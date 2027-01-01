class CatAudioEngine {
  private ctx: AudioContext | null = null;
  private volume = 0.72;
  private lastPurrTime = 0;
  private lastMeowTime = 0;

  private ensureContext(): AudioContext | null {
    if (typeof window === 'undefined') return null;
    if (!this.ctx) {
      const AC = window.AudioContext || (window as unknown as { webkitAudioContext: typeof AudioContext }).webkitAudioContext;
      if (AC) this.ctx = new AC();
    }
    if (this.ctx && this.ctx.state === 'suspended') {
      this.ctx.resume().catch(() => {});
    }
    return this.ctx;
  }

  public setVolume(v: number): void {
    this.volume = Math.max(0, Math.min(1, v));
  }

  public getVolume(): number {
    return this.volume;
  }

  private meowIdx = 0;

  public playMeow(pitchBoost = 1): void {
    if (this.volume <= 0.01) return;
    const nowMs = performance.now();
    if (nowMs - this.lastMeowTime < 140) return;
    this.lastMeowTime = nowMs;

    const ctx = this.ensureContext();
    if (!ctx) return;

    const presets = [1.0, 1.12, 0.92];
    const pVar = presets[(this.meowIdx++) % presets.length] * pitchBoost;
    const t0 = ctx.currentTime;
    const dur = 0.36;
    const osc1 = ctx.createOscillator();
    const osc2 = ctx.createOscillator();
    const vibrato = ctx.createOscillator();
    const vibGain = ctx.createGain();
    const filter = ctx.createBiquadFilter();
    const gain = ctx.createGain();

    osc1.type = 'sawtooth';
    osc2.type = 'triangle';

    const base = 540 * pVar;
    osc1.frequency.setValueAtTime(base * 0.92, t0);
    osc1.frequency.exponentialRampToValueAtTime(base * 1.42, t0 + 0.09);
    osc1.frequency.exponentialRampToValueAtTime(base * 0.84, t0 + dur);

    osc2.frequency.setValueAtTime(base * 1.84, t0);
    osc2.frequency.exponentialRampToValueAtTime(base * 2.84, t0 + 0.09);
    osc2.frequency.exponentialRampToValueAtTime(base * 1.68, t0 + dur);

    vibrato.type = 'sine';
    vibrato.frequency.value = 6.5;
    vibGain.gain.value = 8;
    vibrato.connect(vibGain);
    vibGain.connect(osc1.frequency);

    filter.type = 'bandpass';
    filter.Q.value = 3.0;
    filter.frequency.setValueAtTime(1050, t0);
    filter.frequency.exponentialRampToValueAtTime(2150, t0 + 0.10);
    filter.frequency.exponentialRampToValueAtTime(920, t0 + dur);

    const peak = 0.22 * this.volume;
    gain.gain.setValueAtTime(0.0001, t0);
    gain.gain.exponentialRampToValueAtTime(peak, t0 + 0.045);
    gain.gain.exponentialRampToValueAtTime(peak * 0.82, t0 + 0.21);
    gain.gain.exponentialRampToValueAtTime(0.0001, t0 + dur);

    osc1.connect(filter);
    osc2.connect(filter);
    filter.connect(gain);
    gain.connect(ctx.destination);

    vibrato.start(t0);
    osc1.start(t0);
    osc2.start(t0);
    vibrato.stop(t0 + dur + 0.02);
    osc1.stop(t0 + dur + 0.02);
    osc2.stop(t0 + dur + 0.02);
  }

  public playTrill(): void {
    if (this.volume <= 0.01) return;
    const ctx = this.ensureContext();
    if (!ctx) return;
    const t0 = ctx.currentTime;
    const dur = 0.21;
    const osc = ctx.createOscillator();
    const lfo = ctx.createOscillator();
    const lfoGain = ctx.createGain();
    const gain = ctx.createGain();

    osc.type = 'triangle';
    osc.frequency.setValueAtTime(520, t0);
    osc.frequency.exponentialRampToValueAtTime(960, t0 + dur);

    lfo.type = 'sine';
    lfo.frequency.value = 28;
    lfoGain.gain.value = 28;
    lfo.connect(lfoGain);
    lfoGain.connect(osc.frequency);

    gain.gain.setValueAtTime(0.0001, t0);
    gain.gain.exponentialRampToValueAtTime(0.16 * this.volume, t0 + 0.04);
    gain.gain.exponentialRampToValueAtTime(0.0001, t0 + dur);

    osc.connect(gain);
    gain.connect(ctx.destination);
    lfo.start(t0);
    osc.start(t0);
    lfo.stop(t0 + dur + 0.02);
    osc.stop(t0 + dur + 0.02);
  }

  public playPurr(): void {
    if (this.volume <= 0.01) return;
    const ctx = this.ensureContext();
    if (!ctx) return;
    const nowMs = performance.now();
    if (nowMs - this.lastPurrTime < 350) return;
    this.lastPurrTime = nowMs;

    const t0 = ctx.currentTime;
    const dur = 0.88;
    const carrier = ctx.createOscillator();
    const sub = ctx.createOscillator();
    const lfo = ctx.createOscillator();
    const lfoGain = ctx.createGain();
    const filter = ctx.createBiquadFilter();
    const masterGain = ctx.createGain();

    carrier.type = 'sawtooth';
    carrier.frequency.setValueAtTime(66, t0);
    carrier.frequency.linearRampToValueAtTime(72, t0 + dur * 0.45);
    carrier.frequency.linearRampToValueAtTime(62, t0 + dur);

    sub.type = 'sine';
    sub.frequency.setValueAtTime(132, t0);
    sub.frequency.linearRampToValueAtTime(124, t0 + dur);

    lfo.type = 'sine';
    lfo.frequency.value = 26.5;
    lfoGain.gain.value = 0.095 * this.volume;

    filter.type = 'lowpass';
    filter.frequency.value = 320;

    masterGain.gain.setValueAtTime(0.0001, t0);
    masterGain.gain.exponentialRampToValueAtTime(0.16 * this.volume, t0 + 0.09);
    masterGain.gain.exponentialRampToValueAtTime(0.11 * this.volume, t0 + 0.42);
    masterGain.gain.exponentialRampToValueAtTime(0.18 * this.volume, t0 + 0.62);
    masterGain.gain.exponentialRampToValueAtTime(0.0001, t0 + dur);

    lfo.connect(lfoGain);
    lfoGain.connect(masterGain.gain);
    carrier.connect(filter);
    sub.connect(filter);
    filter.connect(masterGain);
    masterGain.connect(ctx.destination);

    lfo.start(t0);
    carrier.start(t0);
    sub.start(t0);
    lfo.stop(t0 + dur + 0.02);
    carrier.stop(t0 + dur + 0.02);
    sub.stop(t0 + dur + 0.02);
  }

  public playPop(): void {
    if (this.volume <= 0.01) return;
    const ctx = this.ensureContext();
    if (!ctx) return;

    const t0 = ctx.currentTime;
    const osc = ctx.createOscillator();
    const gain = ctx.createGain();
    osc.type = 'sine';
    osc.frequency.setValueAtTime(420, t0);
    osc.frequency.exponentialRampToValueAtTime(190, t0 + 0.055);
    gain.gain.setValueAtTime(0.07 * this.volume, t0);
    gain.gain.exponentialRampToValueAtTime(0.0001, t0 + 0.06);
    osc.connect(gain);
    gain.connect(ctx.destination);
    osc.start(t0);
    osc.stop(t0 + 0.07);
  }
}

export const catAudio = new CatAudioEngine();
