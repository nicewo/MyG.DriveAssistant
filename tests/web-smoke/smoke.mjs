// Yayın öncesi denetim: publish çıktısını GitHub Pages gibi alt yolda sunar, Chromium ile açar.
// Kullanım: node tests/web-smoke/smoke.mjs <wwwroot> [alt yol]
import { createServer } from 'node:http';
import { readFile } from 'node:fs/promises';
import { extname, join, resolve, sep } from 'node:path';

const root = resolve(process.argv[2] ?? 'publish/wwwroot');
const base = process.argv[3] ?? '/MyG.DriveAssistant/';
const types = {
    '.html': 'text/html; charset=utf-8',
    '.js': 'text/javascript',
    '.mjs': 'text/javascript',
    '.css': 'text/css',
    '.json': 'application/json',
    '.webmanifest': 'application/manifest+json',
    '.wasm': 'application/wasm',
    '.png': 'image/png',
};

const server = createServer(async (req, res) => {
    const path = decodeURIComponent(new URL(req.url, 'http://localhost').pathname);
    // Alt yol dışındaki istekler Pages'te de bu siteye ulaşmaz
    if (!path.startsWith(base)) return res.writeHead(404).end();
    const file = join(root, path.slice(base.length) || 'index.html');
    if (!file.startsWith(root + sep)) return res.writeHead(403).end();
    try {
        const body = await readFile(file);
        res.writeHead(200, { 'Content-Type': types[extname(file)] ?? 'application/octet-stream' }).end(body);
    } catch {
        const body = await readFile(join(root, '404.html')).catch(() => '');
        res.writeHead(404, { 'Content-Type': types['.html'] }).end(body);
    }
});

await new Promise(done => server.listen(0, '127.0.0.1', done));

const errors = [];
let browser;
try {
    const { chromium } = await import('playwright');
    browser = await chromium.launch();
    const page = await browser.newPage({ viewport: { width: 360, height: 740 } });
    const checkWidth = async screen => {
        const width = await page.evaluate(() => document.documentElement.scrollWidth);
        if (width > 360) errors.push(`yatay taşma (${screen}): ${width}px`);
    };
    // Service worker kurulum hataları sayfa konsoluna düşmeyebilir: bağlam düzeyinde de dinlenir
    page.context().on('console', m => { if (m.type() === 'error') errors.push(`konsol: ${m.text()} ${m.location().url}`); });
    page.on('pageerror', e => errors.push(`sayfa: ${e.message}`));
    page.on('response', r => { if (r.status() >= 400) errors.push(`HTTP ${r.status()}: ${r.url()}`); });

    const home = `http://127.0.0.1:${server.address().port}${base}`;
    await page.goto(home);
    await page.locator('.cards .card-title').first().waitFor({ timeout: 60_000 });
    // Bütünlük özeti tutmazsa service worker kurulamaz ve "ready" hiç gelmez
    await page.evaluate(() => Promise.race([
        navigator.serviceWorker.ready,
        new Promise((_, fail) => setTimeout(() => fail(new Error('service worker kurulamadı')), 60_000)),
    ]));
    if (await page.locator('#blazor-error-ui').isVisible()) errors.push('Blazor hata bandı görünüyor');
    console.log(`Seri kartı: ${await page.locator('.cards .card').count()}`);
    await checkWidth('sürücü');

    await page.locator('.card-pick', { has: page.locator('.card-title', { hasText: /^Delta MS300$/ }) }).click();
    await page.locator('.card.on .chip', { hasText: '400 V' }).click();

    await page.locator('.bottom a', { hasText: 'Kılavuz' }).click();
    await page.getByLabel('Parametre kodu veya adı ara').fill('frekans');
    await page.locator('.manual .cards .card').first().waitFor();
    await checkWidth('kılavuz');

    await page.locator('.bottom a', { hasText: 'Sihirbaz' }).click();
    await page.locator('.card-pick').first().click();
    await page.getByRole('button', { name: 'İleri' }).click();
    const frequency = await page.getByLabel('Frekans (Hz)').inputValue();
    if (frequency !== '50') throw new Error(`Frekans (Hz) varsayılanı 50 olmalı, gelen: "${frequency}"`);
    for (const [label, value] of [['Güç (kW)', '1,5'], ['Gerilim (V)', '400'], ['Akım (A)', '3,5'],
        ['Frekans (Hz)', '50'], ['Devir (d/dk)', '1420']]) {
        await page.getByLabel(label).fill(value);
    }
    await checkWidth('motor');
    await page.getByRole('button', { name: 'İleri' }).click();
    await page.locator('.result .row-pick').first().waitFor();
    await page.locator('.drawing svg').waitFor();
    await checkWidth('sonuç');

    // Ağ kapalı: sunucu da kapatılır, sayfa yalnız service worker önbelleğinden açılmalı
    server.closeAllConnections();
    server.close();
    await page.context().setOffline(true);
    await page.goto(home);
    await page.locator('.cards .card-title').first().waitFor({ timeout: 60_000 });
} catch (e) {
    errors.push(e.message);
} finally {
    await browser?.close();
    if (server.listening) server.close();
}

if (errors.length) {
    console.error(errors.join('\n'));
    process.exit(1);
}
console.log('Web denetimi geçti.');
