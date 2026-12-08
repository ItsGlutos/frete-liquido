const { seg, eo, lerp, TextFx } = kit;

kit.scene('prova', {
  init(kit) {
    kit.stage.append(kit.h(
      '<div class="ground"><div class="pv-cam">' +
      '<div class="pv-proof">' +
      '<span class="lbl pv-lbl" style="left:150px;top:150px">Conferência independente</span>' +
      '<div class="words pv-words" style="left:150px;top:186px;width:1100px"><h1 class="line">Mesma conta, outra mão.</h1></div>' +
      '<span class="lbl pv-h1" style="left:150px;top:352px">App · 2027</span>' +
      '<span class="lbl pv-h2" style="left:700px;top:352px">Conferência independente</span>' +
      '<span class="lbl pv-h3" style="left:1470px;top:352px;width:300px;text-align:right">Diferença</span>' +
      '<div class="rule pv-r1" style="left:150px;right:150px;top:392px;transform-origin:left center"></div>' +
      '<span class="num pv-v1" style="position:absolute;left:150px;top:404px;font-size:42px">R$ 56.192,50</span>' +
      '<span class="num pv-v2" style="position:absolute;left:700px;top:404px;font-size:42px">R$ 56.192,50</span>' +
      '<span class="num pv-v3" style="position:absolute;left:1470px;top:404px;width:300px;text-align:right;font-size:42px;color:var(--main)">R$ 0,00</span>' +
      '<div class="rule pv-r2" style="left:150px;right:150px;top:474px;transform-origin:left center"></div>' +
      '<span class="note pv-n1" style="position:absolute;left:150px;top:502px">Em todos os anos, de 2026 a 2033.</span>' +
      '<span class="note pv-n2" style="position:absolute;left:150px;top:540px;width:1400px">Cada valor é arredondado uma vez, na casa do centavo. O número que aparece é o que a soma usa.</span>' +
      '<span class="note pv-n3" style="position:absolute;left:150px;top:578px;width:1400px">A resposta do motor fica à vista, para auditoria.</span>' +
      '</div>' +
      '<div class="pv-close" style="opacity:0">' +
      '<div class="pv-brand" style="position:absolute;left:150px;top:402px"></div>' +
      '<div class="words pv-close-words" style="left:150px;top:566px;width:1300px">' +
      '<p class="line" style="font-size:40px">O número que sustenta a renegociação.</p></div>' +
      '<span class="note pv-legal" style="position:absolute;left:150px;top:938px;font-size:19px">Simulação, não apuração fiscal.</span>' +
      '</div>' +
      '</div></div>'
    ));
    const q = (s) => kit.stage.querySelector(s);
    UI.brand(kit, q('.pv-brand'), 122);
    this.cam = new kit.Camera(q('.pv-cam'));
    this.cam.set([
      { t: 0, cx: 960, cy: 540, z: 1, hold: 1.2, drift: [0, -0.4, 0.002] },
      { t: 3.2, cx: 960, cy: 524, z: 1.02 },
      { t: 6, cx: 960, cy: 520, z: 1.03 },
    ]);
    this.line = q('.line');
    this.lbl = q('.pv-lbl').style;
    this.hs = [q('.pv-h1').style, q('.pv-h2').style, q('.pv-h3').style];
    this.r1 = q('.pv-r1').style;
    this.r2 = q('.pv-r2').style;
    this.vs = [q('.pv-v1').style, q('.pv-v2').style, q('.pv-v3').style];
    this.ns = [q('.pv-n1').style, q('.pv-n2').style, q('.pv-n3').style];
    this.proof = q('.pv-proof').style;
    this.close = q('.pv-close').style;
    this.legal = q('.pv-legal').style;
    this.closeLine = q('.pv-close-words').style;
  },
  render(t) {
    this.cam.apply(t);
    TextFx.fadeFromRight(this.line, t, 0.22, { stagger: 0.1, dur: 0.5 });
    this.lbl.opacity = eo(seg(t, 0.08, 0.36));
    this.hs.forEach((h, i) => { h.opacity = eo(seg(t, 0.7 + i * 0.06, 0.98 + i * 0.06)); });
    this.r1.transform = 'scaleX(' + eo(seg(t, 0.64, 0.96)) + ')';
    this.vs.forEach((v, i) => {
      const p = eo(seg(t, 0.88 + i * 0.09, 1.2 + i * 0.09));
      v.opacity = p;
      v.transform = 'translateY(' + (1 - p) * 10 + 'px)';
    });
    this.r2.transform = 'scaleX(' + eo(seg(t, 1.22, 1.5)) + ')';
    this.ns.forEach((n, i) => { n.opacity = eo(seg(t, 1.35 + i * 0.17, 1.62 + i * 0.17)); });
    const out = eo(seg(t, 2.56, 3.04));
    this.proof.opacity = 1 - out;
    this.proof.transform = 'translateY(' + (-16 * out) + 'px)';
    const inn = eo(seg(t, 2.94, 3.44));
    this.close.opacity = inn;
    this.close.transform = 'translateY(' + (1 - inn) * 14 + 'px)';
    this.closeLine.transform = 'translateY(' + (1 - inn) * 10 + 'px)';
    this.legal.opacity = eo(seg(t, 4.0, 4.35)) * inn;
  },
});
