import { CatAppearance, CatPose, CatSkin, ToyType, TrailStyle, Vec3, createBreedAppearance } from './types';
import { add3, clamp, lerp, lerp3, rotateY, v3 } from './rig';

export interface TrailParticle {
  x: number;
  y: number;
  age: number;
  life: number;
  scale: number;
  angle: number;
  seed: number;
}

function sub3(a: Vec3, b: Vec3): Vec3 {
  return { x: a.x - b.x, y: a.y - b.y, z: a.z - b.z };
}

function cross3(a: Vec3, b: Vec3): Vec3 {
  return {
    x: a.y * b.z - a.z * b.y,
    y: a.z * b.x - a.x * b.z,
    z: a.x * b.y - a.y * b.x,
  };
}

function norm3(v: Vec3, fallback: Vec3): Vec3 {
  const len = Math.hypot(v.x, v.y, v.z);
  if (len < 1e-4) return fallback;
  return { x: v.x / len, y: v.y / len, z: v.z / len };
}

function drawSkirt(
  c: CanvasRenderingContext2D,
  top: Projected,
  hem: Projected,
  topR: number,
  hemR: number,
  fillCol: string,
  trimCol: string,
  scale: number,
  pad: number,
  drawTrim: boolean,
) {
  const dx = hem.sx - top.sx;
  const dy = hem.sy - top.sy;
  const len = Math.hypot(dx, dy);
  const ax = len < 1.0 ? 0 : dx / len;
  const ay = len < 1.0 ? 1 : dy / len;
  const px = -ay;
  const py = ax;

  const tR = topR + pad;
  const hR = hemR + pad;
  const tlx = top.sx - px * tR;
  const tly = top.sy - py * tR;
  const trx = top.sx + px * tR;
  const try_ = top.sy + py * tR;
  const blx = hem.sx - px * hR;
  const bly = hem.sy - py * hR;
  const brx = hem.sx + px * hR;
  const bry = hem.sy + py * hR;
  const archTop = Math.max(2, tR * 0.24);
  const archHem = Math.max(3, hR * 0.26) + (drawTrim ? 0 : pad * 0.25);

  const traceHemScallops = () => {
    const scallops = 4;
    for (let i = scallops - 1; i >= 0; i--) {
      const f1 = (i + 1) / scallops;
      const f0 = i / scallops;
      const fm = (f0 + f1) * 0.5;
      const ex = lerp(blx, brx, f0);
      const ey = lerp(bly, bry, f0);
      const bow = archHem + (i % 2 === 0 ? 0.14 : 0.06) * hR;
      const cx = lerp(blx, brx, fm) + ax * bow;
      const cy = lerp(bly, bry, fm) + ay * bow;
      c.quadraticCurveTo(cx, cy, ex, ey);
    }
  };

  c.beginPath();
  c.moveTo(tlx, tly);
  c.quadraticCurveTo(top.sx - ax * archTop, top.sy - ay * archTop, trx, try_);
  c.quadraticCurveTo(lerp(trx, brx, 0.55) + px * hR * 0.08, lerp(try_, bry, 0.55), brx, bry);
  traceHemScallops();
  c.quadraticCurveTo(lerp(blx, tlx, 0.45) - px * hR * 0.08, lerp(bly, tly, 0.45), tlx, tly);
  c.closePath();
  c.fillStyle = fillCol;
  c.fill();

  if (drawTrim) {
    c.save();
    if (len >= scale * 0.16) {
      c.strokeStyle = adjustHexBrightness(fillCol, 0.86);
      c.lineCap = 'round';
      c.lineWidth = Math.max(1.0, scale * 0.024);
      for (const f of [0.28, 0.50, 0.72]) {
        const sx = lerp(tlx, trx, f);
        const sy = lerp(tly, try_, f);
        const ex = lerp(blx, brx, f) + ax * archHem * 0.20;
        const ey = lerp(bly, bry, f) + ay * archHem * 0.20;
        c.beginPath();
        c.moveTo(lerp(sx, ex, 0.26), lerp(sy, ey, 0.26));
        c.lineTo(lerp(sx, ex, 0.78), lerp(sy, ey, 0.78));
        c.stroke();
      }
    }
    c.strokeStyle = trimCol;
    c.lineWidth = Math.max(1.6, scale * 0.044);
    c.lineJoin = 'round';
    c.beginPath();
    c.moveTo(brx, bry);
    traceHemScallops();
    c.stroke();
    c.restore();
  }
}

function drawWing(
  c: CanvasRenderingContext2D,
  wBase: Projected,
  wTip: Projected,
  fillCol: string,
  trimCol: string,
  scale: number,
  pad: number,
  drawTrim: boolean,
) {
  const dx = wTip.sx - wBase.sx;
  const dy = wTip.sy - wBase.sy;
  const len = Math.hypot(dx, dy);
  const rMin = scale * 0.14 + pad;
  if (len < 3) {
    c.fillStyle = fillCol;
    c.beginPath();
    c.arc(wBase.sx, wBase.sy, rMin, 0, Math.PI * 2);
    c.fill();
    return;
  }
  const ux = dx / len;
  const uy = dy / len;
  const nx = -uy;
  const ny = ux;
  const w = scale * 0.24 + pad;
  const midOutX = lerp(wBase.sx, wTip.sx, 0.45) + nx * w;
  const midOutY = lerp(wBase.sy, wTip.sy, 0.45) + ny * w;
  const tipX = wTip.sx + ux * pad * 0.7;
  const tipY = wTip.sy + uy * pad * 0.7;
  const midInX = lerp(wBase.sx, wTip.sx, 0.58) - nx * w * 0.55;
  const midInY = lerp(wBase.sy, wTip.sy, 0.58) - ny * w * 0.55;
  const baseX = wBase.sx - ux * pad * 0.4;
  const baseY = wBase.sy - uy * pad * 0.4;

  c.fillStyle = fillCol;
  c.beginPath();
  c.moveTo(baseX, baseY);
  c.quadraticCurveTo(midOutX, midOutY, tipX, tipY);
  c.quadraticCurveTo(midInX, midInY, baseX, baseY);
  c.closePath();
  c.fill();

  if (drawTrim) {
    c.save();
    c.strokeStyle = trimCol;
    c.lineCap = 'round';
    c.lineWidth = Math.max(1.2, scale * 0.032);
    for (let k = 1; k <= 3; k++) {
      const f = k * 0.24;
      const fx = lerp(wBase.sx, wTip.sx, f);
      const fy = lerp(wBase.sy, wTip.sy, f);
      c.beginPath();
      c.moveTo(fx, fy);
      c.lineTo(fx + (ux * 0.4 - nx * 0.6) * scale * 0.14, fy + (uy * 0.4 - ny * 0.6) * scale * 0.14);
      c.stroke();
    }
    c.restore();
  }
}

export interface RenderCatOptions {
  skin?: CatSkin;
  appearance?: CatAppearance;
  pose: CatPose;
  angleRad: number;
  cx: number;
  cy: number;
  scale: number;
  showBones?: boolean;
  showShadow?: boolean;
  borderScale?: number;
}

function parseHexRgb(hex: string): { r: number; g: number; b: number } {
  const clean = hex.replace('#', '');
  if (clean.length < 6) return { r: 24, g: 24, b: 28 };
  return {
    r: parseInt(clean.slice(0, 2), 16) || 0,
    g: parseInt(clean.slice(2, 4), 16) || 0,
    b: parseInt(clean.slice(4, 6), 16) || 0,
  };
}

function rgbStr(r: number, g: number, b: number, a = 1): string {
  const cr = clamp(Math.round(r), 0, 255);
  const cg = clamp(Math.round(g), 0, 255);
  const cb = clamp(Math.round(b), 0, 255);
  return a >= 0.999 ? `rgb(${cr},${cg},${cb})` : `rgba(${cr},${cg},${cb},${a.toFixed(2)})`;
}

function blendHex(hexA: string, hexB: string, t: number): string {
  const a = parseHexRgb(hexA);
  const b = parseHexRgb(hexB);
  const s = clamp(t);
  return rgbStr(lerp(a.r, b.r, s), lerp(a.g, b.g, s), lerp(a.b, b.b, s));
}

function adjustHexBrightness(hex: string, factor: number): string {
  const c = parseHexRgb(hex);
  return rgbStr(c.r * factor, c.g * factor, c.b * factor);
}

function contrastStroke(hex: string): string {
  const c = parseHexRgb(hex);
  const lum = (c.r * 299 + c.g * 587 + c.b * 114) / 1000;
  return lum < 80 ? blendHex(hex, '#FFFFFF', 0.32) : adjustHexBrightness(hex, 0.62);
}

function isDarkHex(hex: string): boolean {
  const c = parseHexRgb(hex);
  return (c.r * 299 + c.g * 587 + c.b * 114) / 1000 < 75;
}

interface Projected {
  sx: number;
  sy: number;
  depth: number;
}

const CAM_PITCH = 0.44;
const COS_P = Math.cos(CAM_PITCH);
const SIN_P = Math.sin(CAM_PITCH);

function projectPoint(pt: Vec3, yaw: number, cx: number, cy: number, scale: number): Projected {
  const r = rotateY(pt, yaw);
  return {
    sx: cx + r.x * scale,
    sy: cy - r.y * COS_P * scale + r.z * SIN_P * scale,
    depth: r.z * COS_P + r.y * SIN_P,
  };
}

function projectShadow(pt: Vec3, yaw: number, cx: number, cy: number, scale: number): { sx: number; sy: number } {
  const r = rotateY(pt, yaw);
  return {
    sx: cx + r.x * scale,
    sy: cy + r.z * SIN_P * scale,
  };
}

interface DrawPrimitive {
  depth: number;
  drawBorder: (ctx: CanvasRenderingContext2D, borderPx: number) => void;
  drawFill: (ctx: CanvasRenderingContext2D) => void;
}

function drawCapsule(
  ctx: CanvasRenderingContext2D,
  a: Projected,
  b: Projected,
  rA: number,
  rB: number,
  fillStyle: string | CanvasGradient
) {
  const dx = b.sx - a.sx;
  const dy = b.sy - a.sy;
  const len = Math.hypot(dx, dy);
  ctx.fillStyle = fillStyle;
  if (len < 0.2) {
    ctx.beginPath();
    ctx.arc(a.sx, a.sy, Math.max(rA, rB), 0, Math.PI * 2);
    ctx.fill();
    return;
  }
  const nx = -dy / len;
  const ny = dx / len;
  ctx.beginPath();
  ctx.moveTo(a.sx + nx * rA, a.sy + ny * rA);
  ctx.lineTo(b.sx + nx * rB, b.sy + ny * rB);
  const baseAng = Math.atan2(ny, nx);
  ctx.arc(b.sx, b.sy, rB, baseAng, baseAng + Math.PI, true);
  ctx.lineTo(a.sx - nx * rA, a.sy - ny * rA);
  ctx.arc(a.sx, a.sy, rA, baseAng + Math.PI, baseAng, true);
  ctx.closePath();
  ctx.fill();
}

function drawRoundedEar(
  ctx: CanvasRenderingContext2D,
  headCenter: Projected,
  earBase: Projected,
  earTip: Projected,
  baseWidth: number,
  pad: number,
  fillStyle: string
) {
  const bx = lerp(headCenter.sx, earBase.sx, 0.72);
  const by = lerp(headCenter.sy, earBase.sy, 0.72);
  const dx = earTip.sx - bx;
  const dy = earTip.sy - by;
  const len = Math.hypot(dx, dy);
  ctx.fillStyle = fillStyle;
  if (len < 1) {
    ctx.beginPath();
    ctx.arc(bx, by, baseWidth + pad, 0, Math.PI * 2);
    ctx.fill();
    return;
  }
  const ux = dx / len;
  const uy = dy / len;
  const nx = -uy;
  const ny = ux;
  const w = baseWidth + pad;
  const tipX = earTip.sx + ux * pad * 0.9;
  const tipY = earTip.sy + uy * pad * 0.9;

  const pL = { x: bx + nx * w - ux * pad * 0.35, y: by + ny * w - uy * pad * 0.35 };
  const pR = { x: bx - nx * w - ux * pad * 0.35, y: by - ny * w - uy * pad * 0.35 };
  const cL1 = { x: bx + nx * w * 0.85 + ux * len * 0.35, y: by + ny * w * 0.85 + uy * len * 0.35 };
  const cL2 = { x: tipX + nx * (w * 0.24 + pad * 0.3) - ux * len * 0.14, y: tipY + ny * (w * 0.24 + pad * 0.3) - uy * len * 0.14 };
  const cR1 = { x: tipX - nx * (w * 0.24 + pad * 0.3) - ux * len * 0.14, y: tipY - ny * (w * 0.24 + pad * 0.3) - uy * len * 0.14 };
  const cR2 = { x: bx - nx * w * 0.85 + ux * len * 0.35, y: by - ny * w * 0.85 + uy * len * 0.35 };

  ctx.beginPath();
  ctx.moveTo(pL.x, pL.y);
  ctx.bezierCurveTo(cL1.x, cL1.y, cL2.x, cL2.y, tipX, tipY);
  ctx.bezierCurveTo(cR1.x, cR1.y, cR2.x, cR2.y, pR.x, pR.y);
  ctx.closePath();
  ctx.fill();
}

export function renderCat(ctx: CanvasRenderingContext2D, opts: RenderCatOptions): void {
  const { skin = 'black', appearance, pose, angleRad, cx, cy, scale, showBones = false, showShadow = true, borderScale = 1 } = opts;
  const app: CatAppearance = appearance ?? createBreedAppearance(skin === 'orange' ? 'orangeTabby' : 'bombayBlack');
  const yaw = angleRad + pose.yawOffset;

  const furMain = app.primaryColor;
  const furSec = app.secondaryColor;
  const furPatch = app.patchColor;
  const furRim = contrastStroke(furMain);
  const isDarkCoat = isDarkHex(furMain);
  const borderPx = Math.max(2.2, scale * 0.112 * borderScale);

  const P = (pt: Vec3) => projectPoint(pt, yaw, cx, cy, scale);
  const torsoFwd = norm3(sub3(pose.chest, pose.pelvis), v3(1, 0, 0));
  const torsoLRRaw = norm3(sub3(pose.frShoulder, pose.flShoulder), v3(0, 0, 1));
  const torsoUp = norm3(cross3(torsoLRRaw, torsoFwd), v3(0, 1, 0));
  const torsoRight = norm3(cross3(torsoFwd, torsoUp), v3(0, 0, 1));
  const neckAxis = norm3(sub3(pose.neck, pose.chest), torsoUp);
  const neckFront = norm3(cross3(neckAxis, torsoRight), torsoFwd);
  const neckRight = norm3(cross3(neckFront, neckAxis), torsoRight);

  const headRightRaw = norm3(sub3(pose.earRBase, pose.earLBase), torsoRight);
  const earMid = lerp3(pose.earLBase, pose.earRBase, 0.5);
  const headTopRough = norm3(sub3(earMid, pose.head), torsoUp);
  const headFwd = norm3(cross3(headTopRough, headRightRaw), torsoFwd);
  const headUp = norm3(cross3(headRightRaw, headFwd), torsoUp);
  const headRight = norm3(cross3(headFwd, headUp), headRightRaw);

  const PH = (localPt: Vec3) =>
    P({
      x: pose.head.x + headFwd.x * localPt.x + headUp.x * localPt.y + headRight.x * localPt.z,
      y: pose.head.y + headFwd.y * localPt.x + headUp.y * localPt.y + headRight.y * localPt.z,
      z: pose.head.z + headFwd.z * localPt.x + headUp.z * localPt.y + headRight.z * localPt.z,
    });

  if (showShadow) {
    const pelS = projectShadow(pose.pelvis, yaw, cx, cy, scale);
    const chS = projectShadow(pose.chest, yaw, cx, cy, scale);
    const avgHeight = Math.max(0, (pose.pelvis.y + pose.chest.y) * 0.5 - 0.5);
    const heightScale = Math.max(0.55, 1 - avgHeight * 0.32);
    const alphaBase = Math.max(0.035, 0.095 - avgHeight * 0.03);

    ctx.save();
    const midX = (pelS.sx + chS.sx) * 0.5;
    const midY = (pelS.sy + chS.sy) * 0.5 + scale * 0.05;
    const dist = Math.hypot(chS.sx - pelS.sx, chS.sy - pelS.sy);
    const rx = Math.max(scale * 0.34, dist * 0.70 + scale * 0.34) * heightScale;
    const ry = Math.max(scale * 0.30, scale * 0.26) * heightScale;
    const rot = Math.atan2(chS.sy - pelS.sy, chS.sx - pelS.sx);

    ctx.fillStyle = `rgba(0, 0, 0, ${(alphaBase * 0.55).toFixed(3)})`;
    ctx.beginPath();
    ctx.ellipse(midX, midY, rx * 1.24, ry * 1.24, rot, 0, Math.PI * 2);
    ctx.fill();

    ctx.fillStyle = `rgba(0, 0, 0, ${alphaBase.toFixed(3)})`;
    ctx.beginPath();
    ctx.ellipse(midX, midY, rx * 0.88, ry * 0.88, rot, 0, Math.PI * 2);
    ctx.fill();
    ctx.restore();
  }

  let eLTWorld = pose.earLTip;
  let eRTWorld = pose.earRTip;
  if (app.earStyle === 'folded' && pose.ballTuck < 0.5) {
    eLTWorld = add3(lerp3(pose.earLBase, pose.head, 0.15), v3(0.08, 0.06, -0.26));
    eRTWorld = add3(lerp3(pose.earRBase, pose.head, 0.15), v3(0.08, 0.06, 0.26));
  } else if (app.earStyle === 'largeFlared' && pose.ballTuck < 0.5) {
    eLTWorld = add3(pose.earLTip, v3(-0.02, 0.10, -0.15));
    eRTWorld = add3(pose.earRTip, v3(-0.02, 0.10, 0.15));
  } else if (app.earStyle === 'tufted' && pose.ballTuck < 0.5) {
    eLTWorld = add3(pose.earLTip, v3(0, 0.06, -0.03));
    eRTWorld = add3(pose.earRTip, v3(0, 0.06, 0.03));
  }

  const pel = P(pose.pelvis);
  const mid = P(pose.midSpine);
  const ch = P(pose.chest);
  const nk = P(pose.neck);
  const hd = P(pose.head);
  const eLB = P(pose.earLBase); const eLT = P(eLTWorld);
  const eRB = P(pose.earRBase); const eRT = P(eRTWorld);
  const flS = P(pose.flShoulder); const flE = P(pose.flElbow); const flP = P(pose.flPaw);
  const frS = P(pose.frShoulder); const frE = P(pose.frElbow); const frP = P(pose.frPaw);
  const blH = P(pose.blHip); const blK = P(pose.blKnee); const blHk = P(pose.blHock); const blP = P(pose.blPaw);
  const brH = P(pose.brHip); const brK = P(pose.brKnee); const brHk = P(pose.brHock); const brP = P(pose.brPaw);
  const tailP = pose.tail.map(P);

  const primitives: DrawPrimitive[] = [];

  if (pose.ballTuck < 0.5) {
    const tBase = app.pattern === 'sphynxSkin' ? 0.082 : (app.earStyle === 'tufted' ? 0.145 : 0.115);
    const tTip = app.pattern === 'sphynxSkin' ? 0.042 : (app.earStyle === 'tufted' ? 0.105 : 0.078);
    for (let i = 0; i < tailP.length - 1; i++) {
      const t0 = tailP[i];
      const t1 = tailP[i + 1];
      const r0 = scale * lerp(tBase, tTip, i / 6);
      const r1 = scale * lerp(tBase, tTip, (i + 1) / 6);
      let segColor = furMain;
      if (app.pattern === 'tabby' && i % 2 === 1) segColor = furSec;
      else if (app.pattern === 'siamesePoint' && i >= 2) segColor = furSec;
      else if (app.pattern === 'calico') segColor = (i === 2 || i === 3) ? furSec : (i >= 4 ? furPatch : furMain);
      else if (app.pattern === 'bengalSpots' && i % 2 === 1) segColor = furSec;
      else if (app.pattern === 'rosettes' && i % 2 === 1) segColor = furSec;
      else if (app.pattern === 'tuxedo' && i === 5) segColor = furSec;
      else if (app.pattern === 'cowSpots' && (i === 2 || i === 4)) segColor = furSec;
      else if (app.pattern === 'tortoiseshell') segColor = (i % 3 === 1) ? furSec : (i % 3 === 2 ? furPatch : furMain);
      if (app.useTipColors && i === 5) segColor = app.tailTipColor;
      primitives.push({
        depth: (t0.depth + t1.depth) * 0.5 - 0.04,
        drawBorder: (c, b) => drawCapsule(c, t0, t1, r0 + b, r1 + b, '#FFFFFF'),
        drawFill: (c) => drawCapsule(c, t0, t1, r0, r1, segColor),
      });
    }
  }

  const sockFront = app.sockStyle === 'frontPaws' || app.sockStyle === 'allFour' || app.sockStyle === 'stripedKnee';
  const sockBack = app.sockStyle === 'backPaws' || app.sockStyle === 'allFour' || app.sockStyle === 'stripedKnee';
  const stripedSock = app.sockStyle === 'stripedKnee';

  const addFrontLeg = (s: Projected, e: Projected, p: Projected, upperR: number, lowerR: number, pawR: number) => {
    primitives.push({
      depth: (s.depth + e.depth) * 0.5,
      drawBorder: (c, b) => drawCapsule(c, s, e, upperR + b, lowerR + b, '#FFFFFF'),
      drawFill: (c) => drawCapsule(c, s, e, upperR, lowerR, furMain),
    });
    primitives.push({
      depth: (e.depth + p.depth) * 0.5 + 0.01,
      drawBorder: (c, b) => drawCapsule(c, e, p, lowerR + b, pawR + b, '#FFFFFF'),
      drawFill: (c) => {
        const lowerBase = app.pattern === 'siamesePoint' ? furSec : furMain;
        drawCapsule(c, e, p, lowerR, pawR, lowerBase);
        if (sockFront) {
          const sockMid = { sx: lerp(e.sx, p.sx, 0.52), sy: lerp(e.sy, p.sy, 0.52), depth: lerp(e.depth, p.depth, 0.52) };
          const smR = lerp(lowerR, pawR, 0.52);
          drawCapsule(c, sockMid, p, smR * 1.05, pawR * 1.02, app.sockColor);
          if (stripedSock) {
            c.strokeStyle = contrastStroke(app.sockColor);
            c.lineCap = 'round';
            c.lineWidth = Math.max(1.3, scale * 0.036);
            c.beginPath();
            c.moveTo(sockMid.sx - smR * 0.72, sockMid.sy);
            c.lineTo(sockMid.sx + smR * 0.72, sockMid.sy);
            c.stroke();
          }
        }
        if ((app.pattern === 'tabby' || app.pattern === 'bengalSpots') && !sockFront) {
          const mx = lerp(e.sx, p.sx, 0.45);
          const my = lerp(e.sy, p.sy, 0.45);
          c.strokeStyle = furSec;
          c.lineCap = 'round';
          c.lineWidth = Math.max(1.2, scale * 0.036);
          c.beginPath();
          c.moveTo(mx - lowerR * 0.55, my);
          c.lineTo(mx + lowerR * 0.55, my);
          c.stroke();
        }
      },
    });
  };

  const addBackLeg = (h: Projected, k: Projected, hk: Projected, p: Projected, upperR: number, kR: number, pawR: number) => {
    primitives.push({
      depth: (h.depth + k.depth) * 0.5,
      drawBorder: (c, b) => drawCapsule(c, h, k, upperR + b, kR + b, '#FFFFFF'),
      drawFill: (c) => drawCapsule(c, h, k, upperR, kR, furMain),
    });
    primitives.push({
      depth: (k.depth + hk.depth) * 0.5 + 0.005,
      drawBorder: (c, b) => drawCapsule(c, k, hk, kR + b, pawR + b, '#FFFFFF'),
      drawFill: (c) => drawCapsule(c, k, hk, kR, pawR, sockBack && stripedSock ? app.sockColor : furMain),
    });
    primitives.push({
      depth: (hk.depth + p.depth) * 0.5 + 0.01,
      drawBorder: (c, b) => drawCapsule(c, hk, p, pawR + b, pawR + b, '#FFFFFF'),
      drawFill: (c) => {
        const footCol = sockBack ? app.sockColor : (app.pattern === 'siamesePoint' ? furSec : furMain);
        drawCapsule(c, hk, p, pawR * (sockBack ? 1.05 : 1), pawR * (sockBack ? 1.05 : 1), footCol);
        if (sockBack && stripedSock) {
          c.strokeStyle = contrastStroke(app.sockColor);
          c.lineCap = 'round';
          c.lineWidth = Math.max(1.2, scale * 0.036);
          c.beginPath();
          c.moveTo(hk.sx - pawR * 0.65, hk.sy);
          c.lineTo(hk.sx + pawR * 0.65, hk.sy);
          c.stroke();
        }
      },
    });
  };

  if (pose.ballTuck < 0.5) {
    const legSlim = app.pattern === 'sphynxSkin' ? 0.86 : (app.earStyle === 'tufted' ? 1.08 : 1.0);
    const flScale = (pose.strikeSide === 1 || pose.strikeSide === 3) ? pose.strikePawScale : 1;
    const frScale = (pose.strikeSide === 2 || pose.strikeSide === 3) ? pose.strikePawScale : 1;
    addFrontLeg(flS, flE, flP, scale * 0.165 * legSlim, scale * 0.135 * legSlim * (1 + (flScale - 1) * 0.45), scale * 0.13 * flScale);
    addFrontLeg(frS, frE, frP, scale * 0.165 * legSlim, scale * 0.135 * legSlim * (1 + (frScale - 1) * 0.45), scale * 0.13 * frScale);
    addBackLeg(blH, blK, blHk, blP, scale * 0.21 * legSlim, scale * 0.16 * legSlim, scale * 0.135);
    addBackLeg(brH, brK, brHk, brP, scale * 0.21 * legSlim, scale * 0.16 * legSlim, scale * 0.135);
  }

  const bodyFluff = app.earStyle === 'tufted' ? 1.08 : (app.pattern === 'sphynxSkin' ? 0.92 : 1.0);
  const pelR = pose.ballTuck > 0.5 ? scale * 0.46 : scale * lerp(0.39, 0.43, pose.sitBlend) * bodyFluff;
  const midR = pose.ballTuck > 0.5 ? scale * 0.50 : scale * lerp(0.41, 0.37, pose.sitBlend) * bodyFluff;
  const chR = pose.ballTuck > 0.5 ? scale * 0.46 : scale * lerp(0.36, 0.30, pose.sitBlend) * bodyFluff;

  primitives.push({
    depth: (pel.depth + mid.depth) * 0.5,
    drawBorder: (c, b) => drawCapsule(c, pel, mid, pelR + b, midR + b, '#FFFFFF'),
    drawFill: (c) => {
      drawCapsule(c, pel, mid, pelR, midR, furMain);
      if (app.pattern === 'tabby') {
        const dx = mid.sx - pel.sx; const dy = mid.sy - pel.sy;
        const len = Math.hypot(dx, dy) + 0.001;
        const nx = -dy / len; const ny = dx / len;
        c.strokeStyle = furSec; c.lineCap = 'round'; c.lineWidth = Math.max(1.4, scale * 0.055);
        for (const f of [0.28, 0.72]) {
          const sx = lerp(pel.sx, mid.sx, f); const sy = lerp(pel.sy, mid.sy, f);
          c.beginPath(); c.moveTo(sx - nx * midR * 0.48, sy - ny * midR * 0.48); c.lineTo(sx + nx * midR * 0.48, sy + ny * midR * 0.48); c.stroke();
        }
      } else if (app.pattern === 'calico') {
        c.fillStyle = furSec; c.beginPath(); c.ellipse(pel.sx - pelR * 0.08, pel.sy - pelR * 0.04, pelR * 0.48, pelR * 0.40, 0, 0, Math.PI * 2); c.fill();
        c.fillStyle = furPatch; c.beginPath(); c.ellipse(mid.sx + midR * 0.1, mid.sy - midR * 0.06, midR * 0.36, midR * 0.32, 0, 0, Math.PI * 2); c.fill();
      } else if (app.pattern === 'bengalSpots' || app.pattern === 'rosettes') {
        c.fillStyle = blendHex(furMain, app.pattern === 'rosettes' ? furPatch : furSec, 0.42); c.strokeStyle = furSec; c.lineWidth = Math.max(1.3, scale * 0.036);
        const rMul = app.pattern === 'rosettes' ? 0.34 : 0.25;
        for (const [f, off] of [[0.25, -0.26], [0.65, 0.24]] as const) {
          const sx = lerp(pel.sx, mid.sx, f) + midR * off; const sy = lerp(pel.sy, mid.sy, f) - midR * 0.14;
          c.beginPath(); c.ellipse(sx, sy, midR * rMul, midR * (rMul * 0.84), 0, 0, Math.PI * 2); c.fill(); c.stroke();
        }
      } else if (app.pattern === 'cowSpots') {
        c.fillStyle = furSec; c.beginPath(); c.ellipse(pel.sx - pelR * 0.08, pel.sy - pelR * 0.05, pelR * 0.48, pelR * 0.39, 0, 0, Math.PI * 2); c.fill();
        c.fillStyle = furPatch; c.beginPath(); c.ellipse(mid.sx + midR * 0.06, mid.sy - midR * 0.16, midR * 0.36, midR * 0.30, 0, 0, Math.PI * 2); c.fill();
      } else if (app.pattern === 'tortoiseshell') {
        c.save(); c.globalAlpha = 0.82;
        c.fillStyle = furSec; c.beginPath(); c.ellipse(pel.sx - pelR * 0.10, pel.sy, pelR * 0.43, pelR * 0.36, 0, 0, Math.PI * 2); c.fill();
        c.fillStyle = furPatch; c.beginPath(); c.ellipse(lerp(pel.sx, mid.sx, 0.55), lerp(pel.sy, mid.sy, 0.55) - midR * 0.04, midR * 0.40, midR * 0.34, 0, 0, Math.PI * 2); c.fill();
        c.restore();
      } else if (app.pattern === 'sphynxSkin') {
        c.strokeStyle = furSec; c.globalAlpha = 0.56; c.lineCap = 'round'; c.lineWidth = Math.max(1, scale * 0.025);
        c.beginPath(); c.ellipse(pel.sx, pel.sy, pelR * 0.55, pelR * 0.38, 0, 0.3, 2.0); c.stroke();
        c.globalAlpha = 1;
      } else if (isDarkCoat) {
        c.strokeStyle = furRim; c.lineCap = 'round'; c.lineWidth = Math.max(1, scale * 0.022);
        c.beginPath(); c.ellipse(pel.sx, pel.sy, pelR * 0.72, pelR * 0.57, 0, 0.25, 2.15); c.stroke();
      }
    },
  });

  primitives.push({
    depth: (mid.depth + ch.depth) * 0.5 + 0.02,
    drawBorder: (c, b) => drawCapsule(c, mid, ch, midR + b, chR + b, '#FFFFFF'),
    drawFill: (c) => {
      drawCapsule(c, mid, ch, midR, chR, furMain);
      const chFwd = rotateY({ x: 1, y: 0, z: 0 }, yaw);
      if (app.pattern === 'tabby') {
        const dx = ch.sx - mid.sx; const dy = ch.sy - mid.sy;
        const len = Math.hypot(dx, dy) + 0.001;
        const nx = -dy / len; const ny = dx / len;
        c.strokeStyle = furSec; c.lineCap = 'round'; c.lineWidth = Math.max(1.4, scale * 0.055);
        for (const f of [0.25, 0.67]) {
          const sx = lerp(mid.sx, ch.sx, f); const sy = lerp(mid.sy, ch.sy, f);
          c.beginPath(); c.moveTo(sx - nx * chR * 0.48, sy - ny * chR * 0.48); c.lineTo(sx + nx * chR * 0.48, sy + ny * chR * 0.48); c.stroke();
        }
        if (chFwd.z * COS_P > -0.2 && pose.ballTuck < 0.5) {
          const belly = P({ x: pose.chest.x + 0.14, y: pose.chest.y - 0.16, z: pose.chest.z });
          c.save(); c.globalAlpha = 0.72; c.fillStyle = furPatch;
          c.beginPath(); c.ellipse(belly.sx, belly.sy, scale * 0.17, scale * 0.19, 0, 0, Math.PI * 2); c.fill(); c.restore();
        }
      } else if (app.pattern === 'tuxedo' && chFwd.z * COS_P > -0.28 && pose.ballTuck < 0.5) {
        const bib = P({ x: pose.chest.x + 0.15, y: pose.chest.y - 0.14, z: pose.chest.z });
        c.fillStyle = furSec; c.beginPath(); c.ellipse(bib.sx, bib.sy, chR * 0.52, chR * 0.64, 0, 0, Math.PI * 2); c.fill();
      } else if (app.pattern === 'calico') {
        c.fillStyle = furSec; c.beginPath(); c.ellipse(ch.sx - chR * 0.06, ch.sy, chR * 0.36, chR * 0.34, 0, 0, Math.PI * 2); c.fill();
      } else if (app.pattern === 'bengalSpots' || app.pattern === 'rosettes') {
        c.fillStyle = blendHex(furMain, app.pattern === 'rosettes' ? furPatch : furSec, 0.42); c.strokeStyle = furSec; c.lineWidth = Math.max(1.3, scale * 0.036);
        const rMul = app.pattern === 'rosettes' ? 0.34 : 0.27;
        c.beginPath(); c.ellipse(ch.sx, ch.sy - chR * 0.08, chR * rMul, chR * (rMul * 0.78), 0, 0, Math.PI * 2); c.fill(); c.stroke();
        if (chFwd.z * COS_P > -0.2 && pose.ballTuck < 0.5) {
          const belly = P({ x: pose.chest.x + 0.14, y: pose.chest.y - 0.16, z: pose.chest.z });
          c.save(); c.globalAlpha = 0.7; c.fillStyle = furPatch;
          c.beginPath(); c.ellipse(belly.sx, belly.sy, scale * 0.16, scale * 0.18, 0, 0, Math.PI * 2); c.fill(); c.restore();
        }
      } else if (app.pattern === 'cowSpots' || app.pattern === 'tortoiseshell') {
        c.fillStyle = furSec; c.beginPath(); c.ellipse(ch.sx - chR * 0.06, ch.sy, chR * 0.38, chR * 0.34, 0, 0, Math.PI * 2); c.fill();
        if (app.pattern === 'tortoiseshell') {
          c.fillStyle = furPatch; c.beginPath(); c.ellipse(mid.sx + midR * 0.1, mid.sy - midR * 0.06, midR * 0.32, midR * 0.29, 0, 0, Math.PI * 2); c.fill();
        }
      } else if (isDarkCoat && pose.sitBlend > 0.5) {
        c.strokeStyle = furRim; c.lineCap = 'round'; c.lineWidth = Math.max(1, scale * 0.022);
        c.beginPath();
        c.moveTo(flE.sx - scale * 0.07, flE.sy - scale * 0.12); c.lineTo(flP.sx - scale * 0.07, flP.sy + scale * 0.02);
        c.moveTo(frE.sx + scale * 0.06, frE.sy - scale * 0.10); c.lineTo(frP.sx + scale * 0.06, frP.sy + scale * 0.02);
        c.stroke();
      }
    },
  });

  primitives.push({
    depth: (ch.depth + nk.depth) * 0.5 + 0.02,
    drawBorder: (c, b) => drawCapsule(c, ch, nk, chR * 0.85 + b, scale * 0.28 + b, '#FFFFFF'),
    drawFill: (c) => {
      drawCapsule(c, ch, nk, chR * 0.85, scale * 0.28, furMain);
      if (app.earStyle === 'tufted' && app.pattern === 'tabby') {
        c.fillStyle = furPatch; c.beginPath(); c.ellipse(ch.sx, ch.sy + scale * 0.02, scale * 0.22, scale * 0.12, 0, 0, Math.PI * 2); c.fill();
      } else if (app.pattern === 'tuxedo') {
        const chFwd = rotateY({ x: 1, y: 0, z: 0 }, yaw);
        if (chFwd.z * COS_P > -0.25) {
          c.fillStyle = furSec; c.beginPath(); c.ellipse(nk.sx, nk.sy + scale * 0.08, scale * 0.15, scale * 0.12, 0, 0, Math.PI * 2); c.fill();
        }
      }
    },
  });

  const midP = P(pose.midSpine);
  const dPelMid = (pel.depth + midP.depth) * 0.5;
  const dMidCh = (midP.depth + ch.depth) * 0.5;
  const dChNk = (ch.depth + nk.depth) * 0.5;

  // Cute Dresses & Outfits
  if (app.dressStyle !== 'none' && pose.ballTuck < 0.5) {
    const waist = P(lerp3(pose.pelvis, pose.midSpine, 0.35));
    const chestTop = P(lerp3(pose.chest, pose.neck, 0.18));
    const dc = app.dressColor;
    const dt = app.dressTrimColor;

    if (app.dressStyle === 'cozySweater' || app.dressStyle === 'sailorSuit') {
      const wR = midR * 1.12;
      const mR = midR * 1.11;
      const cR = chR * 1.09;
      primitives.push({
        depth: dPelMid + 0.006,
        drawBorder: (c, b) => drawCapsule(c, waist, midP, wR + b, mR + b, '#FFFFFF'),
        drawFill: (c) => {
          drawCapsule(c, waist, midP, wR, mR, dc);
          const dx = midP.sx - waist.sx;
          const dy = midP.sy - waist.sy;
          const len = Math.hypot(dx, dy) + 0.001;
          const nx = -dy / len;
          const ny = dx / len;
          c.strokeStyle = dt;
          c.lineCap = 'round';
          c.lineWidth = Math.max(1.8, scale * 0.052);
          c.beginPath();
          c.moveTo(waist.sx - nx * wR * 0.72, waist.sy - ny * wR * 0.72);
          c.lineTo(waist.sx + nx * wR * 0.72, waist.sy + ny * wR * 0.72);
          c.stroke();
        },
      });
      primitives.push({
        depth: dMidCh + 0.006,
        drawBorder: (c, b) => drawCapsule(c, midP, chestTop, mR + b, cR + b, '#FFFFFF'),
        drawFill: (c) => {
          drawCapsule(c, midP, chestTop, mR, cR, dc);
          const dx = chestTop.sx - midP.sx;
          const dy = chestTop.sy - midP.sy;
          const len = Math.hypot(dx, dy) + 0.001;
          const nx = -dy / len;
          const ny = dx / len;
          const f = app.dressStyle === 'sailorSuit' ? 0.68 : 0.25;
          const rM = app.dressStyle === 'sailorSuit' ? cR * 0.78 : mR * 0.80;
          const sx = lerp(midP.sx, chestTop.sx, f);
          const sy = lerp(midP.sy, chestTop.sy, f);
          c.strokeStyle = dt;
          c.lineCap = 'round';
          c.lineWidth = Math.max(1.8, scale * 0.052);
          c.beginPath();
          c.moveTo(sx - nx * rM, sy - ny * rM);
          c.lineTo(sx + nx * rM, sy + ny * rM);
          c.stroke();
        },
      });
    } else if (app.dressStyle === 'maidDress' || app.dressStyle === 'princessTutu') {
      const mR = midR * 1.08;
      const cR = chR * 1.06;
      primitives.push({
        depth: dMidCh + 0.006,
        drawBorder: (c, b) => drawCapsule(c, midP, chestTop, mR + b, cR + b, '#FFFFFF'),
        drawFill: (c) => {
          drawCapsule(c, midP, chestTop, mR, cR, dc);
          const fwdCam = rotateY(torsoFwd, yaw);
          if (app.dressStyle === 'maidDress' && fwdCam.z * COS_P + torsoFwd.y * SIN_P > -0.25) {
            const ap = P(add3(lerp3(pose.midSpine, pose.chest, 0.52), { x: torsoFwd.x * 0.16, y: torsoFwd.y * 0.16 - 0.04, z: torsoFwd.z * 0.16 }));
            c.fillStyle = dt;
            c.beginPath();
            c.ellipse(ap.sx, ap.sy, scale * 0.16, scale * 0.17, 0, 0, Math.PI * 2);
            c.fill();
          }
        },
      });
      const skirtTopW = lerp3(pose.pelvis, pose.midSpine, 0.50);
      const skirtTop = P(skirtTopW);
      const skirtHem = P(sub3(pose.pelvis, {
        x: torsoFwd.x * 0.05 + torsoUp.x * 0.24,
        y: torsoFwd.y * 0.05 + torsoUp.y * 0.24,
        z: torsoFwd.z * 0.05 + torsoUp.z * 0.24,
      }));
      const topR = mR * 1.04;
      const hemR = scale * (app.dressStyle === 'princessTutu' ? 0.56 : 0.52);
      primitives.push({
        depth: (dPelMid + pel.depth) * 0.5 + 0.028,
        drawBorder: (c, b) => drawSkirt(c, skirtTop, skirtHem, topR, hemR, '#FFFFFF', '#FFFFFF', scale, b, false),
        drawFill: (c) => {
          drawSkirt(c, skirtTop, skirtHem, topR, hemR, dc, dt, scale, 0, true);
          const fwdCam = rotateY(torsoFwd, yaw);
          if (app.dressStyle === 'maidDress' && fwdCam.z * COS_P + torsoFwd.y * SIN_P > -0.25) {
            const apS = P(add3(skirtTopW, { x: torsoFwd.x * 0.12, y: torsoFwd.y * 0.12, z: torsoFwd.z * 0.12 }));
            c.fillStyle = dt;
            c.beginPath();
            c.ellipse(apS.sx, apS.sy, scale * 0.16, scale * 0.11, 0, 0, Math.PI * 2);
            c.fill();
          }
        },
      });
    } else if (app.dressStyle === 'wizardCape') {
      const capeNeck = P(lerp3(pose.chest, pose.neck, 0.46));
      const capeTail = P(sub3(pose.pelvis, {
        x: torsoFwd.x * 0.26 - torsoUp.x * 0.04,
        y: torsoFwd.y * 0.26 - torsoUp.y * 0.04,
        z: torsoFwd.z * 0.26 - torsoUp.z * 0.04,
      }));
      const fwdCam = rotateY(torsoFwd, yaw);
      const facingAway = fwdCam.z * COS_P < 0.05;
      primitives.push({
        depth: facingAway ? Math.max(dPelMid, dMidCh) + 0.032 : Math.min(dPelMid, pel.depth) - 0.12,
        drawBorder: (c, b) => drawSkirt(c, capeNeck, capeTail, scale * 0.28, scale * 0.48, '#FFFFFF', '#FFFFFF', scale, b, false),
        drawFill: (c) => drawSkirt(c, capeNeck, capeTail, scale * 0.28, scale * 0.48, dc, dt, scale, 0, true),
      });
    } else if (app.dressStyle === 'angelWings') {
      const wBaseL = P(add3(pose.chest, {
        x: torsoUp.x * 0.14 - torsoRight.x * 0.18 - torsoFwd.x * 0.06,
        y: torsoUp.y * 0.14 - torsoRight.y * 0.18 - torsoFwd.y * 0.06,
        z: torsoUp.z * 0.14 - torsoRight.z * 0.18 - torsoFwd.z * 0.06,
      }));
      const wTipL = P(add3(pose.midSpine, {
        x: torsoUp.x * 0.42 - torsoRight.x * 0.54 - torsoFwd.x * 0.44,
        y: torsoUp.y * 0.42 - torsoRight.y * 0.54 - torsoFwd.y * 0.44,
        z: torsoUp.z * 0.42 - torsoRight.z * 0.54 - torsoFwd.z * 0.44,
      }));
      const wBaseR = P(add3(pose.chest, {
        x: torsoUp.x * 0.14 + torsoRight.x * 0.18 - torsoFwd.x * 0.06,
        y: torsoUp.y * 0.14 + torsoRight.y * 0.18 - torsoFwd.y * 0.06,
        z: torsoUp.z * 0.14 + torsoRight.z * 0.18 - torsoFwd.z * 0.06,
      }));
      const wTipR = P(add3(pose.midSpine, {
        x: torsoUp.x * 0.42 + torsoRight.x * 0.54 - torsoFwd.x * 0.44,
        y: torsoUp.y * 0.42 + torsoRight.y * 0.54 - torsoFwd.y * 0.44,
        z: torsoUp.z * 0.42 + torsoRight.z * 0.54 - torsoFwd.z * 0.44,
      }));
      primitives.push({
        depth: wBaseL.depth + 0.020,
        drawBorder: (c, b) => drawWing(c, wBaseL, wTipL, '#FFFFFF', '#FFFFFF', scale, b, false),
        drawFill: (c) => drawWing(c, wBaseL, wTipL, dc, dt, scale, 0, true),
      });
      primitives.push({
        depth: wBaseR.depth + 0.020,
        drawBorder: (c, b) => drawWing(c, wBaseR, wTipR, '#FFFFFF', '#FFFFFF', scale, b, false),
        drawFill: (c) => drawWing(c, wBaseR, wTipR, dc, dt, scale, 0, true),
      });
    } else if (app.dressStyle === 'miniBackpack') {
      const bpBot = P(add3(lerp3(pose.pelvis, pose.midSpine, 0.55), { x: torsoUp.x * 0.22, y: torsoUp.y * 0.22, z: torsoUp.z * 0.22 }));
      const bpTop = P(add3(pose.chest, {
        x: torsoUp.x * 0.22 - torsoFwd.x * 0.12,
        y: torsoUp.y * 0.22 - torsoFwd.y * 0.12,
        z: torsoUp.z * 0.22 - torsoFwd.z * 0.12,
      }));
      const fwdCam = rotateY(torsoFwd, yaw);
      const facingAway = fwdCam.z * COS_P < 0.10;
      const packR = scale * 0.26;
      primitives.push({
        depth: facingAway ? Math.max(dPelMid, dMidCh) + 0.032 : Math.min(dPelMid, pel.depth) - 0.05,
        drawBorder: (c, b) => drawCapsule(c, bpBot, bpTop, packR + b, packR * 0.92 + b, '#FFFFFF'),
        drawFill: (c) => {
          drawCapsule(c, bpBot, bpTop, packR, packR * 0.92, dc);
          c.fillStyle = dt;
          c.beginPath();
          c.ellipse(lerp(bpBot.sx, bpTop.sx, 0.42), lerp(bpBot.sy, bpTop.sy, 0.42), scale * 0.12, scale * 0.09, 0, 0, Math.PI * 2);
          c.fill();
        },
      });
    } else if (app.dressStyle === 'cozyHoodie' || app.dressStyle === 'overalls') {
      const wR = midR * 1.12;
      const mR = midR * 1.11;
      const cR = chR * (app.dressStyle === 'overalls' ? 0.98 : 1.09);
      primitives.push({
        depth: dPelMid + 0.006,
        drawBorder: (c, b) => drawCapsule(c, waist, midP, wR + b, mR + b, '#FFFFFF'),
        drawFill: (c) => {
          drawCapsule(c, waist, midP, wR, mR, dc);
          if (app.dressStyle === 'cozyHoodie') {
            const pk = P(sub3(pose.midSpine, { x: torsoUp.x * 0.04, y: torsoUp.y * 0.04, z: torsoUp.z * 0.04 }));
            c.fillStyle = adjustHexBrightness(dc, 0.85);
            c.beginPath(); c.ellipse(pk.sx, pk.sy, scale * 0.15, scale * 0.08, 0, 0, Math.PI * 2); c.fill();
          }
        },
      });
      primitives.push({
        depth: dMidCh + 0.006,
        drawBorder: (c, b) => drawCapsule(c, midP, chestTop, mR + b, cR + b, '#FFFFFF'),
        drawFill: (c) => {
          drawCapsule(c, midP, chestTop, mR, cR, dc);
          if (app.dressStyle === 'overalls') {
            c.strokeStyle = dt; c.lineCap = 'round'; c.lineWidth = Math.max(1.6, scale * 0.045);
            c.beginPath();
            c.moveTo(midP.sx - mR * 0.38, midP.sy); c.lineTo(chestTop.sx - cR * 0.35, chestTop.sy);
            c.moveTo(midP.sx + mR * 0.38, midP.sy); c.lineTo(chestTop.sx + cR * 0.35, chestTop.sy);
            c.stroke();
            c.fillStyle = '#F4C642';
            const br = scale * 0.040;
            c.beginPath(); c.arc(chestTop.sx - cR * 0.35, chestTop.sy, br, 0, Math.PI * 2); c.fill();
            c.beginPath(); c.arc(chestTop.sx + cR * 0.35, chestTop.sy, br, 0, Math.PI * 2); c.fill();
          }
        },
      });
      if (app.dressStyle === 'cozyHoodie') {
        const hoodC = P(add3(lerp3(pose.chest, pose.neck, 0.55), {
          x: -torsoFwd.x * 0.16 + torsoUp.x * 0.08,
          y: -torsoFwd.y * 0.16 + torsoUp.y * 0.08,
          z: -torsoFwd.z * 0.16 + torsoUp.z * 0.08,
        }));
        const hR = scale * 0.24;
        primitives.push({
          depth: Math.min(dChNk, ch.depth) + 0.015,
          drawBorder: (c, b) => drawCapsule(c, ch, hoodC, hR + b, hR * 0.9 + b, '#FFFFFF'),
          drawFill: (c) => drawCapsule(c, ch, hoodC, hR, hR * 0.9, dt),
        });
      }
    } else if (app.dressStyle === 'pumpkinSuit') {
      const wR = midR * 1.24;
      const mR = midR * 1.28;
      const cR = chR * 1.15;
      primitives.push({
        depth: dPelMid + 0.006,
        drawBorder: (c, b) => drawCapsule(c, waist, midP, wR + b, mR + b, '#FFFFFF'),
        drawFill: (c) => drawCapsule(c, waist, midP, wR, mR, dc),
      });
      primitives.push({
        depth: dMidCh + 0.006,
        drawBorder: (c, b) => drawCapsule(c, midP, chestTop, mR + b, cR + b, '#FFFFFF'),
        drawFill: (c) => {
          drawCapsule(c, midP, chestTop, mR, cR, dc);
          c.strokeStyle = contrastStroke(dc); c.lineCap = 'round'; c.lineWidth = Math.max(1.3, scale * 0.032);
          for (const r of [-1, 0, 1]) {
            c.beginPath(); c.moveTo(waist.sx + r * mR * 0.42, waist.sy); c.lineTo(chestTop.sx + r * cR * 0.38, chestTop.sy); c.stroke();
          }
          c.strokeStyle = dt; c.lineWidth = Math.max(1.8, scale * 0.055);
          c.beginPath(); c.ellipse(chestTop.sx, chestTop.sy, cR * 0.7, cR * 0.28, 0, 0.15, Math.PI - 0.15); c.stroke();
        },
      });
    }
  }

  // Collars & Bells/Charms
  if ((app.collarStyle !== 'none' || app.bellStyle !== 'none') && pose.ballTuck < 0.5) {
    const colBase = lerp3(pose.chest, pose.neck, 0.26);
    const BNeck = (fwd: number, up: number, right: number) =>
      P(add3(colBase, {
        x: neckFront.x * fwd + neckAxis.x * up + neckRight.x * right,
        y: neckFront.y * fwd + neckAxis.y * up + neckRight.y * right,
        z: neckFront.z * fwd + neckAxis.z * up + neckRight.z * right,
      }));
    const colL = BNeck(0.06, -0.02, -0.25);
    const colR = BNeck(0.06, -0.02, 0.25);
    const colFront = BNeck(0.28, -0.04, 0);
    const colBack = BNeck(-0.22, 0.02, 0);

    if (app.collarStyle !== 'none') {
      const bandR = app.collarStyle === 'cozyScarf' ? scale * 0.105 : (app.collarStyle === 'pearlNecklace' ? scale * 0.048 : scale * 0.068);
      if (app.collarStyle === 'pearlNecklace' || app.collarStyle === 'flowerLei') {
        const count = 5;
        for (let ci = 0; ci < count; ci++) {
          const frac = ci / (count - 1);
          const lrOff = (frac - 0.5) * 0.48;
          const fwdOff = 0.29 - Math.abs(frac - 0.5) * 0.44;
          const bPt = BNeck(fwdOff, -0.03, lrOff);
          const prR = scale * (app.collarStyle === 'flowerLei' ? 0.095 : 0.062);
          primitives.push({
            depth: Math.max(bPt.depth, dChNk) + 0.030,
            drawBorder: (c, b) => {
              c.fillStyle = '#FFFFFF';
              c.beginPath(); c.arc(bPt.sx, bPt.sy, prR + b * 0.55, 0, Math.PI * 2); c.fill();
            },
            drawFill: (c) => {
              if (app.collarStyle === 'pearlNecklace') {
                c.fillStyle = app.collarColor;
                c.beginPath(); c.arc(bPt.sx, bPt.sy, prR, 0, Math.PI * 2); c.fill();
                c.fillStyle = 'rgba(255,255,255,0.85)';
                c.beginPath(); c.arc(bPt.sx - prR * 0.26, bPt.sy - prR * 0.30, prR * 0.24, 0, Math.PI * 2); c.fill();
              } else {
                const petalCol = ci % 2 === 0 ? app.collarColor : blendHex(app.collarColor, '#FFFFFF', 0.45);
                c.fillStyle = petalCol;
                for (let k = 0; k < 5; k++) {
                  const a = (k * Math.PI * 2) / 5;
                  c.beginPath(); c.arc(bPt.sx + Math.cos(a) * prR * 0.52, bPt.sy + Math.sin(a) * prR * 0.52, prR * 0.44, 0, Math.PI * 2); c.fill();
                }
                c.fillStyle = '#F8D440';
                c.beginPath(); c.arc(bPt.sx, bPt.sy, prR * 0.34, 0, Math.PI * 2); c.fill();
              }
            },
          });
        }
      } else {
        primitives.push({
          depth: (colL.depth + colFront.depth) * 0.5 + 0.028,
          drawBorder: (c, b) => drawCapsule(c, colL, colFront, bandR + b * 0.65, bandR + b * 0.65, '#FFFFFF'),
          drawFill: (c) => drawCapsule(c, colL, colFront, bandR, bandR, app.collarColor),
        });
        primitives.push({
          depth: (colR.depth + colFront.depth) * 0.5 + 0.028,
          drawBorder: (c, b) => drawCapsule(c, colFront, colR, bandR + b * 0.65, bandR + b * 0.65, '#FFFFFF'),
          drawFill: (c) => drawCapsule(c, colFront, colR, bandR, bandR, app.collarColor),
        });
      }

      const showFrontDetail =
        (app.collarStyle === 'studded' && colFront.depth > colBack.depth - 0.12) ||
        (app.collarStyle === 'ribbonBow' && colFront.depth > colBack.depth - 0.18) ||
        app.collarStyle === 'cozyScarf' ||
        (app.collarStyle === 'necktie' && colFront.depth > colBack.depth - 0.14);
      if (showFrontDetail) {
        const tailEnd = BNeck(0.32, -0.34, 0.10);
        const tieEnd = BNeck(0.32, -0.38, 0);
        primitives.push({
          depth: Math.max(colFront.depth, dChNk) + 0.036,
          drawBorder: (c, b) => {
            if (app.collarStyle === 'cozyScarf') {
              drawCapsule(c, colFront, tailEnd, bandR * 0.9 + b * 0.6, bandR * 0.72 + b * 0.6, '#FFFFFF');
            } else if (app.collarStyle === 'necktie') {
              const tdx = tieEnd.sx - colFront.sx; const tdy = tieEnd.sy - colFront.sy;
              const tlen = Math.hypot(tdx, tdy) + 0.001; const ux = tdx / tlen; const uy = tdy / tlen; const nx = -uy; const ny = ux;
              const tw = scale * 0.085;
              c.strokeStyle = '#FFFFFF'; c.fillStyle = '#FFFFFF'; c.lineJoin = 'round'; c.lineWidth = b * 1.4;
              c.beginPath();
              c.moveTo(colFront.sx, colFront.sy);
              c.lineTo(lerp(colFront.sx, tieEnd.sx, 0.70) - nx * tw, lerp(colFront.sy, tieEnd.sy, 0.70) - ny * tw);
              c.lineTo(tieEnd.sx + ux * scale * 0.04, tieEnd.sy + uy * scale * 0.04);
              c.lineTo(lerp(colFront.sx, tieEnd.sx, 0.70) + nx * tw, lerp(colFront.sy, tieEnd.sy, 0.70) + ny * tw);
              c.closePath(); c.fill(); c.stroke();
            }
          },
          drawFill: (c) => {
            if (app.collarStyle === 'studded') {
              c.fillStyle = '#F5F6FA';
              const sr = scale * 0.032;
              c.beginPath(); c.arc(colFront.sx, colFront.sy, sr, 0, Math.PI * 2); c.fill();
              c.beginPath(); c.arc(lerp(colL.sx, colFront.sx, 0.5), lerp(colL.sy, colFront.sy, 0.5), sr * 0.8, 0, Math.PI * 2); c.fill();
              c.beginPath(); c.arc(lerp(colR.sx, colFront.sx, 0.5), lerp(colR.sy, colFront.sy, 0.5), sr * 0.8, 0, Math.PI * 2); c.fill();
            } else if (app.collarStyle === 'ribbonBow') {
              const bw = scale * 0.15;
              const bh = scale * 0.095;
              c.fillStyle = app.collarColor;
              c.strokeStyle = contrastStroke(app.collarColor);
              c.lineWidth = Math.max(1.2, scale * 0.028);
              c.beginPath();
              c.moveTo(colFront.sx, colFront.sy); c.lineTo(colFront.sx - bw, colFront.sy - bh); c.lineTo(colFront.sx - bw, colFront.sy + bh); c.closePath();
              c.fill(); c.stroke();
              c.beginPath();
              c.moveTo(colFront.sx, colFront.sy); c.lineTo(colFront.sx + bw, colFront.sy - bh); c.lineTo(colFront.sx + bw, colFront.sy + bh); c.closePath();
              c.fill(); c.stroke();
              c.beginPath(); c.arc(colFront.sx, colFront.sy, scale * 0.048, 0, Math.PI * 2); c.fill();
            } else if (app.collarStyle === 'cozyScarf') {
              drawCapsule(c, colFront, tailEnd, bandR * 0.9, bandR * 0.72, adjustHexBrightness(app.collarColor, 0.88));
            } else if (app.collarStyle === 'necktie') {
              const tdx = tieEnd.sx - colFront.sx; const tdy = tieEnd.sy - colFront.sy;
              const tlen = Math.hypot(tdx, tdy) + 0.001; const ux = tdx / tlen; const uy = tdy / tlen; const nx = -uy; const ny = ux;
              const tw = scale * 0.085;
              c.fillStyle = app.collarColor;
              c.beginPath();
              c.moveTo(colFront.sx, colFront.sy);
              c.lineTo(lerp(colFront.sx, tieEnd.sx, 0.70) - nx * tw, lerp(colFront.sy, tieEnd.sy, 0.70) - ny * tw);
              c.lineTo(tieEnd.sx + ux * scale * 0.04, tieEnd.sy + uy * scale * 0.04);
              c.lineTo(lerp(colFront.sx, tieEnd.sx, 0.70) + nx * tw, lerp(colFront.sy, tieEnd.sy, 0.70) + ny * tw);
              c.closePath(); c.fill();
              c.strokeStyle = blendHex(app.collarColor, '#FFFFFF', 0.55); c.lineWidth = Math.max(1.2, scale * 0.025);
              c.beginPath();
              c.moveTo(lerp(colFront.sx, tieEnd.sx, 0.4) - nx * tw * 0.5, lerp(colFront.sy, tieEnd.sy, 0.4) - ny * tw * 0.5);
              c.lineTo(lerp(colFront.sx, tieEnd.sx, 0.55) + nx * tw * 0.6, lerp(colFront.sy, tieEnd.sy, 0.55) + ny * tw * 0.6);
              c.stroke();
            }
          },
        });
      }
    }

    if (app.bellStyle !== 'none' && colFront.depth >= colBack.depth - 0.15) {
      const bellP = BNeck(0.33, -0.17, 0);
      const br = scale * 0.105;
      primitives.push({
        depth: Math.max(colFront.depth, dChNk) + 0.042,
        drawBorder: (c, b) => {
          c.fillStyle = '#FFFFFF';
          c.beginPath();
          c.arc(bellP.sx, bellP.sy, br + b * 0.6, 0, Math.PI * 2);
          c.fill();
        },
        drawFill: (c) => {
          if (app.bellStyle === 'goldBell') {
            c.fillStyle = app.bellColor;
            c.strokeStyle = contrastStroke(app.bellColor);
            c.lineWidth = Math.max(1.2, scale * 0.026);
            c.beginPath(); c.arc(bellP.sx, bellP.sy, br, 0, Math.PI * 2); c.fill(); c.stroke();
            c.fillStyle = 'rgba(255,255,255,0.78)';
            c.beginPath(); c.ellipse(bellP.sx - br * 0.25, bellP.sy - br * 0.35, br * 0.22, br * 0.17, 0, 0, Math.PI * 2); c.fill();
            c.fillStyle = '#37260C';
            c.beginPath(); c.arc(bellP.sx, bellP.sy + br * 0.44, br * 0.22, 0, Math.PI * 2); c.fill();
          } else if (app.bellStyle === 'heartTag') {
            const hs = br * 1.15;
            c.fillStyle = app.bellColor;
            c.beginPath();
            c.moveTo(bellP.sx, bellP.sy + hs * 0.8);
            c.bezierCurveTo(bellP.sx - hs * 1.15, bellP.sy - hs * 0.05, bellP.sx - hs * 0.55, bellP.sy - hs * 0.9, bellP.sx, bellP.sy - hs * 0.22);
            c.bezierCurveTo(bellP.sx + hs * 0.55, bellP.sy - hs * 0.9, bellP.sx + hs * 1.15, bellP.sy - hs * 0.05, bellP.sx, bellP.sy + hs * 0.8);
            c.fill();
          } else if (app.bellStyle === 'sushiCharm') {
            c.fillStyle = '#FAFAFC'; c.beginPath(); c.ellipse(bellP.sx, bellP.sy + br * 0.1, br * 1.15, br * 0.65, 0, 0, Math.PI * 2); c.fill();
            c.fillStyle = app.bellColor; c.beginPath(); c.ellipse(bellP.sx, bellP.sy - br * 0.38, br * 1.10, br * 0.48, 0, 0, Math.PI * 2); c.fill();
            c.fillStyle = '#1E2024'; c.fillRect(bellP.sx - br * 0.25, bellP.sy - br * 0.85, br * 0.5, br * 1.55);
          } else if (app.bellStyle === 'fishTag') {
            c.fillStyle = app.bellColor;
            c.beginPath();
            c.moveTo(bellP.sx - br * 0.7, bellP.sy); c.lineTo(bellP.sx - br * 1.45, bellP.sy - br * 0.65); c.lineTo(bellP.sx - br * 1.45, bellP.sy + br * 0.65);
            c.closePath(); c.fill();
            c.beginPath(); c.ellipse(bellP.sx + br * 0.1, bellP.sy, br * 1.05, br * 0.68, 0, 0, Math.PI * 2); c.fill();
            c.fillStyle = '#FFFFFF'; c.beginPath(); c.arc(bellP.sx + br * 0.62, bellP.sy - br * 0.08, br * 0.14, 0, Math.PI * 2); c.fill();
          } else if (app.bellStyle === 'cloverTag') {
            c.fillStyle = app.bellColor;
            for (let k = 0; k < 4; k++) {
              const a = k * (Math.PI * 0.5) + Math.PI * 0.25;
              c.beginPath(); c.arc(bellP.sx + Math.cos(a) * br * 0.52, bellP.sy + Math.sin(a) * br * 0.52, br * 0.56, 0, Math.PI * 2); c.fill();
            }
            c.strokeStyle = adjustHexBrightness(app.bellColor, 0.75); c.lineWidth = Math.max(1.2, scale * 0.025);
            c.beginPath(); c.moveTo(bellP.sx, bellP.sy + br * 0.4); c.lineTo(bellP.sx + br * 0.2, bellP.sy + br * 1.25); c.stroke();
          } else {
            c.fillStyle = app.bellColor;
            c.beginPath();
            for (let k = 0; k < 10; k++) {
              const rr = k % 2 === 0 ? br * 1.25 : br * 0.52;
              const a = (k * Math.PI) / 5 - Math.PI / 2;
              const px = bellP.sx + Math.cos(a) * rr;
              const py = bellP.sy + Math.sin(a) * rr;
              if (k === 0) c.moveTo(px, py);
              else c.lineTo(px, py);
            }
            c.closePath();
            c.fill();
          }
        },
      });
    }
  }

  let earColL = furMain; let earColR = furMain;
  if (app.pattern === 'siamesePoint') { earColL = furSec; earColR = furSec; }
  else if (app.pattern === 'calico' || app.pattern === 'tortoiseshell') { earColL = furSec; earColR = furPatch; }
  else if (app.pattern === 'cowSpots') { earColL = furSec; }

  const earW = scale * (pose.ballTuck > 0.5 ? 0.16 : (app.earStyle === 'largeFlared' ? 0.26 : (app.earStyle === 'folded' ? 0.24 : 0.22)));
  primitives.push({
    depth: (eLB.depth + eLT.depth) * 0.5,
    drawBorder: (c, b) => drawRoundedEar(c, hd, eLB, eLT, earW, b, '#FFFFFF'),
    drawFill: (c) => {
      drawRoundedEar(c, hd, eLB, eLT, earW, 0, earColL);
      if (app.useTipColors && pose.ballTuck < 0.5) {
        const tipB = { sx: lerp(eLB.sx, eLT.sx, 0.54), sy: lerp(eLB.sy, eLT.sy, 0.54), depth: eLT.depth };
        drawRoundedEar(c, tipB, tipB, eLT, earW * 0.44, 0, app.earTipColor);
      }
      if (app.earStyle === 'tufted') {
        const ux = eLT.sx - hd.sx; const uy = eLT.sy - hd.sy; const ul = Math.hypot(ux, uy) + 0.001;
        c.strokeStyle = furSec; c.lineCap = 'round'; c.lineWidth = Math.max(1.4, scale * 0.042);
        c.beginPath(); c.moveTo(eLT.sx, eLT.sy); c.lineTo(eLT.sx + (ux / ul) * scale * 0.14, eLT.sy + (uy / ul) * scale * 0.14); c.stroke();
      } else if (app.earStyle === 'largeFlared') {
        const hFwd = rotateY({ x: 1, y: 0, z: 0 }, yaw + pose.headYaw);
        if (hFwd.z * COS_P > -0.1) drawRoundedEar(c, hd, eLB, eLT, earW * 0.52, -scale * 0.03, app.noseColor);
      }
    },
  });
  primitives.push({
    depth: (eRB.depth + eRT.depth) * 0.5,
    drawBorder: (c, b) => drawRoundedEar(c, hd, eRB, eRT, earW, b, '#FFFFFF'),
    drawFill: (c) => {
      drawRoundedEar(c, hd, eRB, eRT, earW, 0, earColR);
      if (app.useTipColors && pose.ballTuck < 0.5) {
        const tipB = { sx: lerp(eRB.sx, eRT.sx, 0.54), sy: lerp(eRB.sy, eRT.sy, 0.54), depth: eRT.depth };
        drawRoundedEar(c, tipB, tipB, eRT, earW * 0.44, 0, app.earTipColor);
      }
      if (app.earStyle === 'tufted') {
        const ux = eRT.sx - hd.sx; const uy = eRT.sy - hd.sy; const ul = Math.hypot(ux, uy) + 0.001;
        c.strokeStyle = furSec; c.lineCap = 'round'; c.lineWidth = Math.max(1.4, scale * 0.042);
        c.beginPath(); c.moveTo(eRT.sx, eRT.sy); c.lineTo(eRT.sx + (ux / ul) * scale * 0.14, eRT.sy + (uy / ul) * scale * 0.14); c.stroke();
      } else if (app.earStyle === 'largeFlared') {
        const hFwd = rotateY({ x: 1, y: 0, z: 0 }, yaw + pose.headYaw);
        if (hFwd.z * COS_P > -0.1) drawRoundedEar(c, hd, eRB, eRT, earW * 0.52, -scale * 0.03, app.noseColor);
      }
    },
  });

  const headScaleMod = app.earStyle === 'largeFlared' ? 0.94 : (app.earStyle === 'tufted' ? 1.04 : 1.0);
  const headRx = scale * (pose.ballTuck > 0.5 ? 0.50 : 0.49) * headScaleMod;
  const headRy = scale * (pose.ballTuck > 0.5 ? 0.48 : 0.45) * headScaleMod;
  primitives.push({
    depth: hd.depth + 0.06,
    drawBorder: (c, b) => {
      c.fillStyle = '#FFFFFF';
      c.beginPath();
      c.ellipse(hd.sx, hd.sy, headRx + b, headRy + b, 0, 0, Math.PI * 2);
      c.fill();
    },
    drawFill: (c) => {
      c.fillStyle = furMain;
      c.beginPath();
      c.ellipse(hd.sx, hd.sy, headRx, headRy, 0, 0, Math.PI * 2);
      c.fill();

      const headForward = rotateY({ x: 1, y: 0, z: 0 }, yaw + pose.headYaw);
      const facingCam = headForward.z * COS_P + pose.headPitch * 0.5 * SIN_P;

      if (app.pattern === 'siamesePoint' && facingCam > -0.35) {
        const mp = P(add3(pose.head, v3(0.32, -0.06, 0)));
        c.save(); c.globalAlpha = 0.88; c.fillStyle = furSec;
        c.beginPath(); c.ellipse(mp.sx, mp.sy, headRx * 0.62, headRy * 0.52, 0, 0, Math.PI * 2); c.fill(); c.restore();
      } else if (app.pattern === 'tuxedo' && facingCam > -0.15) {
        const muz = P(add3(pose.head, v3(0.38, -0.19, 0)));
        c.fillStyle = furSec; c.beginPath(); c.ellipse(muz.sx, muz.sy, headRx * 0.46, headRy * 0.28, 0, 0, Math.PI * 2); c.fill();
      } else if (app.pattern === 'calico' || app.pattern === 'cowSpots' || app.pattern === 'tortoiseshell') {
        const pTop = P(add3(pose.head, v3(0.08, 0.26, -0.22)));
        c.fillStyle = furSec; c.beginPath(); c.ellipse(pTop.sx, pTop.sy, headRx * 0.44, headRy * 0.34, 0, 0, Math.PI * 2); c.fill();
        if (app.pattern === 'tortoiseshell') {
          const pTop2 = P(add3(pose.head, v3(0.12, 0.18, 0.20)));
          c.fillStyle = furPatch; c.beginPath(); c.ellipse(pTop2.sx, pTop2.sy, headRx * 0.30, headRy * 0.25, 0, 0, Math.PI * 2); c.fill();
        }
      }

      if (app.pattern === 'tabby' || app.pattern === 'bengalSpots' || app.pattern === 'rosettes') {
        const browP = P({ x: pose.head.x + 0.16, y: pose.head.y + 0.28, z: pose.head.z });
        c.strokeStyle = furSec; c.lineCap = 'round'; c.lineWidth = Math.max(1.4, scale * 0.045);
        for (const off of [-1, 0, 1]) {
          const topH = off === 0 ? 0.13 : 0.09;
          c.beginPath(); c.moveTo(browP.sx + off * scale * 0.085, browP.sy - scale * topH); c.lineTo(browP.sx + off * scale * 0.075, browP.sy + scale * 0.05); c.stroke();
        }
        if (facingCam > 0.05) {
          const cheekL = P({ x: pose.head.x + 0.20, y: pose.head.y - 0.08, z: pose.head.z - 0.38 });
          const cheekR = P({ x: pose.head.x + 0.20, y: pose.head.y - 0.08, z: pose.head.z + 0.38 });
          c.lineWidth = Math.max(1.1, scale * 0.032);
          c.beginPath();
          c.moveTo(cheekL.sx - scale * 0.06, cheekL.sy - scale * 0.02); c.lineTo(cheekL.sx + scale * 0.04, cheekL.sy);
          c.moveTo(cheekL.sx - scale * 0.05, cheekL.sy + scale * 0.05); c.lineTo(cheekL.sx + scale * 0.04, cheekL.sy + scale * 0.05);
          c.moveTo(cheekR.sx - scale * 0.04, cheekR.sy); c.lineTo(cheekR.sx + scale * 0.06, cheekR.sy - scale * 0.02);
          c.moveTo(cheekR.sx - scale * 0.04, cheekR.sy + scale * 0.05); c.lineTo(cheekR.sx + scale * 0.05, cheekR.sy + scale * 0.05);
          c.stroke();
        }
      } else if (app.pattern === 'sphynxSkin' && facingCam > -0.35) {
        const browP = P({ x: pose.head.x + 0.22, y: pose.head.y + 0.24, z: pose.head.z });
        c.save(); c.globalAlpha = 0.56; c.strokeStyle = furSec; c.lineCap = 'round'; c.lineWidth = Math.max(1, scale * 0.028);
        c.beginPath();
        c.moveTo(browP.sx - scale * 0.12, browP.sy - scale * 0.02); c.lineTo(browP.sx + scale * 0.12, browP.sy - scale * 0.02);
        c.moveTo(browP.sx - scale * 0.09, browP.sy + scale * 0.04); c.lineTo(browP.sx + scale * 0.09, browP.sy + scale * 0.04);
        c.stroke(); c.restore();
      } else if (isDarkCoat && facingCam > -0.4) {
        c.strokeStyle = furRim; c.lineCap = 'round'; c.lineWidth = Math.max(1, scale * 0.022);
        c.beginPath(); c.ellipse(hd.sx, hd.sy + scale * 0.05, headRx * 0.85, headRy * 0.75, 0, 0.44, 2.36); c.stroke();
      }

      const arcEyeCol = isDarkCoat ? app.eyeColor : (app.useEyeRim && isDarkHex(app.eyeColor) ? '#56280E' : adjustHexBrightness(app.eyeColor, 0.62));
      const drawEye = (localOffset: Vec3) => {
        const eyeWorld = add3(pose.head, localOffset);
        const eyeNorm = rotateY({ x: 0.88, y: 0, z: localOffset.z * 1.25 }, yaw + pose.headYaw);
        const eyeDot = eyeNorm.z * COS_P + eyeNorm.y * SIN_P;
        if (eyeDot < 0.02) return;

        const ep = P(eyeWorld);
        const squashX = clamp(0.44 + eyeDot * 0.66, 0.42, 1.0);
        const er = scale * 0.114;

        if (pose.eyeMode === 'open') {
          if (app.useEyeRim) {
            c.fillStyle = app.eyeRimColor; c.beginPath(); c.ellipse(ep.sx, ep.sy, er * 1.06 * squashX, er * 1.08, 0, 0, Math.PI * 2); c.fill();
            c.fillStyle = app.eyeColor; c.beginPath(); c.ellipse(ep.sx, ep.sy, er * 0.86 * squashX, er * 0.88, 0, 0, Math.PI * 2); c.fill();
            if (!isDarkHex(app.eyeColor)) {
              c.fillStyle = '#101012'; c.beginPath(); c.ellipse(ep.sx, ep.sy, er * 0.45 * squashX, er * 0.52, 0, 0, Math.PI * 2); c.fill();
            }
          } else {
            c.fillStyle = app.eyeColor; c.beginPath(); c.ellipse(ep.sx, ep.sy, er * squashX, er, 0, 0, Math.PI * 2); c.fill();
            c.fillStyle = '#0E0E10'; c.beginPath(); c.ellipse(ep.sx, ep.sy, er * 0.56 * squashX, er * 0.56, 0, 0, Math.PI * 2); c.fill();
          }
          c.fillStyle = 'rgba(255,255,255,0.8)'; c.beginPath(); c.ellipse(ep.sx - er * 0.25 * squashX, ep.sy - er * 0.31, er * 0.17 * squashX, er * 0.17, 0, 0, Math.PI * 2); c.fill();
        } else if (pose.eyeMode === 'happy') {
          c.strokeStyle = arcEyeCol; c.lineCap = 'round'; c.lineWidth = Math.max(2, scale * 0.044);
          c.beginPath(); c.ellipse(ep.sx, ep.sy + er * 0.25, er * 0.88 * squashX, er * 0.88, 0, Math.PI * 1.14, Math.PI * 1.86); c.stroke();
        } else if (pose.eyeMode === 'sleep' || pose.eyeMode === 'blink') {
          c.strokeStyle = arcEyeCol; c.lineCap = 'round'; c.lineWidth = Math.max(2, scale * 0.044);
          c.beginPath(); c.ellipse(ep.sx, ep.sy - er * 0.14, er * 0.84 * squashX, er * 0.84, 0, Math.PI * 0.14, Math.PI * 0.86); c.stroke();
        } else {
          c.strokeStyle = arcEyeCol; c.lineCap = 'round'; c.lineWidth = Math.max(2, scale * 0.044);
          c.beginPath(); c.moveTo(ep.sx - er * 0.72 * squashX, ep.sy - er * 0.08); c.lineTo(ep.sx + er * 0.72 * squashX, ep.sy + er * 0.04); c.stroke();
        }
      };

      drawEye(v3(0.37, -0.05, -0.20));
      drawEye(v3(0.37, -0.05, 0.20));

      if (facingCam > 0.10) {
        const np = P(add3(pose.head, v3(0.45, -0.11, 0)));
        const nr = scale * 0.042;
        c.fillStyle = app.noseColor; c.beginPath(); c.ellipse(np.sx, np.sy, nr * 1.1, nr * 0.7, 0, 0, Math.PI * 2); c.fill();
      }

      if ((app.hatStyle === 'roundGlasses' || app.hatStyle === 'monocle') && facingCam > -0.05) {
        const el = P(add3(pose.head, v3(0.38, -0.05, -0.20)));
        const erp = P(add3(pose.head, v3(0.38, -0.05, 0.20)));
        const squashX = Math.max(0.45, clamp(0.44 + facingCam * 0.66, 0.42, 1.0));
        const gr = scale * 0.128;
        const grX = gr * squashX;
        c.strokeStyle = app.hatColor; c.lineWidth = Math.max(1.6, scale * 0.040);
        if (app.hatStyle === 'monocle') {
          c.beginPath(); c.ellipse(erp.sx, erp.sy, grX, gr, 0, 0, Math.PI * 2); c.stroke();
          const chEnd = P(add3(pose.head, v3(0.24, -0.28, 0.34)));
          c.save(); c.setLineDash([2, 2.5]); c.lineWidth = Math.max(1.1, scale * 0.022);
          c.beginPath(); c.moveTo(erp.sx + grX * 0.8, erp.sy + gr * 0.5); c.quadraticCurveTo(erp.sx + scale * 0.06, erp.sy + scale * 0.16, chEnd.sx, chEnd.sy + scale * 0.08); c.stroke();
          c.restore();
        } else {
          c.beginPath(); c.ellipse(el.sx, el.sy, grX, gr, 0, 0, Math.PI * 2); c.stroke();
          c.beginPath(); c.ellipse(erp.sx, erp.sy, grX, gr, 0, 0, Math.PI * 2); c.stroke();
          const spanX = erp.sx - el.sx;
          if (Math.abs(spanX) > grX * 1.8) {
            const dir = spanX >= 0 ? 1 : -1;
            c.beginPath(); c.moveTo(el.sx + dir * grX * 0.85, el.sy); c.lineTo(erp.sx - dir * grX * 0.85, erp.sy); c.stroke();
          }
        }
      }

      if (pose.mouthOpen > 0.05 && facingCam > -0.25) {
        const mp = P(add3(pose.head, v3(0.42, -0.17, 0)));
        const mr = scale * 0.078 * pose.mouthOpen;
        c.fillStyle = '#D9485C';
        c.beginPath();
        c.ellipse(mp.sx, mp.sy, mr * 0.9, mr * 1.15, 0, 0, Math.PI * 2);
        c.fill();
        c.fillStyle = '#F78A98';
        c.beginPath();
        c.ellipse(mp.sx, mp.sy + mr * 0.35, mr * 0.55, mr * 0.45, 0, 0, Math.PI * 2);
        c.fill();
      }

      if (pose.loadingPhase >= 0 && facingCam > -0.3) {
        const lp = P(add3(pose.head, v3(0.34, 0.21, 0)));
        const dotCount = 8;
        const ringR = scale * 0.095;
        for (let i = 0; i < dotCount; i++) {
          const ang = (i / dotCount) * Math.PI * 2 + pose.loadingPhase * Math.PI * 2;
          const fade = ((i / dotCount + 1 - pose.loadingPhase) % 1 + 1) % 1;
          c.fillStyle = `rgba(255, 250, 236, ${(0.25 + fade * 0.75).toFixed(2)})`;
          c.beginPath();
          c.arc(lp.sx + Math.cos(ang) * ringR, lp.sy + Math.sin(ang) * ringR, scale * 0.024, 0, Math.PI * 2);
          c.fill();
        }
      }
    },
  });

  if (app.hatStyle !== 'none' && app.hatStyle !== 'roundGlasses' && app.hatStyle !== 'monocle' && pose.ballTuck < 0.5) {
    const hdTopRef = PH(v3(0, 0.5, 0));
    const htDx = hdTopRef.sx - hd.sx;
    const htDy = hdTopRef.sy - hd.sy;
    const htLen = Math.hypot(htDx, htDy);
    const hUx = htLen > 1.0 ? htDx / htLen : 0;
    const hUy = htLen > 1.0 ? htDy / htLen : -1;
    const hRx = -hUy;
    const hRy = hUx;
    const hatRot = Math.atan2(hRy, hRx);
    const crownDepth = Math.max(hd.depth, Math.max(eLB.depth, eRB.depth)) + 0.085;
    const hpt = (p: Projected, u: number, r: number): [number, number] => [
      p.sx + hRx * r + hUx * u,
      p.sy + hRy * r + hUy * u,
    ];

    if (app.hatStyle === 'headBow') {
      const hp = PH(v3(0.06, 0.44, -0.22));
      const bw = scale * 0.18;
      const bh = scale * 0.10;
      const traceBow = (c: CanvasRenderingContext2D, wingScale: number) => {
        const bws = bw * wingScale;
        const bhs = bh * wingScale;
        const [lx1, ly1] = hpt(hp, bhs, -bws);
        const [lx2, ly2] = hpt(hp, -bhs, -bws * 0.9);
        const [rx1, ry1] = hpt(hp, bhs, bws);
        const [rx2, ry2] = hpt(hp, -bhs, bws * 0.9);
        c.beginPath();
        c.moveTo(hp.sx, hp.sy); c.lineTo(lx1, ly1); c.lineTo(lx2, ly2); c.closePath();
        c.fill();
        c.beginPath();
        c.moveTo(hp.sx, hp.sy); c.lineTo(rx1, ry1); c.lineTo(rx2, ry2); c.closePath();
        c.fill();
      };
      primitives.push({
        depth: Math.max(hd.depth + 0.08, hp.depth + 0.04),
        drawBorder: (c, b) => {
          c.fillStyle = '#FFFFFF';
          c.beginPath();
          c.ellipse(hp.sx, hp.sy, scale * 0.19 + b, scale * 0.11 + b, hatRot, 0, Math.PI * 2);
          c.fill();
        },
        drawFill: (c) => {
          c.fillStyle = app.hatColor;
          traceBow(c, 1);
          c.fillStyle = blendHex(app.hatColor, '#FFFFFF', 0.35);
          c.beginPath();
          c.arc(hp.sx, hp.sy, scale * 0.05, 0, Math.PI * 2);
          c.fill();
        },
      });
    } else if (app.hatStyle === 'tinyCrown') {
      const cp = PH(v3(0.02, 0.47, 0));
      const cw = scale * 0.22;
      const chH = scale * 0.22;
      const traceCrown = (c: CanvasRenderingContext2D) => {
        const pts: [number, number][] = [
          hpt(cp, -chH * 0.35, -cw),
          hpt(cp, chH * 0.55, -cw * 1.05),
          hpt(cp, chH * 0.10, -cw * 0.42),
          hpt(cp, chH * 0.78, 0),
          hpt(cp, chH * 0.10, cw * 0.42),
          hpt(cp, chH * 0.55, cw * 1.05),
          hpt(cp, -chH * 0.35, cw),
        ];
        c.beginPath();
        c.moveTo(pts[0][0], pts[0][1]);
        for (let i = 1; i < pts.length; i++) c.lineTo(pts[i][0], pts[i][1]);
        c.closePath();
      };
      primitives.push({
        depth: Math.max(crownDepth, cp.depth + 0.04),
        drawBorder: (c, b) => {
          c.strokeStyle = '#FFFFFF';
          c.lineJoin = 'round';
          c.lineWidth = b * 2;
          traceCrown(c);
          c.stroke();
          c.fillStyle = '#FFFFFF';
          traceCrown(c);
          c.fill();
        },
        drawFill: (c) => {
          c.fillStyle = app.hatColor;
          traceCrown(c);
          c.fill();
          c.fillStyle = '#F04880';
          c.beginPath();
          c.arc(cp.sx, cp.sy, scale * 0.036, 0, Math.PI * 2);
          c.fill();
        },
      });
    } else if (app.hatStyle === 'beret') {
      const bp = PH(v3(-0.02, 0.45, 0.06));
      const rx = scale * 0.32;
      const ry = scale * 0.15;
      primitives.push({
        depth: Math.max(crownDepth, bp.depth + 0.04),
        drawBorder: (c, b) => {
          c.fillStyle = '#FFFFFF';
          c.beginPath();
          c.ellipse(bp.sx, bp.sy, rx + b, ry + b, hatRot, 0, Math.PI * 2);
          c.fill();
        },
        drawFill: (c) => {
          c.fillStyle = app.hatColor;
          c.beginPath();
          c.ellipse(bp.sx, bp.sy, rx, ry, hatRot, 0, Math.PI * 2);
          c.fill();
          const [sx, sy] = hpt(bp, ry * 0.7, 0);
          const [ex, ey] = hpt(bp, ry * 1.25, scale * 0.04);
          c.strokeStyle = contrastStroke(app.hatColor);
          c.lineCap = 'round';
          c.lineWidth = Math.max(1.6, scale * 0.04);
          c.beginPath();
          c.moveTo(sx, sy);
          c.lineTo(ex, ey);
          c.stroke();
        },
      });
    } else if (app.hatStyle === 'flowerClip') {
      const fp = PH(v3(0.10, 0.39, -0.26));
      const prR = scale * 0.082;
      primitives.push({
        depth: Math.max(hd.depth + 0.08, fp.depth + 0.04),
        drawBorder: (c, b) => { c.fillStyle = '#FFFFFF'; c.beginPath(); c.arc(fp.sx, fp.sy, prR * 2 + b, 0, Math.PI * 2); c.fill(); },
        drawFill: (c) => {
          c.fillStyle = app.hatColor;
          for (let k = 0; k < 5; k++) {
            const a = (k * Math.PI * 2) / 5 + hatRot;
            c.beginPath(); c.arc(fp.sx + Math.cos(a) * prR * 0.95, fp.sy + Math.sin(a) * prR * 0.95, prR, 0, Math.PI * 2); c.fill();
          }
          c.fillStyle = '#FAD440'; c.beginPath(); c.arc(fp.sx, fp.sy, prR * 0.65, 0, Math.PI * 2); c.fill();
        },
      });
    } else if (app.hatStyle === 'witchHat') {
      const wp = PH(v3(0, 0.44, 0));
      const brimRx = scale * 0.42; const brimRy = scale * 0.14; const cw = scale * 0.23; const cH = scale * 0.48;
      const [x0, y0] = hpt(wp, 0, -cw);
      const [x1, y1] = hpt(wp, cH, cw * 0.55);
      const [x2, y2] = hpt(wp, 0, cw);
      primitives.push({
        depth: Math.max(crownDepth, wp.depth + 0.04),
        drawBorder: (c, b) => {
          c.fillStyle = '#FFFFFF'; c.strokeStyle = '#FFFFFF'; c.lineJoin = 'round'; c.lineWidth = b * 1.8;
          c.beginPath(); c.ellipse(wp.sx, wp.sy, brimRx + b, brimRy + b, hatRot, 0, Math.PI * 2); c.fill();
          c.beginPath(); c.moveTo(x0, y0); c.lineTo(x1, y1); c.lineTo(x2, y2); c.closePath(); c.fill(); c.stroke();
        },
        drawFill: (c) => {
          c.fillStyle = app.hatColor;
          c.beginPath(); c.ellipse(wp.sx, wp.sy, brimRx, brimRy, hatRot, 0, Math.PI * 2); c.fill();
          c.beginPath(); c.moveTo(x0, y0); c.lineTo(x1, y1); c.lineTo(x2, y2); c.closePath(); c.fill();
          c.strokeStyle = '#F5C63E'; c.lineWidth = Math.max(1.8, scale * 0.055);
          c.beginPath(); c.moveTo(lerp(x0, x1, 0.14), lerp(y0, y1, 0.14)); c.lineTo(lerp(x2, x1, 0.14), lerp(y2, y1, 0.14)); c.stroke();
        },
      });
    } else if (app.hatStyle === 'halo') {
      const hp = PH(v3(0.02, 0.72, 0));
      const rx = scale * 0.27; const ry = scale * 0.088;
      primitives.push({
        depth: Math.max(crownDepth, hp.depth + 0.04),
        drawBorder: (c, b) => {
          c.strokeStyle = 'rgba(255, 246, 175, 0.6)'; c.lineWidth = b * 2.2;
          c.beginPath(); c.ellipse(hp.sx, hp.sy, rx, ry, hatRot, 0, Math.PI * 2); c.stroke();
        },
        drawFill: (c) => {
          c.strokeStyle = app.hatColor; c.lineWidth = Math.max(2.2, scale * 0.070);
          c.beginPath(); c.ellipse(hp.sx, hp.sy, rx, ry, hatRot, 0, Math.PI * 2); c.stroke();
          c.strokeStyle = 'rgba(255, 252, 224, 0.9)'; c.lineWidth = Math.max(1.0, scale * 0.026);
          c.beginPath(); c.ellipse(hp.sx, hp.sy, rx, ry, hatRot, 0, Math.PI * 2); c.stroke();
        },
      });
    } else if (app.hatStyle === 'headphones') {
      const cupL = PH(v3(0.02, 0.04, -0.46));
      const cupR = PH(v3(0.02, 0.04, 0.46));
      const archTop = PH(v3(0.02, 0.56, 0));
      const cupRad = scale * 0.175;
      primitives.push({
        depth: hd.depth + 0.068,
        drawBorder: (c, b) => {
          c.strokeStyle = '#FFFFFF'; c.lineCap = 'round'; c.lineWidth = scale * 0.08 + b * 1.4;
          c.beginPath(); c.moveTo(cupL.sx, cupL.sy); c.quadraticCurveTo(archTop.sx, archTop.sy, cupR.sx, cupR.sy); c.stroke();
        },
        drawFill: (c) => {
          c.strokeStyle = app.hatColor; c.lineCap = 'round'; c.lineWidth = scale * 0.075;
          c.beginPath(); c.moveTo(cupL.sx, cupL.sy); c.quadraticCurveTo(archTop.sx, archTop.sy, cupR.sx, cupR.sy); c.stroke();
        },
      });
      for (const cpt of [cupL, cupR]) {
        primitives.push({
          depth: cpt.depth + 0.072,
          drawBorder: (c, b) => { c.fillStyle = '#FFFFFF'; c.beginPath(); c.arc(cpt.sx, cpt.sy, cupRad + b, 0, Math.PI * 2); c.fill(); },
          drawFill: (c) => {
            c.fillStyle = app.hatColor; c.beginPath(); c.arc(cpt.sx, cpt.sy, cupRad, 0, Math.PI * 2); c.fill();
            c.fillStyle = blendHex(app.hatColor, '#FFFFFF', 0.35); c.beginPath(); c.arc(cpt.sx, cpt.sy, cupRad * 0.56, 0, Math.PI * 2); c.fill();
          },
        });
      }
    } else if (app.hatStyle === 'santaHat') {
      const sp = PH(v3(0.02, 0.44, 0));
      const bw = scale * 0.27;
      const [x0, y0] = hpt(sp, 0, -bw);
      const [x2, y2] = hpt(sp, 0, bw);
      const [tx, ty] = hpt(sp, scale * 0.36, scale * 0.28);
      const p0 = { sx: x0, sy: y0, depth: sp.depth };
      const p2 = { sx: x2, sy: y2, depth: sp.depth };
      const cuffR = scale * 0.085; const pomR = scale * 0.088;
      primitives.push({
        depth: Math.max(crownDepth, sp.depth + 0.04),
        drawBorder: (c, b) => {
          c.fillStyle = '#FFFFFF'; c.strokeStyle = '#FFFFFF'; c.lineJoin = 'round'; c.lineWidth = b * 1.8;
          c.beginPath(); c.moveTo(x0, y0); c.lineTo(tx, ty); c.lineTo(x2, y2); c.closePath(); c.fill(); c.stroke();
          drawCapsule(c, p0, p2, cuffR + b, cuffR + b, '#FFFFFF');
          c.beginPath(); c.arc(tx, ty, pomR + b, 0, Math.PI * 2); c.fill();
        },
        drawFill: (c) => {
          c.fillStyle = app.hatColor;
          c.beginPath(); c.moveTo(x0, y0); c.lineTo(tx, ty); c.lineTo(x2, y2); c.closePath(); c.fill();
          drawCapsule(c, p0, p2, cuffR, cuffR, '#FCFCFF');
          c.fillStyle = '#FCFCFF'; c.beginPath(); c.arc(tx, ty, pomR, 0, Math.PI * 2); c.fill();
        },
      });
    } else if (app.hatStyle === 'pumpkinHat') {
      const pp = PH(v3(0.02, 0.44, 0));
      const rx = scale * 0.27; const ry = scale * 0.19;
      primitives.push({
        depth: Math.max(crownDepth, pp.depth + 0.04),
        drawBorder: (c, b) => { c.fillStyle = '#FFFFFF'; c.beginPath(); c.ellipse(pp.sx, pp.sy, rx + b, ry + b, hatRot, 0, Math.PI * 2); c.fill(); },
        drawFill: (c) => {
          c.save(); c.translate(pp.sx, pp.sy); c.rotate(hatRot);
          c.fillStyle = app.hatColor; c.beginPath(); c.ellipse(0, 0, rx, ry, 0, 0, Math.PI * 2); c.fill();
          c.strokeStyle = adjustHexBrightness(app.hatColor, 0.72); c.lineWidth = Math.max(1.3, scale * 0.03);
          c.beginPath(); c.ellipse(0, 0, rx * 0.45, ry * 0.96, 0, 0, Math.PI * 2); c.stroke();
          c.strokeStyle = '#488838'; c.lineCap = 'round'; c.lineWidth = Math.max(2.2, scale * 0.065);
          c.beginPath(); c.moveTo(0, -ry * 0.85); c.lineTo(scale * 0.05, -ry * 1.45); c.stroke();
          c.restore();
        },
      });
    } else if (app.hatStyle === 'strawHat') {
      const sp = PH(v3(0.02, 0.44, 0));
      const brimRx = scale * 0.44; const brimRy = scale * 0.14; const crRx = scale * 0.28; const crRy = scale * 0.16;
      const straw = blendHex(app.hatColor, '#F2D484', 0.55);
      primitives.push({
        depth: Math.max(crownDepth, sp.depth + 0.04),
        drawBorder: (c, b) => {
          c.save(); c.translate(sp.sx, sp.sy); c.rotate(hatRot);
          c.fillStyle = '#FFFFFF';
          c.beginPath(); c.ellipse(0, 0, brimRx + b, brimRy + b, 0, 0, Math.PI * 2); c.fill();
          c.beginPath(); c.ellipse(0, -crRy * 0.6, crRx + b, crRy + b, 0, 0, Math.PI * 2); c.fill();
          c.restore();
        },
        drawFill: (c) => {
          c.save(); c.translate(sp.sx, sp.sy); c.rotate(hatRot);
          c.fillStyle = straw;
          c.beginPath(); c.ellipse(0, 0, brimRx, brimRy, 0, 0, Math.PI * 2); c.fill();
          c.beginPath(); c.ellipse(0, -crRy * 0.6, crRx, crRy * 0.85, 0, 0, Math.PI * 2); c.fill();
          c.strokeStyle = app.hatColor; c.lineWidth = Math.max(2, scale * 0.052);
          c.beginPath(); c.ellipse(0, -crRy * 0.3, crRx * 0.96, crRy * 0.4, 0, 0, Math.PI); c.stroke();
          c.restore();
        },
      });
    } else if (app.hatStyle === 'bunnyEars') {
      for (const sideZ of [-0.16, 0.16]) {
        const earB = PH(v3(-0.04, 0.42, sideZ));
        const earT = { sx: earB.sx + hUx * scale * 0.48 + hRx * sideZ * scale * 0.35, sy: earB.sy + hUy * scale * 0.48 + hRy * sideZ * scale * 0.35, depth: earB.depth };
        const erW = scale * 0.092;
        primitives.push({
          depth: Math.max(hd.depth + 0.07, earB.depth + 0.03),
          drawBorder: (c, b) => drawCapsule(c, earB, earT, erW + b, erW * 0.85 + b, '#FFFFFF'),
          drawFill: (c) => {
            drawCapsule(c, earB, earT, erW, erW * 0.85, app.hatColor);
            const innerB = { sx: lerp(earB.sx, earT.sx, 0.18), sy: lerp(earB.sy, earT.sy, 0.18), depth: earB.depth };
            const innerT = { sx: lerp(earB.sx, earT.sx, 0.84), sy: lerp(earB.sy, earT.sy, 0.84), depth: earB.depth };
            drawCapsule(c, innerB, innerT, erW * 0.45, erW * 0.38, '#F8AEC6');
          },
        });
      }
    }
  }

  primitives.sort((a, b) => a.depth - b.depth);
  for (const prim of primitives) prim.drawBorder(ctx, borderPx);
  for (const prim of primitives) prim.drawFill(ctx);

  if (pose.swipeHint !== 'none') {
    ctx.save();
    ctx.lineCap = 'round';
    ctx.lineWidth = Math.max(1.8, scale * 0.042);
    const drawLines = (pt: Projected, dir: number) => {
      ctx.strokeStyle = 'rgba(24,24,26,0.56)';
      for (let i = -1; i <= 1; i++) {
        ctx.beginPath();
        ctx.moveTo(pt.sx + dir * scale * 0.18, pt.sy + i * scale * 0.11);
        ctx.lineTo(pt.sx + dir * scale * 0.42, pt.sy + i * scale * 0.18);
        ctx.stroke();
      }
      if (pose.strikePawScale > 1.15) {
        ctx.strokeStyle = 'rgba(236,192,52,0.68)';
        ctx.beginPath();
        ctx.arc(pt.sx, pt.sy, scale * 0.24, dir < 0 ? 1.9 : -1.2, dir < 0 ? 4.3 : 1.2);
        ctx.stroke();
      }
    };
    if (pose.swipeHint === 'left' || pose.swipeHint === 'both') drawLines(flP, -1);
    if (pose.swipeHint === 'right' || pose.swipeHint === 'both') drawLines(frP, 1);
    ctx.restore();
  }

  if (pose.meowBubbleAlpha > 0.05) {
    ctx.save();
    ctx.globalAlpha = clamp(pose.meowBubbleAlpha);
    const bx = hd.sx - scale * 0.25;
    const by = hd.sy - scale * 1.12;
    const bw = scale * 1.34;
    const bh = scale * 0.54;
    ctx.fillStyle = '#FFFFFF';
    ctx.strokeStyle = '#18181A';
    ctx.lineWidth = Math.max(1.5, scale * 0.038);
    for (const [ox, oy, rr] of [
      [scale * 0.16, scale * 0.50, scale * 0.048],
      [scale * 0.08, scale * 0.36, scale * 0.072],
    ]) {
      ctx.beginPath();
      ctx.arc(bx + ox, by + oy, rr, 0, Math.PI * 2);
      ctx.fill();
      ctx.stroke();
    }
    ctx.beginPath();
    ctx.roundRect(bx - bw * 0.5, by - bh * 0.5, bw, bh, bh * 0.5);
    ctx.fill();
    ctx.stroke();
    ctx.fillStyle = '#18181A';
    ctx.font = `800 ${Math.max(9, Math.round(scale * 0.26))}px Inter, system-ui, sans-serif`;
    ctx.textAlign = 'center';
    ctx.textBaseline = 'middle';
    ctx.fillText('MEOW!', bx, by + scale * 0.015);
    ctx.restore();
  }

  if (pose.sleepZAlpha > 0.05) {
    ctx.save();
    const tZ = pose.sleepZProgress;
    ctx.fillStyle = '#3B3B40';
    ctx.textAlign = 'center';
    for (let i = 0; i < 2; i++) {
      const pZ = (tZ + i * 0.5) % 1;
      ctx.globalAlpha = clamp(pose.sleepZAlpha * Math.sin(pZ * Math.PI));
      const zx = hd.sx + scale * (0.26 + i * 0.15 + pZ * 0.16);
      const zy = hd.sy - scale * (0.54 + pZ * 0.44);
      ctx.font = `700 ${Math.max(9, Math.round(scale * (0.23 - i * 0.04)))}px Inter, sans-serif`;
      ctx.fillText('Z', zx, zy);
    }
    ctx.restore();
  }

  if (pose.purrProgress >= 0) {
    ctx.save();
    const pp = pose.purrProgress;
    ctx.strokeStyle = 'rgba(0,0,0,0.30)';
    ctx.lineCap = 'round';
    ctx.lineWidth = Math.max(1.5, scale * 0.034);
    for (const side of [-1, 1]) {
      for (let b = 0; b < 2; b++) {
        const rx = hd.sx + side * scale * (0.72 + b * 0.16);
        const ry = hd.sy + scale * 0.25;
        ctx.beginPath();
        ctx.arc(rx, ry, scale * (0.32 + b * 0.12), side > 0 ? -0.45 : Math.PI - 0.45, side > 0 ? 0.45 : Math.PI + 0.45);
        ctx.stroke();
      }
    }
    const hearts = [
      { ox: -0.58, delay: 0.05 },
      { ox: 0.54, delay: 0.28 },
      { ox: 0.12, delay: 0.52 },
    ];
    for (const h of hearts) {
      const hp = clamp((pp - h.delay) / 0.55);
      if (hp <= 0 || hp >= 1) continue;
      ctx.globalAlpha = Math.sin(hp * Math.PI);
      const hx = hd.sx + h.ox * scale;
      const hy = hd.sy - scale * (0.70 + hp * 0.56);
      const hs = scale * 0.14;
      ctx.fillStyle = '#F2B830';
      ctx.beginPath();
      ctx.moveTo(hx, hy + hs * 0.65);
      ctx.bezierCurveTo(hx - hs * 1.1, hy - hs * 0.1, hx - hs * 0.55, hy - hs * 0.9, hx, hy - hs * 0.25);
      ctx.bezierCurveTo(hx + hs * 0.55, hy - hs * 0.9, hx + hs * 1.1, hy - hs * 0.1, hx, hy + hs * 0.65);
      ctx.fill();
    }
    ctx.restore();
  }

  if (pose.dizzyProgress >= 0) {
    ctx.save();
    const dp = pose.dizzyProgress;
    const starCount = 4;
    for (let i = 0; i < starCount; i++) {
      const ang = dp * Math.PI * 10 + (i / starCount) * Math.PI * 2;
      const sx = hd.sx + Math.cos(ang) * scale * 0.46;
      const sy = hd.sy - scale * 0.50 + Math.sin(ang) * scale * 0.12;
      const r = scale * 0.088;
      ctx.fillStyle = '#F2B830';
      ctx.beginPath();
      for (let k = 0; k < 8; k++) {
        const rr = k % 2 === 0 ? r : r * 0.36;
        const a = (k * Math.PI) / 4;
        if (k === 0) ctx.moveTo(sx + Math.cos(a) * rr, sy + Math.sin(a) * rr);
        else ctx.lineTo(sx + Math.cos(a) * rr, sy + Math.sin(a) * rr);
      }
      ctx.closePath();
      ctx.fill();
    }
    ctx.restore();
  }

  if (app.auraStyle !== 'none') {
    const auraT = performance.now() * 0.001;
    ctx.save();
    if (app.auraStyle === 'sparkleStars') {
      for (let i = 0; i < 3; i++) {
        const ang = auraT * 1.9 + i * 2.094;
        const sx = hd.sx + Math.cos(ang) * scale * 0.72;
        const sy = hd.sy - scale * 0.62 + Math.sin(ang * 1.4) * scale * 0.16;
        const sr = scale * (0.075 + 0.025 * Math.sin(auraT * 4 + i));
        ctx.fillStyle = i % 2 === 0 ? 'rgba(248, 206, 68, 0.9)' : app.hatColor;
        ctx.beginPath();
        for (let k = 0; k < 8; k++) {
          const rr = k % 2 === 0 ? sr : sr * 0.34;
          const a = (k * Math.PI) / 4;
          if (k === 0) ctx.moveTo(sx + Math.cos(a) * rr, sy + Math.sin(a) * rr);
          else ctx.lineTo(sx + Math.cos(a) * rr, sy + Math.sin(a) * rr);
        }
        ctx.closePath(); ctx.fill();
      }
    } else if (app.auraStyle === 'sleepyMoon') {
      const mx = hd.sx - scale * 0.62;
      const my = hd.sy - scale * 0.85 + Math.sin(auraT * 2.1) * scale * 0.06;
      const mr = scale * 0.16;
      ctx.fillStyle = 'rgba(248, 212, 82, 0.92)';
      ctx.beginPath(); ctx.arc(mx, my, mr, 0, Math.PI * 2); ctx.fill();
      ctx.fillStyle = '#EFEFEF';
      ctx.beginPath(); ctx.arc(mx + mr * 0.5, my - mr * 0.23, mr * 0.85, 0, Math.PI * 2); ctx.fill();
    } else if (app.auraStyle === 'rainCloud') {
      const cxC = hd.sx + scale * 0.05;
      const cyC = hd.sy - scale * 1.05 + Math.sin(auraT * 2.2) * scale * 0.04;
      ctx.fillStyle = 'rgba(214, 228, 246, 0.9)';
      ctx.beginPath(); ctx.ellipse(cxC, cyC, scale * 0.28, scale * 0.11, 0, 0, Math.PI * 2); ctx.fill();
      ctx.beginPath(); ctx.ellipse(cxC - scale * 0.04, cyC - scale * 0.09, scale * 0.14, scale * 0.11, 0, 0, Math.PI * 2); ctx.fill();
      ctx.beginPath(); ctx.ellipse(cxC + scale * 0.10, cyC - scale * 0.07, scale * 0.12, scale * 0.09, 0, 0, Math.PI * 2); ctx.fill();
      ctx.strokeStyle = 'rgba(96, 178, 244, 0.82)'; ctx.lineCap = 'round'; ctx.lineWidth = Math.max(1.3, scale * 0.036);
      for (const d of [-1, 0, 1]) {
        const dropF = (auraT * 1.8 + (d + 1) * 0.33) % 1;
        const dx = cxC + d * scale * 0.14;
        const dy = cyC + scale * (0.14 + dropF * 0.24);
        ctx.beginPath(); ctx.moveTo(dx, dy); ctx.lineTo(dx - scale * 0.03, dy + scale * 0.08); ctx.stroke();
      }
    } else if (app.auraStyle === 'loveHearts') {
      for (let i = 0; i < 2; i++) {
        const pH = (auraT * 0.85 + i * 0.5) % 1;
        ctx.globalAlpha = Math.sin(pH * Math.PI) * 0.86;
        const hx = hd.sx + (i === 0 ? -0.52 : 0.52) * scale;
        const hy = hd.sy - scale * (0.58 + pH * 0.42);
        const hs = scale * 0.12;
        ctx.fillStyle = '#F46C98';
        ctx.beginPath();
        ctx.moveTo(hx, hy + hs * 0.65);
        ctx.bezierCurveTo(hx - hs * 1.1, hy - hs * 0.1, hx - hs * 0.55, hy - hs * 0.9, hx, hy - hs * 0.25);
        ctx.bezierCurveTo(hx + hs * 0.55, hy - hs * 0.9, hx + hs * 1.1, hy - hs * 0.1, hx, hy + hs * 0.65);
        ctx.fill();
      }
    } else if (app.auraStyle === 'autumnLeaves') {
      for (let i = 0; i < 3; i++) {
        const pL = (auraT * 0.72 + i * 0.33) % 1;
        ctx.globalAlpha = Math.sin(pL * Math.PI) * 0.86;
        const lx = hd.sx + Math.sin(auraT * 2.5 + i * 2) * scale * 0.52;
        const ly = hd.sy - scale * (0.98 - pL * 0.75);
        ctx.fillStyle = i === 0 ? '#EA7C30' : (i === 1 ? '#D64838' : '#F0B234');
        ctx.beginPath(); ctx.ellipse(lx, ly, scale * 0.08, scale * 0.05, pL * 3, 0, Math.PI * 2); ctx.fill();
      }
    }
    ctx.restore();
  }

  if (showBones) {
    const brow = P(pose.browMid);
    const drawBone = (a: Projected, b: Projected, color: string) => {
      ctx.strokeStyle = color;
      ctx.lineWidth = Math.max(1.5, scale * 0.032);
      ctx.beginPath();
      ctx.moveTo(a.sx, a.sy);
      ctx.lineTo(b.sx, b.sy);
      ctx.stroke();
    };
    const drawJoint = (pt: Projected, color: string) => {
      ctx.fillStyle = color;
      ctx.beginPath();
      ctx.arc(pt.sx, pt.sy, Math.max(2.5, scale * 0.05), 0, Math.PI * 2);
      ctx.fill();
    };

    ctx.save();
    drawBone(pel, mid, '#F5C542');
    drawBone(mid, ch, '#F5C542');
    drawBone(ch, nk, '#F5C542');
    drawBone(nk, hd, '#F5C542');

    drawBone(hd, brow, '#60E880');
    drawBone(brow, eLT, '#60E880');
    drawBone(brow, eRT, '#60E880');
    drawBone(eLT, hd, '#60E880');
    drawBone(eRT, hd, '#60E880');

    drawBone(ch, flS, '#44D4EC');
    drawBone(flS, flE, '#44D4EC');
    drawBone(flE, flP, '#44D4EC');
    drawBone(ch, frS, '#5698FF');
    drawBone(frS, frE, '#5698FF');
    drawBone(frE, frP, '#5698FF');

    drawBone(pel, blH, '#FF6B8B');
    drawBone(blH, blK, '#FF6B8B');
    drawBone(blK, blHk, '#FF6B8B');
    drawBone(blHk, blP, '#FF6B8B');
    drawBone(pel, brH, '#FF9B6A');
    drawBone(brH, brK, '#FF9B6A');
    drawBone(brK, brHk, '#FF9B6A');
    drawBone(brHk, brP, '#FF9B6A');

    drawBone(pel, tailP[0], '#B378FF');
    for (let i = 0; i < tailP.length - 1; i++) {
      drawBone(tailP[i], tailP[i + 1], i < 3 ? '#B378FF' : '#D8B8FF');
    }

    for (const pt of [pel, mid, ch, nk, hd]) drawJoint(pt, '#F5C542');
    for (const pt of [brow, eLT, eRT]) drawJoint(pt, '#60E880');
    for (const pt of [flS, flE, flP]) drawJoint(pt, '#44D4EC');
    for (const pt of [frS, frE, frP]) drawJoint(pt, '#5698FF');
    for (const pt of [blH, blK, blHk, blP]) drawJoint(pt, '#FF6B8B');
    for (const pt of [brH, brK, brHk, brP]) drawJoint(pt, '#FF9B6A');
    tailP.forEach((pt, idx) => drawJoint(pt, idx < 4 ? '#B378FF' : '#D8B8FF'));
    ctx.restore();
  }
}

export function drawTrailParticles(ctx: CanvasRenderingContext2D, style: TrailStyle, particles: TrailParticle[], accentColor: string): void {
  if (style === 'none' || particles.length === 0) return;
  for (const pt of particles) {
    const t = clamp(pt.age / Math.max(0.05, pt.life));
    const alpha = Math.sin((1 - t) * Math.PI * 0.5) * 0.82;
    if (alpha <= 0.02) continue;
    const r = pt.scale * (1 - t * 0.3);
    ctx.save();
    ctx.globalAlpha = alpha;
    if (style === 'pawPrints') {
      ctx.translate(pt.x, pt.y);
      ctx.rotate((pt.angle * Math.PI) / 180);
      ctx.fillStyle = '#38383E';
      ctx.beginPath(); ctx.ellipse(0, r * 0.15, r * 0.55, r * 0.42, 0, 0, Math.PI * 2); ctx.fill();
      for (const d of [-1, 0, 1]) {
        ctx.beginPath(); ctx.ellipse(d * r * 0.45, -r * 0.52 + Math.abs(d) * r * 0.14, r * 0.18, r * 0.20, 0, 0, Math.PI * 2); ctx.fill();
      }
    } else if (style === 'sparkles') {
      ctx.fillStyle = pt.seed % 2 === 0 ? '#F6C83E' : accentColor;
      ctx.beginPath();
      for (let k = 0; k < 8; k++) {
        const rr = k % 2 === 0 ? r * 1.1 : r * 0.32;
        const a = (k * Math.PI) / 4 + pt.angle * 0.02;
        if (k === 0) ctx.moveTo(pt.x + Math.cos(a) * rr, pt.y + Math.sin(a) * rr);
        else ctx.lineTo(pt.x + Math.cos(a) * rr, pt.y + Math.sin(a) * rr);
      }
      ctx.closePath(); ctx.fill();
    } else if (style === 'hearts') {
      ctx.fillStyle = pt.seed % 2 === 0 ? '#F27098' : '#F6B848';
      ctx.beginPath();
      ctx.moveTo(pt.x, pt.y + r * 0.8);
      ctx.bezierCurveTo(pt.x - r * 1.15, pt.y - r * 0.05, pt.x - r * 0.55, pt.y - r * 0.9, pt.x, pt.y - r * 0.22);
      ctx.bezierCurveTo(pt.x + r * 0.55, pt.y - r * 0.9, pt.x + r * 1.15, pt.y - r * 0.05, pt.x, pt.y + r * 0.8);
      ctx.fill();
    } else if (style === 'blossoms') {
      ctx.fillStyle = '#FAB6CE';
      for (let k = 0; k < 5; k++) {
        const a = (k * Math.PI * 2) / 5 + pt.seed * 0.4;
        ctx.beginPath(); ctx.arc(pt.x + Math.cos(a) * r * 0.65, pt.y + Math.sin(a) * r * 0.65, r * 0.42, 0, Math.PI * 2); ctx.fill();
      }
      ctx.fillStyle = '#FCE06C';
      ctx.beginPath(); ctx.arc(pt.x, pt.y, r * 0.28, 0, Math.PI * 2); ctx.fill();
    }
    ctx.restore();
  }
}

export function drawToyProp(ctx: CanvasRenderingContext2D, toy: ToyType | 'treat', x: number, y: number, scale: number, animAngle: number): void {
  ctx.save();
  if (toy === 'treat') {
    ctx.fillStyle = 'rgba(0,0,0,0.14)';
    ctx.beginPath(); ctx.ellipse(x, y + 10 * scale, 14 * scale, 4.5 * scale, 0, 0, Math.PI * 2); ctx.fill();
    ctx.translate(x, y);
    ctx.fillStyle = '#EC7A3E'; ctx.strokeStyle = '#FFFFFF'; ctx.lineWidth = 2 * scale;
    ctx.beginPath(); ctx.moveTo(-9 * scale, 0); ctx.lineTo(-18 * scale, -7 * scale); ctx.lineTo(-18 * scale, 7 * scale); ctx.closePath(); ctx.fill(); ctx.stroke();
    ctx.fillStyle = '#F69852';
    ctx.beginPath(); ctx.ellipse(scale, 0, 12 * scale, 8 * scale, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    ctx.fillStyle = '#221812'; ctx.beginPath(); ctx.arc(6.5 * scale, -1.5 * scale, 1.6 * scale, 0, Math.PI * 2); ctx.fill();
  } else if (toy === 'laser') {
    ctx.fillStyle = 'rgba(255, 48, 56, 0.35)'; ctx.beginPath(); ctx.arc(x, y, 12 * scale, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = '#FF3E44'; ctx.beginPath(); ctx.arc(x, y, 6 * scale, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = 'rgba(255, 232, 232, 0.9)'; ctx.beginPath(); ctx.arc(x - 1.2 * scale, y - 1.2 * scale, 2.5 * scale, 0, Math.PI * 2); ctx.fill();
  } else if (toy === 'feather') {
    ctx.translate(x, y);
    ctx.rotate(Math.sin(animAngle) * 0.32);
    ctx.strokeStyle = '#94704A'; ctx.lineCap = 'round'; ctx.lineWidth = 2.5 * scale;
    ctx.beginPath(); ctx.moveTo(16 * scale, -44 * scale); ctx.lineTo(4 * scale, -18 * scale); ctx.stroke();
    ctx.strokeStyle = 'rgba(90,90,96,0.72)'; ctx.lineWidth = 1.4 * scale;
    ctx.beginPath(); ctx.moveTo(4 * scale, -18 * scale); ctx.quadraticCurveTo(0, -9 * scale, 0, 0); ctx.stroke();
    ctx.fillStyle = '#58C6E0'; ctx.beginPath(); ctx.ellipse(-5 * scale, 1 * scale, 8 * scale, 4 * scale, 0, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = '#F26C98'; ctx.beginPath(); ctx.ellipse(0, -2.5 * scale, 9 * scale, 4.5 * scale, 0, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = '#FACE48'; ctx.beginPath(); ctx.ellipse(4.5 * scale, 1.5 * scale, 7.5 * scale, 3.5 * scale, 0, 0, Math.PI * 2); ctx.fill();
  } else if (toy === 'cardboardBox') {
    drawCardboardBox(ctx, x, y, scale, true);
    drawCardboardBox(ctx, x, y, scale, false);
  } else if (toy === 'butterfly') {
    ctx.translate(x, y);
    const flap = 0.35 + 0.65 * Math.abs(Math.cos(animAngle));
    ctx.fillStyle = 'rgba(0,0,0,0.10)'; ctx.beginPath(); ctx.ellipse(0, 18 * scale, 12 * scale, 3.5 * scale, 0, 0, Math.PI * 2); ctx.fill();
    const wW = 11 * scale * flap;
    ctx.strokeStyle = '#FFFFFF'; ctx.lineWidth = 1.8 * scale;
    ctx.fillStyle = '#74B2FA';
    ctx.beginPath(); ctx.ellipse(-wW * 0.55 - 1.5 * scale, -4 * scale, wW * 0.6 + 1.5 * scale, 6 * scale, -0.3, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    ctx.beginPath(); ctx.ellipse(wW * 0.55 + 1.5 * scale, -4 * scale, wW * 0.6 + 1.5 * scale, 6 * scale, 0.3, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    ctx.fillStyle = '#F6C648';
    ctx.beginPath(); ctx.ellipse(-wW * 0.4 - 1 * scale, 4 * scale, wW * 0.42 + 1 * scale, 4.5 * scale, 0.3, 0, Math.PI * 2); ctx.fill();
    ctx.beginPath(); ctx.ellipse(wW * 0.4 + 1 * scale, 4 * scale, wW * 0.42 + 1 * scale, 4.5 * scale, -0.3, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = '#28262E'; ctx.beginPath(); ctx.ellipse(0, 0, 2.5 * scale, 8 * scale, 0, 0, Math.PI * 2); ctx.fill();
  } else if (toy === 'paperPlane') {
    ctx.translate(x, y);
    ctx.rotate(animAngle);
    ctx.strokeStyle = '#4884D6'; ctx.lineWidth = 1.8 * scale; ctx.lineJoin = 'round';
    ctx.fillStyle = '#FAFAFC';
    ctx.beginPath(); ctx.moveTo(18 * scale, 0); ctx.lineTo(-14 * scale, -11 * scale); ctx.lineTo(-7 * scale, -2 * scale); ctx.closePath(); ctx.fill(); ctx.stroke();
    ctx.fillStyle = '#D4E0F0';
    ctx.beginPath(); ctx.moveTo(18 * scale, 0); ctx.lineTo(-7 * scale, -2 * scale); ctx.lineTo(-9 * scale, 4 * scale); ctx.lineTo(-7 * scale, 2 * scale); ctx.closePath(); ctx.fill();
    ctx.fillStyle = '#FAFAFC';
    ctx.beginPath(); ctx.moveTo(18 * scale, 0); ctx.lineTo(-7 * scale, 2 * scale); ctx.lineTo(-14 * scale, 11 * scale); ctx.closePath(); ctx.fill(); ctx.stroke();
  } else if (toy === 'scratchPost') {
    ctx.fillStyle = 'rgba(0,0,0,0.12)'; ctx.beginPath(); ctx.ellipse(x, y + 18 * scale, 26 * scale, 8 * scale, 0, 0, Math.PI * 2); ctx.fill();
    ctx.strokeStyle = '#FFFFFF'; ctx.lineWidth = 2 * scale;
    ctx.fillStyle = '#E4BA84'; ctx.beginPath(); ctx.ellipse(x, y + 14 * scale, 22 * scale, 9 * scale, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    ctx.fillStyle = '#D4A662'; ctx.fillRect(x - 7 * scale, y - 42 * scale, 14 * scale, 52 * scale); ctx.strokeRect(x - 7 * scale, y - 42 * scale, 14 * scale, 52 * scale);
    ctx.strokeStyle = '#A4783E'; ctx.lineWidth = 1.4 * scale;
    for (let ry = -34; ry <= 4; ry += 7) { ctx.beginPath(); ctx.moveTo(x - 6 * scale, y + ry * scale); ctx.lineTo(x + 6 * scale, y + (ry + 3) * scale); ctx.stroke(); }
    ctx.strokeStyle = '#FFFFFF'; ctx.lineWidth = 2 * scale;
    ctx.fillStyle = '#F2CE98'; ctx.beginPath(); ctx.ellipse(x, y - 42 * scale, 16 * scale, 6 * scale, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    ctx.strokeStyle = '#A4783E'; ctx.beginPath(); ctx.moveTo(x + 12 * scale, y - 40 * scale); ctx.lineTo(x + 16 * scale, y - 22 * scale); ctx.stroke();
    ctx.fillStyle = '#F07092'; ctx.beginPath(); ctx.arc(x + 16.5 * scale, y - 20 * scale, 4.5 * scale, 0, Math.PI * 2); ctx.fill();
  } else if (toy === 'foodBowl') {
    ctx.fillStyle = 'rgba(0,0,0,0.12)'; ctx.beginPath(); ctx.ellipse(x, y + 14 * scale, 26 * scale, 8 * scale, 0, 0, Math.PI * 2); ctx.fill();
    ctx.strokeStyle = '#FFFFFF'; ctx.lineWidth = 2 * scale; ctx.fillStyle = '#F086A2';
    ctx.beginPath(); ctx.ellipse(x - 12 * scale, y + 4 * scale, 12 * scale, 9 * scale, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    ctx.beginPath(); ctx.ellipse(x + 12 * scale, y + 4 * scale, 12 * scale, 9 * scale, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    ctx.fillStyle = '#94562C'; ctx.beginPath(); ctx.ellipse(x - 12 * scale, y + 3 * scale, 8 * scale, 5 * scale, 0, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = '#C47E44'; ctx.beginPath(); ctx.ellipse(x - 13 * scale, y + 1 * scale, 3 * scale, 2 * scale, 0, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = '#76D4F6'; ctx.beginPath(); ctx.ellipse(x + 12 * scale, y + 3 * scale, 8 * scale, 5 * scale, 0, 0, Math.PI * 2); ctx.fill();
  }
  ctx.restore();
}

export function drawCardboardBox(ctx: CanvasRenderingContext2D, x: number, y: number, scale: number, backWall: boolean): void {
  const w = 58 * scale;
  const h = 34 * scale;
  ctx.save();
  if (backWall) {
    ctx.fillStyle = 'rgba(0,0,0,0.13)';
    ctx.beginPath(); ctx.ellipse(x, y + h * 0.52, w * 0.56, h * 0.22, 0, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = '#A47646'; ctx.strokeStyle = '#FFFFFF'; ctx.lineWidth = 2.2 * scale;
    ctx.fillRect(x - w * 0.5, y - h * 0.5, w, h * 0.85); ctx.strokeRect(x - w * 0.5, y - h * 0.5, w, h * 0.85);
  } else {
    ctx.fillStyle = '#DAAA72'; ctx.strokeStyle = '#A47646'; ctx.lineWidth = 1.5 * scale;
    ctx.fillRect(x - w * 0.5, y - h * 0.12, w, h * 0.68); ctx.strokeRect(x - w * 0.5, y - h * 0.12, w, h * 0.68);
    ctx.fillStyle = '#E8BC86';
    ctx.beginPath(); ctx.moveTo(x - w * 0.5, y - h * 0.12); ctx.lineTo(x - w * 0.62, y + h * 0.08); ctx.lineTo(x - w * 0.12, y + h * 0.08); ctx.lineTo(x, y - h * 0.12); ctx.closePath(); ctx.fill(); ctx.stroke();
    ctx.beginPath(); ctx.moveTo(x, y - h * 0.12); ctx.lineTo(x + w * 0.12, y + h * 0.08); ctx.lineTo(x + w * 0.62, y + h * 0.08); ctx.lineTo(x + w * 0.5, y - h * 0.12); ctx.closePath(); ctx.fill(); ctx.stroke();
  }
  ctx.restore();
}
