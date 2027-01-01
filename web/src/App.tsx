import { useCallback, useEffect, useRef, useState } from 'react';
import {
  ANIMATION_MAP,
  AnimationId,
  BREED_LIST,
  CatAppearance,
  CatSkin,
  DockActionId,
  PLAY_ANIMATIONS,
  SavedCatProfile,
  ToyType,
  TrailStyle,
  VoicePack,
  createBreedAppearance,
  createStarterProfiles,
  decodeCatShareCode,
  encodeCatShareCode,
  resolveEffectiveAppearance,
} from './cat/types';
import { evaluateCatPose } from './cat/rig';
import { TrailParticle, drawCardboardBox, drawToyProp, drawTrailParticles, renderCat } from './cat/renderer';
import { PlaygroundTab } from './components/PlaygroundTab';
import { CustomizeTab } from './components/CustomizeTab';
import { MechanismTab } from './components/MechanismTab';
import { catAudio } from './audio/sfx';

type ActiveTab = 'playground' | 'customize' | 'mechanism';
type YarnPhase = 'none' | 'dragging' | 'chasing' | 'playing';
const APP_VERSION = '2.0.4';
const VERSION_JSON_URL = 'https://raw.githubusercontent.com/soul-sapphire/cat-cursor/main/version.json';

function isNewerSemver(remote: string, local: string): boolean {
  const pa = remote.replace(/^v/i, '').split('.').map((n) => parseInt(n, 10) || 0);
  const pb = local.replace(/^v/i, '').split('.').map((n) => parseInt(n, 10) || 0);
  for (let i = 0; i < Math.max(pa.length, pb.length); i++) {
    const a = pa[i] ?? 0;
    const b = pb[i] ?? 0;
    if (a > b) return true;
    if (a < b) return false;
  }
  return false;
}

export function App() {
  const [tab, setTab] = useState<ActiveTab>('playground');
  const [appearance, setAppearance] = useState<CatAppearance>(() => {
    try {
      const saved = localStorage.getItem('catcursor_appearance_v1');
      if (saved) return { ...createBreedAppearance('bombayBlack'), ...JSON.parse(saved) };
    } catch {}
    return createBreedAppearance('bombayBlack');
  });
  const skin: CatSkin = appearance.breed === 'orangeTabby' ? 'orange' : 'black';
  const [sizeMul, setSizeMul] = useState<number>(() => {
    try {
      const saved = Number(localStorage.getItem('catcursor_size_v1'));
      if (saved >= 0.45 && saved <= 2.2) return saved;
    } catch {}
    return 1.0;
  });
  const [hideOsCursor, setHideOsCursor] = useState<boolean>(true);
  const [paused, setPaused] = useState<boolean>(false);
  const [trailStyle, setTrailStyle] = useState<TrailStyle>(() => {
    try { return (localStorage.getItem('catcursor_trail_v1') as TrailStyle) || 'none'; } catch { return 'none'; }
  });
  const [voicePack, setVoicePack] = useState<VoicePack>(() => {
    try { return (localStorage.getItem('catcursor_voice_v1') as VoicePack) || 'classic'; } catch { return 'classic'; }
  });
  const [respectTimeOfDay, setRespectTimeOfDay] = useState<boolean>(() => {
    try { return localStorage.getItem('catcursor_tod_v1') !== '0'; } catch { return true; }
  });
  const [showBuddy, setShowBuddy] = useState<boolean>(() => {
    try { return localStorage.getItem('catcursor_buddy_v1') === '1'; } catch { return false; }
  });
  const [savedProfiles, setSavedProfiles] = useState<SavedCatProfile[]>(() => {
    try {
      const raw = localStorage.getItem('catcursor_profiles_v1');
      if (raw) {
        const parsed = JSON.parse(raw);
        if (Array.isArray(parsed) && parsed.length > 0) return parsed;
      }
    } catch {}
    return createStarterProfiles();
  });
  const [seasonalAutoDress, setSeasonalAutoDress] = useState<boolean>(() => {
    try { return localStorage.getItem('catcursor_seasonal_v1') === '1'; } catch { return false; }
  });
  const [purrAsmr, setPurrAsmr] = useState<boolean>(() => {
    try { return localStorage.getItem('catcursor_purrasmr_v1') === '1'; } catch { return false; }
  });
  const [partyMode, setPartyMode] = useState<boolean>(() => {
    try { return localStorage.getItem('catcursor_partymode_v1') === '1'; } catch { return false; }
  });
  const [pomodoroMinutes, setPomodoroMinutes] = useState<number>(() => {
    try {
      const n = Number(localStorage.getItem('catcursor_pomodoro_v1'));
      return n === 25 || n === 50 ? n : 0;
    } catch { return 0; }
  });
  const [mood, setMood] = useState<number>(() => {
    try {
      const n = Number(localStorage.getItem('catcursor_mood_v1'));
      return Number.isFinite(n) && n >= 0 && n <= 100 ? n : 88;
    } catch { return 88; }
  });
  const [breakBannerText, setBreakBannerText] = useState<string | null>(null);
  const [toyType, setToyType] = useState<ToyType>('yarn');
  const [boxPos, setBoxPos] = useState<{ x: number; y: number }>({ x: 380, y: 245 });
  const [propPos, setPropPos] = useState<{ x: number; y: number }>({ x: 470, y: 235 });
  const [treatPos, setTreatPos] = useState<{ x: number; y: number; eating: boolean } | null>(null);
  const [buddyAnim, setBuddyAnim] = useState<AnimationId>('sit');
  const [activeDockAction, setActiveDockAction] = useState<DockActionId>('move');
  const [volume, setVolume] = useState<number>(0.72);
  const effectiveAppearance = resolveEffectiveAppearance(appearance, seasonalAutoDress);
  const [muted, setMuted] = useState<boolean>(false);
  const [volumeOpen, setVolumeOpen] = useState<boolean>(false);
  const [updateBtnText, setUpdateBtnText] = useState<string>(`Check Updates (v${APP_VERSION})`);
  const [checkingUpdate, setCheckingUpdate] = useState<boolean>(false);

  const checkForUpdates = async () => {
    if (checkingUpdate) return;
    setCheckingUpdate(true);
    setUpdateBtnText('Checking...');
    try {
      const resp = await fetch(`${VERSION_JSON_URL}?t=${Date.now()}`, { cache: 'no-store' });
      if (!resp.ok) throw new Error(`HTTP ${resp.status}`);
      const info = (await resp.json()) as { version?: string; downloadUrl?: string };
      const remoteVer = (info.version ?? '').trim();
      const dlUrl = (info.downloadUrl ?? '').trim();
      if (remoteVer && dlUrl && isNewerSemver(remoteVer, APP_VERSION)) {
        setUpdateBtnText(`Downloading v${remoteVer}...`);
        const fileResp = await fetch(`${dlUrl}?t=${Date.now()}`, { cache: 'no-store' });
        if (fileResp.ok) {
          const blob = await fileResp.blob();
          const url = URL.createObjectURL(blob);
          const a = document.createElement('a');
          a.href = url;
          a.download = 'CatCursor.exe';
          document.body.appendChild(a);
          a.click();
          a.remove();
          URL.revokeObjectURL(url);
        } else {
          window.open(dlUrl, '_blank', 'noopener,noreferrer');
        }
        setUpdateBtnText(`Downloaded v${remoteVer}!`);
        catAudio.playTrill();
      } else {
        setUpdateBtnText(`Up to date (v${remoteVer || APP_VERSION})`);
        catAudio.playPop();
      }
    } catch {
      setUpdateBtnText('Update check failed');
    } finally {
      setCheckingUpdate(false);
    }
  };

  useEffect(() => {
    try {
      localStorage.setItem('catcursor_appearance_v1', JSON.stringify(appearance));
      localStorage.setItem('catcursor_size_v1', sizeMul.toFixed(2));
      localStorage.setItem('catcursor_trail_v1', trailStyle);
      localStorage.setItem('catcursor_voice_v1', voicePack);
      localStorage.setItem('catcursor_tod_v1', respectTimeOfDay ? '1' : '0');
      localStorage.setItem('catcursor_buddy_v1', showBuddy ? '1' : '0');
      localStorage.setItem('catcursor_profiles_v1', JSON.stringify(savedProfiles));
    } catch {}
  }, [appearance, sizeMul, trailStyle, voicePack, respectTimeOfDay, showBuddy, savedProfiles]);

  useEffect(() => {
    catAudio.setVoicePack(voicePack);
  }, [voicePack]);

  const trailsRef = useRef<TrailParticle[]>([]);
  const trailLastRef = useRef<{ x: number; y: number; seed: number }>({ x: 438, y: 252, seed: 0 });
  const catnipEndMsRef = useRef<number>(0);
  const nextFeatherLeapRef = useRef<number>(0);
  const treatEndMsRef = useRef<number>(0);
  const treatPosRef = useRef<{ x: number; y: number; eating: boolean } | null>(null);
  treatPosRef.current = treatPos;
  const buddyTimerRef = useRef<number | null>(null);

  useEffect(() => {
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.ctrlKey && e.altKey && e.code === 'KeyC') {
        e.preventDefault();
        setPaused((p) => !p);
      }
    };
    window.addEventListener('keydown', onKeyDown);
    return () => window.removeEventListener('keydown', onKeyDown);
  }, []);

  const [yarnPos, setYarnPos] = useState<{ x: number; y: number }>({ x: 580, y: 315 });
  const [yarnAngle, setYarnAngle] = useState<number>(0);

  const cardRef = useRef<HTMLDivElement | null>(null);
  const cursorCanvasRef = useRef<HTMLCanvasElement | null>(null);
  const windowBoundsRef = useRef<{ x: number; y: number; w: number; h: number }[]>([]);
  const yarnPosRef = useRef(yarnPos);
  yarnPosRef.current = yarnPos;
  const yarnAngleRef = useRef(yarnAngle);
  yarnAngleRef.current = yarnAngle;
  const yarnVelRef = useRef({ vx: 0, vy: 0 });
  const propPosRef = useRef(propPos);
  propPosRef.current = propPos;
  const propVelRef = useRef({ vx: 0, vy: 0 });
  const draggingPropRef = useRef(false);
  const lastAsmrPurrMsRef = useRef(0);
  const partyCatsRef = useRef<{ x: number; y: number; angle: number; anim: AnimationId; animStartMs: number }[]>([
    { x: 385, y: 278, angle: Math.PI * 0.78, anim: 'sit', animStartMs: performance.now() },
    { x: 485, y: 282, angle: Math.PI * 0.78, anim: 'sit', animStartMs: performance.now() },
  ]);

  const pointerRef = useRef({
    x: 420,
    y: 260,
    prevX: 420,
    prevY: 260,
    inside: false,
    lastMoveMs: performance.now(),
    leftDown: false,
    downX: 0,
    downY: 0,
    dragging: false,
  });

  const catRef = useRef({
    x: 438,
    y: 252,
    angle: Math.PI * 0.78,
    targetAngle: Math.PI * 0.78,
    dirAccX: 0,
    dirAccY: 0,
    lastDirSampleMs: performance.now(),
    anim: 'idle' as AnimationId,
    animStartMs: performance.now(),
    oneShotEndMs: 0,
    isResting: false,
    yarnPhase: 'none' as YarnPhase,
    yarnTx: 580,
    yarnTy: 315,
    yarnRelX: 0,
    yarnRelY: 0,
    yarnPlayStyle: 0,
    yarnPlayEndMs: 0,
    nextYarnNudgeMs: 0,
  });

  // Stroke-based shake detector
  const shakeRef = useRef({
    accDx: 0,
    accDy: 0,
    prevDx: 0,
    prevDy: 0,
    prevLen: 0,
    hasPrev: false,
    lastStrokeMs: performance.now(),
    lastFireMs: 0,
    turns: [] as { t: number; dist: number; speed: number }[],
  });

  const lastRawPointerRef = useRef<{ x: number; y: number } | null>(null);
  const scrollTimerRef = useRef<number | null>(null);
  const meowTimerRef = useRef<number | null>(null);

  const effectiveVol = muted ? 0 : volume;
  useEffect(() => {
    catAudio.setVolume(effectiveVol);
  }, [effectiveVol]);

  const triggerOneShot = useCallback((anim: AnimationId, dockAction: DockActionId, durationMs?: number) => {
    const meta = ANIMATION_MAP[anim];
    const dur = durationMs ?? (meta.frameCount / meta.fps) * 1000;
    const now = performance.now();
    catRef.current.anim = anim;
    catRef.current.animStartMs = now;
    catRef.current.oneShotEndMs = now + dur;
    catRef.current.isResting = false;
    setActiveDockAction(dockAction);
  }, []);

  const triggerPomodoroBreak = useCallback(
    (customMsg?: string) => {
      catAudio.playTrill();
      catAudio.playMeow(1.06);
      triggerOneShot('breakWave', 'move', 3200);
      setBreakBannerText(customMsg ?? 'Stretch & sip water! Time for a quick break.');
    },
    [triggerOneShot]
  );

  useEffect(() => {
    try {
      localStorage.setItem('catcursor_seasonal_v1', seasonalAutoDress ? '1' : '0');
      localStorage.setItem('catcursor_purrasmr_v1', purrAsmr ? '1' : '0');
      localStorage.setItem('catcursor_partymode_v1', partyMode ? '1' : '0');
      localStorage.setItem('catcursor_pomodoro_v1', String(pomodoroMinutes));
      localStorage.setItem('catcursor_mood_v1', String(mood));
    } catch {}
  }, [seasonalAutoDress, purrAsmr, partyMode, pomodoroMinutes, mood]);

  useEffect(() => {
    if (pomodoroMinutes <= 0) return;
    const id = window.setInterval(() => triggerPomodoroBreak(), pomodoroMinutes * 60_000);
    return () => window.clearInterval(id);
  }, [pomodoroMinutes, triggerPomodoroBreak]);

  useEffect(() => {
    const id = window.setInterval(() => {
      setMood((m) => (m > 60 ? m - 1 : m));
    }, 45_000);
    return () => window.clearInterval(id);
  }, []);

  const handleDockTrigger = useCallback(
    (action: DockActionId) => {
      switch (action) {
        case 'move':
          catRef.current.yarnPhase = 'none';
          catRef.current.isResting = false;
          catRef.current.oneShotEndMs = 0;
          catRef.current.anim = 'walk';
          setActiveDockAction('move');
          break;
        case 'leftClick':
          catAudio.playPop();
          triggerOneShot('leftPaw', 'leftClick');
          break;
        case 'rightClick':
          catAudio.playPop();
          triggerOneShot('rightPaw', 'rightClick');
          break;
        case 'middleClick':
          catAudio.playTrill();
          triggerOneShot('bothPaws', 'middleClick');
          break;
        case 'dragYarn': {
          const pm = PLAY_ANIMATIONS[catRef.current.yarnPlayStyle % PLAY_ANIMATIONS.length];
          catRef.current.yarnPlayStyle = (catRef.current.yarnPlayStyle + 1) % PLAY_ANIMATIONS.length;
          if (pm.id === 'biscuitKnead' || pm.id === 'bunnyKick' || pm.id === 'roll') catAudio.playPurr();
          else catAudio.playTrill();
          triggerOneShot(pm.id, 'dragYarn', Math.max(1900, (pm.frameCount / pm.fps) * 1000));
          break;
        }
        case 'load':
          triggerOneShot('loading', 'load', 2600);
          break;
        case 'scroll':
          triggerOneShot('roll', 'scroll', 1100);
          break;
        case 'shakeGently':
          catAudio.playPurr();
          triggerOneShot('purrTurn', 'shakeGently');
          break;
        case 'shakeHard':
          catAudio.playMeow(1.25);
          triggerOneShot('spinFall', 'shakeHard');
          break;
        case 'rest':
          catRef.current.yarnPhase = 'none';
          catRef.current.isResting = true;
          catRef.current.anim = 'sleep';
          catRef.current.animStartMs = performance.now();
          catRef.current.oneShotEndMs = Infinity;
          setActiveDockAction('rest');
          break;
        default:
          break;
      }
    },
    [triggerOneShot]
  );

  useEffect(() => {
    const el = cardRef.current;
    if (!el) return;
    setYarnPos({
      x: Math.round(el.clientWidth * 0.72),
      y: Math.round(el.clientHeight * 0.56),
    });
  }, []);

  const handleVolumeChange = useCallback(
    (v: number) => {
      const clamped = Math.max(0, Math.min(1, v));
      setVolume(clamped);
      setMuted(clamped <= 0.01);
      catAudio.setVolume(clamped);
      if (meowTimerRef.current) window.clearTimeout(meowTimerRef.current);
      meowTimerRef.current = window.setTimeout(() => {
        if (clamped > 0.01) catAudio.playMeow(0.92 + clamped * 0.25);
      }, 30);
      triggerOneShot('meow', 'volume', 1350);
    },
    [triggerOneShot]
  );

  useEffect(() => {
    const card = cardRef.current;
    if (!card) return;

    const onMouseMove = (e: MouseEvent) => {
      const rect = card.getBoundingClientRect();
      const x = e.clientX - rect.left;
      const y = e.clientY - rect.top;
      const now = performance.now();

      const p = pointerRef.current;
      p.x = x;
      p.y = y;
      p.inside = true;
      p.lastMoveMs = now;

      if (p.leftDown && !p.dragging && catRef.current.yarnPhase !== 'dragging') {
        if (Math.hypot(x - p.downX, y - p.downY) > 14) {
          p.dragging = true;
        }
      }

      if (catRef.current.isResting) {
        catRef.current.isResting = false;
        const hr = new Date().getHours();
        const morning = respectTimeOfDay && hr >= 6 && hr < 11;
        if (morning) catAudio.playTrill();
        triggerOneShot(morning ? 'stretch' : 'wakeUp', 'move', 950);
      }

      const prev = lastRawPointerRef.current;
      lastRawPointerRef.current = { x, y };
      if (prev && catRef.current.yarnPhase === 'none') {
        const dx = x - prev.x;
        const dy = y - prev.y;
        const sh = shakeRef.current;
        if (now - sh.lastStrokeMs > 450 && Math.hypot(sh.accDx, sh.accDy) < 10) {
          sh.accDx = 0;
          sh.accDy = 0;
          sh.hasPrev = false;
        }
        sh.accDx += dx;
        sh.accDy += dy;
        const accLen = Math.hypot(sh.accDx, sh.accDy);
        if (accLen >= 16) {
          const dtSec = Math.max(0.014, (now - sh.lastStrokeMs) / 1000);
          const speed = accLen / dtSec;
          if (sh.hasPrev) {
            const dot = (sh.accDx * sh.prevDx + sh.accDy * sh.prevDy) / (accLen * sh.prevLen);
            if (dot < -0.3) {
              sh.turns.push({ t: now, dist: accLen, speed });
            }
          }
          sh.prevDx = sh.accDx;
          sh.prevDy = sh.accDy;
          sh.prevLen = accLen;
          sh.hasPrev = true;
          sh.lastStrokeMs = now;
          sh.accDx = 0;
          sh.accDy = 0;

          sh.turns = sh.turns.filter((tr) => now - tr.t <= 1350);
          if (!p.dragging && now > catRef.current.oneShotEndMs + 150 && now > sh.lastFireMs + 550) {
            const fastTurns = sh.turns.filter((tr) => now - tr.t <= 720);
            const fastDist = fastTurns.reduce((s, tr) => s + tr.dist, 0);
            const fastAvgSpd = fastTurns.length ? fastTurns.reduce((s, tr) => s + tr.speed, 0) / fastTurns.length : 0;
            const allDist = sh.turns.reduce((s, tr) => s + tr.dist, 0);

            if (fastTurns.length >= 4 && (fastAvgSpd >= 900 || fastDist >= 560)) {
              sh.turns = [];
              sh.lastFireMs = now;
              catAudio.playMeow(1.25);
              triggerOneShot('spinFall', 'shakeHard');
            } else if (sh.turns.length >= 3 && allDist >= 36) {
              const lastT = sh.turns[sh.turns.length - 1];
              const mightBecomeHard = lastT.speed > 950 && now - lastT.t < 220;
              if (!mightBecomeHard) {
                sh.turns = [];
                sh.lastFireMs = now;
                catAudio.playPurr();
                triggerOneShot('purrTurn', 'shakeGently');
              }
            }
          }
        }
      }
    };

    const onMouseLeave = () => {
      pointerRef.current.inside = false;
    };

    const onCaptureMouseDown = (e: MouseEvent) => {
      if (e.button === 1) {
        e.preventDefault();
        return;
      }
      if (e.button !== 0) return;
      const target = e.target as HTMLElement | null;
      if (target && target.closest('button, input, textarea, [data-no-drag-pose]')) return;
      const rect = card.getBoundingClientRect();
      const p = pointerRef.current;
      p.leftDown = true;
      p.dragging = false;
      p.downX = e.clientX - rect.left;
      p.downY = e.clientY - rect.top;
    };

    const onMouseDown = (e: MouseEvent) => {
      const p = pointerRef.current;
      const target = e.target as HTMLElement | null;
      const onUiControl = !!(target && target.closest('button, input, textarea, [data-no-drag-pose]'));
      if (e.button === 0 && !onUiControl) {
        p.leftDown = true;
        p.dragging = false;
        p.downX = p.x;
        p.downY = p.y;
      }
      if (catRef.current.yarnPhase === 'dragging') return;
      if (e.button === 0) {
        catAudio.playPop();
        triggerOneShot('leftPaw', 'leftClick');
      } else if (e.button === 1) {
        e.preventDefault();
        catAudio.playTrill();
        triggerOneShot('bothPaws', 'middleClick');
      } else if (e.button === 2) {
        catAudio.playPop();
        triggerOneShot('rightPaw', 'rightClick');
      } else if (e.button === 3 || e.button === 4) {
        e.preventDefault();
        catAudio.playTrill();
        triggerOneShot('earTwitch', 'move');
      }
    };

    const onMouseUp = (e: MouseEvent) => {
      if (e.button === 0) {
        pointerRef.current.leftDown = false;
        pointerRef.current.dragging = false;
      }
    };

    const onWheel = () => {
      if (scrollTimerRef.current) window.clearTimeout(scrollTimerRef.current);
      catRef.current.anim = 'earTwitch';
      catRef.current.animStartMs = performance.now();
      catRef.current.oneShotEndMs = performance.now() + 550;
      catAudio.playPop();
      setActiveDockAction('scroll');
      scrollTimerRef.current = window.setTimeout(() => {
        if (!catRef.current.isResting) setActiveDockAction('move');
      }, 600);
    };

    card.addEventListener('mousemove', onMouseMove);
    card.addEventListener('mouseleave', onMouseLeave);
    card.addEventListener('mousedown', onCaptureMouseDown, true);
    card.addEventListener('mousedown', onMouseDown);
    window.addEventListener('mouseup', onMouseUp);
    card.addEventListener('wheel', onWheel, { passive: true });
    return () => {
      card.removeEventListener('mousemove', onMouseMove);
      card.removeEventListener('mouseleave', onMouseLeave);
      card.removeEventListener('mousedown', onCaptureMouseDown, true);
      card.removeEventListener('mousedown', onMouseDown);
      window.removeEventListener('mouseup', onMouseUp);
      card.removeEventListener('wheel', onWheel);
    };
  }, [triggerOneShot, respectTimeOfDay]);

  useEffect(() => {
    let raf = 0;
    let last = performance.now();

    const loop = (now: number) => {
      const dt = Math.min(0.05, (now - last) / 1000);
      last = now;

      const card = cardRef.current;
      const canvas = cursorCanvasRef.current;
      if (card && canvas) {
        const w = card.clientWidth;
        const h = card.clientHeight;
        const dpr = window.devicePixelRatio || 1;
        if (canvas.width !== Math.round(w * dpr) || canvas.height !== Math.round(h * dpr)) {
          canvas.width = Math.round(w * dpr);
          canvas.height = Math.round(h * dpr);
        }

        const ctx = canvas.getContext('2d');
        if (ctx) {
          ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
          ctx.clearRect(0, 0, w, h);

          for (let i = trailsRef.current.length - 1; i >= 0; i--) {
            trailsRef.current[i].age += dt;
            if (trailsRef.current[i].age >= trailsRef.current[i].life) trailsRef.current.splice(i, 1);
          }

          if (paused) {
            raf = requestAnimationFrame(loop);
            return;
          }

          const c = catRef.current;
          const ptr = pointerRef.current;
          const hdrH = (card.querySelector('.card-header') as HTMLElement | null)?.offsetHeight ?? 54;
          const tp = treatPosRef.current;
          const boxCardX = boxPos.x;
          const boxCardY = boxPos.y + hdrH;
          const propCardX = propPosRef.current.x;
          const propCardY = propPosRef.current.y + hdrH;

          if (c.yarnPhase === 'chasing' || c.yarnPhase === 'playing') {
            if (Math.hypot(ptr.x - c.yarnRelX, ptr.y - c.yarnRelY) > 120) {
              c.yarnPhase = 'none';
            }
          }

          if (tp && tab === 'playground') {
            const tx = tp.x;
            const ty = tp.y + hdrH;
            const toTx = tx - c.x;
            const toTy = ty - c.y;
            if (Math.hypot(toTx, toTy) > 6) {
              const targetAng = Math.atan2(toTy, toTx);
              let diff = targetAng - c.angle;
              while (diff > Math.PI) diff -= Math.PI * 2;
              while (diff < -Math.PI) diff += Math.PI * 2;
              c.angle += diff * Math.min(1, dt * 16);
            }
            const stopX = tx - Math.cos(c.angle) * 20 * sizeMul;
            const stopY = ty - Math.sin(c.angle) * 12 * sizeMul;
            const gx = stopX - c.x;
            const gy = stopY - c.y;
            if (!tp.eating) {
              if (Math.hypot(gx, gy) > 10) {
                c.x += gx * Math.min(1, dt * 9);
                c.y += gy * Math.min(1, dt * 9);
                if (c.anim !== 'run') { c.anim = 'run'; c.animStartMs = now; }
              } else {
                setTreatPos({ ...tp, eating: true });
                c.anim = 'treatNibble';
                c.animStartMs = now;
                c.oneShotEndMs = now + 1900;
                treatEndMsRef.current = now + 1900;
                catAudio.playNibble();
              }
            } else if (now >= treatEndMsRef.current) {
              setTreatPos(null);
              catAudio.playPurr();
            }
          } else if (c.yarnPhase === 'dragging') {
            c.anim = 'sit';
            const toYx = yarnPos.x - c.x;
            const toYy = (yarnPos.y + hdrH) - c.y;
            if (Math.hypot(toYx, toYy) > 4) {
              const targetAng = Math.atan2(toYy, toYx);
              let diff = targetAng - c.angle;
              while (diff > Math.PI) diff -= Math.PI * 2;
              while (diff < -Math.PI) diff += Math.PI * 2;
              c.angle += diff * Math.min(1, dt * 12);
            }
            c.targetAngle = c.angle;
            c.dirAccX = 0;
            c.dirAccY = 0;
          } else if (c.yarnPhase === 'chasing') {
            const toYx = c.yarnTx - c.x;
            const toYy = (c.yarnTy + hdrH) - c.y;
            if (Math.hypot(toYx, toYy) > 4) {
              const targetAng = Math.atan2(toYy, toYx);
              let diff = targetAng - c.angle;
              while (diff > Math.PI) diff -= Math.PI * 2;
              while (diff < -Math.PI) diff += Math.PI * 2;
              c.angle += diff * Math.min(1, dt * 16);
            }
            c.targetAngle = c.angle;
            c.dirAccX = 0;
            c.dirAccY = 0;
            const tx = c.yarnTx - Math.cos(c.angle) * 20;
            const ty = (c.yarnTy + hdrH) - Math.sin(c.angle) * 12;
            const cdx = tx - c.x;
            const cdy = ty - c.y;
            if (Math.hypot(cdx, cdy) > 10) {
              c.x += cdx * Math.min(1, dt * 8.5);
              c.y += cdy * Math.min(1, dt * 8.5);
              c.anim = 'run';
            } else {
              c.yarnPhase = 'playing';
              const idx = c.yarnPlayStyle % PLAY_ANIMATIONS.length;
              c.yarnPlayStyle = (c.yarnPlayStyle + 1) % PLAY_ANIMATIONS.length;
              const pm = PLAY_ANIMATIONS[idx];
              const dur = Math.max(1750, (pm.frameCount / pm.fps) * 1000);
              c.anim = pm.id;
              c.animStartMs = now;
              c.yarnPlayEndMs = now + dur;
              c.oneShotEndMs = now + dur;
              c.nextYarnNudgeMs = now + 350;
              if (pm.id === 'yarnPounce' || pm.id === 'zoomies') catAudio.playTrill();
              else if (pm.id === 'yarnBat') catAudio.playPop();
              else catAudio.playPurr();
            }
          } else if (c.yarnPhase === 'playing') {
            if (now >= c.yarnPlayEndMs) {
              c.yarnPhase = 'none';
              setActiveDockAction('move');
            } else if (now >= c.nextYarnNudgeMs) {
              c.nextYarnNudgeMs = now + 360;
              const nx = Math.cos(c.angle) * (c.yarnPlayStyle === 2 ? 7 : 5);
              const ny = Math.sin(c.angle) * 3;
              setYarnPos((yp) => ({
                x: Math.max(30, Math.min(w - 30, yp.x + nx)),
                y: Math.max(30, Math.min(h - 195, yp.y + ny)),
              }));
              setYarnAngle((a) => a + (nx >= 0 ? 0.35 : -0.35));
            }
          } else {
            let trackX = ptr.x;
            let trackY = ptr.y;
            if (!ptr.dragging && tab === 'playground' && toyType === 'laser') {
              trackX = ptr.x + Math.cos(now * 0.0042) * 38;
              trackY = ptr.y + Math.sin(now * 0.0031) * 28;
            } else if (!ptr.dragging && tab === 'playground' && toyType === 'feather') {
              if (now >= nextFeatherLeapRef.current && now > c.oneShotEndMs) {
                nextFeatherLeapRef.current = now + 1550;
                catAudio.playTrill();
                c.anim = 'featherLeap';
                c.animStartMs = now;
                c.oneShotEndMs = now + (ANIMATION_MAP.featherLeap.frameCount / ANIMATION_MAP.featherLeap.fps) * 1000;
              }
            } else if (!ptr.dragging && tab === 'playground' && toyType === 'cardboardBox' && Math.hypot(ptr.x - boxCardX, ptr.y - boxCardY) < 62) {
              trackX = boxCardX;
              trackY = boxCardY;
            } else if (!ptr.dragging && tab === 'playground' && (toyType === 'butterfly' || toyType === 'paperPlane')) {
              const distProp = Math.hypot(ptr.x - propCardX, ptr.y - propCardY);
              if (distProp < 140 || now - ptr.lastMoveMs > 900) {
                trackX = propCardX;
                trackY = propCardY;
              }
              if (Math.hypot(c.x - propCardX, c.y - propCardY) < 34 && now > c.oneShotEndMs) {
                setMood((m) => Math.min(100, m + 3));
                catAudio.playTrill();
                c.anim = 'bothPaws';
                c.animStartMs = now;
                c.oneShotEndMs = now + 520;
                if (toyType === 'paperPlane') {
                  propVelRef.current = { vx: -propVelRef.current.vx * 0.92 || 190, vy: c.y < h * 0.5 ? 65 : -65 };
                }
              }
            } else if (!ptr.dragging && tab === 'playground' && (toyType === 'scratchPost' || toyType === 'foodBowl')) {
              const distProp = Math.hypot(ptr.x - propCardX, ptr.y - propCardY);
              if (distProp < 115 || now - ptr.lastMoveMs > 850) {
                trackX = propCardX;
                trackY = propCardY;
              }
            }

            const moveDx = trackX - ptr.prevX;
            const moveDy = trackY - ptr.prevY;
            const ptrMove = Math.hypot(moveDx, moveDy);
            ptr.prevX = trackX;
            ptr.prevY = trackY;
            const toPtrX = trackX - c.x;
            const toPtrY = trackY - c.y;

            if (now - c.lastDirSampleMs > 180) {
              c.dirAccX = 0;
              c.dirAccY = 0;
            }
            if (ptrMove > 0.5) {
              c.lastDirSampleMs = now;
              if (Math.hypot(c.dirAccX, c.dirAccY) > 0.5 && c.dirAccX * moveDx + c.dirAccY * moveDy < 0) {
                c.dirAccX *= 0.25;
                c.dirAccY *= 0.25;
              }
              c.dirAccX = c.dirAccX * 0.72 + moveDx;
              c.dirAccY = c.dirAccY * 0.72 + moveDy;
              if (Math.hypot(c.dirAccX, c.dirAccY) >= 3.5) {
                c.targetAngle = Math.atan2(c.dirAccY, c.dirAccX);
              }
            } else if (Math.hypot(toPtrX, toPtrY) > 90) {
              c.targetAngle = Math.atan2(toPtrY, toPtrX);
            }

            let angDiff = c.targetAngle - c.angle;
            while (angDiff > Math.PI) angDiff -= Math.PI * 2;
            while (angDiff < -Math.PI) angDiff += Math.PI * 2;
            c.angle = Math.abs(angDiff) > 0.002 ? c.angle + angDiff * Math.min(1, dt * 16) : c.targetAngle;

            const insideBoxSnap = !ptr.dragging && tab === 'playground' && toyType === 'cardboardBox' && Math.hypot(ptr.x - boxCardX, ptr.y - boxCardY) < 62;
            const leadDist = insideBoxSnap ? 0 : (ptr.dragging ? 23 : hideOsCursor ? 19 : 16) * sizeMul;
            const targetX = trackX - Math.cos(c.angle) * leadDist;
            const targetY = trackY - Math.sin(c.angle) * (leadDist * 0.62);
            const dx = targetX - c.x;
            const dy = targetY - c.y;
            const dist = Math.hypot(dx, dy);

            const followRate = ptr.dragging ? 22 : dist > 90 ? 15 : 19;
            c.x += dx * Math.min(1, dt * followRate);
            c.y += dy * Math.min(1, dt * followRate);

            const insideBox = !ptr.dragging && tab === 'playground' && toyType === 'cardboardBox' && Math.hypot(c.x - boxCardX, c.y - boxCardY) < 38;
            const nearProp = !ptr.dragging && tab === 'playground' && (toyType === 'scratchPost' || toyType === 'foodBowl') && Math.hypot(c.x - propCardX, c.y - propCardY) < 42;
            if (ptr.dragging) {
              if (c.anim !== 'stretch') c.animStartMs = now;
              c.anim = 'stretch';
              c.oneShotEndMs = now + 120;
            } else if (now < catnipEndMsRef.current) {
              if (c.anim !== 'zoomies') c.animStartMs = now;
              c.anim = 'zoomies';
            } else if (!c.isResting && now > c.oneShotEndMs) {
              const idleTime = now - ptr.lastMoveMs;
              const hr = new Date().getHours();
              const nightMode = respectTimeOfDay && (hr >= 20 || hr < 6);
              const sleepTimeout = nightMode ? 4800 : 8000;
              if (insideBox) {
                if (c.anim !== 'boxPeek') c.animStartMs = now;
                c.anim = 'boxPeek';
              } else if (nearProp) {
                const targetA: AnimationId = toyType === 'scratchPost' ? 'scratchPost' : 'treatNibble';
                if (c.anim !== targetA) {
                  c.anim = targetA;
                  c.animStartMs = now;
                  if (toyType === 'scratchPost') catAudio.playPop();
                  else catAudio.playPurr(0.5);
                }
              } else if (dist > 45) {
                c.anim = 'run';
                setActiveDockAction((prev) => (prev === 'move' ? prev : 'move'));
              } else if (dist > 4) {
                c.anim = 'walk';
                setActiveDockAction((prev) => (prev === 'move' ? prev : 'move'));
              } else if (idleTime > sleepTimeout) {
                if (c.anim !== 'sleep') {
                  lastAsmrPurrMsRef.current = now;
                  catAudio.playPurr(purrAsmr ? 0.45 : 1.0);
                } else if (purrAsmr && now - lastAsmrPurrMsRef.current > 2300) {
                  lastAsmrPurrMsRef.current = now;
                  catAudio.playPurr(0.45);
                }
                c.anim = 'sleep';
                setActiveDockAction((prev) => (prev === 'rest' ? prev : 'rest'));
              } else if (idleTime > 2600) {
                c.anim = 'sit';
              } else {
                c.anim = 'idle';
                setActiveDockAction((prev) => (prev === 'move' || prev === 'volume' ? prev : 'move'));
              }
            }
          }

          const emitTrail: TrailStyle = now < catnipEndMsRef.current && trailStyle === 'none' ? 'sparkles' : trailStyle;
          if (emitTrail !== 'none') {
            const tdist = Math.hypot(c.x - trailLastRef.current.x, c.y - trailLastRef.current.y);
            const spacing = emitTrail === 'pawPrints' ? 24 : 16;
            if (tdist >= spacing || (now < catnipEndMsRef.current && trailsRef.current.length < 16)) {
              trailLastRef.current.x = c.x;
              trailLastRef.current.y = c.y;
              if (trailsRef.current.length >= 40) trailsRef.current.shift();
              trailsRef.current.push({
                x: c.x - Math.cos(c.angle) * 14 * sizeMul,
                y: c.y + 4,
                age: 0,
                life: emitTrail === 'pawPrints' ? 1.15 : 0.78,
                scale: 7.5 * sizeMul,
                angle: (c.angle * 180) / Math.PI + 90,
                seed: trailLastRef.current.seed++,
              });
            }
          }

          const meta = ANIMATION_MAP[c.anim];
          const elapsedSec = (now - c.animStartMs) / 1000;
          const period = meta.frameCount / meta.fps;
          const t = meta.loop ? (elapsedSec / period) % 1 : Math.min(0.999, elapsedSec / period);
          const pose = evaluateCatPose(c.anim, t);

          if (trailsRef.current.length > 0) {
            drawTrailParticles(ctx, emitTrail, trailsRef.current, effectiveAppearance.patchColor);
          }

          if (tab === 'playground' && toyType === 'cardboardBox') {
            drawCardboardBox(ctx, boxCardX, boxCardY, 1.0, true);
          }

          if (hideOsCursor && ptr.inside) {
            ctx.save();
            ctx.fillStyle = 'rgba(23, 23, 23, 0.45)';
            ctx.strokeStyle = 'rgba(255, 255, 255, 0.9)';
            ctx.lineWidth = 1.5;
            ctx.beginPath();
            ctx.arc(ptr.x, ptr.y, 3.2, 0, Math.PI * 2);
            ctx.fill();
            ctx.stroke();
            ctx.restore();
          }

          if (partyMode) {
            const pCats = partyCatsRef.current;
            const formDist = 52 * sizeMul;
            const getCompanionApp = (idx: number): CatAppearance => {
              let count = 0;
              for (const prof of savedProfiles) {
                const dec = decodeCatShareCode(prof.shareCode);
                if (dec) {
                  if (count === idx) return resolveEffectiveAppearance(dec.appearance, seasonalAutoDress);
                  count++;
                }
              }
              const fbBreed = idx === 0 ? 'calico' : 'siamese';
              const chosen = fbBreed === appearance.breed ? (idx === 0 ? 'orangeTabby' : 'russianBlue') : fbBreed;
              return resolveEffectiveAppearance(createBreedAppearance(chosen), seasonalAutoDress);
            };
            const companions: { x: number; y: number; angle: number; pose: ReturnType<typeof evaluateCatPose>; app: CatAppearance }[] = [];
            for (let pi = 0; pi < pCats.length; pi++) {
              const pc = pCats[pi];
              const slotAng = c.angle + (pi === 0 ? 2.45 : -2.45);
              const goalX = c.x + Math.cos(slotAng) * formDist * (pi === 0 ? 1 : 1.18);
              const goalY = c.y + Math.sin(slotAng) * formDist * 0.68 + (pi === 0 ? 10 : 14);
              const pdx = goalX - pc.x;
              const pdy = goalY - pc.y;
              const pdist = Math.hypot(pdx, pdy);
              pc.x += pdx * Math.min(1, dt * (pi === 0 ? 10.5 : 8.2));
              pc.y += pdy * Math.min(1, dt * (pi === 0 ? 10.5 : 8.2));
              const wantAng = pdist > 14 ? Math.atan2(pdy, pdx) : c.angle;
              let pad = wantAng - pc.angle;
              while (pad > Math.PI) pad -= Math.PI * 2;
              while (pad < -Math.PI) pad += Math.PI * 2;
              pc.angle += pad * Math.min(1, dt * 11);
              const nextPAnim: AnimationId = breakBannerText
                ? 'breakWave'
                : now < catnipEndMsRef.current
                ? 'zoomies'
                : c.anim === 'sleep'
                ? 'sleep'
                : pdist > 44 * sizeMul
                ? 'run'
                : pdist > 6
                ? 'walk'
                : pi === 1 && c.anim === 'sit'
                ? 'earTwitch'
                : 'sit';
              if (nextPAnim !== pc.anim) {
                pc.anim = nextPAnim;
                pc.animStartMs = now;
              }
              const pMeta = ANIMATION_MAP[pc.anim];
              const pPeriod = pMeta.frameCount / pMeta.fps;
              const pElapsed = (now - pc.animStartMs) / 1000;
              const pt = pMeta.loop ? (pElapsed / pPeriod) % 1 : Math.min(0.999, pElapsed / pPeriod);
              companions.push({
                x: pc.x,
                y: pc.y,
                angle: pc.angle,
                pose: evaluateCatPose(pc.anim, pt),
                app: getCompanionApp(pi),
              });
            }
            const drawOrder = [
              { y: c.y, idx: -1 },
              { y: companions[0].y, idx: 0 },
              { y: companions[1].y, idx: 1 },
            ].sort((a, b) => a.y - b.y);
            for (const entry of drawOrder) {
              if (entry.idx < 0) {
                renderCat(ctx, {
                  skin,
                  appearance: effectiveAppearance,
                  pose,
                  angleRad: c.angle,
                  cx: c.x,
                  cy: c.y,
                  scale: 25 * sizeMul,
                  showShadow: true,
                });
              } else {
                const cp = companions[entry.idx];
                renderCat(ctx, {
                  skin,
                  appearance: cp.app,
                  pose: cp.pose,
                  angleRad: cp.angle,
                  cx: cp.x,
                  cy: cp.y,
                  scale: 21.5 * sizeMul,
                  showShadow: true,
                });
              }
            }
          } else {
            renderCat(ctx, {
              skin,
              appearance: effectiveAppearance,
              pose,
              angleRad: c.angle,
              cx: c.x,
              cy: c.y,
              scale: 25 * sizeMul,
              showShadow: true,
            });
          }

          // Flick & Toss physics for Yarn and Paper Plane
          if (tab === 'playground' && toyType === 'yarn' && c.yarnPhase !== 'dragging') {
            let { vx, vy } = yarnVelRef.current;
            if (Math.hypot(vx, vy) > 6) {
              let nx = yarnPosRef.current.x + vx * dt;
              let ny = yarnPosRef.current.y + vy * dt;
              const minY = 26;
              const maxY = Math.max(160, h - hdrH - 135);
              if (nx < 26) { nx = 26; vx = Math.abs(vx) * 0.78; }
              else if (nx > w - 26) { nx = w - 26; vx = -Math.abs(vx) * 0.78; }
              if (ny < minY) { ny = minY; vy = Math.abs(vy) * 0.78; }
              else if (ny > maxY) { ny = maxY; vy = -Math.abs(vy) * 0.78; }
              vx *= Math.pow(0.93, dt * 60);
              vy *= Math.pow(0.93, dt * 60);
              yarnVelRef.current = { vx, vy };
              yarnPosRef.current = { x: nx, y: ny };
              setYarnPos({ x: nx, y: ny });
              const na = yarnAngleRef.current + vx * 0.0022;
              yarnAngleRef.current = na;
              setYarnAngle(na);
              c.yarnTx = nx;
              c.yarnTy = ny;
            }
          } else if (tab === 'playground' && toyType === 'paperPlane' && !draggingPropRef.current) {
            let { vx, vy } = propVelRef.current;
            if (Math.hypot(vx, vy) > 6) {
              let nx = propPosRef.current.x + vx * dt;
              let ny = propPosRef.current.y + (vy + Math.sin(now * 0.0045) * 32) * dt;
              const minY = 30;
              const maxY = Math.max(160, h - hdrH - 135);
              if (nx < 30) { nx = 30; vx = Math.abs(vx) * 0.78; }
              else if (nx > w - 30) { nx = w - 30; vx = -Math.abs(vx) * 0.78; }
              if (ny < minY) { ny = minY; vy = Math.abs(vy) * 0.78; }
              else if (ny > maxY) { ny = maxY; vy = -Math.abs(vy) * 0.78; }
              vx *= Math.pow(0.96, dt * 60);
              vy *= Math.pow(0.96, dt * 60);
              propVelRef.current = { vx, vy };
              propPosRef.current = { x: nx, y: ny };
              setPropPos({ x: nx, y: ny });
            }
          } else if (tab === 'playground' && toyType === 'butterfly' && !draggingPropRef.current) {
            const bx = Math.max(48, Math.min(w - 48, w * 0.5 + Math.sin(now * 0.00145) * 165));
            const by = Math.max(46, Math.min(Math.max(160, h - hdrH - 145), (h - hdrH - 110) * 0.45 + Math.sin(now * 0.0029) * 58));
            propPosRef.current = { x: bx, y: by };
            setPropPos({ x: bx, y: by });
          }

          if (tab === 'playground') {
            if (toyType === 'cardboardBox') {
              drawCardboardBox(ctx, boxCardX, boxCardY, 1.0, false);
            } else if (toyType === 'laser') {
              drawToyProp(ctx, 'laser', ptr.x + Math.cos(now * 0.0042) * 38, ptr.y + Math.sin(now * 0.0031) * 28, 1.0, 0);
            } else if (toyType === 'feather') {
              drawToyProp(ctx, 'feather', ptr.x, ptr.y - 18, 1.0, now * 0.005);
            } else if (toyType === 'butterfly' || toyType === 'paperPlane' || toyType === 'scratchPost' || toyType === 'foodBowl') {
              const pAng =
                toyType === 'paperPlane'
                  ? Math.atan2(propVelRef.current.vy, Math.abs(propVelRef.current.vx) > 4 ? propVelRef.current.vx : -120)
                  : now * 0.006;
              drawToyProp(ctx, toyType, propCardX, propCardY, 1.0, pAng);
            }
            if (tp) {
              drawToyProp(ctx, 'treat', tp.x, tp.y + hdrH, 1.0, 0);
            }
          }
        }
      }

      raf = requestAnimationFrame(loop);
    };

    raf = requestAnimationFrame(loop);
    return () => cancelAnimationFrame(raf);
  }, [skin, appearance, effectiveAppearance, savedProfiles, sizeMul, hideOsCursor, yarnPos, paused, trailStyle, respectTimeOfDay, purrAsmr, partyMode, breakBannerText, tab, toyType, boxPos]);

  return (
    <div className="app-shell">
      <div ref={cardRef} className={`cat-card ${hideOsCursor && !paused ? 'hide-cursor' : ''}`}>
        <header className="card-header" data-no-drag-pose="true">
          <div className="brand-group">
            <button
              className="brand-btn"
              onClick={() => {
                catAudio.playMeow();
                triggerOneShot('meow', 'volume', 1300);
              }}
            >
              <svg width="28" height="24" viewBox="0 0 36 30" style={{ display: 'block' }}>
                <path
                  d="M7 23 C4 20, 4 12, 6 4 L12 9 C15 8, 21 8, 24 9 L30 4 C32 12, 32 20, 29 23 C25 27, 11 27, 7 23 Z"
                  fill="#141414"
                  stroke="#FFFFFF"
                  strokeWidth="3"
                  strokeLinejoin="round"
                />
                <circle cx="13.5" cy="17.5" r="2.7" fill="#F2B830" />
                <circle cx="13.5" cy="17.5" r="1.4" fill="#141414" />
                <circle cx="22.5" cy="17.5" r="2.7" fill="#F2B830" />
                <circle cx="22.5" cy="17.5" r="1.4" fill="#141414" />
              </svg>
              <span>Cat cursor</span>
            </button>
            <span className="author-link">by R.N. Hettiarachchi</span>
          </div>

          <nav className="tab-bar" aria-label="View Switcher">
            <button className={`tab-btn ${tab === 'playground' ? 'active' : ''}`} onClick={() => setTab('playground')}>
              Playground
            </button>
            <button className={`tab-btn ${tab === 'customize' ? 'active' : ''}`} onClick={() => setTab('customize')}>
              Customize
            </button>
            <button className={`tab-btn ${tab === 'mechanism' ? 'active' : ''}`} onClick={() => setTab('mechanism')}>
              Mechanism
            </button>
          </nav>
        </header>

        {tab === 'playground' && (
          <PlaygroundTab
            skin={skin}
            appearance={effectiveAppearance}
            activeDockAction={activeDockAction}
            volume={muted ? 0 : volume}
            volumeOpen={volumeOpen}
            onVolumeChange={handleVolumeChange}
            onToggleVolumePanel={() => {
              setVolumeOpen((o) => !o);
              catAudio.playMeow();
              triggerOneShot('meow', 'volume', 1300);
            }}
            onCycleBreed={() => {
              const curIdx = BREED_LIST.findIndex((b) => b.id === appearance.breed);
              const nextBreed = BREED_LIST[(curIdx + 1) % BREED_LIST.length].id;
              setAppearance(createBreedAppearance(nextBreed));
              catAudio.playTrill();
            }}
            onDockTrigger={handleDockTrigger}
            yarnPos={yarnPos}
            yarnAngle={yarnAngle}
            onYarnDragStart={() => {
              catRef.current.yarnPhase = 'dragging';
              catRef.current.anim = 'sit';
              setActiveDockAction('dragYarn');
            }}
            onYarnMove={(x, y, ang) => {
              setYarnPos({ x, y });
              setYarnAngle(ang);
              catRef.current.yarnTx = x;
              catRef.current.yarnTy = y;
            }}
            onYarnDragEnd={(vx = 0, vy = 0) => {
              yarnVelRef.current = { vx, vy };
              catRef.current.yarnTx = yarnPosRef.current.x;
              catRef.current.yarnTy = yarnPosRef.current.y;
              catRef.current.yarnRelX = pointerRef.current.x;
              catRef.current.yarnRelY = pointerRef.current.y;
              catRef.current.yarnPhase = 'chasing';
              catRef.current.anim = 'run';
              catRef.current.animStartMs = performance.now();
              setActiveDockAction('move');
            }}
            toyType={toyType}
            onSelectToy={(toy) => {
              setToyType(toy);
              if (toy !== 'yarn') catRef.current.yarnPhase = 'none';
              if (toy === 'paperPlane') propVelRef.current = { vx: -140, vy: 32 };
            }}
            boxPos={boxPos}
            onBoxMove={(x, y) => setBoxPos({ x, y })}
            propPos={propPos}
            onPropDragStart={() => {
              draggingPropRef.current = true;
              propVelRef.current = { vx: 0, vy: 0 };
            }}
            onPropMove={(x, y) => {
              propPosRef.current = { x, y };
              setPropPos({ x, y });
            }}
            onPropDragEnd={(vx, vy) => {
              draggingPropRef.current = false;
              propVelRef.current = {
                vx: toyType === 'paperPlane' && Math.hypot(vx, vy) < 35 ? -220 : vx,
                vy: toyType === 'paperPlane' && Math.hypot(vx, vy) < 35 ? -60 : vy,
              };
            }}
            onPropInteract={(kind) => {
              if (kind === 'scratchPost') {
                catAudio.playPop();
                setMood((m) => Math.min(100, m + 5));
                triggerOneShot('scratchPost', 'move', 2500);
              } else {
                catAudio.playPurr();
                setMood((m) => Math.min(100, m + 10));
                triggerOneShot('treatNibble', 'move', 2000);
              }
            }}
            onDropTreat={(x, y) => {
              setTreatPos({ x, y, eating: false });
              catAudio.playTrill();
            }}
            onTriggerCatnip={() => {
              catnipEndMsRef.current = performance.now() + 4200;
              setMood((m) => Math.min(100, m + 12));
              catAudio.playTrill();
              triggerOneShot('zoomies', 'dragYarn', 4200);
            }}
            mood={mood}
            partyMode={partyMode}
            pomodoroMinutes={pomodoroMinutes}
            breakBannerText={breakBannerText}
            onDismissBreak={() => setBreakBannerText(null)}
            onTriggerBreak={() => triggerPomodoroBreak()}
            showBuddy={showBuddy}
            buddyAnim={buddyAnim}
            onPetBuddy={() => {
              catAudio.playPurr();
              setBuddyAnim('purrTurn');
              if (buddyTimerRef.current) window.clearTimeout(buddyTimerRef.current);
              buddyTimerRef.current = window.setTimeout(() => setBuddyAnim('sit'), 2000);
            }}
            onWindowBoundsChange={(bounds) => {
              windowBoundsRef.current = bounds;
            }}
          />
        )}

        {tab === 'customize' && (
          <CustomizeTab
            appearance={appearance}
            effectiveAppearance={effectiveAppearance}
            onChange={setAppearance}
            trailStyle={trailStyle}
            onTrailChange={setTrailStyle}
            voicePack={voicePack}
            onVoiceChange={setVoicePack}
            volume={muted ? 0 : volume}
            onVolumeChange={handleVolumeChange}
            savedProfiles={savedProfiles}
            onSaveProfile={(name) => {
              const code = encodeCatShareCode(appearance, trailStyle, voicePack);
              const existingIdx = savedProfiles.findIndex((p) => p.name.toLowerCase() === name.toLowerCase());
              if (existingIdx >= 0) {
                setSavedProfiles((prev) => prev.map((p, i) => (i === existingIdx ? { ...p, shareCode: code } : p)));
              } else {
                setSavedProfiles((prev) => [...prev, { id: `prof-${Date.now()}`, name, shareCode: code }]);
              }
            }}
            onLoadProfile={(prof) => {
              const res = decodeCatShareCode(prof.shareCode);
              if (res) {
                setAppearance(res.appearance);
                setTrailStyle(res.trail);
                setVoicePack(res.voice);
              }
            }}
            onDeleteProfile={(id) => setSavedProfiles((prev) => prev.filter((p) => p.id !== id))}
            onImportShareCode={(code) => {
              const res = decodeCatShareCode(code);
              if (!res) return false;
              setAppearance(res.appearance);
              setTrailStyle(res.trail);
              setVoicePack(res.voice);
              return true;
            }}
            respectTimeOfDay={respectTimeOfDay}
            onToggleTimeOfDay={() => setRespectTimeOfDay((v) => !v)}
            showBuddy={showBuddy}
            onToggleBuddy={() => setShowBuddy((v) => !v)}
            seasonalAutoDress={seasonalAutoDress}
            onToggleSeasonalAutoDress={() => setSeasonalAutoDress((v) => !v)}
            purrAsmr={purrAsmr}
            onTogglePurrAsmr={() => setPurrAsmr((v) => !v)}
            partyMode={partyMode}
            onTogglePartyMode={() => setPartyMode((v) => !v)}
            pomodoroMinutes={pomodoroMinutes}
            onPomodoroChange={setPomodoroMinutes}
            onTriggerBreak={() => triggerPomodoroBreak()}
          />
        )}

        {tab === 'mechanism' && <MechanismTab appearance={effectiveAppearance} />}

        <canvas
          ref={cursorCanvasRef}
          style={{
            position: 'absolute',
            inset: 0,
            width: '100%',
            height: '100%',
            pointerEvents: 'none',
            zIndex: 70,
          }}
        />
      </div>

      <div className="footer-strip">
        <button className="footer-pill" onClick={() => setPaused((p) => !p)}>
          {paused ? 'Cat Cursor: Paused (Ctrl+Alt+C)' : 'Pause (Ctrl+Alt+C)'}
        </button>
        <button className="footer-pill" onClick={() => setHideOsCursor((v) => !v)}>
          {hideOsCursor ? 'Pointer: Hidden' : 'Pointer: Arrow'}
        </button>
        <label className="footer-pill" style={{ gap: 8 }}>
          <span>Size: {sizeMul.toFixed(2)}×</span>
          <input
            type="range"
            min={0.45}
            max={2.2}
            step={0.05}
            value={sizeMul}
            onChange={(e) => setSizeMul(Number(e.target.value))}
            style={{ width: 92, accentColor: '#ECC034', cursor: 'ew-resize' }}
          />
        </label>
        <button className="footer-pill" onClick={() => setShowBuddy((b) => !b)}>
          {showBuddy ? 'Buddy: On' : 'Buddy: Off'}
        </button>
        <button className="footer-pill" onClick={() => setTab('customize')}>
          {BREED_LIST.find((b) => b.id === appearance.breed)?.label ?? 'Custom'}
        </button>
        <button className="footer-pill" onClick={() => setMuted((m) => !m)}>
          {muted ? 'Sound: Off' : `Vol: ${Math.round(volume * 100)}%`}
        </button>
        <button className="footer-pill" onClick={checkForUpdates} disabled={checkingUpdate}>
          {updateBtnText}
        </button>
        <span style={{ opacity: 0.78 }}>
          Mood: {mood}% • Toys: Yarn / Laser / Feather / Box / Butterfly / Plane / Post / Bowl • Drag files to stretch-carry
        </span>
      </div>
    </div>
  );
}

export default App;
