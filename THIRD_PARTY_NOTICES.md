# Avisos de terceiros

O **Frete Líquido** é distribuído sob a licença proprietária descrita em
[LICENSE](LICENSE). Este arquivo mantém os avisos e as licenças dos componentes
de terceiros incorporados ou usados pelo projeto. Nada na licença proprietária
restringe os direitos concedidos pelas licenças abaixo sobre os respectivos
componentes.

## Motores oficiais da Receita Federal

O projeto incorpora e deriva dos seguintes softwares, ambos distribuídos sob a
licença MIT:

- **Calculadora RTC — Regime Regular**  
  <https://github.com/ReceitaFederal/calculadora-rtc-regime-regular>  
  Copyright (c) 2026 Receita Federal do Brasil

- **Calculadora RTC — Simples Nacional**  
  <https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional>  
  Copyright (c) 2026 Receita Federal do Brasil  
  O subtree em `simples-nacional/` mantém o arquivo original
  [`simples-nacional/LICENSE`](simples-nacional/LICENSE).

### Licença MIT

```text
MIT License

Copyright (c) 2026 Receita Federal do Brasil

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## Maven Wrapper

Os scripts `mvnw` e `mvnw.cmd` são derivados do Maven Wrapper, distribuído sob a
[Apache License 2.0](https://www.apache.org/licenses/LICENSE-2.0).

## Dependências de terceiros

As bibliotecas e ferramentas usadas pelo projeto — incluindo Spring Boot,
SQLite JDBC, Flyway, Springdoc, Avalonia, .NET, React, Vite e GSAP — permanecem
sob suas próprias licenças. As versões e os metadados estão nos arquivos
`pom.xml`, `simples-nacional/pom.xml`, `app/package.json`, `site/package.json`,
`site/package-lock.json` e nos projetos `.csproj` do diretório `desktop/`.
