import React, { useEffect, useRef, useState } from 'react';
import {
  AnimationId,
  ANIMATION_MAP,
  AuraStyle,
  BREED_LIST,
  BellStyle,
  CURATED_SWATCHES,
  CatAppearance,
  CoatPattern,
  CollarStyle,
  DressStyle,
  EarStyle,
  HatStyle,
  SavedCatProfile,
  SockStyle,
  TrailStyle,
  VoicePack,
  createBreedAppearance,
  encodeCatShareCode,
} from '../cat/types';
import { evaluateCatPose } from '../cat/rig';
import { renderCat } from '../cat/renderer';
import { catAudio } from '../audio/sfx';

interface CustomizeTabProps {
  appearance: CatAppearance;
  effectiveAppearance: CatAppearance;
  onChange: (next: CatAppearance) => void;
  trailStyle: TrailStyle;
  onTrailChange: (trail: TrailStyle) => void;
  voicePack: VoicePack;
  onVoiceChange: (voice: VoicePack) => void;
  volume: number;
  onVolumeChange: (v: number) => void;
  savedProfiles: SavedCatProfile[];
  onSaveProfile: (name: string) => void;
  onLoadProfile: (profile: SavedCatProfile) => void;
  onDeleteProfile: (id: string) => void;
  onImportShareCode: (code: string) => boolean;
  respectTimeOfDay: boolean;
  onToggleTimeOfDay: () => void;
  showBuddy: boolean;
  onToggleBuddy: () => void;
  seasonalAutoDress: boolean;
  onToggleSeasonalAutoDress: () => void;
  purrAsmr: boolean;
  onTogglePurrAsmr: () => void;
  partyMode: boolean;
  onTogglePartyMode: () => void;
  pomodoroMinutes: number;
  onPomodoroChange: (mins: number) => void;
  onTriggerBreak: () => void;
}

const PREVIEW_ANIMS: { id: AnimationId; label: string }[] = [
  { id: 'sit', label: 'Sit' },
  { id: 'walk', label: 'Walk' },
  { id: 'run', label: 'Run' },
  { id: 'bothPaws', label: 'Jump' },
  { id: 'drag', label: 'Drag' },
  { id: 'stretch', label: 'Stretch' },
  { id: 'purrTurn', label: 'Purr' },
  { id: 'yarnPounce', label: 'Pounce' },
  { id: 'featherLeap', label: 'Leap' },
  { id: 'treatNibble', label: 'Nibble' },
  { id: 'boxPeek', label: 'Box Peek' },
  { id: 'scratchPost', label: 'Scratch Post' },
  { id: 'breakWave', label: 'Break Wave' },
  { id: 'bunnyKick', label: 'Bunny Kick' },
  { id: 'biscuitKnead', label: 'Biscuits' },
  { id: 'zoomies', label: 'Zoomies' },
];

export const CustomizeTab: React.FC<CustomizeTabProps> = ({
  appearance,
  effectiveAppearance,
  onChange,
  trailStyle,
  onTrailChange,
  voicePack,
  onVoiceChange,
  volume,
  onVolumeChange,
  savedProfiles,
  onSaveProfile,
  onLoadProfile,
  onDeleteProfile,
  onImportShareCode,
  respectTimeOfDay,
  onToggleTimeOfDay,
  showBuddy,
  onToggleBuddy,
  seasonalAutoDress,
  onToggleSeasonalAutoDress,
  purrAsmr,
  onTogglePurrAsmr,
  partyMode,
  onTogglePartyMode,
  pomodoroMinutes,
  onPomodoroChange,
  onTriggerBreak,
}) => {
  const stageRef = useRef<HTMLCanvasElement | null>(null);
  const [previewAngle, setPreviewAngle] = useState<number>(Math.PI * 0.72);
  const [previewAnim, setPreviewAnim] = useState<AnimationId>('sit');
  const draggingRef = useRef<number | null>(null);
  const [newName, setNewName] = useState('');
  const [importInput, setImportInput] = useState('');
  const [shareMsg, setShareMsg] = useState<string | null>(null);

  const flashMsg = (m: string) => {
    setShareMsg(m);
    window.setTimeout(() => setShareMsg((cur) => (cur === m ? null : cur)), 2000);
  };

  useEffect(() => {
    const canvas = stageRef.current;
    if (!canvas) return;
    const width = 260;
    const height = 220;
    const dpr = window.devicePixelRatio || 1;
    canvas.width = Math.round(width * dpr);
    canvas.height = Math.round(height * dpr);
    const ctx = canvas.getContext('2d');
    if (!ctx) return;

    let raf = 0;
    const start = performance.now();
    const loop = (now: number) => {
      const meta = ANIMATION_MAP[previewAnim];
      const period = meta.frameCount / meta.fps;
      const t = ((now - start) / 1000 / period) % 1;
      ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
      ctx.clearRect(0, 0, width, height);

      const cx = width * 0.5;
      const cy = height * 0.72;
      ctx.fillStyle = '#E4E4E0';
      ctx.beginPath();
      ctx.ellipse(cx, cy + 8, 96, 26, 0, 0, Math.PI * 2);
      ctx.fill();

      const pose = evaluateCatPose(previewAnim, t);
      renderCat(ctx, {
        appearance: effectiveAppearance,
        pose,
        angleRad: previewAngle,
        cx,
        cy,
        scale: 56,
        showShadow: true,
      });
      raf = requestAnimationFrame(loop);
    };
    raf = requestAnimationFrame(loop);
    return () => cancelAnimationFrame(raf);
  }, [effectiveAppearance, previewAngle, previewAnim]);

  const randomize = () => {
    const pick = <T,>(arr: T[]): T => arr[Math.floor(Math.random() * arr.length)];
    const breed = pick(BREED_LIST).id;
    const next = createBreedAppearance(breed);
    next.pattern = pick<CoatPattern>(['solid', 'tabby', 'tuxedo', 'siamesePoint', 'calico', 'bengalSpots', 'sphynxSkin', 'cowSpots', 'tortoiseshell', 'rosettes']);
    next.useTipColors = Math.random() < 0.35;
    if (next.useTipColors) {
      next.earTipColor = pick(CURATED_SWATCHES);
      next.tailTipColor = pick(CURATED_SWATCHES);
    }
    next.eyeColor = pick(CURATED_SWATCHES);
    next.sockStyle = pick<SockStyle>(['none', 'frontPaws', 'backPaws', 'allFour', 'stripedKnee']);
    next.sockColor = pick(CURATED_SWATCHES);
    next.dressStyle = pick<DressStyle>([
      'none', 'maidDress', 'cozySweater', 'princessTutu', 'sailorSuit', 'wizardCape',
      'angelWings', 'miniBackpack', 'cozyHoodie', 'overalls', 'pumpkinSuit',
    ]);
    next.dressColor = pick(CURATED_SWATCHES);
    next.dressTrimColor = '#FFFFFF';
    next.collarStyle = pick<CollarStyle>(['none', 'classic', 'studded', 'ribbonBow', 'cozyScarf', 'flowerLei', 'necktie', 'pearlNecklace']);
    next.collarColor = pick(CURATED_SWATCHES);
    next.bellStyle = pick<BellStyle>(['none', 'goldBell', 'heartTag', 'starCharm', 'sushiCharm', 'fishTag', 'cloverTag']);
    next.hatStyle = pick<HatStyle>([
      'none', 'headBow', 'tinyCrown', 'beret', 'flowerClip', 'roundGlasses',
      'witchHat', 'halo', 'headphones', 'monocle', 'santaHat', 'pumpkinHat', 'strawHat', 'bunnyEars',
    ]);
    next.hatColor = pick(CURATED_SWATCHES);
    next.auraStyle = pick<AuraStyle>(['none', 'none', 'sparkleStars', 'sleepyMoon', 'loveHearts', 'autumnLeaves']);
    onChange(next);
    catAudio.playTrill();
  };

  return (
    <div style={{ flex: 1, display: 'flex', gap: 16, padding: '8px 22px 20px', overflow: 'hidden', minHeight: 0 }}>
      {/* Left Preview Stage */}
      <div
        style={{
          width: 280,
          flexShrink: 0,
          background: '#FFFFFF',
          borderRadius: 18,
          padding: 14,
          display: 'flex',
          flexDirection: 'column',
          alignItems: 'center',
          gap: 10,
          boxShadow: '0 2px 10px rgba(0,0,0,0.05)',
        }}
      >
        <div
          onMouseDown={(e) => {
            draggingRef.current = e.clientX;
          }}
          onMouseMove={(e) => {
            if (draggingRef.current !== null) {
              setPreviewAngle((a) => a + (e.clientX - (draggingRef.current ?? e.clientX)) * 0.025);
              draggingRef.current = e.clientX;
            }
          }}
          onMouseUp={() => {
            draggingRef.current = null;
          }}
          onMouseLeave={() => {
            draggingRef.current = null;
          }}
          onDoubleClick={() => catAudio.playMeow()}
          style={{
            background: '#F5F5F3',
            borderRadius: 14,
            width: '100%',
            display: 'flex',
            flexDirection: 'column',
            alignItems: 'center',
            paddingBottom: 6,
            cursor: 'ew-resize',
          }}
        >
          <canvas ref={stageRef} style={{ width: 260, height: 220, display: 'block' }} />
          <span style={{ fontSize: 10.5, color: '#888' }}>Drag left/right to spin 360°</span>
        </div>

        <strong style={{ fontSize: 14, color: '#171717' }}>
          {BREED_LIST.find((b) => b.id === appearance.breed)?.label ?? 'Custom Cat'}
        </strong>

        <div style={{ display: 'flex', flexWrap: 'wrap', gap: 5, justifyContent: 'center' }}>
          {PREVIEW_ANIMS.map((pa) => (
            <button
              key={pa.id}
              onClick={() => {
                setPreviewAnim(pa.id);
                if (pa.id === 'purrTurn' || pa.id === 'biscuitKnead' || pa.id === 'bunnyKick') catAudio.playPurr();
                else if (pa.id === 'bothPaws' || pa.id === 'yarnPounce' || pa.id === 'zoomies') catAudio.playTrill();
              }}
              style={pillStyle(previewAnim === pa.id)}
            >
              {pa.label}
            </button>
          ))}
        </div>

        <div style={{ display: 'flex', gap: 8, marginTop: 'auto' }}>
          <button onClick={randomize} style={pillStyle(false)}>
            Randomize Style
          </button>
          <button onClick={() => onChange(createBreedAppearance(appearance.breed))} style={pillStyle(false)}>
            Reset Breed
          </button>
        </div>
      </div>

      {/* Right Scrollable Studio Controls */}
      <div
        style={{
          flex: 1,
          overflowY: 'auto',
          paddingRight: 6,
          display: 'flex',
          flexDirection: 'column',
          gap: 14,
        }}
      >
        <SectionTitle text="0. Saved Wardrobe & Share Code (CAT1)" />
        <div style={{ display: 'flex', flexWrap: 'wrap', gap: 6, alignItems: 'center' }}>
          {savedProfiles.map((prof) => (
            <div key={prof.id} style={{ display: 'inline-flex', alignItems: 'center', gap: 2, background: '#FFF', borderRadius: 9999, padding: '2px 4px', boxShadow: '0 1px 3px rgba(0,0,0,0.06)' }}>
              <button
                onClick={() => {
                  onLoadProfile(prof);
                  catAudio.playTrill();
                  flashMsg(`Loaded "${prof.name}"`);
                }}
                style={{ border: 'none', background: 'transparent', padding: '4px 8px', fontSize: 11.5, fontWeight: 600, color: '#171717' }}
              >
                {prof.name}
              </button>
              <button
                title="Delete profile"
                onClick={() => onDeleteProfile(prof.id)}
                style={{ border: 'none', background: '#FCE4E4', color: '#911E1E', borderRadius: '50%', width: 18, height: 18, fontSize: 11, fontWeight: 700, padding: 0, lineHeight: '18px' }}
              >
                ×
              </button>
            </div>
          ))}
        </div>
        <div style={{ display: 'flex', flexWrap: 'wrap', gap: 6, alignItems: 'center' }}>
          <input
            type="text"
            placeholder="Preset name..."
            value={newName}
            onChange={(e) => setNewName(e.target.value)}
            style={{ padding: '5px 10px', borderRadius: 9999, border: '1px solid rgba(0,0,0,0.14)', fontSize: 11.5, width: 132 }}
          />
          <button
            onClick={() => {
              const nm = newName.trim() || BREED_LIST.find((b) => b.id === appearance.breed)?.label || 'Custom Cat';
              onSaveProfile(nm);
              setNewName('');
              flashMsg(`Saved "${nm}"`);
            }}
            style={pillStyle(true)}
          >
            + Save Current
          </button>
          <button
            onClick={() => {
              const code = encodeCatShareCode(appearance, trailStyle, voicePack);
              navigator.clipboard?.writeText(code).catch(() => {});
              setImportInput(code);
              flashMsg('Copied CAT1 code! Ready to share or paste into CatCursor.exe');
            }}
            style={pillStyle(false)}
          >
            Copy Share Code
          </button>
          <input
            type="text"
            placeholder="Paste CAT1:... code"
            value={importInput}
            onChange={(e) => setImportInput(e.target.value)}
            style={{ padding: '5px 10px', borderRadius: 9999, border: '1px solid rgba(0,0,0,0.14)', fontSize: 11, width: 155 }}
          />
          <button
            onClick={() => {
              if (onImportShareCode(importInput)) {
                catAudio.playTrill();
                flashMsg('Imported preset!');
              } else {
                flashMsg('Invalid CAT1 code');
              }
            }}
            style={pillStyle(false)}
          >
            Import
          </button>
          {shareMsg && <span style={{ fontSize: 11.5, fontWeight: 600, color: '#0A7B3E' }}>{shareMsg}</span>}
        </div>

        <SectionTitle text="1. Famous Breeds (12)" />
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, minmax(0, 1fr))', gap: 6 }}>
          {BREED_LIST.map((br) => {
            const preset = createBreedAppearance(br.id);
            const active = appearance.breed === br.id;
            return (
              <button
                key={br.id}
                onClick={() => {
                  onChange(createBreedAppearance(br.id));
                  catAudio.playMeow(1.05);
                }}
                style={{
                  border: 'none',
                  borderRadius: 10,
                  padding: '7px 10px',
                  background: active ? '#ECC034' : '#FFFFFF',
                  color: '#171717',
                  fontSize: 12,
                  fontWeight: 600,
                  display: 'flex',
                  alignItems: 'center',
                  gap: 8,
                  boxShadow: '0 1px 3px rgba(0,0,0,0.06)',
                }}
              >
                <span
                  style={{
                    width: 13,
                    height: 13,
                    borderRadius: '50%',
                    background: preset.primaryColor,
                    border: '1px solid rgba(0,0,0,0.2)',
                    flexShrink: 0,
                  }}
                />
                <span style={{ whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{br.label}</span>
              </button>
            );
          })}
        </div>

        <SectionTitle text="2. Fur, Skin & Eyes" />
        <EnumRow<CoatPattern>
          label="Coat Pattern"
          value={appearance.pattern}
          options={[
            ['solid', 'Solid'],
            ['tabby', 'Tabby'],
            ['tuxedo', 'Tuxedo'],
            ['siamesePoint', 'Points'],
            ['calico', 'Calico'],
            ['bengalSpots', 'Bengal'],
            ['sphynxSkin', 'Skin/Fold'],
            ['cowSpots', 'Cow Spots'],
            ['tortoiseshell', 'Tortoiseshell'],
            ['rosettes', 'Rosettes'],
          ]}
          onSelect={(pattern) => onChange({ ...appearance, pattern })}
        />
        <EnumRow<EarStyle>
          label="Ear Shape"
          value={appearance.earStyle}
          options={[
            ['classic', 'Classic'],
            ['folded', 'Folded'],
            ['tufted', 'Tufted'],
            ['largeFlared', 'Large'],
          ]}
          onSelect={(earStyle) => onChange({ ...appearance, earStyle })}
        />
        <ColorRow label="Fur / Skin" value={appearance.primaryColor} onSelect={(primaryColor) => onChange({ ...appearance, primaryColor })} />
        <ColorRow label="Markings" value={appearance.secondaryColor} onSelect={(secondaryColor) => onChange({ ...appearance, secondaryColor })} />
        <ColorRow label="Belly / Accent" value={appearance.patchColor} onSelect={(patchColor) => onChange({ ...appearance, patchColor })} />
        <ColorRow label="Eye Color" value={appearance.eyeColor} onSelect={(eyeColor) => onChange({ ...appearance, eyeColor })} />
        <EnumRow<'off' | 'on'>
          label="Eye Ring"
          value={appearance.useEyeRim ? 'on' : 'off'}
          options={[
            ['off', 'Classic Iris'],
            ['on', 'Outer White Rim'],
          ]}
          onSelect={(v) => onChange({ ...appearance, useEyeRim: v === 'on' })}
        />
        <ColorRow label="Nose / Ear" value={appearance.noseColor} onSelect={(noseColor) => onChange({ ...appearance, noseColor })} />
        <EnumRow<'off' | 'on'>
          label="Ear & Tail Tips"
          value={appearance.useTipColors ? 'on' : 'off'}
          options={[
            ['off', 'Match Coat'],
            ['on', 'Custom Tip Colors'],
          ]}
          onSelect={(v) => onChange({ ...appearance, useTipColors: v === 'on' })}
        />
        <ColorRow label="Ear Tip Color" value={appearance.earTipColor} onSelect={(earTipColor) => onChange({ ...appearance, earTipColor })} />
        <ColorRow label="Tail Tip Color" value={appearance.tailTipColor} onSelect={(tailTipColor) => onChange({ ...appearance, tailTipColor })} />

        <SectionTitle text="3. Feet Socks & Cute Outfits" />
        <EnumRow<SockStyle>
          label="Feet Socks"
          value={appearance.sockStyle}
          options={[
            ['none', 'None'],
            ['frontPaws', 'Front'],
            ['backPaws', 'Back'],
            ['allFour', 'All 4 Paws'],
            ['stripedKnee', 'Striped High'],
          ]}
          onSelect={(sockStyle) => onChange({ ...appearance, sockStyle })}
        />
        <ColorRow label="Sock Color" value={appearance.sockColor} onSelect={(sockColor) => onChange({ ...appearance, sockColor })} />

        <EnumRow<DressStyle>
          label="Cute Outfit"
          value={appearance.dressStyle}
          options={[
            ['none', 'None'],
            ['maidDress', 'Maid Dress'],
            ['cozySweater', 'Sweater'],
            ['princessTutu', 'Princess Tutu'],
            ['sailorSuit', 'Sailor'],
            ['wizardCape', 'Wizard Cape'],
            ['angelWings', 'Angel Wings'],
            ['miniBackpack', 'Backpack'],
            ['cozyHoodie', 'Hoodie'],
            ['overalls', 'Overalls'],
            ['pumpkinSuit', 'Pumpkin'],
          ]}
          onSelect={(dressStyle) => onChange({ ...appearance, dressStyle })}
        />
        <ColorRow label="Dress Color" value={appearance.dressColor} onSelect={(dressColor) => onChange({ ...appearance, dressColor })} />
        <ColorRow label="Dress Trim" value={appearance.dressTrimColor} onSelect={(dressTrimColor) => onChange({ ...appearance, dressTrimColor })} />

        <SectionTitle text="4. Collars, Bells & Head Accessories" />
        <EnumRow<CollarStyle>
          label="Collar"
          value={appearance.collarStyle}
          options={[
            ['none', 'None'],
            ['classic', 'Classic'],
            ['studded', 'Studded'],
            ['ribbonBow', 'Bowtie'],
            ['cozyScarf', 'Scarf'],
            ['flowerLei', 'Flower Lei'],
            ['necktie', 'Necktie'],
            ['pearlNecklace', 'Pearls'],
          ]}
          onSelect={(collarStyle) => onChange({ ...appearance, collarStyle })}
        />
        <ColorRow label="Collar Color" value={appearance.collarColor} onSelect={(collarColor) => onChange({ ...appearance, collarColor })} />

        <EnumRow<BellStyle>
          label="Bell / Charm"
          value={appearance.bellStyle}
          options={[
            ['none', 'None'],
            ['goldBell', 'Jingle Bell'],
            ['heartTag', 'Heart Tag'],
            ['starCharm', 'Star Charm'],
            ['sushiCharm', 'Sushi'],
            ['fishTag', 'Fish Tag'],
            ['cloverTag', 'Clover'],
          ]}
          onSelect={(bellStyle) => onChange({ ...appearance, bellStyle })}
        />
        <ColorRow label="Bell Color" value={appearance.bellColor} onSelect={(bellColor) => onChange({ ...appearance, bellColor })} />

        <EnumRow<HatStyle>
          label="Head Extra"
          value={appearance.hatStyle}
          options={[
            ['none', 'None'],
            ['headBow', 'Bow'],
            ['tinyCrown', 'Crown'],
            ['beret', 'Beret'],
            ['flowerClip', 'Flower'],
            ['roundGlasses', 'Glasses'],
            ['witchHat', 'Witch Hat'],
            ['halo', 'Halo'],
            ['headphones', 'Headphones'],
            ['monocle', 'Monocle'],
            ['santaHat', 'Santa Hat'],
            ['pumpkinHat', 'Pumpkin'],
            ['strawHat', 'Straw Hat'],
            ['bunnyEars', 'Bunny Ears'],
          ]}
          onSelect={(hatStyle) => onChange({ ...appearance, hatStyle })}
        />
        <ColorRow label="Extra Color" value={appearance.hatColor} onSelect={(hatColor) => onChange({ ...appearance, hatColor })} />
        <EnumRow<AuraStyle>
          label="Mood Aura"
          value={appearance.auraStyle}
          options={[
            ['none', 'None'],
            ['sparkleStars', 'Sparkle Stars'],
            ['sleepyMoon', 'Sleepy Moon'],
            ['rainCloud', 'Rain Cloud'],
            ['loveHearts', 'Love Hearts'],
            ['autumnLeaves', 'Autumn Leaves'],
          ]}
          onSelect={(auraStyle) => onChange({ ...appearance, auraStyle })}
        />

        <SectionTitle text="5. Trails, Voice & Behavior" />
        <EnumRow<TrailStyle>
          label="Cursor Trail"
          value={trailStyle}
          options={[
            ['none', 'None'],
            ['pawPrints', 'Paw Prints'],
            ['sparkles', 'Sparkles'],
            ['hearts', 'Hearts'],
            ['blossoms', 'Blossoms'],
          ]}
          onSelect={onTrailChange}
        />
        <EnumRow<VoicePack>
          label="Cat Voice"
          value={voicePack}
          options={[
            ['classic', 'Classic'],
            ['kitten', 'Kitten'],
            ['chonky', 'Chonky Purr'],
            ['trillOnly', 'Trill Only'],
            ['silent', 'Silent'],
          ]}
          onSelect={(vp) => {
            onVoiceChange(vp);
            catAudio.setVoicePack(vp);
            catAudio.playMeow();
          }}
        />
        <div style={{ display: 'flex', alignItems: 'center', gap: 10, flexWrap: 'wrap' }}>
          <span style={{ width: 92, fontSize: 11.5, fontWeight: 600, color: '#444', flexShrink: 0 }}>
            Volume ({Math.round(volume * 100)}%)
          </span>
          <input
            type="range"
            min={0}
            max={1}
            step={0.05}
            value={volume}
            onChange={(e) => onVolumeChange(Number(e.target.value))}
            style={{ width: 150, accentColor: '#ECC034' }}
          />
          <button onClick={onToggleTimeOfDay} style={pillStyle(respectTimeOfDay)}>
            {respectTimeOfDay ? 'Time-of-Day Mood: On' : 'Time-of-Day Mood: Off'}
          </button>
          <button onClick={onToggleBuddy} style={pillStyle(showBuddy)}>
            {showBuddy ? 'Taskbar Buddy: On' : 'Taskbar Buddy: Off'}
          </button>
          <button onClick={onToggleSeasonalAutoDress} style={pillStyle(seasonalAutoDress)}>
            {seasonalAutoDress ? 'Seasonal Auto-Dress: On' : 'Seasonal Auto-Dress: Off'}
          </button>
          <button onClick={onTogglePurrAsmr} style={pillStyle(purrAsmr)}>
            {purrAsmr ? 'Purr ASMR Loop: On' : 'Purr ASMR Loop: Off'}
          </button>
          <button onClick={onTogglePartyMode} style={pillStyle(partyMode)}>
            {partyMode ? 'Party Mode (3 Cats): On' : 'Party Mode (3 Cats): Off'}
          </button>
        </div>
        <div style={{ display: 'flex', alignItems: 'center', gap: 6, flexWrap: 'wrap' }}>
          <span style={{ width: 92, fontSize: 11.5, fontWeight: 600, color: '#444', flexShrink: 0 }}>
            Break Timer
          </span>
          {[0, 25, 50].map((m) => (
            <button key={m} onClick={() => onPomodoroChange(m)} style={pillStyle(pomodoroMinutes === m)}>
              {m === 0 ? 'Off' : `${m}m`}
            </button>
          ))}
          <button onClick={onTriggerBreak} style={pillStyle(false)}>
            Break Wave Now
          </button>
        </div>
      </div>
    </div>
  );
};

const pillStyle = (active: boolean): React.CSSProperties => ({
  border: 'none',
  borderRadius: 9999,
  padding: '5px 11px',
  fontSize: 11.5,
  fontWeight: 600,
  background: active ? '#ECC034' : '#F2F2F0',
  color: '#171717',
  boxShadow: '0 1px 2px rgba(0,0,0,0.05)',
});

const SectionTitle: React.FC<{ text: string }> = ({ text }) => (
  <div style={{ fontSize: 13, fontWeight: 700, color: '#171717', marginTop: 4 }}>{text}</div>
);

function EnumRow<T extends string>({
  label,
  value,
  options,
  onSelect,
}: {
  label: string;
  value: T;
  options: [T, string][];
  onSelect: (v: T) => void;
}) {
  return (
    <div style={{ display: 'flex', alignItems: 'center', gap: 6, flexWrap: 'wrap' }}>
      <span style={{ width: 92, fontSize: 11.5, fontWeight: 600, color: '#444', flexShrink: 0 }}>{label}</span>
      {options.map(([opt, name]) => (
        <button key={opt} onClick={() => onSelect(opt)} style={pillStyle(value === opt)}>
          {name}
        </button>
      ))}
    </div>
  );
}

const ColorRow: React.FC<{ label: string; value: string; onSelect: (hex: string) => void }> = ({ label, value, onSelect }) => (
  <div style={{ display: 'flex', alignItems: 'center', gap: 5, flexWrap: 'wrap' }}>
    <span style={{ width: 92, fontSize: 11.5, fontWeight: 600, color: '#444', flexShrink: 0 }}>{label}</span>
    {CURATED_SWATCHES.map((hex) => {
      const sel = value.toUpperCase() === hex.toUpperCase();
      return (
        <button
          key={hex}
          onClick={() => onSelect(hex)}
          title={hex}
          style={{
            width: 19,
            height: 19,
            borderRadius: 4,
            background: hex,
            border: sel ? '2px solid #141418' : '1px solid rgba(0,0,0,0.2)',
            padding: 0,
          }}
        />
      );
    })}
    <label
      style={{
        display: 'inline-flex',
        alignItems: 'center',
        gap: 4,
        fontSize: 11,
        fontWeight: 600,
        color: '#333',
        background: '#FFF',
        borderRadius: 9999,
        padding: '2px 8px',
        border: '1px solid rgba(0,0,0,0.12)',
        cursor: 'pointer',
      }}
    >
      <span>Custom</span>
      <input
        type="color"
        value={value}
        onChange={(e) => onSelect(e.target.value)}
        style={{ width: 18, height: 18, border: 'none', padding: 0, background: 'transparent' }}
      />
    </label>
  </div>
);
