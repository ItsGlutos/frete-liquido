import { readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { describe, expect, it } from 'vitest';

const css = readFileSync(resolve(process.cwd(), 'src/styles/site.css'), 'utf8');

describe('site.css', () => {
  it('não embarca texto duplamente codificado', () => {
    expect(css).not.toMatch(/[\u00c3\u00c2\ufffd]|â€/);
  });

  it('gera os separadores com os caracteres corretos', () => {
    expect(css).toContain("content: '\u2014';");
    expect(css).toContain("content: 'custo líquido';");
  });
});
