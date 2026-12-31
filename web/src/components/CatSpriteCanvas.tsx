import React, { useEffect, useRef } from 'react';
import { AnimationId, CatAppearance, CatSkin } from '../cat/types';
import { evaluateCatPose } from '../cat/rig';
import { renderCat } from '../cat/renderer';

interface CatSpriteCanvasProps {
  animId: AnimationId;
  skin?: CatSkin;
  appearance?: CatAppearance;
  angleRad: number;
  width: number;
  height: number;
  scale: number;
  progress?: number; // If provided (0..1), renders static frame; otherwise loops automatically
  animate?: boolean;
  showBones?: boolean;
  showShadow?: boolean;
  showGoldPad?: boolean;
  cyOffset?: number;
}

export const CatSpriteCanvas: React.FC<CatSpriteCanvasProps> = ({
  animId,
  skin = 'black',
  appearance,
  angleRad,
  width,
  height,
  scale,
  progress,
  animate = true,
  showBones = false,
  showShadow = true,
  showGoldPad = false,
  cyOffset = 0.72,
}) => {
  const canvasRef = useRef<HTMLCanvasElement | null>(null);

  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;
    const dpr = window.devicePixelRatio || 1;
    canvas.width = Math.round(width * dpr);
    canvas.height = Math.round(height * dpr);
    const ctx = canvas.getContext('2d');
    if (!ctx) return;

    const drawFrame = (t: number) => {
      ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
      ctx.clearRect(0, 0, width, height);

      if (showGoldPad) {
        ctx.save();
        ctx.fillStyle = '#ECC034';
        ctx.beginPath();
        ctx.ellipse(width * 0.5, height * cyOffset + scale * 0.14, scale * 1.05, scale * 0.32, 0, 0, Math.PI * 2);
        ctx.fill();
        ctx.restore();
      }

      const pose = evaluateCatPose(animId, t);
      renderCat(ctx, {
        skin,
        appearance,
        pose,
        angleRad,
        cx: width * 0.5,
        cy: height * cyOffset,
        scale,
        showBones,
        showShadow,
      });
    };

    if (typeof progress === 'number' || !animate) {
      drawFrame(progress ?? 0.15);
      return;
    }

    let raf = 0;
    const start = performance.now();
    const tick = (now: number) => {
      const elapsed = (now - start) / 1000;
      const cycle = (elapsed * 0.9) % 1;
      drawFrame(cycle);
      raf = requestAnimationFrame(tick);
    };
    raf = requestAnimationFrame(tick);
    return () => cancelAnimationFrame(raf);
  }, [animId, skin, appearance, angleRad, width, height, scale, progress, animate, showBones, showShadow, showGoldPad, cyOffset]);

  return (
    <canvas
      ref={canvasRef}
      style={{
        width: `${width}px`,
        height: `${height}px`,
        display: 'block',
        pointerEvents: 'none',
      }}
    />
  );
};
