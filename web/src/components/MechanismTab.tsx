import React, { useEffect, useRef, useState } from 'react';
import { ANIMATIONS, AnimationMeta, CatAppearance, COMPASS_DIRECTIONS, PLAY_ANIMATIONS } from '../cat/types';
import { evaluateCatPose } from '../cat/rig';
import { renderCat } from '../cat/renderer';

const ALL_MECH_ANIMS = [...ANIMATIONS, ...PLAY_ANIMATIONS.filter((a) => a.id !== 'roll')];

interface MechanismTabProps {
  appearance: CatAppearance;
}

export const MechanismTab: React.FC<MechanismTabProps> = ({ appearance }) => {
  const [selectedAnim, setSelectedAnim] = useState<AnimationMeta>(ANIMATIONS[1]); // Walk default
  const [dirId, setDirId] = useState<string>('sw');
  const [frameIndex, setFrameIndex] = useState<number>(0);
  const [playing, setPlaying] = useState<boolean>(true);
  const [speed, setSpeed] = useState<number>(1);
  const [showBones, setShowBones] = useState<boolean>(false);

  const stageCanvasRef = useRef<HTMLCanvasElement | null>(null);
  const frameFloatRef = useRef<number>(0);

  const activeDir = COMPASS_DIRECTIONS.find((d) => d && d.id === dirId) ?? COMPASS_DIRECTIONS[6]!;

  // Keep frameFloat synced when user manually scrubs or steps
  useEffect(() => {
    frameFloatRef.current = frameIndex;
  }, [frameIndex]);

  // Playback loop
  useEffect(() => {
    if (!playing) return;
    let raf = 0;
    let last = performance.now();
    const tick = (now: number) => {
      const dt = Math.min(0.1, (now - last) / 1000);
      last = now;
      frameFloatRef.current =
        (frameFloatRef.current + dt * selectedAnim.fps * speed) % selectedAnim.frameCount;
      setFrameIndex(Math.floor(frameFloatRef.current));
      raf = requestAnimationFrame(tick);
    };
    raf = requestAnimationFrame(tick);
    return () => cancelAnimationFrame(raf);
  }, [playing, selectedAnim, speed]);

  // Draw large turntable + cat
  useEffect(() => {
    const canvas = stageCanvasRef.current;
    if (!canvas) return;
    const width = 440;
    const height = 270;
    const dpr = window.devicePixelRatio || 1;
    canvas.width = Math.round(width * dpr);
    canvas.height = Math.round(height * dpr);
    const ctx = canvas.getContext('2d');
    if (!ctx) return;

    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    ctx.clearRect(0, 0, width, height);

    const cx = width * 0.5;
    const cy = height * 0.78;

    // Circular turntable disc with 8 directional dots
    ctx.save();
    ctx.fillStyle = '#E4E4E2';
    ctx.beginPath();
    ctx.ellipse(cx, cy + 4, 152, 46, 0, 0, Math.PI * 2);
    ctx.fill();

    for (const d of COMPASS_DIRECTIONS) {
      if (!d) continue;
      const isCur = d.id === dirId;
      const px = cx + Math.cos(d.angleRad) * 128;
      const py = cy + 4 + Math.sin(d.angleRad) * 37;
      ctx.fillStyle = isCur ? '#EAB308' : '#CFCFCF';
      ctx.beginPath();
      ctx.arc(px, py, isCur ? 4.5 : 3.2, 0, Math.PI * 2);
      ctx.fill();
    }
    ctx.restore();

    const t = frameIndex / selectedAnim.frameCount;
    const pose = evaluateCatPose(selectedAnim.id, t);
    renderCat(ctx, {
      appearance,
      pose,
      angleRad: activeDir.angleRad,
      cx,
      cy,
      scale: 80,
      showBones,
      showShadow: true,
    });
  }, [appearance, selectedAnim, frameIndex, activeDir, dirId, showBones]);

  const selectAnimation = (anim: AnimationMeta) => {
    setSelectedAnim(anim);
    setFrameIndex(0);
    frameFloatRef.current = 0;
  };

  return (
    <div
      style={{
        flex: 1,
        display: 'flex',
        flexDirection: 'column',
        alignItems: 'center',
        justifyContent: 'space-between',
        padding: '0 26px 26px',
      }}
    >
      {/* Large Turntable Stage */}
      <div style={{ flex: 1, display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
        <canvas
          ref={stageCanvasRef}
          style={{ width: 440, height: 270, maxWidth: '100%', display: 'block' }}
        />
      </div>

      {/* 16 Animation Pills */}
      <div
        style={{
          display: 'flex',
          flexWrap: 'wrap',
          justifyContent: 'center',
          gap: '7px',
          maxWidth: 740,
          marginBottom: 16,
        }}
      >
        {ALL_MECH_ANIMS.map((anim) => {
          const active = anim.id === selectedAnim.id;
          return (
            <button
              key={anim.id}
              onClick={() => selectAnimation(anim)}
              style={{
                border: 'none',
                borderRadius: 9999,
                padding: '7px 15px',
                fontSize: 13,
                fontWeight: active ? 600 : 500,
                background: active ? '#ECC034' : '#F8F8F8',
                color: '#171717',
                boxShadow: '0 1px 2px rgba(0,0,0,0.05)',
                transition: 'background-color 120ms ease',
              }}
            >
              {anim.label}
            </button>
          );
        })}
      </div>

      {/* Bottom Controls Row: 8-Dir Compass | Frame Stepper & Scrubber & Speed | Show Bones */}
      <div
        style={{
          width: '100%',
          maxWidth: 660,
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'space-between',
          gap: 16,
          flexWrap: 'wrap',
        }}
      >
        {/* 8-Way Direction Compass */}
        <div
          style={{
            display: 'grid',
            gridTemplateColumns: 'repeat(3, 36px)',
            gridTemplateRows: 'repeat(3, 36px)',
            gap: 6,
            alignItems: 'center',
            justifyItems: 'center',
          }}
        >
          {COMPASS_DIRECTIONS.map((dir, i) => {
            if (!dir) {
              return (
                <div
                  key={`dot-${i}`}
                  style={{
                    width: 8,
                    height: 8,
                    borderRadius: '50%',
                    background: '#CCCCCC',
                  }}
                />
              );
            }
            const active = dir.id === dirId;
            return (
              <button
                key={dir.id}
                onClick={() => setDirId(dir.id)}
                style={{
                  width: 36,
                  height: 36,
                  borderRadius: '50%',
                  border: 'none',
                  background: active ? '#ECC034' : '#F8F8F8',
                  color: '#171717',
                  fontSize: 15,
                  fontWeight: 600,
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  boxShadow: '0 1px 2px rgba(0,0,0,0.05)',
                }}
              >
                {dir.symbol}
              </button>
            );
          })}
        </div>

        {/* Center Playback Controls */}
        <div
          style={{
            display: 'flex',
            flexDirection: 'column',
            alignItems: 'center',
            gap: 12,
          }}
        >
          <div style={{ display: 'flex', alignItems: 'center', gap: 10 }}>
            <button
              onClick={() => {
                setPlaying(false);
                setFrameIndex((f) => (f - 1 + selectedAnim.frameCount) % selectedAnim.frameCount);
              }}
              style={circleBtnStyle}
              title="Previous frame"
            >
              ‹
            </button>
            <button
              onClick={() => setPlaying((p) => !p)}
              style={circleBtnStyle}
              title={playing ? 'Pause' : 'Play'}
            >
              {playing ? '❚❚' : '▶'}
            </button>
            <button
              onClick={() => {
                setPlaying(false);
                setFrameIndex((f) => (f + 1) % selectedAnim.frameCount);
              }}
              style={circleBtnStyle}
              title="Next frame"
            >
              ›
            </button>
            <span style={{ fontSize: 13, fontWeight: 500, color: '#262626', minWidth: 96, marginLeft: 4 }}>
              Frame {frameIndex + 1} of {selectedAnim.frameCount}
            </span>
          </div>

          <input
            type="range"
            min={0}
            max={selectedAnim.frameCount - 1}
            value={frameIndex}
            onChange={(e) => {
              setPlaying(false);
              setFrameIndex(Number(e.target.value));
            }}
            className="mech-slider"
          />

          <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            {[0.25, 0.5, 1].map((spd) => {
              const active = speed === spd;
              return (
                <button
                  key={spd}
                  onClick={() => setSpeed(spd)}
                  style={{
                    border: 'none',
                    borderRadius: 9999,
                    padding: '6px 13px',
                    fontSize: 12.5,
                    fontWeight: active ? 600 : 500,
                    background: active ? '#ECC034' : '#F8F8F8',
                    color: '#171717',
                  }}
                >
                  {spd}x
                </button>
              );
            })}
          </div>
        </div>

        {/* Show Bones Toggle */}
        <button
          onClick={() => setShowBones((b) => !b)}
          style={{
            border: 'none',
            borderRadius: 9999,
            padding: '9px 18px',
            fontSize: 13,
            fontWeight: showBones ? 600 : 500,
            background: showBones ? '#ECC034' : '#F8F8F8',
            color: '#171717',
            boxShadow: '0 1px 2px rgba(0,0,0,0.05)',
          }}
        >
          Show bones
        </button>
      </div>
    </div>
  );
};

const circleBtnStyle: React.CSSProperties = {
  width: 34,
  height: 34,
  borderRadius: '50%',
  border: 'none',
  background: '#F8F8F8',
  color: '#171717',
  fontSize: 13,
  fontWeight: 700,
  display: 'inline-flex',
  alignItems: 'center',
  justifyContent: 'center',
  boxShadow: '0 1px 2px rgba(0,0,0,0.06)',
};
