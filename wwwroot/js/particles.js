export function resize(canvas) {
    const width = canvas.clientWidth;
    const height = canvas.clientHeight;
    const dpr = window.devicePixelRatio || 1;

    canvas.width = width * dpr;
    canvas.height = height * dpr;

    const ctx = canvas.getContext("2d");
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);

    return [width, height];
}

export function render(canvas, particles) {
    const ctx = canvas.getContext("2d");

    ctx.clearRect(
        0, 0,
        canvas.clientWidth,
        canvas.clientHeight
    );

    ctx.fillStyle = "#C4C1C9";
    ctx.shadowColor = "#C4C1C9";
    ctx.shadowBlur = 6;

    for (const p of particles) {
        ctx.globalAlpha = p.opacity * 0.7;

        ctx.beginPath();
        ctx.arc(p.x, p.y, p.size, 0, Math.PI * 2);
        ctx.fill();
    }

    ctx.globalAlpha = 1;
}