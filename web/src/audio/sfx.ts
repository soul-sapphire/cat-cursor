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

  public playMeow(pitchBoost = 1): void {
    if (this.volume <= 0.01) return;
    const nowMs = performance.now();
    if (nowMs - this.lastMeowTime < 140) return;
    this.lastMeowTime = nowMs;

    const ctx = this.ensureContext();
    if (!ctx) return;

    const t0 = ctx.currentTime;
    const dur = 0.36;
    const osc1 = ctx.createOscillator();
    const osc2 = ctx.createOscillator();
    const filter = ctx.createBiquadFilter();
    const gain = ctx.createGain();

    osc1.type = 'sawtooth';
    osc2.type = 'triangle';

    // Cute kitten "mee-oww" formant contour
    const base = 540 * pitchBoost;
    osc1.frequency.setValueAtTime(base * 0.92, t0);
    osc1.frequency.exponentialRampToValueAtTime(base * 1.38, t0 + 0.09);
    osc1.frequency.exponentialRampToValueAtTime(base * 0.86, t0 + dur);

    osc2.frequency.setValueAtTime(base * 1.84, t0);
    osc2.frequency.exponentialRampToValueAtTime(base * 2.75, t0 + 0.09);
    osc2.frequency.exponentialRampToValueAtTime(base * 1.72, t0 + dur);

    filter.type = 'bandpass';
    filter.Q.value = 3.2;
    filter.frequency.setValueAtTime(1100, t0);
    filter.frequency.exponentialRampToValueAtTime(2100, t0 + 0.10);
    filter.frequency.exponentialRampToValueAtTime(950, t0 + dur);

    const peak = 0.22 * this.volume;
    gain.gain.setValueAtTime(0.0001, t0);
    gain.gain.exponentialRampToValueAtTime(peak, t0 + 0.05);
    gain.gain.exponentialRampToValueAtTime(peak * 0.8, t0 + 0.20);
    gain.gain.exponentialRampToValueAtTime(0.0001, t0 + dur);

    osc1.connect(filter);
    osc2.connect(filter);
    filter.connect(gain);
    gain.connect(ctx.destination);

    osc1.start(t0);
    osc2.start(t0);
    osc1.stop(t0 + dur + 0.02);
    osc2.stop(t0 + dur + 0.02);
  }

  public playPurr(): void {
    if (this.volume <= 0.01) return;
    const nowMs = performance.now();
    if (nowMs - this.lastPurrTime < 350) return;
    this.lastPurrTime = nowMs;

    const ctx = this.ensureContext();
    if (!ctx) return;

    const t0 = ctx.currentTime;
    const dur = 0.52;
    const carrier = ctx.createOscillator();
    const lfo = ctx.createOscillator();
    const lfoGain = ctx.createGain();
    const filter = ctx.createBiquadFilter();
    const masterGain = ctx.createGain();

    carrier.type = 'sawtooth';
    carrier.frequency.setValueAtTime(96, t0);
    carrier.frequency.linearRampToValueAtTime(84, t0 + dur);

    lfo.type = 'sine';
    lfo.frequency.value = 25;
    lfoGain.gain.value = 0.08 * this.volume;

    filter.type = 'lowpass';
    filter.frequency.value = 340;

    masterGain.gain.setValueAtTime(0.0001, t0);
    masterGain.gain.exponentialRampToValueAtTime(0.14 * this.volume, t0 + 0.08);
    masterGain.gain.exponentialRampToValueAtTime(0.0001, t0 + dur);

    lfo.connect(lfoGain);
    lfoGain.connect(masterGain.gain);
    carrier.connect(filter);
    filter.connect(masterGain);
    masterGain.connect(ctx.destination);

    lfo.start(t0);
    carrier.start(t0);
    lfo.stop(t0 + dur + 0.02);
    carrier.stop(t0 + dur + 0.02);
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
