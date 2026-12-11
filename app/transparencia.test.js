import assert from 'node:assert/strict'
import { readFile } from 'node:fs/promises'
import path from 'node:path'
import test from 'node:test'
import { fileURLToPath } from 'node:url'

import { AVISOS_URL, MOTORES, TRANSPARENCIA_URL } from './engine.js'

const RAIZ = path.dirname(fileURLToPath(import.meta.url))

test('motores declaram repositório, licença MIT e versão incorporada', () => {
  for (const motor of Object.values(MOTORES)) {
    assert.match(motor.repositorio, /^https:\/\/github\.com\/ReceitaFederal\//)
    assert.equal(motor.licenca, 'MIT')
    assert.match(motor.versaoIncorporada, /^\d+\.\d+\.\d+$/)
  }
  assert.equal(MOTORES.regimeRegular.versaoIncorporada, '1.7.2')
  assert.equal(MOTORES.simplesNacional.versaoIncorporada, '1.0.2')
  assert.match(TRANSPARENCIA_URL, /TRANSPARENCY\.md$/)
  assert.match(AVISOS_URL, /THIRD_PARTY_NOTICES\.md$/)
})

test('página local de transparência aponta para os dois repositórios oficiais', async () => {
  const html = await readFile(path.join(RAIZ, 'public', 'transparencia.html'), 'utf8')

  assert.match(html, /ReceitaFederal\/calculadora-rtc-regime-regular/)
  assert.match(html, /ReceitaFederal\/calculadora-rtc-simples-nacional/)
  assert.match(html, /versão incorporada 1\.7\.2/)
  assert.match(html, /versão incorporada 1\.0\.2/)
  assert.match(html, /licença MIT/i)
  assert.match(html, /não é afiliado, mantido, patrocinado\s+ou endossado/i)
  assert.match(html, /TRANSPARENCY\.md/)
  assert.match(html, /THIRD_PARTY_NOTICES\.md/)
})

test('interface principal expõe a transparência no rodapé', async () => {
  const html = await readFile(path.join(RAIZ, 'public', 'index.html'), 'utf8')

  assert.match(html, /href="\/transparencia\.html"/)
  assert.match(html, /ReceitaFederal\/calculadora-rtc-regime-regular/)
  assert.match(html, /sem vínculo ou endosso/i)

  const script = await readFile(path.join(RAIZ, 'public', 'app.js'), 'utf8')
  assert.match(script, /transparencia\.html/)
  assert.match(script, /motores publicados pela Receita/)
})
