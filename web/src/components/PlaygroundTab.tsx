import React, { useEffect, useRef, useState } from 'react';
import { ANIMATION_MAP, AnimationId, BREED_LIST, CatAppearance, CatSkin, DockActionId, ToyType, createBreedAppearance } from '../cat/types';
import { CatSpriteCanvas } from './CatSpriteCanvas';
import { catAudio } from '../audio/sfx';

export interface PlaygroundCommand {
  action: DockActionId;
  nonce: number;
}

interface DesktopFile {
  id: string;
  name: string;
  ext: 'TXT' | 'ZIP' | 'ALIAS';
  x: number;
  y: number;
  tags: string[];
  content: string;
  created: string;
  sizeLabel: string;
}

interface OpenWindow {
  id: string;
  kind: 'text' | 'info' | 'quicklook';
  fileId: string;
  x: number;
  y: number;
  z: number;
}

interface ContextMenuState {
  fileId: string;
  x: number;
  y: number;
  openWithSubmenu: boolean;
}

interface PlaygroundTabProps {
  skin: CatSkin;
  appearance: CatAppearance;
  activeDockAction: DockActionId;
  volume: number;
  volumeOpen: boolean;
  onVolumeChange: (v: number) => void;
  onToggleVolumePanel: () => void;
  onCycleBreed: () => void;
  onDockTrigger: (action: DockActionId) => void;
  yarnPos: { x: number; y: number };
  yarnAngle: number;
  onYarnDragStart: () => void;
  onYarnMove: (x: number, y: number, angle: number) => void;
  onYarnDragEnd: (vx?: number, vy?: number) => void;
  toyType: ToyType;
  onSelectToy: (toy: ToyType) => void;
  boxPos: { x: number; y: number };
  onBoxMove: (x: number, y: number) => void;
  propPos: { x: number; y: number };
  onPropDragStart: () => void;
  onPropMove: (x: number, y: number) => void;
  onPropDragEnd: (vx: number, vy: number) => void;
  onPropInteract: (kind: 'scratchPost' | 'foodBowl') => void;
  onDropTreat: (x: number, y: number) => void;
  onTriggerCatnip: () => void;
  mood: number;
  partyMode: boolean;
  pomodoroMinutes: number;
  breakBannerText: string | null;
  onDismissBreak: () => void;
  onTriggerBreak: () => void;
  showBuddy: boolean;
  buddyAnim: AnimationId;
  onPetBuddy: () => void;
  onWindowBoundsChange?: (bounds: { x: number; y: number; w: number; h: number }[]) => void;
}

const TAG_COLORS = [
  { name: 'Red', hex: '#FF3B30' },
  { name: 'Orange', hex: '#FF9500' },
  { name: 'Yellow', hex: '#FFCC00' },
  { name: 'Green', hex: '#34C759' },
  { name: 'Blue', hex: '#007AFF' },
  { name: 'Purple', hex: '#AF52DE' },
  { name: 'Gray', hex: '#8E8E93' },
];

const INITIAL_CONTENT = `meow
meow meow
meow meow meow

To do
1. Nap
2. Catch the yarn
3. Nap again`;

const DOCK_ITEMS: { id: DockActionId; label: string; anim: AnimationId; angle: number; progress?: number }[] = [
  { id: 'move', label: 'Move', anim: 'walk', angle: Math.PI * 0.78 },
  { id: 'leftClick', label: 'Left click', anim: 'leftPaw', angle: Math.PI * 0.72, progress: 0.45 },
  { id: 'rightClick', label: 'Right click', anim: 'rightPaw', angle: Math.PI * 0.72, progress: 0.45 },
  { id: 'middleClick', label: 'Middle click', anim: 'bothPaws', angle: Math.PI * 0.52, progress: 0.42 },
  { id: 'dragYarn', label: 'Drag yarn', anim: 'stretch', angle: Math.PI * 0.75, progress: 0.52 },
  { id: 'load', label: 'Load', anim: 'loading', angle: Math.PI * 0.55 },
  { id: 'scroll', label: 'Scroll', anim: 'roll', angle: Math.PI * 0.75, progress: 0.06 },
  { id: 'volume', label: 'Volume', anim: 'meow', angle: Math.PI * 0.68, progress: 0.45 },
  { id: 'shakeGently', label: 'Shake gently', anim: 'purrTurn', angle: Math.PI * 0.55, progress: 0.16 },
  { id: 'shakeHard', label: 'Shake hard', anim: 'spinFall', angle: Math.PI * 0.80, progress: 0.50 },
  { id: 'rest', label: 'Rest', anim: 'sleep', angle: Math.PI * 0.68 },
  { id: 'skin', label: 'Orange cat', anim: 'sit', angle: Math.PI * 0.68, progress: 0.12 },
];

export const PlaygroundTab: React.FC<PlaygroundTabProps> = ({
  skin,
  appearance,
  activeDockAction,
  volume,
  volumeOpen,
  onVolumeChange,
  onToggleVolumePanel,
  onCycleBreed,
  onDockTrigger,
  yarnPos,
  yarnAngle,
  onYarnDragStart,
  onYarnMove,
  onYarnDragEnd,
  toyType,
  onSelectToy,
  boxPos,
  onBoxMove,
  propPos,
  onPropDragStart,
  onPropMove,
  onPropDragEnd,
  onPropInteract,
  onDropTreat,
  onTriggerCatnip,
  mood,
  partyMode,
  pomodoroMinutes,
  breakBannerText,
  onDismissBreak,
  onTriggerBreak,
  showBuddy,
  buddyAnim,
  onPetBuddy,
  onWindowBoundsChange,
}) => {
  const containerRef = useRef<HTMLDivElement | null>(null);

  const [files, setFiles] = useState<DesktopFile[]>([
    {
      id: 'meow-txt',
      name: 'meow.txt',
      ext: 'TXT',
      x: 720,
      y: 20,
      tags: [],
      content: INITIAL_CONTENT,
      created: 'Thursday, December 24, 2026',
      sizeLabel: '74 bytes (4 KB on disk)',
    },
  ]);
  const [selectedFileId, setSelectedFileId] = useState<string | null>(null);
  const [renamingId, setRenamingId] = useState<string | null>(null);
  const [renameText, setRenameText] = useState('');
  const [clipboardFile, setClipboardFile] = useState<DesktopFile | null>(null);
  const [toast, setToast] = useState<string | null>(null);

  const [windows, setWindows] = useState<OpenWindow[]>([]);
  const topZRef = useRef(20);
  const [contextMenu, setContextMenu] = useState<ContextMenuState | null>(null);

  // Dragging refs
  const dragFileRef = useRef<{ id: string; ox: number; oy: number; moved: boolean } | null>(null);
  const dragWinRef = useRef<{ id: string; ox: number; oy: number } | null>(null);
  const dragYarnRef = useRef<{ ox: number; oy: number; lastX: number; lastY: number; lastT: number; vx: number; vy: number; ang: number } | null>(null);
  const dragBoxRef = useRef<{ ox: number; oy: number } | null>(null);
  const dragPropRef = useRef<{ ox: number; oy: number; lastX: number; lastY: number; lastT: number; vx: number; vy: number; moved: boolean } | null>(null);
  const draggingVolRef = useRef(false);
  const volTrackRef = useRef<HTMLDivElement | null>(null);

  // Keep meow.txt positioned near top-right on initial measure
  useEffect(() => {
    const el = containerRef.current;
    if (!el) return;
    const rect = el.getBoundingClientRect();
    setFiles((prev) =>
      prev.map((f) => (f.id === 'meow-txt' && f.x === 720 ? { ...f, x: Math.max(40, rect.width - 108) } : f))
    );
  }, []);

  // Report open window bounds for cat walking on titlebars
  useEffect(() => {
    if (!onWindowBoundsChange) return;
    onWindowBoundsChange(
      windows.map((w) => ({
        x: w.x,
        y: w.y,
        w: w.kind === 'info' ? 304 : 316,
        h: w.kind === 'info' ? 190 : 220,
      }))
    );
  }, [windows, onWindowBoundsChange]);

  const showToast = (msg: string) => {
    setToast(msg);
    setTimeout(() => setToast((cur) => (cur === msg ? null : cur)), 1800);
  };

  const openWindowForFile = (fileId: string, kind: 'text' | 'info' | 'quicklook') => {
    const containerW = containerRef.current?.clientWidth ?? 820;
    const containerH = containerRef.current?.clientHeight ?? 500;
    topZRef.current += 1;
    const z = topZRef.current;
    setWindows((prev) => {
      const existing = prev.find((w) => w.fileId === fileId && w.kind === kind);
      if (existing) {
        return prev.map((w) => (w.id === existing.id ? { ...w, z } : w));
      }
      const offset = prev.length * 22;
      return [
        ...prev,
        {
          id: `${kind}-${fileId}-${Date.now()}`,
          kind,
          fileId,
          x: Math.max(48, Math.round(containerW * 0.5 - 156 + offset)),
          y: Math.max(36, Math.round(containerH * 0.34 - 80 + offset)),
          z,
        },
      ];
    });
  };

  const handleGlobalMouseMove = (e: MouseEvent) => {
    const rect = containerRef.current?.getBoundingClientRect();
    if (!rect) return;
    const rx = e.clientX - rect.left;
    const ry = e.clientY - rect.top;

    if (dragFileRef.current) {
      const df = dragFileRef.current;
      const nx = Math.max(12, Math.min(rect.width - 82, rx - df.ox));
      const ny = Math.max(10, Math.min(rect.height - 230, ry - df.oy));
      df.moved = true;
      setFiles((prev) => prev.map((f) => (f.id === df.id ? { ...f, x: nx, y: ny } : f)));
    }

    if (dragWinRef.current) {
      const dw = dragWinRef.current;
      const nx = Math.max(8, Math.min(rect.width - 260, rx - dw.ox));
      const ny = Math.max(6, Math.min(rect.height - 210, ry - dw.oy));
      setWindows((prev) => prev.map((w) => (w.id === dw.id ? { ...w, x: nx, y: ny } : w)));
    }

    if (dragBoxRef.current) {
      const db = dragBoxRef.current;
      const nx = Math.max(42, Math.min(rect.width - 42, rx - db.ox));
      const ny = Math.max(52, Math.min(rect.height - 195, ry - db.oy));
      onBoxMove(nx, ny);
    }

    if (dragPropRef.current) {
      const dp = dragPropRef.current;
      const nx = Math.max(32, Math.min(rect.width - 32, rx - dp.ox));
      const ny = Math.max(36, Math.min(rect.height - 195, ry - dp.oy));
      const nowT = performance.now();
      const dtSec = Math.max(0.012, (nowT - dp.lastT) / 1000);
      const svx = Math.max(-1100, Math.min(1100, (nx - dp.lastX) / dtSec));
      const svy = Math.max(-1100, Math.min(1100, (ny - dp.lastY) / dtSec));
      dp.vx = dp.vx * 0.45 + svx * 0.55;
      dp.vy = dp.vy * 0.45 + svy * 0.55;
      if (Math.hypot(nx - dp.lastX, ny - dp.lastY) > 3) dp.moved = true;
      dp.lastX = nx;
      dp.lastY = ny;
      dp.lastT = nowT;
      onPropMove(nx, ny);
    }

    if (dragYarnRef.current) {
      const dy = dragYarnRef.current;
      const nx = Math.max(24, Math.min(rect.width - 24, rx - dy.ox));
      const ny = Math.max(24, Math.min(rect.height - 195, ry - dy.oy));
      const nowT = performance.now();
      const dtSec = Math.max(0.012, (nowT - dy.lastT) / 1000);
      const svx = Math.max(-1100, Math.min(1100, (nx - dy.lastX) / dtSec));
      const svy = Math.max(-1100, Math.min(1100, (ny - dy.lastY) / dtSec));
      dy.vx = dy.vx * 0.45 + svx * 0.55;
      dy.vy = dy.vy * 0.45 + svy * 0.55;
      const dist = Math.hypot(nx - dy.lastX, ny - dy.lastY);
      dy.ang += (nx >= dy.lastX ? 1 : -1) * dist * 0.08;
      dy.lastX = nx;
      dy.lastY = ny;
      dy.lastT = nowT;
      onYarnMove(nx, ny, dy.ang);
    }

    if (draggingVolRef.current && volTrackRef.current) {
      const tr = volTrackRef.current.getBoundingClientRect();
      const ratio = 1 - Math.max(0, Math.min(1, (e.clientY - tr.top) / tr.height));
      onVolumeChange(ratio);
    }
  };

  const handleGlobalMouseUp = () => {
    dragFileRef.current = null;
    dragWinRef.current = null;
    dragBoxRef.current = null;
    if (dragPropRef.current) {
      const dp = dragPropRef.current;
      dragPropRef.current = null;
      onPropDragEnd(dp.vx, dp.vy);
      if (!dp.moved && (toyType === 'scratchPost' || toyType === 'foodBowl')) {
        onPropInteract(toyType);
      }
    }
    if (dragYarnRef.current) {
      const dy = dragYarnRef.current;
      dragYarnRef.current = null;
      onYarnDragEnd(dy.vx, dy.vy);
    }
    draggingVolRef.current = false;
  };

  useEffect(() => {
    window.addEventListener('mousemove', handleGlobalMouseMove);
    window.addEventListener('mouseup', handleGlobalMouseUp);
    return () => {
      window.removeEventListener('mousemove', handleGlobalMouseMove);
      window.removeEventListener('mouseup', handleGlobalMouseUp);
    };
  });

  const handleDuplicate = (file: DesktopFile) => {
    const base = file.name.replace(/\.txt$/i, '');
    const copyName = `${base} copy.txt`;
    const newId = `file-${Date.now()}`;
    setFiles((prev) => [
      ...prev,
      {
        ...file,
        id: newId,
        name: copyName,
        x: Math.max(24, file.x - 140),
        y: file.y + 34,
      },
    ]);
    setSelectedFileId(newId);
    catAudio.playPop();
  };

  const handleCompress = (file: DesktopFile) => {
    const newId = `zip-${Date.now()}`;
    setFiles((prev) => [
      ...prev,
      {
        ...file,
        id: newId,
        name: `${file.name}.zip`,
        ext: 'ZIP',
        x: Math.max(24, file.x - 90),
        y: file.y + 72,
        sizeLabel: '164 bytes (4 KB on disk)',
      },
    ]);
    setSelectedFileId(newId);
    catAudio.playPop();
  };

  const handleAlias = (file: DesktopFile) => {
    const newId = `alias-${Date.now()}`;
    setFiles((prev) => [
      ...prev,
      {
        ...file,
        id: newId,
        name: `${file.name} alias`,
        ext: 'ALIAS',
        x: Math.max(24, file.x - 95),
        y: file.y + 82,
      },
    ]);
    setSelectedFileId(newId);
    catAudio.playPop();
  };

  const handleTrash = (file: DesktopFile) => {
    setFiles((prev) => prev.filter((f) => f.id !== file.id));
    setWindows((prev) => prev.filter((w) => w.fileId !== file.id));
    if (selectedFileId === file.id) setSelectedFileId(null);
    catAudio.playPop();
    showToast(`Moved "${file.name}" to Trash`);
  };

  const toggleTag = (fileId: string, tagName: string) => {
    setFiles((prev) =>
      prev.map((f) => {
        if (f.id !== fileId) return f;
        const exists = f.tags.includes(tagName);
        return { ...f, tags: exists ? f.tags.filter((t) => t !== tagName) : [...f.tags, tagName] };
      })
    );
  };

  const handleVolumeTrackDown = (e: React.MouseEvent<HTMLDivElement>) => {
    e.stopPropagation();
    draggingVolRef.current = true;
    if (volTrackRef.current) {
      const tr = volTrackRef.current.getBoundingClientRect();
      const ratio = 1 - Math.max(0, Math.min(1, (e.clientY - tr.top) / tr.height));
      onVolumeChange(ratio);
    }
  };

  const activeFileForMenu = contextMenu ? files.find((f) => f.id === contextMenu.fileId) ?? null : null;

  return (
    <div
      ref={containerRef}
      style={{
        position: 'relative',
        flex: 1,
        display: 'flex',
        flexDirection: 'column',
        justifyContent: 'space-between',
        overflow: 'hidden',
      }}
      onMouseDown={() => {
        setSelectedFileId(null);
        setContextMenu(null);
        if (renamingId) setRenamingId(null);
      }}
    >
      {/* Desktop Area */}
      <div style={{ position: 'relative', flex: 1 }}>
        {/* Toy Switcher & Treats Bar */}
        <div
          data-no-drag-pose="true"
          onMouseDown={(e) => { if (e.button === 0) e.stopPropagation(); }}
          style={{
            position: 'absolute',
            left: 20,
            top: 12,
            display: 'flex',
            gap: 5,
            flexWrap: 'wrap',
            background: 'rgba(255,255,255,0.88)',
            backdropFilter: 'blur(10px)',
            borderRadius: 9999,
            padding: '4px 6px',
            boxShadow: '0 2px 10px rgba(0,0,0,0.06)',
            zIndex: 28,
          }}
        >
          {(
            [
              ['yarn', 'Yarn'],
              ['laser', 'Laser'],
              ['feather', 'Feather'],
              ['cardboardBox', 'Box'],
              ['butterfly', 'Butterfly'],
              ['paperPlane', 'Paper Plane'],
              ['scratchPost', 'Scratch Post'],
              ['foodBowl', 'Food Bowl'],
            ] as [ToyType, string][]
          ).map(([id, label]) => (
            <button
              key={id}
              onClick={() => {
                onSelectToy(id);
                catAudio.playPop();
              }}
              style={{
                border: 'none',
                borderRadius: 9999,
                padding: '4px 10px',
                fontSize: 11.5,
                fontWeight: 600,
                background: toyType === id ? '#ECC034' : '#F3F3F1',
                color: '#171717',
              }}
            >
              {label}
            </button>
          ))}
          <button
            onClick={() => {
              const w = containerRef.current?.clientWidth ?? 800;
              const h = containerRef.current?.clientHeight ?? 480;
              onDropTreat(Math.round(w * 0.48), Math.round(h * 0.46));
            }}
            style={{
              border: 'none',
              borderRadius: 9999,
              padding: '4px 10px',
              fontSize: 11.5,
              fontWeight: 600,
              background: '#FCE8D5',
              color: '#8C3B10',
            }}
          >
            Drop Treat
          </button>
          <button
            onClick={onTriggerCatnip}
            style={{
              border: 'none',
              borderRadius: 9999,
              padding: '4px 10px',
              fontSize: 11.5,
              fontWeight: 600,
              background: '#E3F7E8',
              color: '#1A6B38',
            }}
          >
            Catnip!
          </button>
          <button
            onClick={onTriggerBreak}
            style={{
              border: 'none',
              borderRadius: 9999,
              padding: '4px 10px',
              fontSize: 11.5,
              fontWeight: 600,
              background: '#FFF2CC',
              color: '#5C3C04',
            }}
          >
            Break Now
          </button>
          <span
            style={{
              borderRadius: 9999,
              padding: '4px 10px',
              fontSize: 11,
              fontWeight: 700,
              background: '#FFFFFF',
              color: '#2B2B2F',
              boxShadow: 'inset 0 0 0 1px rgba(0,0,0,0.08)',
            }}
          >
            Mood {mood}%{partyMode ? ' · Party ×3' : ''}{pomodoroMinutes > 0 ? ` · ${pomodoroMinutes}m` : ''}
          </span>
        </div>

        {/* Left Vertical Volume Slider (shown when Volume is clicked) */}
        {volumeOpen && (
          <div
            ref={volTrackRef}
            data-no-drag-pose="true"
            onMouseDown={handleVolumeTrackDown}
            style={{
              position: 'absolute',
              left: 28,
              top: '44%',
              transform: 'translateY(-50%)',
              width: 34,
              height: 224,
              borderRadius: 9999,
              background: '#FFFFFF',
              boxShadow: '0 6px 22px rgba(0,0,0,0.09)',
              overflow: 'hidden',
              zIndex: 25,
              display: 'flex',
              flexDirection: 'column',
              justifyContent: 'flex-end',
              padding: 3,
            }}
          >
            <div
              style={{
                width: '100%',
                height: `${Math.max(15, Math.round(volume * 100))}%`,
                borderRadius: 9999,
                background: '#ECC034',
                transition: draggingVolRef.current ? 'none' : 'height 80ms ease',
                display: 'flex',
                alignItems: 'flex-end',
                justifyContent: 'center',
                paddingBottom: 8,
              }}
            >
              <svg width="14" height="14" viewBox="0 0 24 24" fill="#171717">
                <path d="M3 10v4h4l5 5V5L7 10H3zm13.5 2c0-1.77-1.02-3.29-2.5-4.03v8.05c1.48-.73 2.5-2.25 2.5-4.02zM14 3.23v2.06c2.89.86 5 3.54 5 6.71s-2.11 5.85-5 6.71v2.06c4.01-.91 7-4.49 7-8.77s-2.99-7.86-7-8.77z" />
              </svg>
            </div>
          </div>
        )}

        {/* Desktop Files */}
        {files.map((file) => {
          const isSelected = selectedFileId === file.id;
          return (
            <div
              key={file.id}
              onMouseDown={(e) => {
                if (e.button === 1) return;
                e.stopPropagation();
                setSelectedFileId(file.id);
                setContextMenu(null);
                if (e.button !== 0) return;
                const rect = containerRef.current?.getBoundingClientRect();
                if (!rect) return;
                dragFileRef.current = {
                  id: file.id,
                  ox: e.clientX - rect.left - file.x,
                  oy: e.clientY - rect.top - file.y,
                  moved: false,
                };
              }}
              onDoubleClick={(e) => {
                e.stopPropagation();
                openWindowForFile(file.id, 'text');
              }}
              onContextMenu={(e) => {
                e.preventDefault();
                e.stopPropagation();
                setSelectedFileId(file.id);
                const rect = containerRef.current?.getBoundingClientRect();
                if (!rect) return;
                const menuW = 240;
                const menuH = 385;
                const rawX = e.clientX - rect.left;
                const rawY = e.clientY - rect.top;
                const clampedX = Math.min(rawX, rect.width - menuW - 14);
                const clampedY = Math.min(rawY, rect.height - menuH - 10);
                setContextMenu({
                  fileId: file.id,
                  x: Math.max(12, clampedX),
                  y: Math.max(12, clampedY),
                  openWithSubmenu: false,
                });
              }}
              style={{
                position: 'absolute',
                left: file.x,
                top: file.y,
                width: 78,
                display: 'flex',
                flexDirection: 'column',
                alignItems: 'center',
                gap: 5,
                zIndex: 8,
              }}
            >
              {/* macOS File Icon */}
              <div
                style={{
                  width: 56,
                  height: 64,
                  borderRadius: 6,
                  background: isSelected ? 'rgba(0,0,0,0.09)' : 'transparent',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  padding: 4,
                }}
              >
                <div
                  style={{
                    width: 44,
                    height: 54,
                    background: '#FFFFFF',
                    borderRadius: 3,
                    border: '1px solid rgba(0,0,0,0.12)',
                    boxShadow: '0 2px 6px rgba(0,0,0,0.08)',
                    position: 'relative',
                    display: 'flex',
                    flexDirection: 'column',
                    alignItems: 'center',
                    justifyContent: 'space-between',
                    padding: '10px 6px 6px',
                  }}
                >
                  {/* Folded Corner */}
                  <div
                    style={{
                      position: 'absolute',
                      top: 0,
                      right: 0,
                      width: 11,
                      height: 11,
                      background: 'linear-gradient(225deg, #efefef 50%, #e1e1e1 50%)',
                      borderBottomLeftRadius: 2,
                    }}
                  />
                  <div style={{ width: '100%', display: 'flex', flexDirection: 'column', gap: 3 }}>
                    <div style={{ height: 2, width: '72%', background: '#D4D4D4', borderRadius: 1 }} />
                    <div style={{ height: 2, width: '92%', background: '#D4D4D4', borderRadius: 1 }} />
                    <div style={{ height: 2, width: '80%', background: '#D4D4D4', borderRadius: 1 }} />
                    <div style={{ height: 2, width: '60%', background: '#D4D4D4', borderRadius: 1 }} />
                  </div>
                  <span style={{ fontSize: 8.5, fontWeight: 700, color: '#8A8A8E', letterSpacing: '0.03em' }}>
                    {file.ext}
                  </span>
                </div>
              </div>

              {/* Filename + Tags */}
              {renamingId === file.id ? (
                <input
                  autoFocus
                  value={renameText}
                  onChange={(e) => setRenameText(e.target.value)}
                  onMouseDown={(e) => e.stopPropagation()}
                  onKeyDown={(e) => {
                    if (e.key === 'Enter') {
                      const trimmed = renameText.trim();
                      if (trimmed) setFiles((prev) => prev.map((f) => (f.id === file.id ? { ...f, name: trimmed } : f)));
                      setRenamingId(null);
                    } else if (e.key === 'Escape') {
                      setRenamingId(null);
                    }
                  }}
                  onBlur={() => {
                    const trimmed = renameText.trim();
                    if (trimmed) setFiles((prev) => prev.map((f) => (f.id === file.id ? { ...f, name: trimmed } : f)));
                    setRenamingId(null);
                  }}
                  style={{
                    width: 82,
                    fontSize: 11,
                    textAlign: 'center',
                    borderRadius: 4,
                    border: '2px solid #007AFF',
                    outline: 'none',
                    padding: '1px 3px',
                    background: '#fff',
                  }}
                />
              ) : (
                <div
                  style={{
                    display: 'inline-flex',
                    alignItems: 'center',
                    gap: 4,
                    padding: '2px 7px',
                    borderRadius: 5,
                    background: isSelected ? '#0063E1' : 'transparent',
                    color: isSelected ? '#FFFFFF' : '#1A1A1A',
                    fontSize: 11.5,
                    fontWeight: 500,
                    textAlign: 'center',
                    lineHeight: 1.25,
                    wordBreak: 'break-word',
                  }}
                >
                  {file.tags.length > 0 && (
                    <span
                      style={{
                        width: 7,
                        height: 7,
                        borderRadius: '50%',
                        background: TAG_COLORS.find((t) => t.name === file.tags[file.tags.length - 1])?.hex ?? '#8E8E93',
                        flexShrink: 0,
                      }}
                    />
                  )}
                  <span>{file.name}</span>
                </div>
              )}
            </div>
          );
        })}

        {/* Restore button if user trashed all files */}
        {files.length === 0 && (
          <button
            onClick={(e) => {
              e.stopPropagation();
              const w = containerRef.current?.clientWidth ?? 820;
              setFiles([
                {
                  id: 'meow-txt',
                  name: 'meow.txt',
                  ext: 'TXT',
                  x: Math.max(40, w - 108),
                  y: 20,
                  tags: [],
                  content: INITIAL_CONTENT,
                  created: 'Thursday, December 24, 2026',
                  sizeLabel: '74 bytes (4 KB on disk)',
                },
              ]);
            }}
            style={{
              position: 'absolute',
              right: 26,
              top: 22,
              border: '1px solid rgba(0,0,0,0.1)',
              background: '#fff',
              borderRadius: 9999,
              padding: '6px 12px',
              fontSize: 12,
              color: '#555',
            }}
          >
            Restore meow.txt
          </button>
        )}

        {/* Open macOS Windows */}
        {windows.map((win) => {
          const file = files.find((f) => f.id === win.fileId);
          if (!file) return null;
          const isInfo = win.kind === 'info';
          return (
            <div
              key={win.id}
              onMouseDown={(e) => {
                if (e.button !== 0) return;
                e.stopPropagation();
                topZRef.current += 1;
                const z = topZRef.current;
                setWindows((prev) => prev.map((w) => (w.id === win.id ? { ...w, z } : w)));
              }}
              style={{
                position: 'absolute',
                left: win.x,
                top: win.y,
                width: isInfo ? 304 : 316,
                background: '#FFFFFF',
                borderRadius: 11,
                boxShadow: '0 16px 40px rgba(0,0,0,0.16), 0 0 0 1px rgba(0,0,0,0.08)',
                overflow: 'hidden',
                zIndex: win.z,
              }}
            >
              {/* macOS Titlebar */}
              <div
                onMouseDown={(e) => {
                  if (e.button !== 0) return;
                  e.stopPropagation();
                  const rect = containerRef.current?.getBoundingClientRect();
                  if (!rect) return;
                  topZRef.current += 1;
                  const z = topZRef.current;
                  setWindows((prev) => prev.map((w) => (w.id === win.id ? { ...w, z } : w)));
                  dragWinRef.current = {
                    id: win.id,
                    ox: e.clientX - rect.left - win.x,
                    oy: e.clientY - rect.top - win.y,
                  };
                }}
                style={{
                  height: 30,
                  background: '#F6F6F6',
                  borderBottom: '1px solid rgba(0,0,0,0.08)',
                  display: 'flex',
                  alignItems: 'center',
                  padding: '0 11px',
                  position: 'relative',
                }}
              >
                <div style={{ display: 'flex', gap: 7, zIndex: 2 }}>
                  <button
                    title="Close"
                    onMouseDown={(e) => e.stopPropagation()}
                    onClick={(e) => {
                      e.stopPropagation();
                      setWindows((prev) => prev.filter((w) => w.id !== win.id));
                      catAudio.playPop();
                    }}
                    style={{
                      width: 12,
                      height: 12,
                      borderRadius: '50%',
                      border: 'none',
                      background: '#FF5F57',
                      padding: 0,
                    }}
                  />
                  <span style={{ width: 12, height: 12, borderRadius: '50%', background: '#FEBC2E', display: 'inline-block' }} />
                  <span style={{ width: 12, height: 12, borderRadius: '50%', background: '#28C840', display: 'inline-block' }} />
                </div>
                <div
                  style={{
                    position: 'absolute',
                    inset: 0,
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'center',
                    fontSize: 12,
                    fontWeight: 600,
                    color: '#2B2B2B',
                    pointerEvents: 'none',
                  }}
                >
                  {isInfo ? `${file.name} Info` : file.name}
                </div>
              </div>

              {/* Window Content */}
              {isInfo ? (
                <div
                  style={{
                    padding: '14px 18px 16px',
                    fontSize: 11.5,
                    lineHeight: 1.65,
                    color: '#262626',
                    display: 'grid',
                    gridTemplateColumns: '64px 1fr',
                    gap: '2px 8px',
                  }}
                >
                  <strong style={{ textAlign: 'right', color: '#444' }}>Kind:</strong>
                  <span>{file.ext === 'ZIP' ? 'ZIP Archive' : 'Plain Text Document'}</span>
                  <strong style={{ textAlign: 'right', color: '#444' }}>Size:</strong>
                  <span>{file.sizeLabel}</span>
                  <strong style={{ textAlign: 'right', color: '#444' }}>Where:</strong>
                  <span>Macintosh HD › Users › cat › Desktop</span>
                  <strong style={{ textAlign: 'right', color: '#444' }}>Created:</strong>
                  <span>{file.created}</span>
                  <strong style={{ textAlign: 'right', color: '#444' }}>Tags:</strong>
                  <span>{file.tags.length > 0 ? file.tags.join(', ') : 'None'}</span>
                </div>
              ) : (
                <textarea
                  value={file.content}
                  onMouseDown={(e) => e.stopPropagation()}
                  onChange={(e) => {
                    const val = e.target.value;
                    setFiles((prev) => prev.map((f) => (f.id === file.id ? { ...f, content: val } : f)));
                  }}
                  style={{
                    width: '100%',
                    height: 210,
                    border: 'none',
                    outline: 'none',
                    resize: 'none',
                    padding: '12px 16px',
                    fontSize: 13,
                    lineHeight: 1.5,
                    color: '#171717',
                    background: '#FFFFFF',
                  }}
                />
              )}
            </div>
          );
        })}

        {/* Finder Right-Click Context Menu */}
        {contextMenu && activeFileForMenu && (
          <div
            data-no-drag-pose="true"
            onMouseDown={(e) => e.stopPropagation()}
            style={{
              position: 'absolute',
              left: contextMenu.x,
              top: contextMenu.y,
              width: 226,
              background: 'rgba(246, 246, 248, 0.96)',
              backdropFilter: 'blur(18px)',
              borderRadius: 9,
              boxShadow: '0 14px 34px rgba(0,0,0,0.18), 0 0 0 1px rgba(0,0,0,0.09)',
              padding: '5px',
              zIndex: 55,
              fontSize: 12.5,
              color: '#1D1D1F',
            }}
          >
            <MenuRow
              label="Open"
              onClick={() => {
                openWindowForFile(activeFileForMenu.id, 'text');
                setContextMenu(null);
              }}
            />
            <div
              style={{ position: 'relative' }}
              onMouseEnter={() => setContextMenu((c) => (c ? { ...c, openWithSubmenu: true } : c))}
              onMouseLeave={() => setContextMenu((c) => (c ? { ...c, openWithSubmenu: false } : c))}
            >
              <MenuRow label="Open With" hasSubmenu active={contextMenu.openWithSubmenu} onClick={() => {}} />
              {contextMenu.openWithSubmenu && (
                <div
                  style={{
                    position: 'absolute',
                    right: '100%',
                    top: -4,
                    marginRight: 4,
                    width: 174,
                    background: 'rgba(246, 246, 248, 0.97)',
                    backdropFilter: 'blur(18px)',
                    borderRadius: 9,
                    boxShadow: '0 12px 30px rgba(0,0,0,0.18), 0 0 0 1px rgba(0,0,0,0.09)',
                    padding: 5,
                    zIndex: 60,
                  }}
                >
                  <MenuRow
                    label="TextEdit (default)"
                    onClick={() => {
                      openWindowForFile(activeFileForMenu.id, 'text');
                      setContextMenu(null);
                    }}
                  />
                  <div style={{ height: 1, background: 'rgba(0,0,0,0.09)', margin: '4px 6px' }} />
                  <MenuRow label="App Store..." onClick={() => { showToast('Cat App Store: 10/10 purrs'); setContextMenu(null); }} />
                  <MenuRow label="Other..." onClick={() => { openWindowForFile(activeFileForMenu.id, 'text'); setContextMenu(null); }} />
                </div>
              )}
            </div>
            <MenuDivider />
            <MenuRow
              label="Move to Trash"
              onClick={() => {
                handleTrash(activeFileForMenu);
                setContextMenu(null);
              }}
            />
            <MenuDivider />
            <MenuRow
              label="Get Info"
              onClick={() => {
                openWindowForFile(activeFileForMenu.id, 'info');
                setContextMenu(null);
              }}
            />
            <MenuRow
              label="Rename"
              onClick={() => {
                setRenamingId(activeFileForMenu.id);
                setRenameText(activeFileForMenu.name);
                setContextMenu(null);
              }}
            />
            <MenuRow
              label={`Compress "${activeFileForMenu.name}"`}
              onClick={() => {
                handleCompress(activeFileForMenu);
                setContextMenu(null);
              }}
            />
            <MenuRow
              label="Duplicate"
              onClick={() => {
                handleDuplicate(activeFileForMenu);
                setContextMenu(null);
              }}
            />
            <MenuRow
              label="Make Alias"
              onClick={() => {
                handleAlias(activeFileForMenu);
                setContextMenu(null);
              }}
            />
            <MenuRow
              label="Quick Look"
              onClick={() => {
                openWindowForFile(activeFileForMenu.id, 'text');
                setContextMenu(null);
              }}
            />
            <MenuDivider />
            <MenuRow
              label="Copy"
              onClick={() => {
                setClipboardFile(activeFileForMenu);
                showToast(`Copied "${activeFileForMenu.name}"`);
                setContextMenu(null);
              }}
            />
            <MenuRow
              label="Share..."
              onClick={() => {
                showToast(clipboardFile ? `Shared ${clipboardFile.name}` : `Shared ${activeFileForMenu.name}`);
                setContextMenu(null);
              }}
            />
            <MenuDivider />
            <div style={{ display: 'flex', alignItems: 'center', gap: 7, padding: '5px 10px 3px' }}>
              {TAG_COLORS.map((tc) => {
                const tagged = activeFileForMenu.tags.includes(tc.name);
                return (
                  <button
                    key={tc.name}
                    title={tc.name}
                    onClick={() => toggleTag(activeFileForMenu.id, tc.name)}
                    style={{
                      width: 12,
                      height: 12,
                      borderRadius: '50%',
                      border: tagged ? '2px solid #171717' : 'none',
                      background: tc.hex,
                      padding: 0,
                    }}
                  />
                );
              })}
            </div>
            <MenuRow label="Tags..." onClick={() => setContextMenu(null)} />
            <MenuDivider />
            <MenuRow label="Quick Actions" hasSubmenu onClick={() => setContextMenu(null)} />
            <MenuRow label="Services" hasSubmenu onClick={() => setContextMenu(null)} />
          </div>
        )}

        {/* Break Banner */}
        {breakBannerText && (
          <div
            onClick={onDismissBreak}
            style={{
              position: 'absolute',
              top: 10,
              left: '50%',
              transform: 'translateX(-50%)',
              background: '#FEF0B2',
              border: '1.5px solid #E0AA20',
              borderRadius: 9999,
              padding: '6px 14px',
              fontSize: 12,
              fontWeight: 700,
              color: '#342408',
              boxShadow: '0 4px 14px rgba(0,0,0,0.10)',
              cursor: 'pointer',
              zIndex: 45,
            }}
          >
            Break Time! {breakBannerText} (click to dismiss)
          </div>
        )}

        {/* Draggable Golden Yarn Ball (when yarn toy selected) */}
        {toyType === 'yarn' && (
          <div
            data-no-drag-pose="true"
            onMouseDown={(e) => {
              if (e.button !== 0) return;
              e.stopPropagation();
              const rect = containerRef.current?.getBoundingClientRect();
              if (!rect) return;
              dragYarnRef.current = {
                ox: e.clientX - rect.left - yarnPos.x,
                oy: e.clientY - rect.top - yarnPos.y,
                lastX: yarnPos.x,
                lastY: yarnPos.y,
                lastT: performance.now(),
                vx: 0,
                vy: 0,
                ang: yarnAngle,
              };
              onYarnDragStart();
              catAudio.playPop();
            }}
            style={{
              position: 'absolute',
              left: yarnPos.x - 22,
              top: yarnPos.y - 22,
              width: 56,
              height: 46,
              zIndex: 14,
            }}
          >
            <svg
              width="58"
              height="46"
              viewBox="0 0 58 46"
              style={{ position: 'absolute', inset: 0, overflow: 'visible', pointerEvents: 'none' }}
            >
              <ellipse cx="21" cy="37" rx="14" ry="4.5" fill="rgba(0,0,0,0.12)" />
              <path d="M 32 34 Q 44 37, 50 34 T 62 35" fill="none" stroke="#E6B229" strokeWidth="2.3" strokeLinecap="round" />
            </svg>
            <svg
              width="42"
              height="42"
              viewBox="0 0 42 42"
              style={{
                transform: `rotate(${yarnAngle}rad)`,
                display: 'block',
                pointerEvents: 'none',
              }}
            >
              <circle cx="21" cy="21" r="16.5" fill="#DFAB22" stroke="#FFFFFF" strokeWidth="2.2" />
              <circle cx="21" cy="21" r="14.5" fill="#ECC034" />
              <path d="M 9 16 Q 21 9, 33 17" fill="none" stroke="#BA8814" strokeWidth="1.6" strokeLinecap="round" />
              <path d="M 8 22 Q 21 15, 34 23" fill="none" stroke="#BA8814" strokeWidth="1.6" strokeLinecap="round" />
              <path d="M 10 28 Q 21 22, 32 29" fill="none" stroke="#BA8814" strokeWidth="1.6" strokeLinecap="round" />
              <path d="M 14 10 Q 11 21, 16 33" fill="none" stroke="#C99618" strokeWidth="1.5" strokeLinecap="round" />
              <path d="M 24 8 Q 28 20, 22 34" fill="none" stroke="#C99618" strokeWidth="1.5" strokeLinecap="round" />
            </svg>
          </div>
        )}

        {/* Draggable Cardboard Box hit handle (box visual drawn in 3D canvas around cat!) */}
        {toyType === 'cardboardBox' && (
          <div
            data-no-drag-pose="true"
            title="Drag box anywhere — hover near it so your cat peeks inside!"
            onMouseDown={(e) => {
              if (e.button !== 0) return;
              e.stopPropagation();
              const rect = containerRef.current?.getBoundingClientRect();
              if (!rect) return;
              dragBoxRef.current = {
                ox: e.clientX - rect.left - boxPos.x,
                oy: e.clientY - rect.top - boxPos.y,
              };
              catAudio.playPop();
            }}
            style={{
              position: 'absolute',
              left: boxPos.x - 36,
              top: boxPos.y - 24,
              width: 72,
              height: 48,
              cursor: 'grab',
              zIndex: 14,
            }}
          />
        )}

        {/* Interactive v2.0 Toy Prop Drag / Click Handle */}
        {(toyType === 'butterfly' || toyType === 'paperPlane' || toyType === 'scratchPost' || toyType === 'foodBowl') && (
          <div
            data-no-drag-pose="true"
            title={
              toyType === 'paperPlane'
                ? 'Drag & flick the Paper Plane to watch your cat chase it!'
                : toyType === 'scratchPost'
                ? 'Click or hover near the Scratching Post to sharpen claws!'
                : toyType === 'foodBowl'
                ? 'Click or hover near the Bowl to nibble & boost Mood!'
                : 'Hover or drag the Butterfly!'
            }
            onMouseDown={(e) => {
              if (e.button !== 0) return;
              e.stopPropagation();
              const rect = containerRef.current?.getBoundingClientRect();
              if (!rect) return;
              dragPropRef.current = {
                ox: e.clientX - rect.left - propPos.x,
                oy: e.clientY - rect.top - propPos.y,
                lastX: propPos.x,
                lastY: propPos.y,
                lastT: performance.now(),
                vx: 0,
                vy: 0,
                moved: false,
              };
              onPropDragStart();
            }}
            style={{
              position: 'absolute',
              left: propPos.x - 38,
              top: propPos.y - 38,
              width: 76,
              height: 76,
              cursor: 'grab',
              zIndex: 14,
            }}
          />
        )}

        {/* Optional Taskbar Corner Buddy */}
        {showBuddy && (
          <div
            data-no-drag-pose="true"
            title="Click to pet buddy!"
            onMouseDown={(e) => {
              e.stopPropagation();
              onPetBuddy();
            }}
            style={{
              position: 'absolute',
              right: 24,
              bottom: 6,
              display: 'flex',
              flexDirection: 'column',
              alignItems: 'center',
              background: 'rgba(255,255,255,0.72)',
              borderRadius: 14,
              padding: '2px 6px',
              boxShadow: '0 2px 8px rgba(0,0,0,0.06)',
              zIndex: 28,
            }}
          >
            <CatSpriteCanvas
              animId={buddyAnim}
              skin={skin}
              appearance={appearance}
              angleRad={Math.PI * 0.72}
              width={68}
              height={54}
              scale={15}
              animate={true}
              showShadow={true}
              cyOffset={0.78}
            />
            <span style={{ fontSize: 9.5, fontWeight: 700, color: '#555', marginTop: -4 }}>Corner Buddy</span>
          </div>
        )}

        {/* Subtle toast notification */}
        {toast && (
          <div
            style={{
              position: 'absolute',
              top: 14,
              left: '50%',
              transform: 'translateX(-50%)',
              background: 'rgba(23,23,23,0.85)',
              color: '#fff',
              padding: '5px 12px',
              borderRadius: 9999,
              fontSize: 12,
              zIndex: 60,
            }}
          >
            {toast}
          </div>
        )}
      </div>

      {/* Bottom 2x6 Action Dock */}
      <div
        data-no-drag-pose="true"
        onMouseDown={(e) => { if (e.button === 0) e.stopPropagation(); }}
        style={{
          padding: '6px 28px 22px',
          display: 'grid',
          gridTemplateColumns: 'repeat(6, minmax(0, 1fr))',
          gap: '8px 6px',
          zIndex: 30,
        }}
      >
        {DOCK_ITEMS.map((item) => {
          const isSkinTile = item.id === 'skin';
          const curIdx = BREED_LIST.findIndex((b) => b.id === appearance.breed);
          const nextBreed = BREED_LIST[(curIdx + 1) % BREED_LIST.length];
          const itemAppearance = isSkinTile ? createBreedAppearance(nextBreed.id) : appearance;
          const label = isSkinTile ? nextBreed.label : item.label;
          const isActive = activeDockAction === item.id || (item.id === 'volume' && volumeOpen);

          return (
            <button
              key={item.id}
              onClick={() => {
                if (item.id === 'skin') {
                  onCycleBreed();
                } else if (item.id === 'volume') {
                  onToggleVolumePanel();
                } else {
                  onDockTrigger(item.id);
                }
              }}
              style={{
                border: 'none',
                background: 'transparent',
                padding: '4px 2px',
                display: 'flex',
                flexDirection: 'column',
                alignItems: 'center',
                gap: 2,
                position: 'relative',
              }}
            >
              <div style={{ position: 'relative', width: 72, height: 54, display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
                <CatSpriteCanvas
                  animId={item.anim}
                  skin={skin}
                  appearance={itemAppearance}
                  angleRad={item.angle}
                  width={72}
                  height={54}
                  scale={16}
                  progress={item.progress}
                  animate={isActive || item.id === 'load' || item.id === 'rest' || item.id === 'scroll'}
                  showGoldPad={isActive}
                  showShadow={!isActive}
                  cyOffset={0.77}
                />
                {item.id === 'volume' && (
                  <span
                    style={{
                      position: 'absolute',
                      top: -1,
                      left: 5,
                      background: '#FFFFFF',
                      border: '1.5px solid #171717',
                      borderRadius: 9999,
                      padding: '1px 5px',
                      fontSize: 8,
                      fontWeight: 800,
                      color: '#171717',
                      lineHeight: 1.1,
                      pointerEvents: 'none',
                    }}
                  >
                    MEOW!
                  </span>
                )}
                {item.id === 'dragYarn' && (
                  <span
                    style={{
                      position: 'absolute',
                      right: 12,
                      bottom: 8,
                      width: 10,
                      height: 10,
                      borderRadius: '50%',
                      background: '#ECC034',
                      border: '1.5px solid #fff',
                      pointerEvents: 'none',
                    }}
                  />
                )}
              </div>
              <span
                style={{
                  fontSize: 11.5,
                  fontWeight: isActive ? 700 : 500,
                  color: isActive ? '#171717' : '#636366',
                  letterSpacing: '-0.01em',
                }}
              >
                {label}
              </span>
            </button>
          );
        })}
      </div>
    </div>
  );
};

const MenuRow: React.FC<{
  label: string;
  hasSubmenu?: boolean;
  active?: boolean;
  onClick: () => void;
}> = ({ label, hasSubmenu, active, onClick }) => {
  const [hover, setHover] = useState(false);
  const highlighted = hover || active;
  return (
    <button
      onMouseEnter={() => setHover(true)}
      onMouseLeave={() => setHover(false)}
      onClick={onClick}
      style={{
        width: '100%',
        border: 'none',
        borderRadius: 5,
        background: highlighted ? '#0063E1' : 'transparent',
        color: highlighted ? '#FFFFFF' : '#1D1D1F',
        padding: '4px 10px',
        fontSize: 12.5,
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'space-between',
        textAlign: 'left',
      }}
    >
      <span>{label}</span>
      {hasSubmenu && <span style={{ fontSize: 12, opacity: 0.75 }}>›</span>}
    </button>
  );
};

const MenuDivider: React.FC = () => (
  <div style={{ height: 1, background: 'rgba(0,0,0,0.09)', margin: '4px 8px' }} />
);

export { ANIMATION_MAP };
