// Keyboard flow for the POS screen. F2 focuses search, F3 opens tables, F4 focuses cash, F7 prints kitchen, F8 holds cart, F9 completes sale.
// One document-level listener, so the keys work wherever the focus is (including inside inputs).
window.posShortcuts = (() => {
  let handler = null;
  return {
    register(dotNetRef) {
      this.unregister();
      handler = (event) => {
        if (!['F2', 'F3', 'F4', 'F7', 'F8', 'F9'].includes(event.key)) return;
        event.preventDefault();
        if (event.key === 'F2' || event.key === 'F4') {
          const el = document.getElementById(event.key === 'F2' ? 'pos-search' : 'pos-cash');
          el?.focus();
          el?.select?.();
          return;
        }
        // Commit a half-typed amount first, then let the server see the final values.
        const active = document.activeElement;
        if (active && active !== document.body && typeof active.blur === 'function') active.blur();
        setTimeout(() => dotNetRef.invokeMethodAsync('OnShortcut', event.key), 60);
      };
      document.addEventListener('keydown', handler);
    },
    unregister() {
      if (handler) document.removeEventListener('keydown', handler);
      handler = null;
    },
  };
})();

// Prints a receipt or kitchen ticket URL in a hidden iframe so the cashier stays on a fresh POS screen.
window.posPrintSilent = (url) => {
  const iframe = document.createElement('iframe');
  iframe.style.position = 'fixed';
  iframe.style.right = '0';
  iframe.style.bottom = '0';
  iframe.style.width = '0';
  iframe.style.height = '0';
  iframe.style.border = '0';
  iframe.style.visibility = 'hidden';
  iframe.setAttribute('aria-hidden', 'true');
  iframe.src = url;
  document.body.appendChild(iframe);

  const cleanup = () => {
    setTimeout(() => iframe.remove(), 1500);
  };
  iframe.addEventListener('load', () => {
    try {
      iframe.contentWindow?.addEventListener('afterprint', cleanup, { once: true });
    } catch { /* cross-origin guard */ }
    setTimeout(cleanup, 60000);
  }, { once: true });
};

// Plays a short gentle chime on Dispatch when a new delivery order arrives.
window.posPlayChime = () => {
  try {
    const AudioCtx = window.AudioContext || window.webkitAudioContext;
    if (!AudioCtx) return;
    const ctx = new AudioCtx();
    const now = ctx.currentTime;
    [587.33, 880].forEach((freq, idx) => {
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      osc.type = 'sine';
      osc.frequency.setValueAtTime(freq, now + idx * 0.12);
      gain.gain.setValueAtTime(0.08, now + idx * 0.12);
      gain.gain.exponentialRampToValueAtTime(0.001, now + idx * 0.12 + 0.25);
      osc.connect(gain);
      gain.connect(ctx.destination);
      osc.start(now + idx * 0.12);
      osc.stop(now + idx * 0.12 + 0.26);
    });
  } catch { /* audio blocked before user gesture */ }
};

window.posScrollIntoView = (el) => {
  try {
    el?.scrollIntoView({ behavior: 'smooth', block: 'center' });
  } catch { /* ignore */ }
};
