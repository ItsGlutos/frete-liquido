kit.score(function (S, T) {
  S.tempo(100, { t0: 0 });
  S.program('pad', 'pad', { rev: 0.7, gain: -5 });
  S.program('ep', 'ep', { rev: 0.4, gain: -3 });
  S.program('bass', 'bass', { gain: -4 });
  S.program('mal', 'marimba', { rev: 0.3, gain: -2 });

  S.chord('pad', ['D2', 'A2', 'D3'], { beat: 0, beats: 9, vel: 26 });
  S.note('mal', 'D5', { t: 0.35, dur: 1.2, vel: 30 });
  S.note('mal', 'A4', { t: 2.3, dur: 1, vel: 24 });

  S.drums({ kick: 'x...x...', sidestick: '..x...x.', hat: 'oxoxoxox' }, { from: 6, repeat: 4, vel: 50 });

  const A = [
    [6, ['D3', 'F3', 'A3', 'C4'], 'D2'],
    [10, ['Bb2', 'D3', 'F3', 'A3'], 'Bb1'],
    [14, ['F3', 'A3', 'C4', 'E4'], 'F2'],
    [18, ['C3', 'E3', 'G3', 'Bb3'], 'C2'],
    [22, ['D3', 'F3', 'A3', 'C4'], 'D2'],
    [26, ['Bb2', 'D3', 'F3', 'A3'], 'Bb1'],
  ];
  for (const [b, ch, root] of A) {
    S.chord('ep', ch, { beat: b, beats: 3.6, vel: 42 });
    S.note('bass', root, { beat: b, beats: 3.4, vel: 62 });
  }
  S.pattern('mal', 'x.x.X.xx', { from: 8, repeat: 3, pitch: ['D5', 'A4'], vel: 50 });

  S.fx('whoosh', 18, { dur: 0.45 });
  S.drums({ kick: 'x..x..x.', sidestick: '...x..x.', hat: 'oxoXoxoX' }, { from: 30, repeat: 3, vel: 56 });

  const Bd = [
    [30, ['F3', 'A3', 'C4', 'E4'], 'F2'],
    [34, ['A3', 'C4', 'E4', 'G4'], 'A2'],
    [38, ['D3', 'F3', 'A3', 'C4'], 'D2'],
  ];
  for (const [b, ch, root] of Bd) {
    S.chord('ep', ch, { beat: b, beats: 3.6, vel: 46 });
    S.note('bass', root, { beat: b, beats: 3.4, vel: 66 });
  }
  S.run('mal', ['A4', 'C5', 'D5', 'E5', 'F5', 'A5'], { t: 23.5, step: 0.09, vel: 46, cresc: 10 });

  S.fx('revswell', 24, { dur: 1.5 });
  S.chord('ep', ['D3', 'F3', 'A3', 'E4'], { beat: 40, beats: 5, vel: 76 });
  S.note('bass', 'D2', { beat: 40, beats: 4, vel: 84 });
  S.drum('kick', { beat: 40, vel: 96 });
  S.drum('crash', { beat: 40, vel: 44 });

  S.chord('ep', ['Bb2', 'D3', 'F3', 'A3'], { beat: 44, beats: 2.4, vel: 38 });
  S.chord('pad', ['F3', 'A3', 'C4', 'E4'], { beat: 46, beats: 4, vel: 34 });
  S.fx('chime', 27.9, { vel: 40 });

  [12.42, 12.68, 12.8, 12.92, 13.06].forEach((t) => S.fx('tick', t, { vel: 20 }));
  S.fx('pop', 13.44, { vel: 34 });
  S.fx('pop', 19.31, { vel: 44 });
  S.fx('ding', 20.4, { vel: 38 });

  S.master({ gain: -6, fadeOut: 1.3 });
});
