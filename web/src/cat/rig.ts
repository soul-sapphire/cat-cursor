import { AnimationId, CatPose, EyeMode, Vec3 } from './types';

export function v3(x: number, y: number, z: number): Vec3 {
  return { x, y, z };
}

export function add3(a: Vec3, b: Vec3): Vec3 {
  return { x: a.x + b.x, y: a.y + b.y, z: a.z + b.z };
}

export function lerp(a: number, b: number, t: number): number {
  return a + (b - a) * t;
}

export function clamp(v: number, min = 0, max = 1): number {
  return Math.max(min, Math.min(max, v));
}

function smoothstep(t: number): number {
  const c = clamp(t);
  return c * c * (3 - 2 * c);
}

export function lerp3(a: Vec3, b: Vec3, t: number): Vec3 {
  return { x: lerp(a.x, b.x, t), y: lerp(a.y, b.y, t), z: lerp(a.z, b.z, t) };
}

export function rotateX(p: Vec3, angle: number): Vec3 {
  if (angle === 0) return p;
  const c = Math.cos(angle);
  const s = Math.sin(angle);
  return { x: p.x, y: p.y * c - p.z * s, z: p.y * s + p.z * c };
}

export function rotateY(p: Vec3, angle: number): Vec3 {
  if (angle === 0) return p;
  const c = Math.cos(angle);
  const s = Math.sin(angle);
  return { x: p.x * c - p.z * s, y: p.y, z: p.x * s + p.z * c };
}

export function rotateZ(p: Vec3, angle: number): Vec3 {
  if (angle === 0) return p;
  const c = Math.cos(angle);
  const s = Math.sin(angle);
  return { x: p.x * c - p.y * s, y: p.x * s + p.y * c, z: p.z };
}

function shiftHead(p: CatPose, dx: number, dy: number, dz: number): void {
  const d = v3(dx, dy, dz);
  p.head = add3(p.head, d);
  p.browMid = add3(p.browMid, d);
  p.earLBase = add3(p.earLBase, d);
  p.earLTip = add3(p.earLTip, d);
  p.earRBase = add3(p.earRBase, d);
  p.earRTip = add3(p.earRTip, d);
}

function makeBasePose(): CatPose {
  return {
    pelvis: v3(-0.32, 0.56, 0),
    midSpine: v3(-0.01, 0.59, 0),
    chest: v3(0.30, 0.65, 0),
    neck: v3(0.38, 0.90, 0),
    head: v3(0.42, 1.18, 0),
    browMid: v3(0.58, 1.38, 0),
    earLBase: v3(0.36, 1.44, -0.22),
    earLTip: v3(0.32, 1.94, -0.28),
    earRBase: v3(0.36, 1.44, 0.22),
    earRTip: v3(0.32, 1.94, 0.28),
    flShoulder: v3(0.30, 0.56, -0.18),
    flElbow: v3(0.30, 0.35, -0.19),
    flPaw: v3(0.33, 0.14, -0.19),
    frShoulder: v3(0.30, 0.56, 0.18),
    frElbow: v3(0.30, 0.35, 0.19),
    frPaw: v3(0.33, 0.14, 0.19),
    blHip: v3(-0.32, 0.52, -0.19),
    blKnee: v3(-0.26, 0.36, -0.21),
    blHock: v3(-0.38, 0.24, -0.20),
    blPaw: v3(-0.30, 0.14, -0.20),
    brHip: v3(-0.32, 0.52, 0.19),
    brKnee: v3(-0.26, 0.36, 0.21),
    brHock: v3(-0.38, 0.24, 0.20),
    brPaw: v3(-0.30, 0.14, 0.20),
    tail: [
      v3(-0.54, 0.60, 0),
      v3(-0.70, 0.70, 0),
      v3(-0.80, 0.90, 0),
      v3(-0.83, 1.14, 0),
      v3(-0.82, 1.38, 0),
      v3(-0.78, 1.58, 0),
      v3(-0.72, 1.74, 0),
    ],
    headPitch: 0,
    headYaw: 0,
    headRoll: 0,
    bodyPitch: 0,
    bodyRoll: 0,
    yawOffset: 0,
    eyeMode: 'open',
    mouthOpen: 0,
    ballTuck: 0,
    sitBlend: 0,
    loadingPhase: -1,
    meowBubbleAlpha: 0,
    sleepZAlpha: 0,
    sleepZProgress: 0,
    purrProgress: -1,
    dizzyProgress: -1,
    swipeHint: 'none',
    strikePawScale: 1,
    strikeSide: 0,
  };
}

function makeSitPose(t: number, eyeMode: EyeMode = 'open'): CatPose {
  const p = makeBasePose();
  const breath = Math.sin(t * Math.PI * 2) * 0.016;
  p.pelvis = v3(-0.18, 0.34, 0);
  p.midSpine = v3(-0.04, 0.62 + breath * 0.5, 0);
  p.chest = v3(0.10, 0.88 + breath, 0);
  p.neck = v3(0.14, 1.10 + breath, 0);
  p.head = v3(0.18, 1.36 + breath, 0);
  p.browMid = v3(0.35, 1.55 + breath, 0);
  p.earLBase = v3(0.12, 1.62 + breath, -0.22);
  p.earLTip = v3(0.08, 2.12 + breath, -0.28);
  p.earRBase = v3(0.12, 1.62 + breath, 0.22);
  p.earRTip = v3(0.08, 2.12 + breath, 0.28);

  p.flShoulder = v3(0.14, 0.74 + breath * 0.5, -0.17);
  p.flElbow = v3(0.19, 0.44, -0.16);
  p.flPaw = v3(0.22, 0.14, -0.15);
  p.frShoulder = v3(0.14, 0.74 + breath * 0.5, 0.17);
  p.frElbow = v3(0.19, 0.44, 0.16);
  p.frPaw = v3(0.22, 0.14, 0.15);

  p.blHip = v3(-0.20, 0.34, -0.24);
  p.blKnee = v3(-0.04, 0.32, -0.26);
  p.blHock = v3(-0.14, 0.20, -0.25);
  p.blPaw = v3(-0.02, 0.14, -0.24);
  p.brHip = v3(-0.20, 0.34, 0.24);
  p.brKnee = v3(-0.04, 0.32, 0.26);
  p.brHock = v3(-0.14, 0.20, 0.25);
  p.brPaw = v3(-0.02, 0.14, 0.24);

  const wag = Math.sin(t * Math.PI * 2) * 0.06;
  p.tail = [
    v3(-0.38, 0.22, 0),
    v3(-0.58, 0.15, 0.05 + wag * 0.3),
    v3(-0.78, 0.13, 0.12 + wag * 0.6),
    v3(-0.96, 0.13, 0.15 + wag),
    v3(-1.12, 0.14, 0.12 + wag * 1.1),
    v3(-1.24, 0.16, 0.06 + wag * 1.2),
    v3(-1.32, 0.19, 0.02 + wag * 1.2),
  ];
  p.eyeMode = eyeMode;
  p.sitBlend = 1;
  return p;
}

function makeSleepPose(t: number): CatPose {
  const p = makeBasePose();
  const breath = Math.sin(t * Math.PI * 2) * 0.022;
  p.pelvis = v3(-0.30, 0.24, 0);
  p.midSpine = v3(-0.02, 0.29 + breath, 0);
  p.chest = v3(0.22, 0.29 + breath, 0);
  p.neck = v3(0.32, 0.39 + breath * 0.6, 0);
  p.head = v3(0.38, 0.50 + breath * 0.5, 0.04);
  p.browMid = v3(0.54, 0.66 + breath * 0.5, 0.04);
  p.earLBase = v3(0.32, 0.72 + breath * 0.5, -0.19);
  p.earLTip = v3(0.27, 1.06 + breath * 0.5, -0.26);
  p.earRBase = v3(0.32, 0.72 + breath * 0.5, 0.27);
  p.earRTip = v3(0.27, 1.06 + breath * 0.5, 0.34);

  p.flShoulder = v3(0.24, 0.25, -0.18);
  p.flElbow = v3(0.38, 0.16, -0.18);
  p.flPaw = v3(0.50, 0.12, -0.14);
  p.frShoulder = v3(0.24, 0.25, 0.18);
  p.frElbow = v3(0.38, 0.16, 0.18);
  p.frPaw = v3(0.50, 0.12, 0.14);

  p.blHip = v3(-0.32, 0.22, -0.23);
  p.blKnee = v3(-0.16, 0.18, -0.26);
  p.blHock = v3(-0.18, 0.14, -0.24);
  p.blPaw = v3(-0.06, 0.12, -0.22);
  p.brHip = v3(-0.32, 0.22, 0.23);
  p.brKnee = v3(-0.16, 0.18, 0.26);
  p.brHock = v3(-0.18, 0.14, 0.24);
  p.brPaw = v3(-0.06, 0.12, 0.22);

  p.tail = [
    v3(-0.50, 0.18, 0),
    v3(-0.68, 0.14, 0.12),
    v3(-0.68, 0.13, 0.34),
    v3(-0.50, 0.13, 0.45),
    v3(-0.28, 0.13, 0.45),
    v3(-0.10, 0.13, 0.38),
    v3(0.04, 0.13, 0.30),
  ];
  p.eyeMode = 'sleep';
  p.headPitch = -0.10;
  return p;
}

function lerpPose(a: CatPose, b: CatPose, t: number): CatPose {
  const s = clamp(t);
  return {
    pelvis: lerp3(a.pelvis, b.pelvis, s),
    midSpine: lerp3(a.midSpine, b.midSpine, s),
    chest: lerp3(a.chest, b.chest, s),
    neck: lerp3(a.neck, b.neck, s),
    head: lerp3(a.head, b.head, s),
    browMid: lerp3(a.browMid, b.browMid, s),
    earLBase: lerp3(a.earLBase, b.earLBase, s),
    earLTip: lerp3(a.earLTip, b.earLTip, s),
    earRBase: lerp3(a.earRBase, b.earRBase, s),
    earRTip: lerp3(a.earRTip, b.earRTip, s),
    flShoulder: lerp3(a.flShoulder, b.flShoulder, s),
    flElbow: lerp3(a.flElbow, b.flElbow, s),
    flPaw: lerp3(a.flPaw, b.flPaw, s),
    frShoulder: lerp3(a.frShoulder, b.frShoulder, s),
    frElbow: lerp3(a.frElbow, b.frElbow, s),
    frPaw: lerp3(a.frPaw, b.frPaw, s),
    blHip: lerp3(a.blHip, b.blHip, s),
    blKnee: lerp3(a.blKnee, b.blKnee, s),
    blHock: lerp3(a.blHock, b.blHock, s),
    blPaw: lerp3(a.blPaw, b.blPaw, s),
    brHip: lerp3(a.brHip, b.brHip, s),
    brKnee: lerp3(a.brKnee, b.brKnee, s),
    brHock: lerp3(a.brHock, b.brHock, s),
    brPaw: lerp3(a.brPaw, b.brPaw, s),
    tail: a.tail.map((pt, i) => lerp3(pt, b.tail[i], s)),
    headPitch: lerp(a.headPitch, b.headPitch, s),
    headYaw: lerp(a.headYaw, b.headYaw, s),
    headRoll: lerp(a.headRoll, b.headRoll, s),
    bodyPitch: lerp(a.bodyPitch, b.bodyPitch, s),
    bodyRoll: lerp(a.bodyRoll, b.bodyRoll, s),
    yawOffset: lerp(a.yawOffset, b.yawOffset, s),
    eyeMode: s < 0.5 ? a.eyeMode : b.eyeMode,
    mouthOpen: lerp(a.mouthOpen, b.mouthOpen, s),
    ballTuck: lerp(a.ballTuck, b.ballTuck, s),
    sitBlend: lerp(a.sitBlend, b.sitBlend, s),
    loadingPhase: b.loadingPhase,
    meowBubbleAlpha: lerp(a.meowBubbleAlpha, b.meowBubbleAlpha, s),
    sleepZAlpha: lerp(a.sleepZAlpha, b.sleepZAlpha, s),
    sleepZProgress: lerp(a.sleepZProgress, b.sleepZProgress, s),
    purrProgress: b.purrProgress,
    dizzyProgress: b.dizzyProgress,
    swipeHint: s < 0.5 ? a.swipeHint : b.swipeHint,
    strikePawScale: lerp(a.strikePawScale, b.strikePawScale, s),
    strikeSide: s < 0.5 ? a.strikeSide : b.strikeSide,
  };
}

function makeStretchPose(strength: number): CatPose {
  const p = makeBasePose();
  const s = clamp(strength);
  p.pelvis = v3(-0.40, lerp(0.56, 0.72, s), 0);
  p.midSpine = v3(-0.02, lerp(0.59, 0.44, s), 0);
  p.chest = v3(0.36, lerp(0.65, 0.32, s), 0);
  p.neck = v3(0.48, lerp(0.90, 0.50, s), 0);
  p.head = v3(0.54, lerp(1.18, 0.78, s), 0);
  p.browMid = v3(0.72, lerp(1.38, 0.96, s), 0);
  p.earLBase = v3(0.48, lerp(1.44, 1.04, s), -0.22);
  p.earLTip = v3(0.44, lerp(1.94, 1.50, s), -0.28);
  p.earRBase = v3(0.48, lerp(1.44, 1.04, s), 0.22);
  p.earRTip = v3(0.44, lerp(1.94, 1.50, s), 0.28);

  p.flShoulder = v3(0.36, 0.32, -0.17);
  p.flElbow = v3(0.58, 0.20, -0.17);
  p.flPaw = v3(0.84, 0.12, -0.16);
  p.frShoulder = v3(0.36, 0.32, 0.17);
  p.frElbow = v3(0.58, 0.20, 0.17);
  p.frPaw = v3(0.84, 0.12, 0.16);

  p.blHip = v3(-0.40, 0.68, -0.19);
  p.blKnee = v3(-0.42, 0.44, -0.20);
  p.blHock = v3(-0.50, 0.28, -0.20);
  p.blPaw = v3(-0.44, 0.14, -0.20);
  p.brHip = v3(-0.40, 0.68, 0.19);
  p.brKnee = v3(-0.42, 0.44, 0.20);
  p.brHock = v3(-0.50, 0.28, 0.20);
  p.brPaw = v3(-0.44, 0.14, 0.20);

  p.tail = [
    v3(-0.60, 0.80, 0),
    v3(-0.70, 1.00, 0),
    v3(-0.72, 1.24, 0),
    v3(-0.68, 1.48, 0),
    v3(-0.60, 1.70, 0),
    v3(-0.48, 1.88, 0),
    v3(-0.36, 1.98, 0),
  ];
  p.headPitch = 0.10 * s;
  return p;
}

function applyBodyTransform(pose: CatPose, pivot: Vec3): CatPose {
  const { bodyPitch, bodyRoll, headPitch, headYaw, headRoll } = pose;
  const xformBody = (pt: Vec3): Vec3 => {
    let q = { x: pt.x - pivot.x, y: pt.y - pivot.y, z: pt.z - pivot.z };
    q = rotateZ(q, bodyPitch);
    q = rotateX(q, bodyRoll);
    return add3(q, pivot);
  };
  const out: CatPose = {
    ...pose,
    pelvis: xformBody(pose.pelvis),
    midSpine: xformBody(pose.midSpine),
    chest: xformBody(pose.chest),
    neck: xformBody(pose.neck),
    head: xformBody(pose.head),
    browMid: xformBody(pose.browMid),
    earLBase: xformBody(pose.earLBase),
    earLTip: xformBody(pose.earLTip),
    earRBase: xformBody(pose.earRBase),
    earRTip: xformBody(pose.earRTip),
    flShoulder: xformBody(pose.flShoulder),
    flElbow: xformBody(pose.flElbow),
    flPaw: xformBody(pose.flPaw),
    frShoulder: xformBody(pose.frShoulder),
    frElbow: xformBody(pose.frElbow),
    frPaw: xformBody(pose.frPaw),
    blHip: xformBody(pose.blHip),
    blKnee: xformBody(pose.blKnee),
    blHock: xformBody(pose.blHock),
    blPaw: xformBody(pose.blPaw),
    brHip: xformBody(pose.brHip),
    brKnee: xformBody(pose.brKnee),
    brHock: xformBody(pose.brHock),
    brPaw: xformBody(pose.brPaw),
    tail: pose.tail.map(xformBody),
  };

  if (headPitch !== 0 || headYaw !== 0 || headRoll !== 0) {
    const hc = out.head;
    const xformHead = (pt: Vec3): Vec3 => {
      let q = { x: pt.x - hc.x, y: pt.y - hc.y, z: pt.z - hc.z };
      q = rotateZ(q, headPitch);
      q = rotateY(q, headYaw);
      q = rotateX(q, headRoll);
      return add3(q, hc);
    };
    out.browMid = xformHead(out.browMid);
    out.earLBase = xformHead(out.earLBase);
    out.earLTip = xformHead(out.earLTip);
    out.earRBase = xformHead(out.earRBase);
    out.earRTip = xformHead(out.earRTip);
  }

  return out;
}

export function evaluateCatPose(animId: AnimationId, tRaw: number): CatPose {
  const t = ((tRaw % 1) + 1) % 1;
  let p = makeBasePose();

  switch (animId) {
    case 'idle': {
      const breath = Math.sin(t * Math.PI * 2) * 0.022;
      const sway = Math.sin(t * Math.PI * 2) * 0.13;
      p.midSpine.y += breath * 0.6;
      p.chest.y += breath;
      p.neck.y += breath;
      shiftHead(p, 0, breath * 1.1, 0);
      p.headYaw = Math.sin(t * Math.PI * 2) * 0.06;
      p.tail.forEach((pt, idx) => {
        const f = idx / 6;
        pt.z += sway * f * f;
        pt.x += Math.cos(t * Math.PI * 2) * 0.04 * f;
      });
      if (t > 0.72 && t < 0.82) p.eyeMode = 'blink';
      break;
    }

    case 'walk': {
      const ph = t * Math.PI * 2;
      const bob = Math.abs(Math.sin(ph)) * 0.045;
      p.pelvis.y += bob * 0.7;
      p.midSpine.y += bob * 0.9;
      p.chest.y += bob;
      p.neck.y += bob * 0.9;
      shiftHead(p, 0, bob * 0.8 + Math.sin(ph * 2) * 0.012, 0);
      p.headRoll = Math.sin(ph) * 0.04;

      const stride = 0.23;
      const lift = 0.14;
      const step = (offset: number, baseX: number, z: number, isFront: boolean) => {
        const a = ph + offset;
        const sx = Math.sin(a) * stride;
        const sy = Math.max(0, Math.cos(a)) * lift;
        return {
          paw: v3(baseX + sx, 0.14 + sy, z),
          mid: v3(baseX + sx * 0.45 + (isFront ? -0.02 : 0.05), 0.35 + sy * 0.6, z),
          hock: v3(baseX + sx * 0.72 - 0.06, 0.24 + sy * 0.8, z),
        };
      };
      const fl = step(0, 0.32, -0.18, true);
      const br = step(0.4, -0.32, 0.20, false);
      const fr = step(Math.PI, 0.32, 0.18, true);
      const bl = step(Math.PI + 0.4, -0.32, -0.20, false);

      p.flPaw = fl.paw; p.flElbow = fl.mid;
      p.frPaw = fr.paw; p.frElbow = fr.mid;
      p.blPaw = bl.paw; p.blKnee = bl.mid; p.blHock = bl.hock;
      p.brPaw = br.paw; p.brKnee = br.mid; p.brHock = br.hock;

      p.tail.forEach((pt, idx) => {
        const f = idx / 6;
        pt.z += Math.sin(ph - f * 1.4) * 0.15 * f;
        pt.y += bob * 0.8;
      });
      break;
    }

    case 'run': {
      const ph = t * Math.PI * 2;
      const bound = Math.sin(ph);
      const airHang = Math.max(0, -Math.cos(ph));
      const liftAll = airHang * 0.34 + Math.max(0, bound) * 0.05;
      p.pelvis.y += liftAll + bound * 0.11;
      p.midSpine.y += liftAll + 0.07;
      p.chest.y += liftAll - bound * 0.09;
      p.neck.y += liftAll - bound * 0.07;
      shiftHead(p, 0.14, liftAll - bound * 0.04 + airHang * 0.04, 0);
      p.headRoll = Math.sin(ph) * 0.08;
      p.headPitch = 0.06 * bound + 0.05;
      p.earLTip.y += Math.sin(ph + 0.4) * 0.07 - 0.02;
      p.earRTip.y += Math.sin(ph - 0.2) * 0.07 - 0.02;
      p.earLTip.x -= 0.05;
      p.earRTip.x -= 0.05;
      p.bodyPitch = -bound * 0.22;

      const frontStride = Math.sin(ph + 0.35) * 0.42;
      const frontLift = Math.max(0, Math.cos(ph + 0.35)) * 0.28 + liftAll;
      const frontStrideR = Math.sin(ph + 0.65) * 0.42;
      const frontLiftR = Math.max(0, Math.cos(ph + 0.65)) * 0.28 + liftAll;
      const backStride = Math.sin(ph + Math.PI) * 0.42;
      const backLift = Math.max(0, Math.cos(ph + Math.PI)) * 0.28 + liftAll;
      const backStrideR = Math.sin(ph + Math.PI + 0.3) * 0.42;
      const backLiftR = Math.max(0, Math.cos(ph + Math.PI + 0.3)) * 0.28 + liftAll;

      p.flPaw = v3(0.40 + frontStride, 0.14 + frontLift, -0.19);
      p.flElbow = v3(0.32 + frontStride * 0.5, 0.38 + frontLift * 0.7, -0.19);
      p.frPaw = v3(0.44 + frontStrideR, 0.14 + frontLiftR, 0.19);
      p.frElbow = v3(0.34 + frontStrideR * 0.5, 0.38 + frontLiftR * 0.7, 0.19);

      p.blPaw = v3(-0.36 + backStride, 0.14 + backLift, -0.21);
      p.blHock = v3(-0.42 + backStride * 0.65, 0.26 + backLift * 0.75, -0.21);
      p.blKnee = v3(-0.35 + backStride * 0.35, 0.38 + backLift * 0.7, -0.21);
      p.brPaw = v3(-0.32 + backStrideR, 0.14 + backLiftR, 0.21);
      p.brHock = v3(-0.38 + backStrideR * 0.65, 0.26 + backLiftR * 0.75, 0.21);
      p.brKnee = v3(-0.33 + backStrideR * 0.35, 0.38 + backLiftR * 0.7, 0.21);

      p.tail = [
        v3(-0.54, 0.66 + liftAll, 0),
        v3(-0.74, 0.80 + liftAll + bound * 0.05, Math.sin(ph) * 0.06),
        v3(-0.92, 0.98 + liftAll + bound * 0.08, Math.sin(ph + 0.4) * 0.13),
        v3(-1.06, 1.18 + liftAll + bound * 0.10, Math.sin(ph + 0.9) * 0.18),
        v3(-1.14, 1.36 + liftAll + bound * 0.10, Math.sin(ph + 1.4) * 0.22),
        v3(-1.16, 1.52 + liftAll + bound * 0.08, Math.sin(ph + 1.9) * 0.24),
        v3(-1.12, 1.66 + liftAll + bound * 0.06, Math.sin(ph + 2.4) * 0.24),
      ];
      break;
    }

    case 'sit': {
      const eye: EyeMode = t > 0.76 && t < 0.85 ? 'blink' : 'open';
      p = makeSitPose(t, eye);
      p.headYaw = Math.sin(t * Math.PI * 2) * 0.09;
      break;
    }

    case 'loading': {
      p = makeSitPose(t, 'open');
      p.headPitch = 0.05;
      p.loadingPhase = t;
      break;
    }

    case 'lieDown': {
      const sit = makeSitPose(0);
      const slp = makeSleepPose(0);
      const k = smoothstep(t);
      p = lerpPose(sit, slp, k);
      p.eyeMode = k > 0.75 ? 'sleep' : 'open';
      break;
    }

    case 'sleep': {
      p = makeSleepPose(t);
      p.sleepZAlpha = 1;
      p.sleepZProgress = t;
      break;
    }

    case 'wakeUp': {
      const slp = makeSleepPose(0);
      const perk = makeSleepPose(0);
      shiftHead(perk, 0, 0.22, 0);
      perk.eyeMode = 'open';
      const str = makeStretchPose(0.92);
      str.eyeMode = 'sleep';
      const stand = makeBasePose();
      if (t < 0.25) {
        const k = smoothstep(t / 0.25);
        p = lerpPose(slp, perk, k);
        p.eyeMode = t < 0.10 ? 'sleep' : 'open';
        p.sleepZAlpha = Math.max(0, 1 - t / 0.22);
        p.sleepZProgress = t * 2;
      } else if (t < 0.65) {
        const k = smoothstep((t - 0.25) / 0.4);
        p = lerpPose(perk, str, k);
        p.eyeMode = k > 0.35 ? 'sleep' : 'open';
      } else {
        const k = smoothstep((t - 0.65) / 0.35);
        p = lerpPose(str, stand, k);
        p.eyeMode = k < 0.45 ? 'squint' : 'open';
      }
      break;
    }

    case 'leftPaw':
    case 'rightPaw': {
      const isLeft = animId === 'leftPaw';
      const side = isLeft ? -1 : 1;
      let strike = 0;
      let lift = 0;
      if (t < 0.18) {
        const k = smoothstep(t / 0.18);
        lift = k;
        strike = k * 0.45;
      } else if (t < 0.44) {
        const k = smoothstep((t - 0.18) / 0.26);
        lift = lerp(1, 0.28, k);
        strike = lerp(0.45, 1, k);
      } else {
        const k = smoothstep((t - 0.44) / 0.56);
        lift = lerp(0.28, 0, k);
        strike = lerp(1, 0, k);
      }
      const hop = Math.sin(clamp(t / 0.62) * Math.PI) * 0.16;
      p.pelvis.x -= 0.06 * strike;
      p.pelvis.y += hop * 0.65;
      p.midSpine.y += hop * 0.85;
      p.chest.y += hop + 0.16 * lift + 0.04 * strike;
      p.neck.y += hop + 0.18 * lift + 0.05 * strike;
      shiftHead(p, 0.05 * strike, hop + 0.18 * lift + 0.05 * strike, 0);
      p.bodyPitch = 0.20 * strike + 0.10 * lift;
      p.headYaw = side * (0.18 * strike + 0.10 * lift);
      p.blHip.y += hop * 0.6; p.brHip.y += hop * 0.6;
      p.blKnee.y += hop * 0.55; p.brKnee.y += hop * 0.55;
      p.blHock.y += hop * 0.45; p.brHock.y += hop * 0.45;
      p.blPaw.y += hop * 0.35; p.brPaw.y += hop * 0.35;
      p.tail.forEach((pt, idx) => { pt.y += hop * (0.6 + 0.05 * idx); });

      const pawY = Math.max(0.11, 0.14 + hop + 0.64 * lift - 0.04 * strike);
      const pawX = 0.36 + 0.60 * strike + 0.18 * lift;
      const pawZ = side * (0.20 + 0.24 * strike + 0.16 * lift);
      const raisedPaw = v3(pawX, pawY, pawZ);
      const raisedElbow = v3(lerp(0.32, pawX, 0.52), lerp(0.36, Math.max(0.18, pawY), 0.50), side * (0.19 + 0.14 * strike));
      if (isLeft) {
        p.flPaw = raisedPaw; p.flElbow = raisedElbow;
        p.frPaw.y += hop * 0.7; p.frElbow.y += hop * 0.7;
      } else {
        p.frPaw = raisedPaw; p.frElbow = raisedElbow;
        p.flPaw.y += hop * 0.7; p.flElbow.y += hop * 0.7;
      }
      p.strikeSide = isLeft ? 1 : 2;
      p.strikePawScale = 1 + 0.44 * Math.max(strike, lift * 0.7);
      if (strike > 0.35 || lift > 0.45) p.swipeHint = isLeft ? 'left' : 'right';
      break;
    }

    case 'bothPaws': {
      const crouch = t < 0.14 ? smoothstep(t / 0.14) : (t < 0.24 ? lerp(1, 0, (t - 0.14) / 0.10) : 0);
      const jump = t >= 0.14 ? Math.sin(clamp((t - 0.14) / 0.64) * Math.PI) : 0;
      const slam = t < 0.26 ? smoothstep(t / 0.26) * 0.35 : (t < 0.56 ? lerp(0.35, 1, smoothstep((t - 0.26) / 0.30)) : lerp(1, 0, smoothstep((t - 0.56) / 0.44)));
      const liftY = jump * 0.46 - crouch * 0.09;
      p.pelvis.y += liftY * 0.72;
      p.midSpine.y += liftY * 0.90;
      p.chest.y += liftY * 1.08;
      p.neck.y += liftY * 1.12;
      shiftHead(p, 0.05 * slam, liftY * 1.14, 0);
      p.earLTip.y += jump * 0.07;
      p.earRTip.y += jump * 0.07;
      p.bodyPitch = 0.22 * jump + 0.10 * slam - 0.08 * crouch;

      p.flShoulder.y += liftY * 0.95;
      p.frShoulder.y += liftY * 0.95;
      const reachX = 0.40 + 0.42 * slam;
      const reachY = Math.max(0.12, 0.22 + liftY * 1.18 + 0.14 * jump - 0.20 * Math.max(0, slam - 0.55));
      const spreadZ = 0.24 + 0.34 * jump;
      p.flElbow = v3(lerp(0.32, reachX, 0.5), 0.42 + liftY * 0.85, -spreadZ * 0.65);
      p.flPaw = v3(reachX, reachY, -spreadZ);
      p.frElbow = v3(lerp(0.32, reachX, 0.5), 0.42 + liftY * 0.85, spreadZ * 0.65);
      p.frPaw = v3(reachX, reachY, spreadZ);

      p.blHip.y += liftY * 0.72; p.brHip.y += liftY * 0.72;
      p.blKnee.y += liftY * 0.68; p.brKnee.y += liftY * 0.68;
      p.blHock.y += liftY * 0.62; p.brHock.y += liftY * 0.62;
      p.blPaw.y += Math.max(-0.02, liftY * 0.58); p.brPaw.y += Math.max(-0.02, liftY * 0.58);
      p.tail.forEach((pt, idx) => {
        pt.y += liftY * (0.7 + 0.04 * idx);
        pt.z += Math.sin(t * Math.PI * 3 + idx * 0.4) * 0.06 * jump;
      });
      p.eyeMode = jump > 0.35 ? 'happy' : 'open';
      p.strikeSide = 3;
      p.strikePawScale = 1 + 0.38 * Math.max(jump, slam);
      if (jump > 0.28 || slam > 0.45) p.swipeHint = 'both';
      break;
    }

    case 'spinFall': {
      const fallen = makeBasePose();
      fallen.pelvis = v3(-0.34, 0.24, 0);
      fallen.midSpine = v3(-0.02, 0.23, 0);
      fallen.chest = v3(0.28, 0.26, 0);
      fallen.neck = v3(0.42, 0.29, 0);
      fallen.head = v3(0.56, 0.35, 0);
      fallen.browMid = v3(0.70, 0.24, 0);
      fallen.earLBase = v3(0.62, 0.26, -0.20);
      fallen.earLTip = v3(0.86, 0.12, -0.26);
      fallen.earRBase = v3(0.62, 0.26, 0.20);
      fallen.earRTip = v3(0.86, 0.12, 0.26);
      fallen.flShoulder = v3(0.28, 0.36, -0.17);
      fallen.flElbow = v3(0.28, 0.58, -0.19);
      fallen.flPaw = v3(0.26, 0.80, -0.20);
      fallen.frShoulder = v3(0.28, 0.36, 0.17);
      fallen.frElbow = v3(0.32, 0.58, 0.19);
      fallen.frPaw = v3(0.34, 0.82, 0.20);
      fallen.blHip = v3(-0.34, 0.34, -0.18);
      fallen.blKnee = v3(-0.34, 0.52, -0.20);
      fallen.blHock = v3(-0.32, 0.68, -0.20);
      fallen.blPaw = v3(-0.30, 0.82, -0.20);
      fallen.brHip = v3(-0.34, 0.34, 0.18);
      fallen.brKnee = v3(-0.30, 0.52, 0.20);
      fallen.brHock = v3(-0.28, 0.68, 0.20);
      fallen.brPaw = v3(-0.26, 0.82, 0.20);
      fallen.tail = [
        v3(-0.56, 0.22, 0),
        v3(-0.74, 0.20, 0.04),
        v3(-0.92, 0.20, 0.07),
        v3(-1.08, 0.21, 0.05),
        v3(-1.22, 0.23, 0.02),
        v3(-1.34, 0.25, 0),
        v3(-1.42, 0.27, 0),
      ];
      fallen.eyeMode = 'squint';

      if (t < 0.13) {
        const k = t / 0.13;
        p.yawOffset = k * Math.PI * 2;
        p.bodyRoll = Math.sin(k * Math.PI) * 0.32;
      } else if (t < 0.88) {
        const dazedT = (t - 0.13) / 0.75;
        const k = smoothstep(Math.min(1, dazedT / 0.08));
        p = lerpPose(makeBasePose(), fallen, k);
        const kick = Math.sin(dazedT * Math.PI * 12) * 0.06;
        p.flPaw.y += kick; p.frPaw.y -= kick;
        p.blPaw.y -= kick; p.brPaw.y += kick;
        p.bodyRoll = Math.sin(dazedT * Math.PI * 8) * 0.05;
        p.dizzyProgress = dazedT;
      } else {
        const k = smoothstep((t - 0.88) / 0.12);
        p = lerpPose(fallen, makeBasePose(), k);
      }
      break;
    }

    case 'purrTurn': {
      p.yawOffset = t * Math.PI * 2;
      const bounce = Math.abs(Math.sin(t * Math.PI * 4)) * 0.045;
      p.pelvis.y += bounce; p.midSpine.y += bounce; p.chest.y += bounce; p.neck.y += bounce;
      shiftHead(p, 0, bounce, 0);
      p.headRoll = Math.sin(t * Math.PI * 4) * 0.09;
      p.eyeMode = 'happy';
      p.purrProgress = t;
      p.tail.forEach((pt, idx) => {
        pt.z += Math.sin(t * Math.PI * 6 + idx * 0.5) * 0.08 * (idx / 6);
      });
      break;
    }

    case 'stretch': {
      const k = Math.sin(clamp(t) * Math.PI);
      p = makeStretchPose(smoothstep(k));
      p.eyeMode = k > 0.45 ? 'happy' : 'open';
      break;
    }

    case 'meow': {
      const ph = Math.sin(clamp(t / 0.85) * Math.PI);
      shiftHead(p, 0, ph * 0.05, 0);
      p.headPitch = ph * 0.14;
      p.eyeMode = ph > 0.28 ? 'happy' : 'open';
      p.mouthOpen = clamp(Math.sin(clamp((t - 0.08) / 0.65) * Math.PI) * 1.15);
      p.meowBubbleAlpha = clamp(Math.sin(clamp((t - 0.04) / 0.86) * Math.PI) * 1.45);
      break;
    }

    case 'roll': {
      p.ballTuck = 1;
      p.bodyPitch = -t * Math.PI * 2;
      p.pelvis = v3(-0.14, 0.48, 0);
      p.midSpine = v3(0, 0.52, 0);
      p.chest = v3(0.14, 0.48, 0);
      p.neck = v3(0.16, 0.56, 0);
      p.head = v3(0.06, 0.56, 0);
      p.browMid = v3(0.18, 0.68, 0);
      p.earLBase = v3(0.02, 0.80, -0.20);
      p.earLTip = v3(-0.04, 1.12, -0.25);
      p.earRBase = v3(0.02, 0.80, 0.20);
      p.earRTip = v3(-0.04, 1.12, 0.25);
      p.flShoulder = v3(0.12, 0.44, -0.16); p.flElbow = v3(0.14, 0.34, -0.16); p.flPaw = v3(0.12, 0.28, -0.16);
      p.frShoulder = v3(0.12, 0.44, 0.16); p.frElbow = v3(0.14, 0.34, 0.16); p.frPaw = v3(0.12, 0.28, 0.16);
      p.blHip = v3(-0.14, 0.44, -0.16); p.blKnee = v3(-0.14, 0.34, -0.16); p.blHock = v3(-0.14, 0.30, -0.16); p.blPaw = v3(-0.12, 0.28, -0.16);
      p.brHip = v3(-0.14, 0.44, 0.16); p.brKnee = v3(-0.14, 0.34, 0.16); p.brHock = v3(-0.14, 0.30, 0.16); p.brPaw = v3(-0.12, 0.28, 0.16);
      p.tail = [
        v3(-0.24, 0.48, 0),
        v3(-0.34, 0.56, 0),
        v3(-0.30, 0.72, 0),
        v3(-0.16, 0.82, 0),
        v3(0.02, 0.82, 0),
        v3(0.16, 0.74, 0),
        v3(0.24, 0.62, 0),
      ];
      p.eyeMode = 'open';
      break;
    }

    case 'yarnPounce': {
      if (t < 0.34) {
        const k = smoothstep(t / 0.20);
        const wig = Math.sin((t / 0.34) * Math.PI * 5) * 0.09;
        p.pelvis.y -= 0.12 * k; p.pelvis.z += wig;
        p.midSpine.y -= 0.16 * k; p.midSpine.z += wig * 0.5;
        p.chest.y -= 0.22 * k;
        p.neck.y -= 0.22 * k;
        shiftHead(p, 0.08 * k, -0.22 * k, 0);
        p.tail[1].z += wig; p.tail[3].z -= wig; p.tail[6].z += wig * 1.4;
        p.eyeMode = 'open';
      } else if (t < 0.68) {
        const ph = (t - 0.34) / 0.34;
        const hop = Math.sin(ph * Math.PI);
        p.pelvis.y += hop * 0.36; p.midSpine.y += hop * 0.44;
        p.chest.y += hop * 0.52; p.neck.y += hop * 0.54;
        shiftHead(p, 0.18 * hop, hop * 0.54, 0);
        p.flPaw = v3(0.68 + 0.16 * hop, 0.26 + 0.40 * hop, -0.26);
        p.frPaw = v3(0.68 + 0.16 * hop, 0.26 + 0.40 * hop, 0.26);
        p.flElbow = v3(0.50, 0.42 + 0.30 * hop, -0.24);
        p.frElbow = v3(0.50, 0.42 + 0.30 * hop, 0.24);
        p.strikeSide = 3;
        p.strikePawScale = 1.35;
        p.swipeHint = 'both';
        p.eyeMode = 'happy';
      } else {
        const k = smoothstep((t - 0.68) / 0.32);
        p = lerpPose(makeStretchPose(0.5), makeBasePose(), k);
        p.eyeMode = 'happy';
      }
      break;
    }

    case 'yarnBat': {
      const cyc = (t * 4) % 2;
      const hitLeft = cyc < 1;
      const localT = cyc % 1;
      const swat = Math.sin(localT * Math.PI);
      p.chest.y += 0.10;
      p.neck.y += 0.10;
      shiftHead(p, 0.04, 0.10, 0);
      p.headPitch = -0.10;
      p.headRoll = (hitLeft ? -1 : 1) * 0.08 * swat;
      p.eyeMode = 'happy';
      if (hitLeft) {
        p.flPaw = v3(0.46 + 0.42 * swat, 0.16 + 0.38 * swat, -0.22 - 0.14 * swat);
        p.flElbow = v3(0.38 + 0.18 * swat, 0.38 + 0.18 * swat, -0.22);
        p.strikeSide = 1;
        p.swipeHint = swat > 0.3 ? 'left' : 'none';
      } else {
        p.frPaw = v3(0.46 + 0.42 * swat, 0.16 + 0.38 * swat, 0.22 + 0.14 * swat);
        p.frElbow = v3(0.38 + 0.18 * swat, 0.38 + 0.18 * swat, 0.22);
        p.strikeSide = 2;
        p.swipeHint = swat > 0.3 ? 'right' : 'none';
      }
      p.strikePawScale = 1 + 0.36 * swat;
      p.tail.forEach((pt, idx) => {
        pt.z += Math.sin(t * Math.PI * 8 + idx * 0.4) * 0.10 * (idx / 6);
      });
      break;
    }

    case 'bunnyKick': {
      const bellyUp = makeBasePose();
      bellyUp.pelvis = v3(-0.30, 0.25, 0);
      bellyUp.midSpine = v3(0, 0.24, 0);
      bellyUp.chest = v3(0.26, 0.28, 0);
      bellyUp.neck = v3(0.38, 0.34, 0);
      bellyUp.head = v3(0.48, 0.44, 0);
      bellyUp.browMid = v3(0.64, 0.34, 0);
      bellyUp.earLBase = v3(0.54, 0.36, -0.20);
      bellyUp.earLTip = v3(0.76, 0.22, -0.26);
      bellyUp.earRBase = v3(0.54, 0.36, 0.20);
      bellyUp.earRTip = v3(0.76, 0.22, 0.26);
      bellyUp.flShoulder = v3(0.26, 0.38, -0.17); bellyUp.flElbow = v3(0.34, 0.56, -0.16); bellyUp.flPaw = v3(0.48, 0.72, -0.12);
      bellyUp.frShoulder = v3(0.26, 0.38, 0.17); bellyUp.frElbow = v3(0.34, 0.56, 0.16); bellyUp.frPaw = v3(0.48, 0.72, 0.12);
      bellyUp.blHip = v3(-0.30, 0.36, -0.18); bellyUp.blKnee = v3(-0.18, 0.56, -0.19); bellyUp.blHock = v3(-0.08, 0.68, -0.18); bellyUp.blPaw = v3(0.06, 0.78, -0.16);
      bellyUp.brHip = v3(-0.30, 0.36, 0.18); bellyUp.brKnee = v3(-0.18, 0.56, 0.19); bellyUp.brHock = v3(-0.08, 0.68, 0.18); bellyUp.brPaw = v3(0.06, 0.78, 0.16);
      bellyUp.tail = [
        v3(-0.52, 0.22, 0), v3(-0.72, 0.20, 0.08), v3(-0.90, 0.22, 0.14),
        v3(-1.06, 0.26, 0.10), v3(-1.20, 0.30, 0.02), v3(-1.30, 0.34, -0.06), v3(-1.38, 0.36, -0.12),
      ];
      bellyUp.eyeMode = 'happy';

      const blend = t < 0.16 ? smoothstep(t / 0.16) : (t > 0.84 ? smoothstep((1 - t) / 0.16) : 1);
      p = lerpPose(makeBasePose(), bellyUp, blend);
      const kickCycle = Math.sin(t * Math.PI * 10);
      const kickCycle2 = Math.cos(t * Math.PI * 10);
      p.blPaw.x += kickCycle * 0.20 * blend; p.blPaw.y += kickCycle2 * 0.12 * blend;
      p.brPaw.x -= kickCycle * 0.20 * blend; p.brPaw.y -= kickCycle2 * 0.12 * blend;
      p.blHock.x += kickCycle * 0.10 * blend; p.brHock.x -= kickCycle * 0.10 * blend;
      p.bodyRoll = Math.sin(t * Math.PI * 6) * 0.14 * blend;
      p.purrProgress = t;
      p.eyeMode = 'happy';
      break;
    }

    case 'zoomies': {
      const ph = t * Math.PI * 4;
      p.yawOffset = t * Math.PI * 4;
      const hop = Math.abs(Math.sin(ph)) * 0.26;
      p.pelvis.y += hop; p.midSpine.y += hop + 0.04; p.chest.y += hop; p.neck.y += hop;
      shiftHead(p, 0.10, hop + 0.04, 0);
      p.headRoll = Math.sin(ph) * 0.12;
      const str = Math.sin(ph * 1.5) * 0.38;
      p.flPaw = v3(0.42 + str, 0.18 + hop * 1.2, -0.22);
      p.frPaw = v3(0.42 - str, 0.18 + hop * 1.2, 0.22);
      p.blPaw = v3(-0.34 - str, 0.16 + hop * 1.1, -0.22);
      p.brPaw = v3(-0.34 + str, 0.16 + hop * 1.1, 0.22);
      p.tail.forEach((pt, idx) => {
        pt.y += hop + 0.10 * (idx / 6);
        pt.z += Math.cos(ph + idx * 0.5) * 0.18 * (idx / 6);
      });
      p.eyeMode = 'happy';
      p.swipeHint = (t % 0.25) < 0.12 ? 'both' : 'none';
      break;
    }

    case 'biscuitKnead': {
      p = makeSitPose(t, 'happy');
      const cyc = Math.sin(t * Math.PI * 6);
      const pushL = Math.max(0, cyc);
      const pushR = Math.max(0, -cyc);
      p.flElbow = v3(0.24 + pushL * 0.08, 0.40 + pushL * 0.06, -0.15);
      p.flPaw = v3(0.32 + pushL * 0.12, 0.14 + (1 - pushL) * 0.14, -0.14);
      p.frElbow = v3(0.24 + pushR * 0.08, 0.40 + pushR * 0.06, 0.15);
      p.frPaw = v3(0.32 + pushR * 0.12, 0.14 + (1 - pushR) * 0.14, 0.14);
      p.headRoll = cyc * 0.07;
      p.headPitch = -0.06;
      p.purrProgress = t;
      break;
    }

    case 'earTwitch': {
      const twitch = Math.sin(t * Math.PI * 5);
      p.headRoll = Math.sin(t * Math.PI * 2) * 0.16;
      p.headPitch = Math.sin(t * Math.PI) * 0.08;
      p.headYaw = Math.sin(t * Math.PI * 2) * 0.12;
      p.earLTip.y -= Math.max(0, twitch) * 0.16;
      p.earLTip.z -= Math.max(0, twitch) * 0.08;
      p.earRTip.y -= Math.max(0, -twitch) * 0.16;
      p.earRTip.z += Math.max(0, -twitch) * 0.08;
      p.tail.forEach((pt, idx) => { pt.z += Math.sin(t * Math.PI * 3 + idx * 0.4) * 0.09 * (idx / 6); });
      break;
    }

    case 'featherLeap': {
      const arc = Math.sin(clamp(t) * Math.PI);
      const lift = arc * 0.46;
      const bat = Math.sin(t * Math.PI * 6);
      p.bodyPitch = 0.62 * arc;
      p.pelvis.y += lift * 0.72; p.midSpine.y += lift * 0.85; p.chest.y += lift; p.neck.y += lift;
      p.head.y += lift; p.browMid.y += lift;
      p.earLBase.y += lift; p.earLTip.y += lift; p.earRBase.y += lift; p.earRTip.y += lift;
      p.flShoulder.y += lift;
      p.flElbow = v3(0.46, 0.86 + lift + bat * 0.14, -0.22);
      p.flPaw = v3(0.58, 1.18 + lift + bat * 0.20, -0.18);
      p.frShoulder.y += lift;
      p.frElbow = v3(0.46, 0.86 + lift - bat * 0.14, 0.22);
      p.frPaw = v3(0.58, 1.18 + lift - bat * 0.20, 0.18);
      p.blHip.y += lift * 0.72; p.blKnee.y += lift * 0.52; p.blHock.y += lift * 0.42; p.blPaw.y += lift * 0.36;
      p.brHip.y += lift * 0.72; p.brKnee.y += lift * 0.52; p.brHock.y += lift * 0.42; p.brPaw.y += lift * 0.36;
      for (let i = 0; i < 7; i++) p.tail[i].y += lift * 0.7;
      p.eyeMode = 'happy';
      p.swipeHint = 'both';
      p.strikePawScale = 1.32;
      break;
    }

    case 'treatNibble': {
      const nom = Math.abs(Math.sin(t * Math.PI * 5));
      p.pelvis.y -= 0.08; p.midSpine.y -= 0.10; p.chest.y -= 0.16; p.neck.y -= 0.22;
      p.head = v3(0.52, 0.68 - nom * 0.10, Math.sin(t * Math.PI * 4) * 0.04);
      p.browMid = v3(0.66, 0.85 - nom * 0.10, p.head.z);
      p.earLBase = v3(0.45, 0.90 - nom * 0.10, -0.22);
      p.earLTip = v3(0.40, 1.36 - nom * 0.10, -0.28);
      p.earRBase = v3(0.45, 0.90 - nom * 0.10, 0.22);
      p.earRTip = v3(0.40, 1.36 - nom * 0.10, 0.28);
      p.headPitch = -0.34 - nom * 0.12;
      p.mouthOpen = nom * 0.75;
      p.eyeMode = 'happy';
      p.purrProgress = t;
      p.tail.forEach((pt, idx) => { pt.z += Math.sin(t * Math.PI * 4 + idx * 0.5) * 0.11 * (idx / 6); });
      break;
    }

    case 'boxPeek': {
      p = makeSitPose(t, 'open');
      const pop = 0.5 + 0.5 * Math.sin(t * Math.PI * 2);
      const liftY = (pop - 0.5) * 0.18;
      p.neck.y += liftY * 0.5;
      p.head.y += liftY; p.browMid.y += liftY;
      p.earLBase.y += liftY; p.earLTip.y += liftY;
      p.earRBase.y += liftY; p.earRTip.y += liftY;
      p.headYaw = Math.sin(t * Math.PI * 2) * 0.24;
      p.flElbow = v3(0.32, 0.54 + liftY * 0.4, -0.17);
      p.flPaw = v3(0.48, 0.56 + liftY * 0.5, -0.16);
      p.frElbow = v3(0.32, 0.54 + liftY * 0.4, 0.17);
      p.frPaw = v3(0.48, 0.56 + liftY * 0.5, 0.16);
      break;
    }

    case 'scratchPost': {
      p = makeSitPose(t, 'happy');
      const rake = Math.sin(t * Math.PI * 4);
      const liftL = 0.5 + 0.5 * rake;
      const liftR = 0.5 - 0.5 * rake;
      p.pelvis = v3(-0.22, 0.36, 0);
      p.midSpine = v3(-0.02, 0.64, 0);
      p.chest = v3(0.18, 0.90, 0);
      p.neck = v3(0.24, 1.12, 0);
      p.head = v3(0.28, 1.36, 0);
      p.browMid = v3(0.44, 1.54, 0);
      p.earLBase = v3(0.22, 1.62, -0.22); p.earLTip = v3(0.18, 2.10, -0.28);
      p.earRBase = v3(0.22, 1.62, 0.22); p.earRTip = v3(0.18, 2.10, 0.28);
      p.flShoulder = v3(0.20, 0.86, -0.17);
      p.flElbow = v3(0.42, 0.98 + liftL * 0.16, -0.17);
      p.flPaw = v3(0.62, 1.02 + liftL * 0.26, -0.14);
      p.frShoulder = v3(0.20, 0.86, 0.17);
      p.frElbow = v3(0.42, 0.98 + liftR * 0.16, 0.17);
      p.frPaw = v3(0.62, 1.02 + liftR * 0.26, 0.14);
      p.headPitch = 0.16;
      p.purrProgress = t;
      break;
    }

    case 'breakWave': {
      p = makeSitPose(t, 'happy');
      const wave = Math.sin(t * Math.PI * 6);
      const raise = Math.sin(clamp(t / 0.92) * Math.PI);
      p.flElbow = v3(0.30, 0.88 + raise * 0.24, -0.24);
      p.flPaw = v3(0.36, 1.24 + raise * 0.36, -0.26 + wave * 0.16);
      p.headRoll = wave * 0.09;
      p.meowBubbleAlpha = clamp(Math.sin(clamp(t / 0.92) * Math.PI) * 1.45);
      p.purrProgress = t;
      break;
    }

    case 'drag': {
      const ph = t * Math.PI * 2;
      const pushBlend = 0.5 - 0.5 * Math.cos(ph);
      const heave = smoothstep(pushBlend);
      p.pelvis = v3(-0.36 + heave * 0.06, 0.48 + heave * 0.05, 0);
      p.midSpine = v3(0.0 + heave * 0.05, 0.46 + heave * 0.03, 0);
      p.chest = v3(0.34 + heave * 0.04, 0.43 + heave * 0.02, 0);
      p.neck = v3(0.45 + heave * 0.03, 0.62, 0);
      p.head = v3(0.51 + heave * 0.03, 0.82, 0);
      p.browMid = v3(0.69 + heave * 0.03, 1.01, 0);
      p.earLBase = v3(0.45 + heave * 0.03, 1.07, -0.22);
      p.earLTip = v3(0.42 + heave * 0.03, 1.51, -0.28);
      p.earRBase = v3(0.45 + heave * 0.03, 1.07, 0.22);
      p.earRTip = v3(0.42 + heave * 0.03, 1.51, 0.28);

      p.flShoulder = v3(0.34 + heave * 0.04, 0.38, -0.17);
      p.flElbow = v3(0.54 + heave * 0.03, 0.24, -0.17);
      p.flPaw = v3(0.84 + heave * 0.03, 0.15 + heave * 0.02, -0.14);
      p.frShoulder = v3(0.34 + heave * 0.04, 0.38, 0.17);
      p.frElbow = v3(0.54 + heave * 0.03, 0.24, 0.17);
      p.frPaw = v3(0.84 + heave * 0.03, 0.15 + heave * 0.02, 0.14);

      for (let side = 0; side < 2; side++) {
        const a = ph + (side === 0 ? 0 : 0.42);
        const sz = side === 0 ? -0.20 : 0.20;
        const kick = -Math.cos(a);
        const gatherLift = Math.max(0, -Math.sin(a)) * 0.14;
        const pushFlick = Math.max(0, kick - 0.15) * 0.24;

        const hip = v3(-0.36 + heave * 0.06, 0.46 + heave * 0.04, sz);
        const knee = v3(-0.34 - kick * 0.24, 0.39 + gatherLift * 0.4 - Math.max(0, kick) * 0.05, sz * 1.04);
        const hock = v3(-0.46 - kick * 0.38, 0.28 + gatherLift * 0.7 + pushFlick * 0.55, sz);
        const paw = v3(-0.48 - kick * 0.50, 0.13 + gatherLift + pushFlick, sz * 0.95);

        if (side === 0) {
          p.blHip = hip; p.blKnee = knee; p.blHock = hock; p.blPaw = paw;
        } else {
          p.brHip = hip; p.brKnee = knee; p.brHock = hock; p.brPaw = paw;
        }
      }

      const wag = Math.sin(ph) * 0.07;
      p.tail[0] = v3(-0.54 + heave * 0.04, 0.58 + heave * 0.04, 0);
      p.tail[1] = v3(-0.70 + heave * 0.03, 0.70 + heave * 0.05, wag * 0.3);
      p.tail[2] = v3(-0.82 + heave * 0.02, 0.86 + heave * 0.05, wag * 0.6);
      p.tail[3] = v3(-0.88, 1.04 + heave * 0.04, wag * 0.8);
      p.tail[4] = v3(-0.88, 1.22 + heave * 0.03, wag * 0.9);
      p.tail[5] = v3(-0.82, 1.36 + heave * 0.02, wag * 0.8);
      p.tail[6] = v3(-0.72, 1.44 + heave * 0.02, wag * 0.6);

      p.headPitch = -0.06;
      p.bodyPitch = heave * 0.08;
      p.eyeMode = 'open';
      break;
    }
  }

  return applyBodyTransform(p, v3(0, 0.52, 0));
}
