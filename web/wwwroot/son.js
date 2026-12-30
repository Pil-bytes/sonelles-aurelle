// Joue les morceaux fabriqués par l'ouvrier du son ; en garde quatre d'avance, comme la version Windows.
class Haut extends AudioWorkletProcessor {
  constructor() { super(); this.file = []; this.i = 0; this.du = 0; this.port.onmessage = e => { this.p = e.data; this.p.onmessage = q => { this.file.push(new Int16Array(q.data)); this.du--; }; }; }
  process(_, [s]) {
    if (!this.p) return true; const manque = 4 - this.file.length - this.du; if (manque > 0) { this.du += manque; this.p.postMessage(manque); }
    const g = s[0], d = s[1] ?? s[0]; for (let n = 0; n < g.length; n++) { const m = this.file[0]; if (!m) break; g[n] = m[this.i++] / 32768; d[n] = m[this.i++] / 32768; if (this.i >= m.length) { this.file.shift(); this.i = 0; } } return true;
  }
}
registerProcessor('sonelles', Haut);
