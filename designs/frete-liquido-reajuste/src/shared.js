window.UI = {
  brl(v, casas) {
    const n = Math.abs(v).toLocaleString('pt-BR', {
      minimumFractionDigits: casas == null ? 2 : casas,
      maximumFractionDigits: casas == null ? 2 : casas,
    });
    return (v < 0 ? '\u2212' : '') + 'R$ ' + n;
  },
  pct(v, casas) {
    const s = Math.abs(v).toFixed(casas == null ? 2 : casas).replace('.', ',');
    return (v > 0 ? '+' : v < 0 ? '\u2212' : '') + s + '%';
  },
  brand(kit, parent, px, color) {
    const el = document.createElement('span');
    el.style.cssText =
      'display:inline-flex;align-items:baseline;gap:' + (px * 0.055) + 'px;' +
      'font-family:' + (kit.fonts.display || kit.fonts.sans) + ';font-size:' + px + 'px;' +
      'font-weight:600;letter-spacing:-0.04em;line-height:1;color:' + (color || 'var(--second)');
    const word = document.createElement('span');
    word.textContent = 'Frete L\u00edquido';
    const dot = document.createElement('span');
    dot.style.cssText =
      'display:inline-block;width:' + (px * 0.13) + 'px;height:' + (px * 0.13) + 'px;' +
      'background:var(--main);transform:translateY(-0.06em)';
    el.append(word, dot);
    parent.append(el);
    return el;
  },
};
