const { seg, eo } = kit;

const CSS = `
.ct-root{position:absolute;inset:0;background:#070B11;color:#F2F5FA;font-family:var(--sans,system-ui,sans-serif)}
.ct-side{position:absolute;left:0;top:0;bottom:0;width:363px;background:#090E15;border-right:1px solid #1A2330}
.ct-mark{position:absolute;left:40px;top:40px;font-family:var(--display,var(--sans,sans-serif));font-size:34px;font-weight:600;letter-spacing:-0.03em}
.ct-tagline{position:absolute;left:40px;top:96px;font-size:15px;color:#8A97A9}
.ct-nav{position:absolute;left:20px;right:20px;height:52px;border-radius:4px;display:flex;align-items:center;gap:16px;padding:0 20px}
.ct-nav b{font-family:var(--mono,monospace);font-size:15px;font-weight:500;color:#8A97A9;letter-spacing:0.08em}
.ct-nav span{font-size:19px;font-weight:500;color:#C3CDDB}
.ct-nav.on{background:#101925}
.ct-nav.on span{color:#F2F5FA}
.ct-nav.on b{color:#FF6A2C}
.ct-cap{position:absolute;left:40px;font-family:var(--mono,monospace);font-size:13px;letter-spacing:0.14em;text-transform:uppercase;color:#8A97A9}
.ct-side-note{position:absolute;left:40px;font-size:16px;color:#C3CDDB}
.ct-bullet{display:inline-block;width:7px;height:7px;background:#FF6A2C;margin-right:9px;vertical-align:1px}
.ct-top{position:absolute;left:363px;right:0;top:0;height:84px;background:#090E15;border-bottom:1px solid #1A2330;display:flex;align-items:center;justify-content:space-between;padding:0 64px}
.ct-crumb{font-size:17px;color:#8A97A9}
.ct-crumb b{color:#F2F5FA;font-weight:500}
.ct-btn{border:1px solid #52627A;border-radius:4px;padding:10px 18px;font-size:17px;color:#E4EAF3}
.ct-main{position:absolute;left:427px;right:64px;top:0;bottom:0}
.ct-h1{position:absolute;left:0;top:108px;font-family:var(--display,var(--sans,sans-serif));font-size:44px;font-weight:600;letter-spacing:-0.035em;line-height:1}
.ct-sub{position:absolute;left:0;top:170px;font-size:19px;color:#8A97A9}
.ct-h2{position:absolute;left:0;font-family:var(--display,var(--sans,sans-serif));font-size:26px;font-weight:600;letter-spacing:-0.03em}
.ct-small{position:absolute;left:0;font-size:16px;color:#8A97A9}
.ct-rule{position:absolute;left:0;right:0;height:1px;background:#1A2330}
.ct-chip{position:absolute;border:1px solid #1A2330;border-radius:4px;padding:6px 10px;font-family:var(--mono,monospace);font-size:12px;letter-spacing:0.15em;text-transform:uppercase;color:#8A97A9}
.ct-row{position:absolute;left:0;width:720px;display:flex;justify-content:space-between;align-items:baseline}
.ct-l{font-size:18px;color:#E4EAF3}
.ct-v{font-family:var(--mono,monospace);font-size:18px;font-variant-numeric:tabular-nums;color:#F2F5FA}
.ct-hot{color:#FF6A2C}
.ct-sec{position:absolute;left:0;font-family:var(--mono,monospace);font-size:13px;letter-spacing:0.14em;text-transform:uppercase;color:#8A97A9}
.ct-dash{position:absolute;left:0;width:720px;height:0;border-top:1px dashed #3A4757}
.ct-tot{position:absolute;left:0;width:720px;text-align:right;font-family:var(--mono,monospace);font-size:42px;font-weight:500;letter-spacing:-0.03em;font-variant-numeric:tabular-nums}
.ct-note{position:absolute;left:0;font-size:15px;color:#8A97A9}
.ct-prem{position:absolute;left:783px;top:0;bottom:0;width:646px}
.ct-prow{position:absolute;left:0;right:0;height:40px;display:flex;justify-content:space-between;align-items:center;border-bottom:1px solid #161F2B}
.ct-pl{font-family:var(--mono,monospace);font-size:13px;letter-spacing:0.12em;text-transform:uppercase;color:#8A97A9}
.ct-pv{font-size:17px;color:#E4EAF3}
.ct-pnote{position:absolute;left:16px;width:620px;font-size:15px;line-height:1.5;color:#C3CDDB}
.ct-dot{position:absolute;left:0;top:6px;width:6px;height:6px;background:#FF6A2C;border-radius:50%}
`;

kit.scene('conta', {
  init(kit) {
    kit.css(CSS);
    const R = [
      [356, 'Faturamento bruto', 'R$ 66.500,00', '', 0.42, 'row'],
      [406, 'Crédito recuperável', '', '', 0.56, 'sec'],
      [432, 'ICMS 7,00%', 'R$ 4.655,00', '', 0.68, 'row'],
      [478, 'PIS/COFINS 9,25%', 'R$ 6.151,25', '', 0.8, 'row'],
      [524, 'Crédito', 'R$ 10.806,25', 'ct-hot', 0.92, 'row'],
      [570, 'Fase de teste · sem crédito', '', '', 1.06, 'sec'],
      [596, 'CBS/IBS 1,00%', 'R$ 665,00', '', 1.18, 'row'],
    ];
    const P = [
      ['Competência', 'Novembro de 2026'],
      ['Dias', '19 dias úteis'],
      ['Diária', 'R$ 3.500,00'],
      ['Rota', 'SP → BA'],
      ['Regime', 'Regime regular'],
      ['Operação', 'B2B'],
      ['Pagadora', 'Lucro Real'],
    ];
    let rows = '';
    R.forEach(([y, label, value, vcls, t, kind]) => {
      if (kind === 'sec') {
        rows += '<div class="ct-sec ct-anim" data-t="' + t + '" style="top:' + y + 'px">' + label + '</div>';
      } else {
        rows += '<div class="ct-row ct-anim" data-t="' + t + '" style="top:' + y + 'px">' +
          '<span class="ct-l">' + label + '</span>' +
          (value ? '<span class="ct-v ' + vcls + '">' + value + '</span>' : '') + '</div>';
      }
    });
    let prem = '';
    P.forEach((r, i) => {
      prem += '<div class="ct-prow ct-anim" data-t="' + (1.5 + i * 0.08) + '" style="top:' + (306 + i * 44) + 'px">' +
        '<span class="ct-pl">' + r[0] + '</span><span class="ct-pv">' + r[1] + '</span></div>';
    });
    kit.stage.append(kit.h(
      '<div class="ct-root"><div class="ct-side">' +
      '<div class="ct-mark">Frete Líquido.</div>' +
      '<div class="ct-tagline">Custo líquido de frete</div>' +
      '<div class="ct-nav" style="top:196px"><b>01</b><span>Norte</span></div>' +
      '<div class="ct-nav" style="top:248px"><b>02</b><span>Horizonte</span></div>' +
      '<div class="ct-nav" style="top:300px"><b>03</b><span>Comparador</span></div>' +
      '<div class="ct-nav on" style="top:352px"><b>04</b><span>Memória</span></div>' +
      '<div class="ct-cap" style="top:452px">Cenário</div>' +
      '<div class="ct-side-note" style="top:478px;color:#F2F5FA">Carreta dedicada · SP → BA</div>' +
      '<div class="ct-side-note" style="top:508px">SP → BA · nov 2026</div>' +
      '<div class="ct-side-note" style="top:534px">Regime regular · B2B</div>' +
      '<div class="ct-side-note" style="top:572px;color:#8A97A9">Editar cenário</div>' +
      '<div class="ct-cap" style="top:930px">Motores</div>' +
      '<div class="ct-side-note" style="top:958px;font-size:17px"><span class="ct-bullet"></span>1.7.2 · SN offline</div>' +
      '<div class="ct-side-note" style="top:990px;font-size:15px;color:#8A97A9">Base V0073 · verifique os motores</div>' +
      '<div class="ct-side-note" style="top:1030px;font-size:16px;color:#8A97A9">Versão anterior ↗</div>' +
      '</div>' +
      '<div class="ct-top"><span class="ct-crumb">Painel <b>/</b> <b>Memória</b></span><span class="ct-btn">Exportar</span></div>' +
      '<div class="ct-main">' +
      '<div class="ct-h1">A conta aberta</div>' +
      '<div class="ct-sub">Cada tributo e cada crédito do frete do mês selecionado.</div>' +
      '<div class="ct-rule" style="top:230px"></div>' +
      '<div class="ct-h2 ct-anim" data-t="0.3" style="top:258px">Novembro de 2026</div>' +
      '<div class="ct-small ct-anim" data-t="0.34" style="top:298px">19 dias úteis · R$ 3.500,00/dia</div>' +
      '<div class="ct-chip ct-anim" data-t="0.38" style="left:660px;top:256px">Recibo</div>' +
      '<div class="ct-rule ct-anim" data-t="0.28" style="top:340px;right:auto;width:720px"></div>' +
      rows +
      '<div class="ct-dash ct-anim" data-t="1.3" style="top:640px"></div>' +
      '<div class="ct-sec ct-anim" data-t="1.36" style="top:686px">Custo líquido</div>' +
      '<div class="ct-tot ct-anim" data-t="1.44" style="top:666px">R$ 55.693,75</div>' +
      '<div class="ct-note ct-anim" data-t="1.56" style="top:748px">Crédito de 16,25% sobre o faturamento bruto.</div>' +
      '<div class="ct-prem">' +
      '<div class="ct-h2 ct-anim" data-t="1.42" style="top:258px">Premissas</div>' +
      prem +
      '<div class="ct-dot ct-anim" data-t="2.1" style="top:664px"></div>' +
      '<div class="ct-pnote ct-anim" data-t="2.1" style="top:656px">CBS e IBS de 2026 estão em fase de teste e não entram no crédito nem no custo líquido.</div>' +
      '<div class="ct-note ct-anim" data-t="2.2" style="top:742px">Base V0073 · CBS/IBS pelo motor 1.7.2 · LC 214/2025</div>' +
      '</div>' +
      '<div class="ct-note ct-anim" data-t="2.34" style="top:862px;font-size:17px;color:#E4EAF3">Memória do motor</div>' +
      '<div class="ct-note ct-anim" data-t="2.34" style="top:864px;left:auto;right:0;font-size:14px">HTTP 200 · API 1.7.2 · base V0073</div>' +
      '<div class="ct-rule ct-anim" data-t="2.4" style="top:952px"></div>' +
      '<div class="ct-note ct-anim" data-t="2.44" style="top:972px;font-size:15px">Cálculo pela LC 214/2025 · 19 dias úteis em novembro de 2026</div>' +
      '<div class="ct-note ct-anim" data-t="2.44" style="top:972px;left:auto;right:0;font-size:14px">Base V0073 · CBS/IBS pelo motor 1.7.2</div>' +
      '</div></div>'
    ));
    const q = (s) => kit.stage.querySelector(s);
    this.cam = new kit.Camera(q('.ct-root'));
    this.cam.set([
      { t: 0, cx: 960, cy: 540, z: 1, hold: 0.55, drift: [0, -0.8, 0.003] },
      { t: 2.35, cx: 1080, cy: 566, z: 1.36 },
      { t: 6, cx: 1082, cy: 572, z: 1.38 },
    ]);
    this.anims = Array.from(kit.stage.querySelectorAll('.ct-anim')).map((el) => ({
      el,
      t0: parseFloat(el.getAttribute('data-t')),
    }));
  },
  render(t) {
    this.cam.apply(t);
    for (const a of this.anims) {
      const p = eo(seg(t, a.t0, a.t0 + 0.34));
      a.el.style.opacity = p;
      a.el.style.transform = 'translateY(' + (1 - p) * 9 + 'px)';
    }
  },
});
