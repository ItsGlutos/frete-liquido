const { seg, eo, eob, lerp, TextFx } = kit;

kit.scene('resposta', {
  init(kit) {
    const R = [
      { y: 440, lab: 'Pedido de +8%', b: '71.820,00', l: '60.687,90', t: 0.85, hot: false },
      { y: 520, lab: 'Preço travado', b: '66.500,00', l: '56.192,50', t: 1.08, hot: false },
      { y: 600, lab: 'Repasse neutro', b: '65.909,76', l: '55.693,75', t: 1.31, hot: true },
    ];
    let rows = '';
    R.forEach((r, i) => {
      rows += '<div class="rp-row" style="position:absolute;left:150px;top:' + r.y + 'px;width:1620px">' +
        '<span class="rp-lab" style="position:absolute;left:0;top:0;font-size:26px;color:' + (r.hot ? 'var(--second)' : 'var(--accent)') + '">' + r.lab + '</span>' +
        '<span class="num rp-b' + i + '" style="position:absolute;left:860px;top:0;width:380px;text-align:right;font-size:26px;color:' + (r.hot ? 'var(--second)' : 'var(--ink-2)') + '">' + r.b + '</span>' +
        '<span class="num rp-l' + i + '" style="position:absolute;left:1320px;top:0;width:300px;text-align:right;font-size:26px;color:' + (r.hot ? 'var(--main)' : 'var(--second)') + '">' + r.l + '</span>' +
        '</div>';
    });
    kit.stage.append(kit.h(
      '<div class="ground"><div class="rp-cam">' +
      '<span class="lbl rp-lbl" style="left:150px;top:150px">Conferência · janeiro de 2027</span>' +
      '<div class="words rp-words" style="left:150px;top:186px;width:1100px"><h1 class="line">A resposta não é 8%.</h1></div>' +
      '<span class="stamp rp-stamp" style="position:absolute;left:1470px;top:196px">Resposta</span>' +
      '<div class="rule rp-hr" style="left:150px;right:150px;top:392px;transform-origin:left center"></div>' +
      '<span class="lbl rp-h1" style="left:150px;top:352px">Proposta</span>' +
      '<span class="lbl rp-h2" style="left:1160px;top:352px;width:230px;text-align:right">Bruto</span>' +
      '<span class="lbl rp-h3" style="left:1470px;top:352px;width:300px;text-align:right">Líquido</span>' +
      rows +
      '<div class="rule rp-line" style="left:150px;right:150px;top:640px;height:2px;background:var(--main);transform-origin:left center"></div>' +
      '<span class="tag rp-chip" style="position:absolute;left:376px;top:604px;color:var(--main);border-color:var(--main)">−0,89%</span>' +
      '<span class="stamp rp-seal" style="position:absolute;left:1404px;top:660px">Teto de repasse</span>' +
      '<span class="note rp-note" style="position:absolute;left:150px;top:660px;width:1180px">O crédito cai de 16,25% para 15,50%: sai PIS/COFINS, entra CBS e IBS.</span>' +
      '<span class="note rp-foot" style="position:absolute;left:150px;top:732px;width:1200px;color:var(--ink-2)">Vai para o anexo do contrato como teto de repasse.</span>' +
      '<div class="rule rp-r" style="left:150px;right:150px;top:860px;transform-origin:left center"></div>' +
      '</div></div>'
    ));
    const q = (s) => kit.stage.querySelector(s);
    this.cam = new kit.Camera(q('.rp-cam'));
    this.cam.set([
      { t: 0, cx: 960, cy: 540, z: 1, hold: 0.8, drift: [0, -0.5, 0.003] },
      { t: 6, cx: 960, cy: 530, z: 1.04 },
    ]);
    this.line = q('.line');
    this.lbl = q('.rp-lbl').style;
    this.stamp = q('.rp-stamp').style;
    this.hr = q('.rp-hr').style;
    this.h1 = q('.rp-h1').style; this.h2 = q('.rp-h2').style; this.h3 = q('.rp-h3').style;
    this.labs = Array.from(kit.stage.querySelectorAll('.rp-lab')).map((e) => e.style);
    this.bs = [0, 1, 2].map((i) => q('.rp-b' + i).style);
    this.ls = [0, 1, 2].map((i) => q('.rp-l' + i).style);
    this.chip = q('.rp-chip').style;
    this.lineEl = q('.rp-line').style;
    this.seal = q('.rp-seal').style;
    this.note = q('.rp-note').style;
    this.foot = q('.rp-foot').style;
    this.r = q('.rp-r').style;
  },
  render(t) {
    this.cam.apply(t);
    TextFx.fadeFromRight(this.line, t, 0.3, { stagger: 0.1, dur: 0.5 });
    this.lbl.opacity = eo(seg(t, 0.12, 0.4));
    const s1 = eo(seg(t, 0.12, 0.42));
    this.stamp.opacity = s1;
    this.stamp.transform = 'rotate(' + lerp(-3, 0, eob(seg(t, 0.12, 0.5), 1.5)) + 'deg)';
    this.hr.transform = 'scaleX(' + eo(seg(t, 0.7, 1.05)) + ')';
    [this.h1, this.h2, this.h3].forEach((h, i) => {
      h.opacity = eo(seg(t, 0.72 + i * 0.06, 1 + i * 0.06));
    });
    const T = [0.85, 1.08, 1.31];
    for (let i = 0; i < 3; i++) {
      const p = eo(seg(t, T[i], T[i] + 0.3));
      this.labs[i].opacity = p;
      this.bs[i].opacity = p;
      this.ls[i].opacity = p;
      this.labs[i].transform = 'translateY(' + (1 - p) * 8 + 'px)';
    }
    const c = eo(seg(t, 1.62, 1.9));
    this.chip.opacity = c;
    this.lineEl.transform = 'scaleX(' + eo(seg(t, 1.85, 2.3)) + ')';
    const sl = eo(seg(t, 2.4, 2.75));
    this.seal.opacity = sl;
    this.seal.transform = 'rotate(' + lerp(-4, 0, eob(seg(t, 2.4, 2.85), 1.5)) + 'deg)';
    this.note.opacity = eo(seg(t, 2.7, 3.0));
    const f = eo(seg(t, 3.1, 3.45));
    this.foot.opacity = f;
    this.foot.transform = 'translateY(' + (1 - f) * 8 + 'px)';
    this.r.transform = 'scaleX(' + eo(seg(t, 3.3, 3.7)) + ')';
  },
});
