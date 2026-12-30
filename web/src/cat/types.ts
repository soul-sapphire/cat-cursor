export type CatSkin = 'black' | 'orange';

export type AnimationId =
  | 'idle'
  | 'walk'
  | 'run'
  | 'sit'
  | 'loading'
  | 'lieDown'
  | 'sleep'
  | 'wakeUp'
  | 'leftPaw'
  | 'rightPaw'
  | 'bothPaws'
  | 'spinFall'
  | 'purrTurn'
  | 'stretch'
  | 'meow'
  | 'roll'
  | 'yarnPounce'
  | 'yarnBat';

export interface AnimationMeta {
  id: AnimationId;
  label: string;
  frameCount: number;
  fps: number;
  loop: boolean;
}

export const ANIMATIONS: AnimationMeta[] = [
  { id: 'idle', label: 'Idle', frameCount: 24, fps: 14, loop: true },
  { id: 'walk', label: 'Walk', frameCount: 16, fps: 18, loop: true },
  { id: 'run', label: 'Run', frameCount: 12, fps: 20, loop: true },
  { id: 'sit', label: 'Sit', frameCount: 32, fps: 14, loop: true },
  { id: 'loading', label: 'Loading', frameCount: 24, fps: 16, loop: true },
  { id: 'lieDown', label: 'Lie down', frameCount: 16, fps: 16, loop: false },
  { id: 'sleep', label: 'Sleep', frameCount: 24, fps: 10, loop: true },
  { id: 'wakeUp', label: 'Wake up', frameCount: 16, fps: 14, loop: false },
  { id: 'leftPaw', label: 'Left paw', frameCount: 12, fps: 32, loop: false },
  { id: 'rightPaw', label: 'Right paw', frameCount: 12, fps: 32, loop: false },
  { id: 'bothPaws', label: 'Both paws', frameCount: 14, fps: 32, loop: false },
  { id: 'spinFall', label: 'Spin and fall', frameCount: 60, fps: 18, loop: false },
  { id: 'purrTurn', label: 'Purr and turn', frameCount: 40, fps: 20, loop: false },
  { id: 'stretch', label: 'Stretch', frameCount: 24, fps: 16, loop: false },
  { id: 'meow', label: 'Meow', frameCount: 28, fps: 18, loop: false },
  { id: 'roll', label: 'Roll', frameCount: 16, fps: 20, loop: true },
];

const EXTRA_ANIMATIONS: Record<'yarnPounce' | 'yarnBat', AnimationMeta> = {
  yarnPounce: { id: 'yarnPounce', label: 'Yarn pounce', frameCount: 36, fps: 18, loop: false },
  yarnBat: { id: 'yarnBat', label: 'Yarn bat', frameCount: 32, fps: 20, loop: false },
};

export const ANIMATION_MAP: Record<AnimationId, AnimationMeta> = {
  ...(Object.fromEntries(ANIMATIONS.map((a) => [a.id, a])) as Record<AnimationId, AnimationMeta>),
  ...EXTRA_ANIMATIONS,
};

/** Screen-space direction angles in radians (0 = right, PI/2 = down/toward viewer, PI = left, -PI/2 = up/away). */
export interface DirectionPreset {
  id: string;
  symbol: string;
  angleRad: number;
  dx: number;
  dy: number;
}

export const COMPASS_DIRECTIONS: (DirectionPreset | null)[] = [
  { id: 'nw', symbol: '↖', angleRad: (-3 * Math.PI) / 4, dx: -1, dy: -1 },
  { id: 'n', symbol: '↑', angleRad: -Math.PI / 2, dx: 0, dy: -1 },
  { id: 'ne', symbol: '↗', angleRad: -Math.PI / 4, dx: 1, dy: -1 },
  { id: 'w', symbol: '←', angleRad: Math.PI, dx: -1, dy: 0 },
  null,
  { id: 'e', symbol: '→', angleRad: 0, dx: 1, dy: 0 },
  { id: 'sw', symbol: '↙', angleRad: (3 * Math.PI) / 4, dx: -1, dy: 1 },
  { id: 's', symbol: '↓', angleRad: Math.PI / 2, dx: 0, dy: 1 },
  { id: 'se', symbol: '↘', angleRad: Math.PI / 4, dx: 1, dy: 1 },
];

export type DockActionId =
  | 'move'
  | 'leftClick'
  | 'rightClick'
  | 'middleClick'
  | 'dragYarn'
  | 'load'
  | 'scroll'
  | 'volume'
  | 'shakeGently'
  | 'shakeHard'
  | 'rest'
  | 'skin';

export interface Vec3 {
  x: number;
  y: number;
  z: number;
}

export type EyeMode = 'open' | 'blink' | 'happy' | 'sleep' | 'squint';

export interface CatPose {
  pelvis: Vec3;
  midSpine: Vec3;
  chest: Vec3;
  neck: Vec3;
  head: Vec3;
  browMid: Vec3;
  earLBase: Vec3;
  earLTip: Vec3;
  earRBase: Vec3;
  earRTip: Vec3;
  flShoulder: Vec3;
  flElbow: Vec3;
  flPaw: Vec3;
  frShoulder: Vec3;
  frElbow: Vec3;
  frPaw: Vec3;
  blHip: Vec3;
  blKnee: Vec3;
  blHock: Vec3;
  blPaw: Vec3;
  brHip: Vec3;
  brKnee: Vec3;
  brHock: Vec3;
  brPaw: Vec3;
  tail: Vec3[]; // 7 points from base to tip
  headPitch: number;
  headYaw: number;
  headRoll: number;
  bodyPitch: number;
  bodyRoll: number;
  yawOffset: number;
  eyeMode: EyeMode;
  mouthOpen: number; // 0..1
  ballTuck: number; // 0..1 (for roll animation)
  sitBlend: number; // 0..1 (for pear-shaped sit silhouette)
  loadingPhase: number; // -1 if off, 0..1 if on
  meowBubbleAlpha: number; // 0..1
  sleepZAlpha: number; // 0..1
  sleepZProgress: number; // 0..1
  purrProgress: number; // -1 if off, 0..1 if on
  dizzyProgress: number; // -1 if off, 0..1 if on
  swipeHint: 'none' | 'left' | 'right' | 'both';
  strikePawScale: number;
  strikeSide: 0 | 1 | 2 | 3;
}
