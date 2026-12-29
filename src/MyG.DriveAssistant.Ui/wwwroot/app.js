// Sonuç adımı: rapor indirme / paylaşma / yazdırma, pano ve ekranı açık tutma

export function copyText(text) {
    return navigator.clipboard.writeText(text);
}

function download(file) {
    const url = URL.createObjectURL(file);
    const a = document.createElement('a');
    a.href = url;
    a.download = file.name;
    document.body.appendChild(a);
    a.click();
    a.remove();
    setTimeout(() => URL.revokeObjectURL(url), 60000);
}

// Dönüş: "shared", "downloaded" veya "cancelled"
export async function shareFile(name, content, type = 'text/html') {
    const file = new File([content], name, { type });
    if (navigator.share && navigator.canShare && navigator.canShare({ files: [file] })) {
        try {
            await navigator.share({ files: [file], title: name });
            return 'shared';
        } catch (e) {
            if (e.name === 'AbortError') return 'cancelled';
        }
    }
    download(file);
    return 'downloaded';
}

// Açılır pencere engellendiyse false
export function printHtml(html) {
    const w = window.open('', '_blank');
    if (!w) return false;
    w.document.open();
    w.document.write(html);
    w.document.close();
    setTimeout(() => { w.focus(); w.print(); }, 300);
    return true;
}

let wanted = false;
let lock = null;

async function acquire() {
    if (!wanted || lock || !('wakeLock' in navigator) || document.visibilityState !== 'visible') return;
    try {
        const sentinel = await navigator.wakeLock.request('screen');
        if (!wanted || lock) {
            await sentinel.release();
            return;
        }
        lock = sentinel;
        sentinel.addEventListener('release', () => { if (lock === sentinel) lock = null; });
    } catch {
        // Pil tasarrufu vb. reddedebilir; ekran normal davranır
    }
}

export async function keepAwake() {
    wanted = true;
    document.addEventListener('visibilitychange', acquire);
    await acquire();
}

export async function allowSleep() {
    wanted = false;
    document.removeEventListener('visibilitychange', acquire);
    const current = lock;
    lock = null;
    if (current) await current.release();
}
