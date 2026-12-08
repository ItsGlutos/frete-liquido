const { seg, eo, lerp, TextFx } = kit;

kit.scene('dois-precos', {
  init(kit) {
    kit.stage.append(kit.h(
      '<div class="ground"><div class="dp-cam">' +
      '<div class="words dp-words" style="left:150px;top:140px;width:900px">' +
      '<h1 class="line">O preço pedido não é o preço pago.</h1></div>' +
      '<span class="lbl dp-k1" style="left:150px;top:398px">Nominal</span>' +
      '<span class="big dp-v1" style="left:150px;top:430px;font-size:96px;color:var(--accent)"></span>' +
      '<span class="lbl dp-k2" style="left:1010px;top:398px">Líquido</span>' +
      '<span class="big dp-v2" style="left:1010px;top:430px;font-size:96px;color:var(--second)"></span>' +
      '<div class="dp-bar" style="position:absolute;left:150px;top:650px;width:1620px;height:14px;background:var(--hair)">' +
      '<div class="dp-liq" style="position:absolute;left:0;top:0;bottom:0;width:83.75%;background:var(--accent);transform-origin:left center"></div>' +
      '<div class="dp-cred" style="position:absolute;left:83.75%;right:0;top:0;bottom:0;background:var(--main);transform-origin:left center"></div>' +
      '</div>' +
      '<span class="lbl dp-l1" style="left:150px;top:682px">Líquido · 83,75%</span>' +
      '<span class="lbl dp-l2" style="left:1370px;top:682px;width:400px;text-align:right;color:var(--ink-2)">Crédito · 16,25%</span>' +
      '<span class="num dp-eq" style="position:absolute;left:150px;top:760px;font-size:30px;color:var(--ink-2)">66.500,00 − 10.806,25 = 55.693,75</span>' +
      '<span class="note dp-note" style="position:absolute;left:150px;top:820px;width:1100px">O crédito vem do ICMS, do PIS e da COFINS do documento.</span>' +
      '<span class="lbl dp-y" style="left:1500px;top:928px;width:270px;text-align:right">2026 · regime regular</span>' +
      '<div class="rule dp-r" style="left:150px;right:150px;top:962px;transform-origin:left center"></div>' +
      '</div></div>'
    ));
    const q = (s) => kit.stage.querySelector(s);
    this.cam = new kit.Camera(q('.dp-cam'));
    this.cam.set([
      { t: 0, cx: 960, cy: 560, z: 1, hold: 1.2, drift: [0, -0.55, 0.004] },
      { t: 4.2, cx: 940, cy: 596, z: 1.035 },
    ]);
    this.line = q('.line');
    this.v1 = q('.dp-v1'); this.v2 = q('.dp-v2');
    this.liq = q('.dp-liq').style; this.cred = q('.dp-cred').style;
    this.k1 = q('.dp-k1').style; this.k2 = q('.dp-k2').style;
    this.l1 = q('.dp-l1').style; this.l2 = q('.dp-l2').style;
    this.eq = q('.dp-eq').style; this.note = q('.dp-note').style;
    this.r = q('.dp-r').style; this.y = q('.dp-y').style;
  },
  render(t) {
    this.cam.apply(t);
    TextFx.fadeFromRight(this.line, t, 0.05, { stagger: 0.1, dur: 0.5 });
    this.v1.textContent = UI.brl(66500 * eo(seg(t, 0.32, 0.95)));
    this.v2.textContent = UI.brl(55693.75 * eo(seg(t, 0.55, 1.2)));
    this.k1.opacity = eo(seg(t, 0.2, 0.5));
    this.k2.opacity = eo(seg(t, 0.42, 0.72));
    this.liq.transform = 'scaleX(' + eo(seg(t, 0.95, 1.65)) + ')';
    this.cred.transform = 'scaleX(' + eo(seg(t, 1.6, 2.1)) + ')';
    this.l1.opacity = eo(seg(t, 1.05, 1.4));
    this.l2.opacity = eo(seg(t, 1.65, 1.95));
    const p = eo(seg(t, 1.95, 2.35));
    this.eq.opacity = p;
    this.eq.transform = 'translateY(' + (1 - p) * 8 + 'px)';
    this.note.opacity = eo(seg(t, 2.25, 2.6));
    this.y.opacity = eo(seg(t, 2.4, 2.7));
    this.r.transform = 'scaleX(' + eo(seg(t, 2.35, 2.8)) + ')';
  },
});
