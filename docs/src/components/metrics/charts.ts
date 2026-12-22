// The Metrics page's two charts as SVG markup, drawn at build time (DownloadsChart.astro,
// StarsChart.astro) and again in the browser when the live numbers arrive (live.ts), so both
// draws match. Imports nothing that needs Node.
import type { History, Stars } from '../../data/metrics';
import { compact, longDate, niceStep, number } from '../../data/figures';
import { LabelPlacer } from './labels';

const W = 720;
const P = { left: 56, right: 24, top: 28, bottom: 44 };
const f = (n: number) => n.toFixed(1);
const t = (d: string) => Date.parse(`${d.slice(0, 10)}T00:00:00Z`);
const esc = (s: string) => s.replace(/[&<>"]/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c]!);
const text = (cls: string, x: number, y: number, anchor: string, body: string | number) =>
	`<text class="${cls}" x="${f(x)}" y="${f(y)}" text-anchor="${anchor}">${esc(String(body))}</text>`;

function axes(H: number, yMax: number, step: number, start: number, end: number, y: (n: number) => number) {
	const out: string[] = [];
	for (let n = 0; n <= yMax; n += step) {
		out.push(
			`<g class="grid"><line x1="${P.left}" x2="${W - P.right}" y1="${f(y(n))}" y2="${f(y(n))}" />${text('', P.left - 10, y(n) + 4, 'end', compact(n))}</g>`,
		);
	}
	for (let yr = new Date(start).getUTCFullYear() + 1; Date.UTC(yr, 0, 1) < end; yr++) {
		out.push(text('year', P.left + ((Date.UTC(yr, 0, 1) - start) / (end - start)) * (W - P.left - P.right), H - 14, 'middle', yr));
	}
	return out.join('');
}

// Total downloads over time. GitHub keeps no download dates, so the chart has two parts:
//   - Dashed: the running total after each release, counted on the first recording and placed
//     at its release date, joined by straight lines.
//   - Solid line and dots: the all-release total recorded once a month since then.
// Every checkpoint carries its total beside its point. Labels never overlap (labels.ts); one with
// no free spot is left out, except the newest total. Null without a history.
export function downloadsChart(history: History | null): string | null {
	const H = 300;
	const steps = history?.baseline.releases ?? [];
	const points = history?.points ?? [];
	if (!history || steps.length === 0) return null;

	const start = t(steps[0].published);
	const lastDate = points.at(-1)?.date ?? history.baseline.recordedFrom;
	const end = Math.max(t(lastDate), t(steps.at(-1)!.published)) + 60 * 864e5;
	const stepTotal = steps.reduce((sum, r) => sum + r.downloads, 0);
	const top = Math.max(stepTotal, ...points.map((p) => p.total), 1);
	const step = niceStep(top);
	const yMax = Math.ceil(top / step) * step;
	const x = (d: string) => P.left + ((t(d) - start) / (end - start)) * (W - P.left - P.right);
	const y = (n: number) => H - P.bottom - (n / yMax) * (H - P.top - P.bottom);

	// Labels may use the margin left of the plot, except where the y-axis numbers are.
	const placer = new LabelPlacer({ x0: 0, y0: 0, x1: W, y1: H - P.bottom - 2 });
	for (let n = 0; n <= yMax; n += step) placer.block(P.left - 44, y(n) - 8, 36, 16);
	const width = (s: string, size: number, em = 0.58) => s.length * size * em;

	let sum = 0;
	let stepPath = '';
	let prev: { x: number; y: number } | null = null;
	const corners: { x: number; y: number; total: number; downloads: number }[] = [];
	for (const r of steps) {
		const px = x(r.published);
		const before = sum;
		sum += r.downloads;
		// Straight from one release's running total to the next: sharp corners, no stairs.
		if (sum === before && prev) continue;
		stepPath += stepPath ? ` L${f(px)},${f(y(sum))}` : `M${f(px)},${f(y(sum))}`;
		if (prev) placer.line(prev.x, prev.y, px, y(sum));
		prev = { x: px, y: y(sum) };
		// A release with no downloads (v1.1) sits on the previous step, so it gets no label of its own.
		if (r.downloads > 0) corners.push({ x: px, y: y(sum), total: sum, downloads: r.downloads });
	}
	const recordedStart = history.baseline.recordedFrom;
	stepPath += ` L${f(x(recordedStart))},${f(y(stepTotal))}`;
	if (prev) placer.line(prev.x, prev.y, x(recordedStart), prev.y);

	const dots = points.map((p) => ({ x: x(p.date), y: y(p.total), total: p.total }));
	const linePath = dots.length
		? `M${f(x(recordedStart))},${f(y(stepTotal))} ` + dots.map((d) => `L${f(d.x)},${f(d.y)}`).join(' ')
		: '';
	let from = { x: x(recordedStart), y: y(stepTotal) };
	for (const d of dots) {
		placer.line(from.x, from.y, d.x, d.y);
		from = d;
	}
	for (const c of corners) placer.point(c.x, c.y, 4);
	for (const d of dots) placer.point(d.x, d.y, 6);

	// Most important first: the newest total, then the releases by their own size, then the
	// older months, newest first. A release label with no spot as a full number tries "67.8k".
	const newest = dots.at(-1);
	const latest = points.at(-1);
	const newestSpot = newest ? placer.place(newest.x, newest.y, width(number(newest.total), 26, 0.45), 26, true) : null;
	const short = (n: number) => (n >= 1e3 ? `${+(n / 1e3).toFixed(1)}k` : String(n));
	const labels: string[] = [];
	for (const c of [...corners].sort((a, b) => b.downloads - a.downloads)) {
		for (const s of [number(c.total), short(c.total)]) {
			const spot = placer.place(c.x, c.y, width(s, 13), 16);
			if (spot) {
				labels.push(text('mark', spot.x, spot.y, spot.anchor, s));
				break;
			}
		}
	}
	for (const d of dots.slice(0, -1).reverse()) {
		const spot = placer.place(d.x, d.y, width(number(d.total), 13), 16);
		if (spot) labels.push(text('mark', spot.x, spot.y, spot.anchor, number(d.total)));
	}

	const desc = `Release counts as of ${longDate(recordedStart)} placed at each release date, then the recorded monthly total${latest ? `, ${number(latest.total)} on ${longDate(latest.date)}` : ''}.`;
	return [
		`<svg viewBox="0 0 ${W} ${H}" role="img" aria-labelledby="chart-title chart-desc">`,
		`<title id="chart-title">Total downloads over time</title><desc id="chart-desc">${esc(desc)}</desc>`,
		axes(H, yMax, step, start, end, y),
		`<path class="steps" d="${stepPath}" />`,
		linePath ? `<path class="line" d="${linePath}" />` : '',
		...corners.map((c) => `<circle class="corner" cx="${f(c.x)}" cy="${f(c.y)}" r="3.5" />`),
		...dots.map((d) => `<circle class="dot" cx="${f(d.x)}" cy="${f(d.y)}" r="5" />`),
		...labels,
		newest && newestSpot ? text('latest', newestSpot.x, newestSpot.y, newestSpot.anchor, number(newest.total)) : '',
		'</svg>',
	].join('');
}

// GitHub stars over time: one point per month that gained stars (the running total after that
// month's last star, placed on that day), joined by straight lines. A point shows its total when
// hovered, and the table lists every month for screen readers. Removed stars aren't in GitHub's
// list, so the line shows today's stargazers by the day they starred. Null without stars.
export function starsChart(stars: Stars | null): { svg: string; table: string } | null {
	const H = 260;
	const dates = stars?.dates ?? [];
	if (!stars || dates.length === 0) return null;

	const start = t(dates[0]) - 30 * 864e5;
	const end = Math.max(t(stars.updated), t(dates.at(-1)!)) + 30 * 864e5;
	const step = niceStep(dates.length);
	const yMax = Math.max(Math.ceil(dates.length / step) * step, step);
	const x = (d: string) => P.left + ((t(d) - start) / (end - start)) * (W - P.left - P.right);
	const y = (n: number) => H - P.bottom - (n / yMax) * (H - P.top - P.bottom);

	const months: { date: string; total: number }[] = [];
	dates.forEach((d, i) => {
		if (months.at(-1)?.date.slice(0, 7) === d.slice(0, 7)) months.at(-1)!.date = d;
		else months.push({ date: d, total: 0 });
		months.at(-1)!.total = i + 1;
	});
	const dots = months.map((m) => ({ x: x(m.date), y: y(m.total), total: m.total }));
	// The line starts from zero on the first of the first star's month.
	const originDate = `${dates[0].slice(0, 7)}-01`;
	const line = x(originDate) < dots[0].x ? [{ x: x(originDate), y: y(0) }, ...dots] : dots;
	const path = line.map((p, i) => `${i ? 'L' : 'M'}${f(p.x)},${f(p.y)}`).join(' ');

	// The newest total is always shown, set large. Each other month shows its total only while
	// its point is hovered: just above the point, or below it near the top edge.
	const placer = new LabelPlacer({ x0: 0, y0: 0, x1: W, y1: H - P.bottom - 2 });
	for (let i = 1; i < line.length; i++) placer.line(line[i - 1].x, line[i - 1].y, line[i].x, line[i].y);
	for (const d of dots) placer.point(d.x, d.y, 4);
	const newest = dots.at(-1)!;
	const newestSpot = placer.place(newest.x, newest.y, number(newest.total).length * 26 * 0.45, 26, true);
	const monthName = (iso: string) =>
		new Date(`${iso.slice(0, 7)}-01T00:00:00Z`).toLocaleDateString('en-GB', { month: 'long', year: 'numeric', timeZone: 'UTC' });
	const hovers = months.slice(0, -1).map((m, i) => {
		const d = dots[i];
		const ty = d.y - 12 > 14 ? d.y - 12 : d.y + 22;
		return (
			`<g class="pt"><title>${esc(`${monthName(m.date)}: ${number(d.total)} stars`)}</title>` +
			`<circle class="hit" cx="${f(d.x)}" cy="${f(d.y)}" r="10" /><circle class="dot" cx="${f(d.x)}" cy="${f(d.y)}" r="3.5" />` +
			`${text('mark', Math.min(Math.max(d.x, 14), W - 14), ty, 'middle', d.total)}</g>`
		);
	});

	const desc = `${number(dates.length)} stars, the first on ${longDate(dates[0])} and the latest on ${longDate(dates.at(-1)!)}.`;
	const svg = [
		`<svg viewBox="0 0 ${W} ${H}" role="img" aria-labelledby="stars-title stars-desc">`,
		`<title id="stars-title">GitHub stars over time</title><desc id="stars-desc">${esc(desc)}</desc>`,
		axes(H, yMax, step, start, end, y),
		`<path class="line" d="${path}" />`,
		...hovers,
		`<circle class="dot" cx="${f(newest.x)}" cy="${f(newest.y)}" r="4.5" />`,
		newestSpot ? text('latest', newestSpot.x, newestSpot.y, newestSpot.anchor, number(newest.total)) : '',
		'</svg>',
	].join('');
	const table =
		'<caption>GitHub stars by month</caption><tr><th scope="col">Month</th><th scope="col">Stars</th></tr>' +
		months.map((m) => `<tr><td>${esc(monthName(m.date))}</td><td>${m.total}</td></tr>`).join('');
	return { svg, table };
}
