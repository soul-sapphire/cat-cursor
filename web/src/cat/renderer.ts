import { CatAppearance, CatPose, CatSkin, Vec3, createBreedAppearance } from './types';
import { add3, clamp, lerp, lerp3, rotateX, rotateY, rotateZ, v3 } from './rig';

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
  const PH = (localPt: Vec3) => {
    let q = rotateZ(localPt, pose.headPitch);
    q = rotateY(q, pose.headYaw);
    q = rotateX(q, pose.headRoll);
    const pivot = { x: 0, y: 0.52, z: 0 };
    const wp = add3(pose.head, q);
    let bq = rotateZ({ x: wp.x - pivot.x, y: wp.y - pivot.y, z: wp.z - pivot.z }, pose.bodyPitch);
    bq = rotateX(bq, pose.bodyRoll);
    return P(add3(bq, pivot));
  };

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
      else if (app.pattern === 'tuxedo' && i === 5) segColor = furSec;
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
        const lowerBase = sockFront ? app.sockColor : (app.pattern === 'siamesePoint' ? furSec : furMain);
        if (sockFront) {
          const midPt = { sx: lerp(e.sx, p.sx, 0.35), sy: lerp(e.sy, p.sy, 0.35), depth: lerp(e.depth, p.depth, 0.35) };
          const smR = lerp(lowerR, pawR, 0.35);
          drawCapsule(c, e, midPt, lowerR, smR, furMain);
          drawCapsule(c, midPt, p, smR * 1.04, pawR, lowerBase);
          if (stripedSock) {
            c.strokeStyle = contrastStroke(app.sockColor);
            c.lineCap = 'round';
            c.lineWidth = Math.max(1.3, scale * 0.038);
            c.beginPath();
            c.moveTo(midPt.sx - smR * 0.72, midPt.sy);
            c.lineTo(midPt.sx + smR * 0.72, midPt.sy);
            c.stroke();
          }
        } else {
          drawCapsule(c, e, p, lowerR, pawR, lowerBase);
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
      } else if (app.pattern === 'bengalSpots') {
        c.fillStyle = blendHex(furMain, furSec, 0.38); c.strokeStyle = furSec; c.lineWidth = Math.max(1.3, scale * 0.036);
        for (const [f, off] of [[0.25, -0.26], [0.65, 0.24]] as const) {
          const sx = lerp(pel.sx, mid.sx, f) + midR * off; const sy = lerp(pel.sy, mid.sy, f) - midR * 0.14;
          c.beginPath(); c.ellipse(sx, sy, midR * 0.25, midR * 0.21, 0, 0, Math.PI * 2); c.fill(); c.stroke();
        }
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
      } else if (app.pattern === 'bengalSpots') {
        c.fillStyle = blendHex(furMain, furSec, 0.38); c.strokeStyle = furSec; c.lineWidth = Math.max(1.3, scale * 0.036);
        c.beginPath(); c.ellipse(ch.sx, ch.sy - chR * 0.08, chR * 0.27, chR * 0.21, 0, 0, Math.PI * 2); c.fill(); c.stroke();
        if (chFwd.z * COS_P > -0.2 && pose.ballTuck < 0.5) {
          const belly = P({ x: pose.chest.x + 0.14, y: pose.chest.y - 0.16, z: pose.chest.z });
          c.save(); c.globalAlpha = 0.7; c.fillStyle = furPatch;
          c.beginPath(); c.ellipse(belly.sx, belly.sy, scale * 0.16, scale * 0.18, 0, 0, Math.PI * 2); c.fill(); c.restore();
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

  // Cute Dresses & Outfits
  if (app.dressStyle !== 'none' && pose.ballTuck < 0.5) {
    const waist = P(lerp3(pose.pelvis, pose.midSpine, 0.35));
    const chestTop = P(lerp3(pose.chest, pose.neck, 0.18));
    const dc = app.dressColor;
    const dt = app.dressTrimColor;

    if (app.dressStyle === 'cozySweater' || app.dressStyle === 'sailorSuit') {
      const wR = midR * 1.12; const cR = chR * 1.10;
      primitives.push({
        depth: (waist.depth + chestTop.depth) * 0.5 + 0.032,
        drawBorder: (c, b) => drawCapsule(c, waist, chestTop, wR + b, cR + b, '#FFFFFF'),
        drawFill: (c) => {
          drawCapsule(c, waist, chestTop, wR, cR, dc);
          const dx = chestTop.sx - waist.sx; const dy = chestTop.sy - waist.sy;
          const len = Math.hypot(dx, dy) + 0.001;
          const nx = -dy / len; const ny = dx / len;
          c.strokeStyle = dt; c.lineCap = 'round'; c.lineWidth = Math.max(1.8, scale * 0.052);
          c.beginPath();
          c.moveTo(waist.sx - nx * wR * 0.72, waist.sy - ny * wR * 0.72);
          c.lineTo(waist.sx + nx * wR * 0.72, waist.sy + ny * wR * 0.72);
          const f = app.dressStyle === 'sailorSuit' ? 0.78 : 0.50;
          const rM = app.dressStyle === 'sailorSuit' ? cR * 0.78 : midR * 0.80;
          const sx = lerp(waist.sx, chestTop.sx, f); const sy = lerp(waist.sy, chestTop.sy, f);
          c.moveTo(sx - nx * rM, sy - ny * rM); c.lineTo(sx + nx * rM, sy + ny * rM);
          c.stroke();
        },
      });
    } else if (app.dressStyle === 'maidDress' || app.dressStyle === 'princessTutu') {
      primitives.push({
        depth: (waist.depth + chestTop.depth) * 0.5 + 0.032,
        drawBorder: (c, b) => drawCapsule(c, waist, chestTop, midR * 1.08 + b, chR * 1.05 + b, '#FFFFFF'),
        drawFill: (c) => {
          drawCapsule(c, waist, chestTop, midR * 1.08, chR * 1.05, dc);
          const fwd = rotateY({ x: 1, y: 0, z: 0 }, yaw);
          if (app.dressStyle === 'maidDress' && fwd.z * COS_P > -0.25) {
            const ap = P(add3(lerp3(pose.pelvis, pose.chest, 0.55), v3(0.18, -0.05, 0)));
            c.fillStyle = dt; c.beginPath(); c.ellipse(ap.sx, ap.sy, scale * 0.16, scale * 0.17, 0, 0, Math.PI * 2); c.fill();
          }
        },
      });
      const skirtC = lerp3(pose.pelvis, pose.midSpine, 0.25);
      for (let li = 0; li < 7; li++) {
        const aRing = (li / 7) * Math.PI * 2;
        const pp = P(add3(skirtC, v3(Math.cos(aRing) * 0.34, -0.14, Math.sin(aRing) * 0.34)));
        const prR = scale * (app.dressStyle === 'princessTutu' ? 0.22 : 0.20);
        const lobeCol = (app.dressStyle === 'princessTutu' && li % 2 === 1) ? blendHex(dc, dt, 0.55) : dc;
        primitives.push({
          depth: pp.depth + 0.036,
          drawBorder: (c, b) => { c.fillStyle = '#FFFFFF'; c.beginPath(); c.ellipse(pp.sx, pp.sy, prR + b, prR * 0.82 + b, 0, 0, Math.PI * 2); c.fill(); },
          drawFill: (c) => {
            c.fillStyle = lobeCol; c.beginPath(); c.ellipse(pp.sx, pp.sy, prR, prR * 0.82, 0, 0, Math.PI * 2); c.fill();
            c.strokeStyle = dt; c.lineWidth = Math.max(1.3, scale * 0.035);
            c.beginPath(); c.ellipse(pp.sx, pp.sy, prR * 0.88, prR * 0.72, 0, 0.25, Math.PI - 0.25); c.stroke();
          },
        });
      }
    } else if (app.dressStyle === 'wizardCape') {
      const capeNeck = P(lerp3(pose.chest, pose.neck, 0.55));
      const capeTail = P(add3(pose.pelvis, v3(-0.36, -0.06, 0)));
      primitives.push({
        depth: Math.min(pel.depth, ch.depth) + 0.034,
        drawBorder: (c, b) => drawCapsule(c, capeTail, capeNeck, scale * 0.44 + b, scale * 0.30 + b, '#FFFFFF'),
        drawFill: (c) => {
          drawCapsule(c, capeTail, capeNeck, scale * 0.44, scale * 0.30, dc);
          c.strokeStyle = dt; c.lineCap = 'round'; c.lineWidth = Math.max(1.6, scale * 0.042);
          c.beginPath(); c.ellipse(capeTail.sx, capeTail.sy, scale * 0.34, scale * 0.24, 0, 0.35, Math.PI - 0.35); c.stroke();
        },
      });
    }
  }

  // Collars & Bells/Charms
  if ((app.collarStyle !== 'none' || app.bellStyle !== 'none') && pose.ballTuck < 0.5) {
    const colBase = lerp3(pose.chest, pose.neck, 0.52);
    const colL = P(add3(colBase, v3(0.06, -0.02, -0.25)));
    const colR = P(add3(colBase, v3(0.06, -0.02, 0.25)));
    const colFront = P(add3(colBase, v3(0.28, -0.04, 0)));
    const colBack = P(add3(colBase, v3(-0.22, 0.02, 0)));

    if (app.collarStyle !== 'none') {
      const bandR = app.collarStyle === 'cozyScarf' ? scale * 0.105 : scale * 0.068;
      primitives.push({
        depth: (colL.depth + colFront.depth) * 0.5 + 0.045,
        drawBorder: (c, b) => {
          drawCapsule(c, colL, colFront, bandR + b * 0.65, bandR + b * 0.65, '#FFFFFF');
          drawCapsule(c, colFront, colR, bandR + b * 0.65, bandR + b * 0.65, '#FFFFFF');
        },
        drawFill: (c) => {
          drawCapsule(c, colL, colFront, bandR, bandR, app.collarColor);
          drawCapsule(c, colFront, colR, bandR, bandR, app.collarColor);
          if (app.collarStyle === 'studded' && colFront.depth > colBack.depth - 0.12) {
            c.fillStyle = '#F5F6FA';
            const sr = scale * 0.032;
            c.beginPath(); c.arc(colFront.sx, colFront.sy, sr, 0, Math.PI * 2); c.fill();
            c.beginPath(); c.arc(lerp(colL.sx, colFront.sx, 0.5), lerp(colL.sy, colFront.sy, 0.5), sr * 0.8, 0, Math.PI * 2); c.fill();
            c.beginPath(); c.arc(lerp(colR.sx, colFront.sx, 0.5), lerp(colR.sy, colFront.sy, 0.5), sr * 0.8, 0, Math.PI * 2); c.fill();
          } else if (app.collarStyle === 'ribbonBow' && colFront.depth > colBack.depth - 0.18) {
            const bw = scale * 0.15; const bh = scale * 0.095;
            c.fillStyle = app.collarColor; c.strokeStyle = contrastStroke(app.collarColor); c.lineWidth = Math.max(1.2, scale * 0.028);
            c.beginPath();
            c.moveTo(colFront.sx, colFront.sy); c.lineTo(colFront.sx - bw, colFront.sy - bh); c.lineTo(colFront.sx - bw, colFront.sy + bh); c.closePath();
            c.moveTo(colFront.sx, colFront.sy); c.lineTo(colFront.sx + bw, colFront.sy - bh); c.lineTo(colFront.sx + bw, colFront.sy + bh); c.closePath();
            c.fill(); c.stroke();
            c.beginPath(); c.arc(colFront.sx, colFront.sy, scale * 0.048, 0, Math.PI * 2); c.fill();
          } else if (app.collarStyle === 'cozyScarf') {
            const tailEnd = P(add3(colBase, v3(0.32, -0.34, 0.10)));
            drawCapsule(c, colFront, tailEnd, bandR * 0.9, bandR * 0.72, adjustHexBrightness(app.collarColor, 0.88));
          }
        },
      });
    }

    if (app.bellStyle !== 'none' && colFront.depth >= colBack.depth - 0.15) {
      const bellP = P(add3(colBase, v3(0.33, -0.17, 0)));
      const br = scale * 0.105;
      primitives.push({
        depth: bellP.depth + 0.068,
        drawBorder: (c, b) => { c.fillStyle = '#FFFFFF'; c.beginPath(); c.arc(bellP.sx, bellP.sy, br + b * 0.6, 0, Math.PI * 2); c.fill(); },
        drawFill: (c) => {
          if (app.bellStyle === 'goldBell') {
            c.fillStyle = app.bellColor; c.strokeStyle = contrastStroke(app.bellColor); c.lineWidth = Math.max(1.2, scale * 0.026);
            c.beginPath(); c.arc(bellP.sx, bellP.sy, br, 0, Math.PI * 2); c.fill(); c.stroke();
            c.fillStyle = 'rgba(255,255,255,0.78)'; c.beginPath(); c.ellipse(bellP.sx - br * 0.25, bellP.sy - br * 0.35, br * 0.22, br * 0.17, 0, 0, Math.PI * 2); c.fill();
            c.fillStyle = '#37260C'; c.beginPath(); c.arc(bellP.sx, bellP.sy + br * 0.44, br * 0.22, 0, Math.PI * 2); c.fill();
          } else if (app.bellStyle === 'heartTag') {
            const hs = br * 1.15;
            c.fillStyle = app.bellColor; c.beginPath();
            c.moveTo(bellP.sx, bellP.sy + hs * 0.8);
            c.bezierCurveTo(bellP.sx - hs * 1.15, bellP.sy - hs * 0.05, bellP.sx - hs * 0.55, bellP.sy - hs * 0.9, bellP.sx, bellP.sy - hs * 0.22);
            c.bezierCurveTo(bellP.sx + hs * 0.55, bellP.sy - hs * 0.9, bellP.sx + hs * 1.15, bellP.sy - hs * 0.05, bellP.sx, bellP.sy + hs * 0.8);
            c.fill();
          } else {
            c.fillStyle = app.bellColor; c.beginPath();
            for (let k = 0; k < 10; k++) {
              const rr = k % 2 === 0 ? br * 1.25 : br * 0.52;
              const a = (k * Math.PI) / 5 - Math.PI / 2;
              const px = bellP.sx + Math.cos(a) * rr; const py = bellP.sy + Math.sin(a) * rr;
              if (k === 0) c.moveTo(px, py); else c.lineTo(px, py);
            }
            c.closePath(); c.fill();
          }
        },
      });
    }
  }

  let earColL = furMain; let earColR = furMain;
  if (app.pattern === 'siamesePoint') { earColL = furSec; earColR = furSec; }
  else if (app.pattern === 'calico') { earColL = furSec; earColR = furPatch; }

  const earW = scale * (pose.ballTuck > 0.5 ? 0.16 : (app.earStyle === 'largeFlared' ? 0.26 : (app.earStyle === 'folded' ? 0.24 : 0.22)));
  primitives.push({
    depth: (eLB.depth + eLT.depth) * 0.5,
    drawBorder: (c, b) => drawRoundedEar(c, hd, eLB, eLT, earW, b, '#FFFFFF'),
    drawFill: (c) => {
      drawRoundedEar(c, hd, eLB, eLT, earW, 0, earColL);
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
      } else if (app.pattern === 'calico') {
        const pTop = P(add3(pose.head, v3(0.08, 0.26, -0.22)));
        c.fillStyle = furSec; c.beginPath(); c.ellipse(pTop.sx, pTop.sy, headRx * 0.42, headRy * 0.32, 0, 0, Math.PI * 2); c.fill();
      }

      if (app.pattern === 'tabby' || app.pattern === 'bengalSpots') {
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

      if (app.hatStyle === 'roundGlasses' && facingCam > -0.05) {
        const el = P(add3(pose.head, v3(0.42, -0.05, -0.20)));
        const erp = P(add3(pose.head, v3(0.42, -0.05, 0.20)));
        const gr = scale * 0.145;
        c.strokeStyle = app.hatColor; c.lineWidth = Math.max(1.6, scale * 0.042);
        c.beginPath(); c.arc(el.sx, el.sy, gr, 0, Math.PI * 2); c.stroke();
        c.beginPath(); c.arc(erp.sx, erp.sy, gr, 0, Math.PI * 2); c.stroke();
        c.beginPath(); c.moveTo(el.sx + gr * 0.7, el.sy); c.lineTo(erp.sx - gr * 0.7, erp.sy); c.stroke();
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

  if (app.hatStyle !== 'none' && app.hatStyle !== 'roundGlasses' && pose.ballTuck < 0.5) {
    if (app.hatStyle === 'headBow') {
      const hp = PH(v3(0.06, 0.45, -0.22));
      primitives.push({
        depth: hp.depth + 0.09,
        drawBorder: (c, b) => { c.fillStyle = '#FFFFFF'; c.beginPath(); c.ellipse(hp.sx, hp.sy, scale * 0.19 + b, scale * 0.11 + b, 0, 0, Math.PI * 2); c.fill(); },
        drawFill: (c) => {
          const bw = scale * 0.18; const bh = scale * 0.10;
          c.fillStyle = app.hatColor;
          c.beginPath();
          c.moveTo(hp.sx, hp.sy); c.lineTo(hp.sx - bw, hp.sy - bh); c.lineTo(hp.sx - bw * 0.9, hp.sy + bh); c.closePath();
          c.moveTo(hp.sx, hp.sy); c.lineTo(hp.sx + bw, hp.sy - bh); c.lineTo(hp.sx + bw * 0.9, hp.sy + bh); c.closePath();
          c.fill();
          c.fillStyle = blendHex(app.hatColor, '#FFFFFF', 0.35);
          c.beginPath(); c.arc(hp.sx, hp.sy, scale * 0.05, 0, Math.PI * 2); c.fill();
        },
      });
    } else if (app.hatStyle === 'tinyCrown') {
      const cp = PH(v3(0.02, 0.48, 0));
      const cw = scale * 0.22; const chH = scale * 0.22;
      const drawPoly = (c: CanvasRenderingContext2D) => {
        c.beginPath();
        c.moveTo(cp.sx - cw, cp.sy + chH * 0.35);
        c.lineTo(cp.sx - cw * 1.05, cp.sy - chH * 0.55);
        c.lineTo(cp.sx - cw * 0.42, cp.sy - chH * 0.10);
        c.lineTo(cp.sx, cp.sy - chH * 0.78);
        c.lineTo(cp.sx + cw * 0.42, cp.sy - chH * 0.10);
        c.lineTo(cp.sx + cw * 1.05, cp.sy - chH * 0.55);
        c.lineTo(cp.sx + cw, cp.sy + chH * 0.35);
        c.closePath();
      };
      primitives.push({
        depth: cp.depth + 0.09,
        drawBorder: (c, b) => { c.strokeStyle = '#FFFFFF'; c.lineJoin = 'round'; c.lineWidth = b * 2; drawPoly(c); c.stroke(); },
        drawFill: (c) => {
          c.fillStyle = app.hatColor; drawPoly(c); c.fill();
          c.fillStyle = '#F04880'; c.beginPath(); c.arc(cp.sx, cp.sy, scale * 0.036, 0, Math.PI * 2); c.fill();
        },
      });
    } else if (app.hatStyle === 'beret') {
      const bp = PH(v3(-0.02, 0.46, 0.06));
      const rx = scale * 0.32; const ry = scale * 0.15;
      primitives.push({
        depth: bp.depth + 0.09,
        drawBorder: (c, b) => { c.fillStyle = '#FFFFFF'; c.beginPath(); c.ellipse(bp.sx, bp.sy, rx + b, ry + b, 0, 0, Math.PI * 2); c.fill(); },
        drawFill: (c) => {
          c.fillStyle = app.hatColor; c.beginPath(); c.ellipse(bp.sx, bp.sy, rx, ry, 0, 0, Math.PI * 2); c.fill();
          c.strokeStyle = contrastStroke(app.hatColor); c.lineCap = 'round'; c.lineWidth = Math.max(1.6, scale * 0.04);
          c.beginPath(); c.moveTo(bp.sx, bp.sy - ry * 0.7); c.lineTo(bp.sx + scale * 0.04, bp.sy - ry * 1.25); c.stroke();
        },
      });
    } else if (app.hatStyle === 'flowerClip') {
      const fp = PH(v3(0.10, 0.40, -0.26));
      const prR = scale * 0.082;
      primitives.push({
        depth: fp.depth + 0.09,
        drawBorder: (c, b) => { c.fillStyle = '#FFFFFF'; c.beginPath(); c.arc(fp.sx, fp.sy, prR * 2 + b, 0, Math.PI * 2); c.fill(); },
        drawFill: (c) => {
          c.fillStyle = app.hatColor;
          for (let k = 0; k < 5; k++) {
            const a = (k * Math.PI * 2) / 5;
            c.beginPath(); c.arc(fp.sx + Math.cos(a) * prR * 0.95, fp.sy + Math.sin(a) * prR * 0.95, prR, 0, Math.PI * 2); c.fill();
          }
          c.fillStyle = '#FAD440'; c.beginPath(); c.arc(fp.sx, fp.sy, prR * 0.65, 0, Math.PI * 2); c.fill();
        },
      });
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
