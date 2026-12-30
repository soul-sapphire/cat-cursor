import React, { useEffect, useState } from 'react';
import { ANIMATIONS, AnimationMeta, CatSkin } from '../cat/types';
import { CatSpriteCanvas } from './CatSpriteCanvas';

interface SpriteSheetTabProps {
  skin: CatSkin;
}

export const SpriteSheetTab: React.FC<SpriteSheetTabProps> = ({ skin }) => {
  const [selectedAnim, setSelectedAnim] = useState<AnimationMeta | null>(null);
  const [hoveredId, setHoveredId] = useState<string | null>(null);
  const [highlightIdx, setHighlightIdx] = useState(0);

  useEffect(() => {
    const timer = setInterval(() => {
      setHighlightIdx((i) => i + 1);
    }, 320);
    return () => clearInterval(timer);
  }, []);

  if (selectedAnim) {
    const frames = Array.from({ length: selectedAnim.frameCount }, (_, i) => i);
    const activeCell = highlightIdx % selectedAnim.frameCount;

    return (
      <div
        style={{
          flex: 1,
          display: 'flex',
          flexDirection: 'column',
          padding: '10px 28px 24px',
          overflowY: 'auto',
        }}
      >
        <div
          style={{
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'space-between',
            marginBottom: 14,
          }}
        >
          <span style={{ fontSize: 15, fontWeight: 600, color: '#171717' }}>{selectedAnim.label}</span>
          <button
            onClick={() => setSelectedAnim(null)}
            style={{
              border: 'none',
              background: '#FFFFFF',
              borderRadius: 9999,
              padding: '7px 16px',
              fontSize: 12.5,
              fontWeight: 500,
              color: '#171717',
              boxShadow: '0 1px 4px rgba(0,0,0,0.08)',
            }}
          >
            All animations
          </button>
        </div>

        <div
          style={{
            display: 'grid',
            gridTemplateColumns: 'repeat(4, minmax(0, 1fr))',
            gap: '14px 10px',
            flex: 1,
            alignContent: 'start',
          }}
        >
          {frames.map((frameIdx) => {
            const t = frameIdx / selectedAnim.frameCount;
            return (
              <div
                key={frameIdx}
                style={{
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  padding: '4px',
                }}
              >
                <CatSpriteCanvas
                  animId={selectedAnim.id}
                  skin={skin}
                  angleRad={Math.PI * 0.72}
                  width={108}
                  height={92}
                  scale={26}
                  progress={t}
                  animate={false}
                  showGoldPad={activeCell === frameIdx}
                  showShadow={activeCell !== frameIdx}
                  cyOffset={0.75}
                />
              </div>
            );
          })}
        </div>
      </div>
    );
  }

  return (
    <div
      style={{
        flex: 1,
        padding: '6px 26px 20px',
        overflowY: 'auto',
      }}
    >
      <div
        style={{
          display: 'grid',
          gridTemplateColumns: 'repeat(2, minmax(0, 1fr))',
          gap: '8px 18px',
        }}
      >
        {ANIMATIONS.map((anim) => {
          const isHovered = hoveredId === anim.id;
          const activePreviewSlot = highlightIdx % 4;

          return (
            <button
              key={anim.id}
              onMouseEnter={() => setHoveredId(anim.id)}
              onMouseLeave={() => setHoveredId(null)}
              onClick={() => setSelectedAnim(anim)}
              style={{
                border: 'none',
                borderRadius: 14,
                background: isHovered ? 'rgba(0,0,0,0.055)' : 'transparent',
                padding: '6px 10px',
                textAlign: 'left',
                transition: 'background-color 140ms ease',
              }}
            >
              <div
                style={{
                  fontSize: 12,
                  fontWeight: 500,
                  color: '#3A3A3C',
                  marginBottom: 2,
                  paddingLeft: 4,
                }}
              >
                {anim.label}
              </div>
              <div
                style={{
                  display: 'grid',
                  gridTemplateColumns: 'repeat(4, minmax(0, 1fr))',
                  alignItems: 'center',
                }}
              >
                {[0, 0.25, 0.5, 0.75].map((prog, slotIdx) => (
                  <div key={slotIdx} style={{ display: 'flex', justifyContent: 'center' }}>
                    <CatSpriteCanvas
                      animId={anim.id}
                      skin={skin}
                      angleRad={Math.PI * 0.72}
                      width={74}
                      height={58}
                      scale={17.5}
                      progress={prog}
                      animate={false}
                      showGoldPad={slotIdx === activePreviewSlot}
                      showShadow={slotIdx !== activePreviewSlot}
                      cyOffset={0.77}
                    />
                  </div>
                ))}
              </div>
            </button>
          );
        })}
      </div>
    </div>
  );
};
