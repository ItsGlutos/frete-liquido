const { seg, eo, TextFx } = kit;

kit.scene('compromissos', {
  init(kit) {
    const rows = [
      ['01', 'Não recria imposto.', 'A conta de CBS e IBS vem da calculadora oficial da Receita.'],
      ['02', 'Diz o peso de cada número.', 'Lei, referência ou premissa — no mesmo lugar.'],
      ['03', 'Abre a conta.', 'Bruto, imposto, crédito, líquido — e projeta até 2033.'],
      ['04', 'Falha à vista.', 'Sem o motor, mostra o erro. Não inventa número.'],
    ];
    const Y = [346, 456, 566, 676];
    let html = '<div class="ground"><div class="cp-cam">' +
      '<div class="words cp-words" style="left:150px;top:190px;width:1400px"><h1 class="line">O que o Frete Líquido garante.</h1></div>' +
      '<div class="rule cp-r0" style="left:150px;right:150px;top:320px;transform-origin:left center"></div>' +
      '<span class="note cp-foot" style="position:absolute;left:150px;top:798px;width:1520px;font-size:23px;color:var(--ink-2)">Dois motores oficiais: regime regular e Simples Nacional. Rodando na sua máquina.</span>';
    rows.forEach((r, i) => {
      html += '<div class="cp-row" style="position:absolute;left:150px;top:' + Y[i] + 'px;width:1620px">' +
        '<span class="num cp-n' + i + '" style="position:absolute;left:0;top:8px;font-size:19px;letter-spacing:0.12em;color:var(--main)">' + r[0] + '</span>' +
        '<span class="line cp-t' + i + '" style="position:absolute;left:70px;top:0;width:620px;font-size:34px;line-height:1.15">' + r[1] + '</span>' +
        '<span class="note cp-d' + i + '" style="position:absolute;left:750px;top:10px;width:800px;font-size:23px">' + r[2] + '</span>' +
        '</div>';
      if (i < 3) {
        html += '<div class="rule cp-r' + (i + 1) + '" style="left:150px;right:150px;top:' + (430 + i * 110) + 'px;transform-origin:left center"></div>';
      }
    });
    html += '<div class="rule cp-r4" style="left:150px;right:150px;top:740px;transform-origin:left center"></div></div></div>';
    kit.stage.append(kit.h(html));
    const q = (s) => kit.stage.querySelector(s);
    this.cam = new kit.Camera(q('.cp-cam'));
    this.cam.set([
      { t: 0, cx: 960, cy: 540, z: 1, hold: 1.4, drift: [0, -0.4, 0.003] },
      { t: 4.2, cx: 952, cy: 528, z: 1.02 },
    ]);
    this.line = q('.line');
    this.foot = q('.cp-foot').style;
    this.rules = [0, 1, 2, 3, 4].map((i) => q('.cp-r' + i).style);
    this.rows = [0, 1, 2, 3].map((i) => ({
      n: q('.cp-n' + i).style,
      t: q('.cp-t' + i).style,
      d: q('.cp-d' + i).style,
    }));
  },
  render(t) {
    this.cam.apply(t);
    TextFx.fadeFromRight(this.line, t, 0.05, { stagger: 0.09, dur: 0.5 });
    this.rules.forEach((r, i) => {
      r.transform = 'scaleX(' + eo(seg(t, 0.16 + i * 0.24, 0.5 + i * 0.24)) + ')';
    });
    this.rows.forEach((row, i) => {
      const t0 = 0.22 + i * 0.24;
      const p = eo(seg(t, t0, t0 + 0.34));
      row.n.opacity = p;
      row.t.opacity = p;
      row.d.opacity = p;
      row.t.transform = 'translateY(' + (1 - p) * 10 + 'px)';
      row.d.transform = 'translateY(' + (1 - p) * 10 + 'px)';
    });
    const f = eo(seg(t, 1.55, 1.9));
    this.foot.opacity = f;
    this.foot.transform = 'translateY(' + (1 - f) * 8 + 'px)';
  },
});
