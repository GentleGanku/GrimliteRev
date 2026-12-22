// Grimlite Rev's counter, a Cloudflare Worker with a D1 database. GitHub Pages is static, so
// this records what GitHub doesn't: where the site's downloads come from, the site's page views,
// the Roadmap's votes and its visitor suggestions. Download totals are GitHub's own; the Worker
// keeps a copy of them, and of the stars' dates, so the site can show them live.
//
//   GET  /download/<tag>/<file>  counts one download with the visitor's country, then redirects
//                                to the GitHub release file. The site's download buttons point here.
//   POST /hit                    counts one page view; the body is the page path (text/plain).
//   GET  /votes                  vote counts per Roadmap item, and the items this visitor voted for.
//   POST /vote, POST /unvote     adds or takes back this visitor's vote; the body is the item id.
//   GET  /suggestions            the Roadmap's open visitor suggestions, and how many of them are
//                                this visitor's.
//   POST /suggest                adds a suggestion under Proposed; the body is JSON text
//                                {title, description, author}. Up to 5 open per visitor.
//   GET  /counts                 every count and the open suggestions, read by
//                                docs/scripts/downloads-chart.mjs at build time.
//   GET  /live                   GitHub's download counts and star dates as last copied, with
//                                the countries and page views, read by the site on page load.
//
// Two cron triggers (wrangler.toml): every 5 minutes the Worker copies GitHub's counts into the
// snapshots table, and once a day it starts the site's Deploy docs workflow, which redraws the
// README chart and records the month's total. Both use the GITHUB_TOKEN secret (a fine-grained
// token for this repository with Actions read and write and Contents read).
//
// Suggestions go live at once. To take one down, or to mark one adopted after copying it into
// docs/src/data/roadmap.json under the same id (so its votes carry over), run in worker/:
//   npx wrangler d1 execute grimliterev --remote --command "UPDATE suggestions SET state = 'removed' WHERE id = 's-…'"
//   npx wrangler d1 execute grimliterev --remote --command "UPDATE suggestions SET state = 'adopted' WHERE id = 's-…'"
//
// Visitors are told apart by a SHA-256 hash of their IP and the secret IP_SALT. IPs are never
// stored. POST bodies are text/plain so browsers send them without a CORS preflight.

const TAG = /^v[\w.-]{1,40}$/;
const FILE = /^[\w.-]{1,100}\.(zip|rar|7z)$/;
const ITEM = /^[a-z0-9-]{1,64}$/;
const PAGE = /^\/GrimliteRev\/[\w./-]{0,200}$/;
// Link previews (Discord, Slack and the like) fetch a pasted link without downloading anything.
const BOT = /bot|crawl|spider|preview|discord|slack|telegram|whatsapp|facebookexternalhit|embed|curl\/|wget\//i;

export default {
	async fetch(request, env, ctx) {
		const url = new URL(request.url);
		const parts = url.pathname.split('/').filter(Boolean).map(decodeURIComponent);
		const route = `${request.method} /${parts[0] ?? ''}`;
		try {
			if (request.method === 'OPTIONS') return withCors(request, env, new Response(null, { status: 204 }));
			if ((route === 'GET /download' || route === 'HEAD /download') && parts.length === 3) {
				return download(request, env, ctx, parts[1], parts[2]);
			}
			if (route === 'POST /hit') return withCors(request, env, await hit(request, env));
			if (route === 'GET /votes') return withCors(request, env, await listVotes(request, env));
			if (route === 'POST /vote') return withCors(request, env, await vote(request, env, true));
			if (route === 'POST /unvote') return withCors(request, env, await vote(request, env, false));
			if (route === 'GET /suggestions') return withCors(request, env, await listSuggestions(request, env));
			if (route === 'POST /suggest') return withCors(request, env, await suggest(request, env));
			if (route === 'GET /counts') return withCors(request, env, await counts(env));
			if (route === 'GET /live') return withCors(request, env, await live(env));
			return withCors(request, env, json({ error: 'Not found' }, 404));
		} catch (err) {
			console.error(err);
			return withCors(request, env, json({ error: 'Something went wrong' }, 500));
		}
	},

	async scheduled(event, env, ctx) {
		ctx.waitUntil(event.cron === DAILY ? startDeploy(env) : copyGitHub(env));
	},
};

const REPO_API = 'https://api.github.com/repos/GentleGanku/GrimliteRev';
const WORKFLOW = 'deploy-docs.yml';
// The daily trigger's expression in wrangler.toml; the other trigger copies GitHub's counts.
const DAILY = '0 3 * * *';

function github(env, accept = 'application/vnd.github+json') {
	const headers = { Accept: accept, 'User-Agent': 'grimlite-rev-counter', 'X-GitHub-Api-Version': '2022-11-28' };
	if (env.GITHUB_TOKEN) headers.Authorization = `Bearer ${env.GITHUB_TOKEN}`;
	return headers;
}

async function gitHubJson(env, url, accept) {
	const res = await fetch(url, { headers: github(env, accept) });
	if (!res.ok) throw new Error(`GitHub answered ${res.status} for ${url}`);
	return { body: await res.json(), next: res.headers.get('link')?.match(/<([^>]+)>;\s*rel="next"/)?.[1] };
}

// Copies every published release's download counts per file and the day each star was given
// (the star+json media type adds starred_at; no user names are kept). GitHub only lists stars to
// a signed-in request, so without the token the last copy's star dates are kept. A failed copy
// of the releases keeps the last copy whole.
async function copyGitHub(env) {
	const last = await env.DB.prepare("SELECT body FROM snapshots WHERE key = 'github'").first('body');
	const releases = {};
	try {
		for (let url = `${REPO_API}/releases?per_page=100`; url; ) {
			const page = await gitHubJson(env, url);
			for (const r of page.body) {
				if (!r.draft) releases[r.tag_name] = Object.fromEntries(r.assets.map((a) => [a.name, a.download_count]));
			}
			url = page.next;
		}
	} catch (err) {
		console.error('GitHub release copy failed', err);
		return;
	}
	let stars = [];
	try {
		for (let url = `${REPO_API}/stargazers?per_page=100`; url; ) {
			const page = await gitHubJson(env, url, 'application/vnd.github.star+json');
			for (const s of page.body) stars.push(s.starred_at.slice(0, 10));
			url = page.next;
		}
		stars.sort();
	} catch (err) {
		console.error('GitHub star copy failed', err);
		stars = last ? JSON.parse(last).stars : [];
	}
	await env.DB.prepare(
		`INSERT INTO snapshots (key, body, updated) VALUES ('github', ?1, ?2)
		 ON CONFLICT (key) DO UPDATE SET body = excluded.body, updated = excluded.updated`,
	)
		.bind(JSON.stringify({ releases, stars }), new Date().toISOString())
		.run();
}

// Starts the Deploy docs workflow on main, as its own daily schedule once did.
async function startDeploy(env) {
	const res = await fetch(`${REPO_API}/actions/workflows/${WORKFLOW}/dispatches`, {
		method: 'POST',
		headers: { ...github(env), 'Content-Type': 'application/json' },
		body: JSON.stringify({ ref: 'main' }),
	});
	if (!res.ok) console.error(`Deploy docs didn't start: GitHub answered ${res.status}`, await res.text());
}

// GitHub's numbers as last copied (null before the first copy), and the Worker's own counts.
// Browsers and Cloudflare may keep the answer for a minute.
async function live(env) {
	const [snapshot, downloads, pageviews] = await env.DB.batch([
		env.DB.prepare("SELECT body, updated FROM snapshots WHERE key = 'github'"),
		env.DB.prepare('SELECT tag, file, country, count FROM downloads'),
		env.DB.prepare('SELECT path, SUM(count) AS n FROM pageviews GROUP BY path'),
	]);
	const row = snapshot.results[0];
	const countries = {};
	for (const { tag, file, country, count } of downloads.results) {
		const entry = (countries[`${tag}/${file}`] ??= {});
		entry[country] = (entry[country] ?? 0) + count;
	}
	const response = json({
		github: row ? { updated: row.updated, ...JSON.parse(row.body) } : null,
		countries,
		pageviews: Object.fromEntries(pageviews.results.map((r) => [r.path, r.n])),
	});
	response.headers.set('Cache-Control', 'public, max-age=60');
	return response;
}

// The redirect never waits for the database, and a failed count still sends the file.
function download(request, env, ctx, tag, file) {
	if (!TAG.test(tag) || !FILE.test(file)) return json({ error: 'Unknown file' }, 404);
	const target = `${env.FILES_BASE}/${encodeURIComponent(tag)}/${encodeURIComponent(file)}`;
	const counted = request.method === 'GET' && !BOT.test(request.headers.get('User-Agent') ?? '');
	if (counted) {
		const country = request.cf?.country ?? 'XX';
		ctx.waitUntil(
			env.DB.prepare(
				`INSERT INTO downloads (tag, file, country, count) VALUES (?1, ?2, ?3, 1)
				 ON CONFLICT (tag, file, country) DO UPDATE SET count = count + 1`,
			)
				.bind(tag, file, country)
				.run()
				.catch((err) => console.error('download count failed', err)),
		);
	}
	return new Response(null, { status: 302, headers: { Location: target, 'Cache-Control': 'no-store' } });
}

async function hit(request, env) {
	const path = (await request.text()).trim();
	if (!PAGE.test(path)) return json({ error: 'Unknown page' }, 400);
	const month = new Date().toISOString().slice(0, 7);
	await env.DB.prepare(
		`INSERT INTO pageviews (path, month, count) VALUES (?1, ?2, 1)
		 ON CONFLICT (path, month) DO UPDATE SET count = count + 1`,
	)
		.bind(path, month)
		.run();
	return new Response(null, { status: 204 });
}

async function listVotes(request, env) {
	const voter = await visitor(request, env);
	const [all, mine] = await env.DB.batch([
		env.DB.prepare('SELECT item, COUNT(*) AS n FROM votes GROUP BY item'),
		env.DB.prepare('SELECT item FROM votes WHERE voter = ?1').bind(voter),
	]);
	return json({
		counts: Object.fromEntries(all.results.map((r) => [r.item, r.n])),
		mine: mine.results.map((r) => r.item),
	});
}

async function vote(request, env, add) {
	const item = (await request.text()).trim();
	if (!ITEM.test(item)) return json({ error: 'Unknown item' }, 400);
	const voter = await visitor(request, env);
	const change = add
		? env.DB.prepare('INSERT OR IGNORE INTO votes (item, voter, created) VALUES (?1, ?2, ?3)').bind(item, voter, new Date().toISOString())
		: env.DB.prepare('DELETE FROM votes WHERE item = ?1 AND voter = ?2').bind(item, voter);
	const [, count] = await env.DB.batch([change, env.DB.prepare('SELECT COUNT(*) AS n FROM votes WHERE item = ?1').bind(item)]);
	return json({ item, count: count.results[0].n, voted: add });
}

const OPEN_LIMIT = 5;
const LIMITS = { title: [3, 60], description: [10, 240], author: [0, 32] };
const OPEN_SUGGESTIONS = "SELECT id, title, description, author, created FROM suggestions WHERE state = 'open' ORDER BY created DESC";
const OPEN_BY_VOTER = "SELECT COUNT(*) AS n FROM suggestions WHERE voter = ?1 AND state = 'open'";

// Plain text only: control characters and runs of whitespace fold to single spaces. The site
// renders suggestions as text, never as HTML.
const clean = (value) =>
	String(value ?? '')
		.replace(/[\u0000-\u001f\u007f]+/g, ' ')
		.replace(/\s+/g, ' ')
		.trim();

async function listSuggestions(request, env) {
	const voter = await visitor(request, env);
	const [open, mine] = await env.DB.batch([env.DB.prepare(OPEN_SUGGESTIONS), env.DB.prepare(OPEN_BY_VOTER).bind(voter)]);
	return json({ suggestions: open.results, mine: mine.results[0].n, limit: OPEN_LIMIT });
}

async function suggest(request, env) {
	let body;
	try {
		body = JSON.parse(await request.text());
	} catch {
		return json({ error: "The suggestion couldn't be read." }, 400);
	}
	const fields = {};
	for (const [name, [min, max]] of Object.entries(LIMITS)) {
		const value = clean(body?.[name]);
		if (value.length < min || value.length > max) {
			return json({ error: `The ${name} must be ${min} to ${max} characters.`, field: name }, 400);
		}
		fields[name] = value;
	}
	fields.author ||= 'A visitor';
	const voter = await visitor(request, env);
	const open = await env.DB.prepare(OPEN_BY_VOTER).bind(voter).first('n');
	if (open >= OPEN_LIMIT) return json({ error: `You already have ${OPEN_LIMIT} open suggestions.` }, 429);
	const id = `s-${[...crypto.getRandomValues(new Uint8Array(5))].map((b) => b.toString(16).padStart(2, '0')).join('')}`;
	const created = new Date().toISOString();
	await env.DB.prepare('INSERT INTO suggestions (id, title, description, author, voter, created) VALUES (?1, ?2, ?3, ?4, ?5, ?6)')
		.bind(id, fields.title, fields.description, fields.author, voter, created)
		.run();
	return json({ suggestion: { id, ...fields, created }, mine: open + 1, limit: OPEN_LIMIT }, 201);
}

async function counts(env) {
	const [downloads, pageviews, votes, suggestions] = await env.DB.batch([
		env.DB.prepare('SELECT tag, file, country, count FROM downloads'),
		env.DB.prepare('SELECT path, SUM(count) AS n FROM pageviews GROUP BY path'),
		env.DB.prepare('SELECT item, COUNT(*) AS n FROM votes GROUP BY item'),
		env.DB.prepare(OPEN_SUGGESTIONS),
	]);
	const files = {};
	for (const { tag, file, country, count } of downloads.results) {
		const entry = (files[`${tag}/${file}`] ??= { total: 0, countries: {} });
		entry.total += count;
		entry.countries[country] = (entry.countries[country] ?? 0) + count;
	}
	return json({
		downloads: files,
		pageviews: Object.fromEntries(pageviews.results.map((r) => [r.path, r.n])),
		votes: Object.fromEntries(votes.results.map((r) => [r.item, r.n])),
		suggestions: suggestions.results,
	});
}

async function visitor(request, env) {
	if (!env.IP_SALT) throw new Error('The IP_SALT secret is not set');
	const ip = request.headers.get('CF-Connecting-IP') ?? '';
	const digest = await crypto.subtle.digest('SHA-256', new TextEncoder().encode(`${env.IP_SALT}|${ip}`));
	return [...new Uint8Array(digest)].map((b) => b.toString(16).padStart(2, '0')).join('');
}

function json(data, status = 200) {
	return new Response(JSON.stringify(data), {
		status,
		headers: { 'Content-Type': 'application/json', 'Cache-Control': 'no-store' },
	});
}

// The site may read and send votes; local dev servers may too, for testing. Anything else
// (scripts, the build) gets the data without CORS headers, which only browsers enforce.
function withCors(request, env, response) {
	const origin = request.headers.get('Origin') ?? '';
	if (origin !== env.SITE_ORIGIN && !/^http:\/\/(localhost|127\.0\.0\.1)(:\d+)?$/.test(origin)) return response;
	const headers = new Headers(response.headers);
	headers.set('Access-Control-Allow-Origin', origin);
	headers.set('Access-Control-Allow-Methods', 'GET, POST, OPTIONS');
	headers.set('Access-Control-Allow-Headers', 'Content-Type');
	headers.set('Vary', 'Origin');
	return new Response(response.body, { status: response.status, headers });
}
