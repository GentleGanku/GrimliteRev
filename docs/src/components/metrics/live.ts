// Brings the build's numbers up to date in the browser: on pages that show any, it reads the
// counter Worker's /live (GitHub's download counts and star dates as the Worker last copied
// them, every 5 minutes, and the Worker's own countries and page views) and rewrites what's
// marked for it. Loaded on every page by Footer.astro. When the Worker can't be read, or hasn't
// copied GitHub's numbers yet, the page keeps the build's numbers.
//   data-live="<key>"      a number: total, stars, views, countries, release:<tag> or
//                          file:<tag>/<file>; with data-unit it reads "12 downloads"
//   data-live-aria         a download button whose label ends in its count (data-live-key)
//   data-live-since        the Metrics page's "Downloads since" figure (metrics.ts)
//   data-live-bars         a ranked list (RankedBars.astro)
//   data-live-chart        a chart, redrawn with its own data and the live numbers (charts.ts)
import worker from '../../data/worker.json';
import type { History, Stars } from '../../data/metrics';
import { countryName, number } from '../../data/figures';
import { downloadsChart, starsChart } from './charts';

interface Live {
	github: { updated: string; releases: Record<string, Record<string, number>>; stars: string[] } | null;
	countries: Record<string, Record<string, number>>;
	pageviews: Record<string, number>;
}

const counted = (n: number, unit?: string) => (unit ? `${number(n)} ${n === 1 ? unit.replace(/s$/, '') : unit}` : number(n));

function sums(live: Live) {
	const values = new Map<string, number>();
	const github = live.github;
	if (github) {
		let total = 0;
		for (const [tag, files] of Object.entries(github.releases)) {
			let release = 0;
			for (const [name, n] of Object.entries(files)) {
				values.set(`file:${tag}/${name}`, n);
				release += n;
			}
			values.set(`release:${tag}`, release);
			total += release;
		}
		values.set('total', total);
		if (github.stars.length > 0) values.set('stars', github.stars.length);
	}
	const countries: Record<string, number> = {};
	for (const perFile of Object.values(live.countries)) {
		for (const [code, n] of Object.entries(perFile)) countries[code] = (countries[code] ?? 0) + n;
	}
	const views = Object.values(live.pageviews).reduce((sum, n) => sum + n, 0);
	if (views > 0) values.set('views', views);
	const countryTotal = Object.values(countries).reduce((sum, n) => sum + n, 0);
	if (countryTotal > 0) values.set('countries', countryTotal);
	return { values, countries };
}

// Rewrites a ranked list: existing rows keep their place in the markup, new ones are copies of
// the first row, and all are put in order with the leader's bar in the accent.
function updateBars(list: HTMLElement, rows: { key: string; value: number; label?: string }[]) {
	const template = list.querySelector<HTMLElement>(':scope > li');
	if (!template || rows.length === 0) return;
	const unit = list.dataset.unit ?? '';
	const max = Math.max(rows[0].value, 1);
	const keep = new Set<Element>();
	rows.forEach((row, i) => {
		let li = list.querySelector<HTMLElement>(`:scope > li[data-key="${CSS.escape(row.key)}"]`);
		if (!li) {
			li = template.cloneNode(true) as HTMLElement;
			li.dataset.key = row.key;
			const link = li.querySelector<HTMLAnchorElement>('.label a');
			if (link) {
				link.textContent = row.label ?? row.key;
				link.href = row.key;
			} else li.querySelector('.label')!.textContent = row.label ?? row.key;
		}
		li.classList.toggle('lead', i === 0);
		li.querySelector('.n')!.textContent = number(row.value);
		li.querySelector('.unit')!.textContent = row.value === 1 ? unit.replace(/s$/, '') : unit;
		li.querySelector<HTMLElement>('.bar')!.style.width = `${Math.max((row.value / max) * 100, 0.5)}%`;
		keep.add(li);
		list.append(li);
	});
	for (const li of [...list.children]) if (!keep.has(li)) li.remove();
}

function chartData<T>(figure: Element): T | null {
	try {
		return JSON.parse(figure.querySelector('script[type="application/json"]')?.textContent ?? 'null');
	} catch {
		return null;
	}
}

function apply(live: Live) {
	const { values, countries } = sums(live);
	const github = live.github;
	const today = github?.updated.slice(0, 10);

	for (const el of document.querySelectorAll<HTMLElement>('[data-live]')) {
		const n = values.get(el.dataset.live!);
		if (n !== undefined) el.textContent = counted(n, el.dataset.unit);
	}
	for (const el of document.querySelectorAll<HTMLElement>('[data-live-aria]')) {
		const n = values.get(el.dataset.liveKey!);
		if (n !== undefined) el.setAttribute('aria-label', el.dataset.liveAria + counted(n, 'downloads'));
	}
	for (const el of document.querySelectorAll<HTMLElement>('[data-live-since]')) {
		const total = values.get('total');
		const release = values.get(`release:${el.dataset.tag}`);
		if (total === undefined || release === undefined) continue;
		const since = total - Number(el.dataset.base);
		const latest = release - Number(el.dataset.before);
		const parts: Record<string, number> = { total: since, latest, older: since - latest };
		for (const part of el.querySelectorAll<HTMLElement>('[data-since]')) part.textContent = number(parts[part.dataset.since!]);
	}

	for (const list of document.querySelectorAll<HTMLElement>('[data-live-bars]')) {
		const kind = list.dataset.liveBars;
		const limit = Number(list.dataset.limit) || Infinity;
		const titles: Record<string, string> = list.dataset.titles ? JSON.parse(list.dataset.titles) : {};
		const rows =
			kind === 'releases'
				? [...list.querySelectorAll<HTMLElement>(':scope > li[data-key]')].map((li) => ({
						key: li.dataset.key!,
						value: values.get(`release:${li.dataset.key}`) ?? Number(li.querySelector('.n')!.textContent!.replace(/\D/g, '')),
					}))
				: kind === 'countries'
					? Object.entries(countries).map(([key, value]) => ({ key, value, label: countryName(key) }))
					: Object.entries(live.pageviews).map(([key, value]) => ({ key, value, label: titles[key] }));
		if (kind === 'releases' && !github) continue;
		updateBars(list, rows.sort((a, b) => b.value - a.value).slice(0, limit));
	}

	if (!github || !today) return;
	for (const figure of document.querySelectorAll('[data-live-chart="downloads"]')) {
		const history = chartData<History>(figure);
		if (!history) continue;
		// The build's rule: one point per month, the current month's replaced by the newest total.
		const point = { month: today.slice(0, 7), date: today, total: values.get('total')! };
		const points = history.points.at(-1)?.month === point.month ? [...history.points.slice(0, -1), point] : [...history.points, point];
		const svg = downloadsChart({ ...history, points });
		if (svg) figure.querySelector('svg')!.outerHTML = svg;
	}
	for (const figure of document.querySelectorAll('[data-live-chart="stars"]')) {
		if (!chartData<Stars>(figure) || github.stars.length === 0) continue;
		const chart = starsChart({ updated: today, total: github.stars.length, dates: github.stars });
		if (!chart) continue;
		figure.querySelector('svg')!.outerHTML = chart.svg;
		figure.querySelector('table')!.innerHTML = chart.table;
	}
}

if (document.querySelector('[data-live], [data-live-bars], [data-live-chart]')) {
	fetch(`${worker.url}/live`)
		.then((res) => (res.ok ? res.json() : null))
		.then((live: Live | null) => live && apply(live))
		.catch(() => {});
}
