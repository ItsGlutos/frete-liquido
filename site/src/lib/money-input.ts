export function parseDraft(value: string) {
  const clean = value.replace(/[^\d.,]/g, '');
  if (!clean) return NaN;

  const lastDot = clean.lastIndexOf('.');
  const lastComma = clean.lastIndexOf(',');
  let decimalSeparator = '';

  if (lastDot >= 0 && lastComma >= 0) {
    // O separador que aparece por último é o decimal; o outro é de milhar.
    decimalSeparator = lastDot > lastComma ? '.' : ',';
  } else if (lastDot >= 0 || lastComma >= 0) {
    const separator = lastDot >= 0 ? '.' : ',';
    const parts = clean.split(separator);

    if (parts.length > 2) {
      // Vários separadores iguais: só é válido como milhar (todos os grupos com 3 dígitos).
      if (!parts.slice(1).every(part => part.length === 3)) return NaN;
    } else {
      const [integer, fraction] = parts;
      const grouped = fraction.length === 3 && integer.length <= 3;
      if (!grouped) decimalSeparator = separator;
    }
  }

  let normalized: string;
  if (decimalSeparator) {
    const cut = clean.lastIndexOf(decimalSeparator);
    const integer = clean.slice(0, cut).replace(/[.,]/g, '');
    const fraction = clean.slice(cut + 1).replace(/[.,]/g, '');
    normalized = `${integer}.${fraction}`;
  } else {
    normalized = clean.replace(/[.,]/g, '');
  }

  const number = Number(normalized);
  return Number.isFinite(number) ? number : NaN;
}
