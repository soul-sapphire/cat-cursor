import { CatPose, CatSkin, Vec3 } from './types';
import { add3, clamp, lerp, rotateY, v3 } from './rig';

export interface RenderCatOptions {
  skin: CatSkin;
  pose: CatPose;
  angleRad: number;
  cx: number;
  cy: number;
  scale: number;
  showBones?: boolean;
  showShadow?: boolean;
  borderScale?: number;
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
  const { skin, pose, angleRad, cx, cy, scale, showBones = false, showShadow = true, borderScale = 1 } = opts;
  const yaw = angleRad + pose.yawOffset;

  const isBlack = skin === 'black';
  const furMain = isBlack ? '#101012' : '#EA8C38';
  const furStripe = isBlack ? '#2E2E34' : '#BF5E1B';
  const furRim = isBlack ? '#38383E' : '#F5A65C';
  const creamSoft = 'rgba(252, 228, 196, 0.68)';
  const borderPx = Math.max(2.2, scale * 0.112 * borderScale);

  const P = (pt: Vec3) => projectPoint(pt, yaw, cx, cy, scale);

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

  const pel = P(pose.pelvis);
  const mid = P(pose.midSpine);
  const ch = P(pose.chest);
  const nk = P(pose.neck);
  const hd = P(pose.head);
  const eLB = P(pose.earLBase); const eLT = P(pose.earLTip);
  const eRB = P(pose.earRBase); const eRT = P(pose.earRTip);
  const flS = P(pose.flShoulder); const flE = P(pose.flElbow); const flP = P(pose.flPaw);
  const frS = P(pose.frShoulder); const frE = P(pose.frElbow); const frP = P(pose.frPaw);
  const blH = P(pose.blHip); const blK = P(pose.blKnee); const blHk = P(pose.blHock); const blP = P(pose.blPaw);
  const brH = P(pose.brHip); const brK = P(pose.brKnee); const brHk = P(pose.brHock); const brP = P(pose.brPaw);
  const tailP = pose.tail.map(P);

  const primitives: DrawPrimitive[] = [];

  if (pose.ballTuck < 0.5) {
    for (let i = 0; i < tailP.length - 1; i++) {
      const t0 = tailP[i];
      const t1 = tailP[i + 1];
      const r0 = scale * lerp(0.115, 0.078, i / 6);
      const r1 = scale * lerp(0.115, 0.078, (i + 1) / 6);
      const segColor = !isBlack && i % 2 === 1 ? furStripe : furMain;
      primitives.push({
        depth: (t0.depth + t1.depth) * 0.5 - 0.04,
        drawBorder: (c, b) => drawCapsule(c, t0, t1, r0 + b, r1 + b, '#FFFFFF'),
        drawFill: (c) => drawCapsule(c, t0, t1, r0, r1, segColor),
      });
    }
  }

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
        drawCapsule(c, e, p, lowerR, pawR, furMain);
        if (!isBlack) {
          const mx = lerp(e.sx, p.sx, 0.45);
          const my = lerp(e.sy, p.sy, 0.45);
          c.strokeStyle = furStripe;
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
      drawFill: (c) => drawCapsule(c, k, hk, kR, pawR, furMain),
    });
    primitives.push({
      depth: (hk.depth + p.depth) * 0.5 + 0.01,
      drawBorder: (c, b) => drawCapsule(c, hk, p, pawR + b, pawR + b, '#FFFFFF'),
      drawFill: (c) => drawCapsule(c, hk, p, pawR, pawR, furMain),
    });
  };

  if (pose.ballTuck < 0.5) {
    const flScale = (pose.strikeSide === 1 || pose.strikeSide === 3) ? pose.strikePawScale : 1;
    const frScale = (pose.strikeSide === 2 || pose.strikeSide === 3) ? pose.strikePawScale : 1;
    addFrontLeg(flS, flE, flP, scale * 0.165, scale * 0.135 * (1 + (flScale - 1) * 0.45), scale * 0.13 * flScale);
    addFrontLeg(frS, frE, frP, scale * 0.165, scale * 0.135 * (1 + (frScale - 1) * 0.45), scale * 0.13 * frScale);
    addBackLeg(blH, blK, blHk, blP, scale * 0.21, scale * 0.16, scale * 0.135);
    addBackLeg(brH, brK, brHk, brP, scale * 0.21, scale * 0.16, scale * 0.135);
  }

  const pelR = pose.ballTuck > 0.5 ? scale * 0.46 : scale * lerp(0.39, 0.43, pose.sitBlend);
  const midR = pose.ballTuck > 0.5 ? scale * 0.50 : scale * lerp(0.41, 0.37, pose.sitBlend);
  const chR = pose.ballTuck > 0.5 ? scale * 0.46 : scale * lerp(0.36, 0.30, pose.sitBlend);

  primitives.push({
    depth: (pel.depth + mid.depth) * 0.5,
    drawBorder: (c, b) => drawCapsule(c, pel, mid, pelR + b, midR + b, '#FFFFFF'),
    drawFill: (c) => {
      drawCapsule(c, pel, mid, pelR, midR, furMain);
      if (!isBlack) {
        const dx = mid.sx - pel.sx;
        const dy = mid.sy - pel.sy;
        const len = Math.hypot(dx, dy) + 0.001;
        const nx = -dy / len;
        const ny = dx / len;
        c.strokeStyle = furStripe;
        c.lineCap = 'round';
        c.lineWidth = Math.max(1.4, scale * 0.055);
        for (const f of [0.28, 0.72]) {
          const sx = lerp(pel.sx, mid.sx, f);
          const sy = lerp(pel.sy, mid.sy, f);
          c.beginPath();
          c.moveTo(sx - nx * midR * 0.45, sy - ny * midR * 0.45);
          c.lineTo(sx + nx * midR * 0.45, sy + ny * midR * 0.45);
          c.stroke();
        }
      } else {
        c.strokeStyle = furRim;
        c.lineCap = 'round';
        c.lineWidth = Math.max(1, scale * 0.022);
        c.beginPath();
        c.ellipse(pel.sx, pel.sy, pelR * 0.72, pelR * 0.57, 0, 0.25, 2.15);
        c.stroke();
      }
    },
  });

  primitives.push({
    depth: (mid.depth + ch.depth) * 0.5 + 0.02,
    drawBorder: (c, b) => drawCapsule(c, mid, ch, midR + b, chR + b, '#FFFFFF'),
    drawFill: (c) => {
      drawCapsule(c, mid, ch, midR, chR, furMain);
      if (!isBlack) {
        const dx = ch.sx - mid.sx;
        const dy = ch.sy - mid.sy;
        const len = Math.hypot(dx, dy) + 0.001;
        const nx = -dy / len;
        const ny = dx / len;
        c.strokeStyle = furStripe;
        c.lineCap = 'round';
        c.lineWidth = Math.max(1.4, scale * 0.055);
        for (const f of [0.25, 0.67]) {
          const sx = lerp(mid.sx, ch.sx, f);
          const sy = lerp(mid.sy, ch.sy, f);
          c.beginPath();
          c.moveTo(sx - nx * chR * 0.45, sy - ny * chR * 0.45);
          c.lineTo(sx + nx * chR * 0.45, sy + ny * chR * 0.45);
          c.stroke();
        }
        const chFwd = rotateY({ x: 1, y: 0, z: 0 }, yaw);
        if (chFwd.z * COS_P > -0.2 && pose.ballTuck < 0.5) {
          const belly = P({ x: pose.chest.x + 0.14, y: pose.chest.y - 0.16, z: pose.chest.z });
          c.fillStyle = creamSoft;
          c.beginPath();
          c.ellipse(belly.sx, belly.sy, scale * 0.16, scale * 0.18, 0, 0, Math.PI * 2);
          c.fill();
        }
      } else if (pose.sitBlend > 0.5) {
        c.strokeStyle = furRim;
        c.lineCap = 'round';
        c.lineWidth = Math.max(1, scale * 0.022);
        c.beginPath();
        c.moveTo(flE.sx - scale * 0.07, flE.sy - scale * 0.12);
        c.lineTo(flP.sx - scale * 0.07, flP.sy + scale * 0.02);
        c.moveTo(frE.sx + scale * 0.06, frE.sy - scale * 0.10);
        c.lineTo(frP.sx + scale * 0.06, frP.sy + scale * 0.02);
        c.stroke();
      }
    },
  });

  primitives.push({
    depth: (ch.depth + nk.depth) * 0.5 + 0.02,
    drawBorder: (c, b) => drawCapsule(c, ch, nk, chR * 0.85 + b, scale * 0.28 + b, '#FFFFFF'),
    drawFill: (c) => drawCapsule(c, ch, nk, chR * 0.85, scale * 0.28, furMain),
  });

  const earW = scale * (pose.ballTuck > 0.5 ? 0.16 : 0.22);
  primitives.push({
    depth: (eLB.depth + eLT.depth) * 0.5,
    drawBorder: (c, b) => drawRoundedEar(c, hd, eLB, eLT, earW, b, '#FFFFFF'),
    drawFill: (c) => drawRoundedEar(c, hd, eLB, eLT, earW, 0, furMain),
  });
  primitives.push({
    depth: (eRB.depth + eRT.depth) * 0.5,
    drawBorder: (c, b) => drawRoundedEar(c, hd, eRB, eRT, earW, b, '#FFFFFF'),
    drawFill: (c) => drawRoundedEar(c, hd, eRB, eRT, earW, 0, furMain),
  });

  const headRx = scale * (pose.ballTuck > 0.5 ? 0.50 : 0.49);
  const headRy = scale * (pose.ballTuck > 0.5 ? 0.48 : 0.45);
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

      if (!isBlack) {
        if (facingCam > -0.35) {
          const browP = P({ x: pose.head.x + 0.24, y: pose.head.y + 0.25, z: pose.head.z });
          c.strokeStyle = furStripe;
          c.lineCap = 'round';
          c.lineWidth = Math.max(1.4, scale * 0.045);
          for (const off of [-1, 0, 1]) {
            const topH = off === 0 ? 0.13 : 0.09;
            c.beginPath();
            c.moveTo(browP.sx + off * scale * 0.085, browP.sy - scale * topH);
            c.lineTo(browP.sx + off * scale * 0.075, browP.sy + scale * 0.05);
            c.stroke();
          }
        }
        if (facingCam > 0.05) {
          const cheekL = P({ x: pose.head.x + 0.20, y: pose.head.y - 0.08, z: pose.head.z - 0.38 });
          const cheekR = P({ x: pose.head.x + 0.20, y: pose.head.y - 0.08, z: pose.head.z + 0.38 });
          c.strokeStyle = furStripe;
          c.lineCap = 'round';
          c.lineWidth = Math.max(1.1, scale * 0.032);
          c.beginPath();
          c.moveTo(cheekL.sx - scale * 0.06, cheekL.sy - scale * 0.02);
          c.lineTo(cheekL.sx + scale * 0.04, cheekL.sy);
          c.moveTo(cheekL.sx - scale * 0.05, cheekL.sy + scale * 0.05);
          c.lineTo(cheekL.sx + scale * 0.04, cheekL.sy + scale * 0.05);
          c.moveTo(cheekR.sx - scale * 0.04, cheekR.sy);
          c.lineTo(cheekR.sx + scale * 0.06, cheekR.sy - scale * 0.02);
          c.moveTo(cheekR.sx - scale * 0.04, cheekR.sy + scale * 0.05);
          c.lineTo(cheekR.sx + scale * 0.05, cheekR.sy + scale * 0.05);
          c.stroke();
        }
      } else if (facingCam > -0.4) {
        c.strokeStyle = furRim;
        c.lineCap = 'round';
        c.lineWidth = Math.max(1, scale * 0.022);
        c.beginPath();
        c.ellipse(hd.sx, hd.sy + scale * 0.05, headRx * 0.85, headRy * 0.75, 0, 0.44, 2.36);
        c.stroke();
      }

      const drawEye = (localOffset: Vec3) => {
        const eyeWorld = add3(pose.head, localOffset);
        const eyeNorm = rotateY({ x: 0.88, y: 0, z: localOffset.z * 1.25 }, yaw + pose.headYaw);
        const eyeDot = eyeNorm.z * COS_P + eyeNorm.y * SIN_P;
        if (eyeDot < 0.02) return;

        const ep = P(eyeWorld);
        const squashX = clamp(0.44 + eyeDot * 0.66, 0.42, 1.0);
        const er = scale * 0.112;

        if (pose.eyeMode === 'open') {
          if (isBlack) {
            c.fillStyle = '#F2B42E';
            c.beginPath();
            c.ellipse(ep.sx, ep.sy, er * squashX, er, 0, 0, Math.PI * 2);
            c.fill();
            c.fillStyle = '#0E0E10';
            c.beginPath();
            c.ellipse(ep.sx, ep.sy, er * 0.56 * squashX, er * 0.56, 0, 0, Math.PI * 2);
            c.fill();
          } else {
            c.fillStyle = '#FFF8EE';
            c.beginPath();
            c.ellipse(ep.sx, ep.sy, er * 1.04 * squashX, er * 1.06, 0, 0, Math.PI * 2);
            c.fill();
            c.fillStyle = '#181210';
            c.beginPath();
            c.ellipse(ep.sx, ep.sy, er * 0.84 * squashX, er * 0.86, 0, 0, Math.PI * 2);
            c.fill();
          }
        } else if (pose.eyeMode === 'happy') {
          c.strokeStyle = isBlack ? '#F2B42E' : '#56280E';
          c.lineCap = 'round';
          c.lineWidth = Math.max(2, scale * 0.044);
          c.beginPath();
          c.ellipse(ep.sx, ep.sy + er * 0.25, er * 0.88 * squashX, er * 0.88, 0, Math.PI * 1.14, Math.PI * 1.86);
          c.stroke();
        } else if (pose.eyeMode === 'sleep' || pose.eyeMode === 'blink') {
          c.strokeStyle = isBlack ? '#F2B42E' : '#56280E';
          c.lineCap = 'round';
          c.lineWidth = Math.max(2, scale * 0.044);
          c.beginPath();
          c.ellipse(ep.sx, ep.sy - er * 0.14, er * 0.84 * squashX, er * 0.84, 0, Math.PI * 0.14, Math.PI * 0.86);
          c.stroke();
        } else {
          c.strokeStyle = isBlack ? '#F2B42E' : '#56280E';
          c.lineCap = 'round';
          c.lineWidth = Math.max(2, scale * 0.044);
          c.beginPath();
          c.moveTo(ep.sx - er * 0.72 * squashX, ep.sy - er * 0.08);
          c.lineTo(ep.sx + er * 0.72 * squashX, ep.sy + er * 0.04);
          c.stroke();
        }
      };

      drawEye(v3(0.37, -0.05, -0.20));
      drawEye(v3(0.37, -0.05, 0.20));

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
