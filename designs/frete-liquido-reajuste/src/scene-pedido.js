const { seg, eo, eob, lerp, TextFx } = kit;

kit.scene('pedido', {
  init(kit) {
    kit.stage.append(kit.h(
      '<div class="ground"><div class="pedido-cam">' +
      '<div class="sheet-head pedido-head"><span class="lbl">Conferência de contrato</span><span class="lbl">Dezembro de 2026</span></div>' +
      '<div class="rule pedido-r1" style="left:150px;right:150px;top:112px;transform-origin:left center"></div>' +
      '<div class="words pedido-words" style="left:150px;top:172px;width:780px">' +
      '<h1 class="line">Chega o pedido de reajuste.</h1>' +
      '<p class="sub pedido-sub">Quanto disso vem da reforma?</p></div>' +
      '<div class="rule pedido-r2" style="left:150px;right:150px;top:470px;transform-origin:left center"></div>' +
      '<span class="lbl pedido-k1" style="left:150px;top:494px">Contrato</span>' +
      '<span class="num pedido-v1" style="left:150px;top:524px;font-size:30px;color:var(--ink-2)">Serra Azul Cargas · SP → BA · R$ 66.500,00/mês</span>' +
      '<span class="lbl pedido-k2" style="left:1500px;top:494px;width:270px;text-align:right">Competência</span>' +
      '<span class="num pedido-v2" style="left:1500px;top:524px;width:270px;text-align:right;font-size:30px;color:var(--ink-2)">novembro de 2026</span>' +
      '<span class="lbl pedido-k3" style="left:150px;top:690px">Pedido de reajuste</span>' +
      '<span class="tag pedido-tag" style="position:absolute;left:412px;top:682px">Exemplo</span>' +
      '<span class="big pedido-pct" style="position:absolute;left:150px;top:726px;font-size:150px;color:var(--main);transform-origin:left bottom">+8%</span>' +
      '<span class="num pedido-when" style="position:absolute;left:470px;top:826px;font-size:32px;color:var(--ink-2)">a partir de janeiro de 2027</span>' +
      '<span class="stamp pedido-stamp" style="position:absolute;left:1430px;top:730px">Pedido de reajuste</span>' +
      '<div class="rule pedido-r3" style="left:150px;right:150px;top:928px;transform-origin:left center"></div>' +
      '</div></div>'
    ));
    const q = (s) => kit.stage.querySelector(s);
    this.cam = new kit.Camera(q('.pedido-cam'));
    this.cam.set([
      { t: 0, cx: 960, cy: 540, z: 1, hold: 1.1, drift: [0, -0.5, 0.0035] },
      { t: 3.6, cx: 960, cy: 536, z: 1.022 },
    ]);
    for (const k of ['head', 'r1', 'r2', 'r3', 'k1', 'v1', 'k2', 'v2', 'k3', 'tag', 'pct', 'when', 'stamp', 'sub']) {
      this[k] = q('.pedido-' + k).style;
    }
    this.words = q('.pedido-words').style;
    this.line = q('.line');
  },
  render(t) {
    this.cam.apply(t);
    TextFx.fadeFromRight(this.line, t, -1.05, { stagger: 0.09, dur: 0.45 });
    const p = eo(seg(t, 0.22, 0.58));
    this.sub.opacity = p;
    this.sub.transform = 'translateY(' + (1 - p) * 10 + 'px)';
    this.head.opacity = eo(seg(t, -0.4, 0.2));
    this.r1.transform = 'scaleX(' + eo(seg(t, 0, 0.45)) + ')';
    this.r2.transform = 'scaleX(' + eo(seg(t, 0.5, 0.95)) + ')';
    this.r3.transform = 'scaleX(' + eo(seg(t, 2, 2.4)) + ')';
    const a = eo(seg(t, 0.3, 0.62));
    this.k1.opacity = a; this.v1.opacity = a;
    this.v1.transform = 'translateY(' + (1 - a) * 8 + 'px)';
    const b = eo(seg(t, 0.42, 0.74));
    this.k2.opacity = b; this.v2.opacity = b;
    this.v2.transform = 'translateY(' + (1 - b) * 8 + 'px)';
    const c = eo(seg(t, 1.05, 1.3));
    this.k3.opacity = c; this.tag.opacity = c;
    this.pct.opacity = eo(seg(t, 1.1, 1.32));
    this.pct.transform = 'scale(' + lerp(0.9, 1, eob(seg(t, 1.05, 1.65), 1.6)) + ')';
    const d = eo(seg(t, 1.45, 1.75));
    this.when.opacity = d;
    this.when.transform = 'translateY(' + (1 - d) * 8 + 'px)';
    const e = eo(seg(t, 1.8, 2.1));
    this.stamp.opacity = e;
    this.stamp.transform = 'rotate(' + lerp(-4, 0, eob(seg(t, 1.8, 2.2), 1.5)) + 'deg)';
  },
});
