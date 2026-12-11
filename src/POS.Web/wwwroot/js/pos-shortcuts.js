// Keyboard flow for the POS screen. F2 focuses search, F4 focuses cash, F8 holds the cart, F9 completes the sale.
// One document-level listener, so the keys work wherever the focus is (including inside inputs).
window.posShortcuts = (() => {
  let handler = null;
  return {
    register(dotNetRef) {
      this.unregister();
      handler = (event) => {
        if (!['F2', 'F4', 'F8', 'F9'].includes(event.key)) return;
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
