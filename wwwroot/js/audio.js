const sounds = new Map();

export async function playSound(path, volume = 1) {
    const url = new URL(path, document.baseURI).href;

    console.log("[Audio] Loading:", url);

    let audio = sounds.get(url);

    if (!audio) {
        audio = new Audio(url);
        sounds.set(url, audio);
    }

    audio.currentTime = 0;
    audio.volume = Math.max(0, Math.min(1, volume));

    try {
        await audio.play();
        console.log("[Audio] Playing:", url);
    } catch (error) {
        console.error("[Audio] Playback failed:", error);
        throw error;
    }
}