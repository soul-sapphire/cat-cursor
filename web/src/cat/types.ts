export type CatSkin = 'black' | 'orange';

export type CatBreed =
  | 'bombayBlack'
  | 'orangeTabby'
  | 'tuxedo'
  | 'siamese'
  | 'calico'
  | 'russianBlue'
  | 'bengal'
  | 'scottishFold'
  | 'ragdoll'
  | 'whitePersian'
  | 'maineCoon'
  | 'sphynx';

export type CoatPattern =
  | 'solid'
  | 'tabby'
  | 'tuxedo'
  | 'siamesePoint'
  | 'calico'
  | 'bengalSpots'
  | 'sphynxSkin';

export type EarStyle = 'classic' | 'folded' | 'tufted' | 'largeFlared';
export type SockStyle = 'none' | 'frontPaws' | 'backPaws' | 'allFour' | 'stripedKnee';
export type DressStyle = 'none' | 'maidDress' | 'cozySweater' | 'princessTutu' | 'sailorSuit' | 'wizardCape';
export type CollarStyle = 'none' | 'classic' | 'studded' | 'ribbonBow' | 'cozyScarf';
export type BellStyle = 'none' | 'goldBell' | 'heartTag' | 'starCharm';
export type HatStyle = 'none' | 'headBow' | 'tinyCrown' | 'beret' | 'flowerClip' | 'roundGlasses';

export interface CatAppearance {
  breed: CatBreed;
  pattern: CoatPattern;
  earStyle: EarStyle;
  primaryColor: string;
  secondaryColor: string;
  patchColor: string;
  eyeColor: string;
  eyeRimColor: string;
  useEyeRim: boolean;
  noseColor: string;
  sockStyle: SockStyle;
  sockColor: string;
  dressStyle: DressStyle;
  dressColor: string;
  dressTrimColor: string;
  collarStyle: CollarStyle;
  collarColor: string;
  bellStyle: BellStyle;
  bellColor: string;
  hatStyle: HatStyle;
  hatColor: string;
}

export const BREED_LIST: { id: CatBreed; label: string }[] = [
  { id: 'bombayBlack', label: 'Black Bombay' },
  { id: 'orangeTabby', label: 'Orange Tabby' },
  { id: 'tuxedo', label: 'Tuxedo' },
  { id: 'siamese', label: 'Siamese' },
  { id: 'calico', label: 'Calico' },
  { id: 'russianBlue', label: 'Russian Blue' },
  { id: 'bengal', label: 'Bengal' },
  { id: 'scottishFold', label: 'Scottish Fold' },
  { id: 'ragdoll', label: 'Ragdoll' },
  { id: 'whitePersian', label: 'White Persian' },
  { id: 'maineCoon', label: 'Maine Coon' },
  { id: 'sphynx', label: 'Sphynx' },
];

export const CURATED_SWATCHES = [
  '#121216',
  '#F8F6F4',
  '#EA8C38',
  '#F4E0BE',
  '#845838',
  '#627288',
  '#EAB2A2',
  '#F480A6',
  '#AC88E8',
  '#58C4AC',
  '#4898F4',
  '#F2C436',
];

export function createBreedAppearance(breed: CatBreed): CatAppearance {
  const base: CatAppearance = {
    breed,
    pattern: 'solid',
    earStyle: 'classic',
    primaryColor: '#101012',
    secondaryColor: '#38383E',
    patchColor: '#EA8C38',
    eyeColor: '#F2B42E',
    eyeRimColor: '#FFF8EE',
    useEyeRim: false,
    noseColor: '#342E32',
    sockStyle: 'none',
    sockColor: '#FAFAFC',
    dressStyle: 'none',
    dressColor: '#EC80A6',
    dressTrimColor: '#FFFAFC',
    collarStyle: 'none',
    collarColor: '#DA3A48',
    bellStyle: 'none',
    bellColor: '#F5C636',
    hatStyle: 'none',
    hatColor: '#F26C94',
  };
  switch (breed) {
    case 'orangeTabby':
      return { ...base, pattern: 'tabby', primaryColor: '#EA8C38', secondaryColor: '#BA5816', patchColor: '#FCE4C4', eyeColor: '#181210', useEyeRim: true, noseColor: '#EE8E90' };
    case 'tuxedo':
      return { ...base, pattern: 'tuxedo', primaryColor: '#141418', secondaryColor: '#F8F8FA', patchColor: '#F8F8FA', eyeColor: '#48D06E', sockStyle: 'allFour', sockColor: '#F8F8FA', noseColor: '#F094A8' };
    case 'siamese':
      return { ...base, pattern: 'siamesePoint', earStyle: 'largeFlared', primaryColor: '#F4E8D2', secondaryColor: '#4C3428', patchColor: '#5C4234', eyeColor: '#3EA2FC', eyeRimColor: '#FAF8FF', useEyeRim: true, sockStyle: 'allFour', sockColor: '#4C3428', noseColor: '#583C32' };
    case 'calico':
      return { ...base, pattern: 'calico', primaryColor: '#FAF5EC', secondaryColor: '#E47A2C', patchColor: '#222024', eyeColor: '#E6B636', noseColor: '#F498A8' };
    case 'russianBlue':
      return { ...base, pattern: 'solid', primaryColor: '#627288', secondaryColor: '#A4B6CC', eyeColor: '#44D674', noseColor: '#5C6272' };
    case 'bengal':
      return { ...base, pattern: 'bengalSpots', primaryColor: '#DA923E', secondaryColor: '#5E2E10', patchColor: '#FCE4C0', eyeColor: '#80D844', noseColor: '#C4664C' };
    case 'scottishFold':
      return { ...base, pattern: 'tabby', earStyle: 'folded', primaryColor: '#B0B6C0', secondaryColor: '#6C7280', patchColor: '#ECEEF2', eyeColor: '#EC8C26', noseColor: '#E494A2' };
    case 'ragdoll':
      return { ...base, pattern: 'siamesePoint', earStyle: 'tufted', primaryColor: '#F8F4EE', secondaryColor: '#7A8294', patchColor: '#FFFCF8', eyeColor: '#58B6FF', eyeRimColor: '#FFFFFF', useEyeRim: true, noseColor: '#F0A2AE' };
    case 'whitePersian':
      return { ...base, pattern: 'solid', earStyle: 'tufted', primaryColor: '#F6F6FA', secondaryColor: '#DADCDE', patchColor: '#F8C4D2', eyeColor: '#34CEDA', eyeRimColor: '#D2DCE4', useEyeRim: true, noseColor: '#F498AE' };
    case 'maineCoon':
      return { ...base, pattern: 'tabby', earStyle: 'tufted', primaryColor: '#845838', secondaryColor: '#422816', patchColor: '#E4CEB6', eyeColor: '#E8B634', noseColor: '#BE6E60' };
    case 'sphynx':
      return { ...base, pattern: 'sphynxSkin', earStyle: 'largeFlared', primaryColor: '#EAB2A2', secondaryColor: '#C68676', patchColor: '#F6CCC2', eyeColor: '#54D6B2', noseColor: '#DE808A' };
    default:
      return base;
  }
}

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
  | 'yarnBat'
  | 'bunnyKick'
  | 'zoomies'
  | 'biscuitKnead';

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
  { id: 'bothPaws', label: 'Both paws', frameCount: 16, fps: 28, loop: false },
  { id: 'spinFall', label: 'Spin and fall', frameCount: 60, fps: 18, loop: false },
  { id: 'purrTurn', label: 'Purr and turn', frameCount: 40, fps: 20, loop: false },
  { id: 'stretch', label: 'Stretch', frameCount: 24, fps: 16, loop: false },
  { id: 'meow', label: 'Meow', frameCount: 28, fps: 18, loop: false },
  { id: 'roll', label: 'Roll', frameCount: 16, fps: 20, loop: true },
];

export const PLAY_ANIMATIONS: AnimationMeta[] = [
  { id: 'yarnPounce', label: 'Yarn pounce', frameCount: 36, fps: 18, loop: false },
  { id: 'yarnBat', label: 'Yarn bat', frameCount: 32, fps: 20, loop: false },
  { id: 'roll', label: 'Roll', frameCount: 16, fps: 20, loop: true },
  { id: 'bunnyKick', label: 'Bunny kick', frameCount: 36, fps: 20, loop: false },
  { id: 'zoomies', label: 'Zoomies', frameCount: 44, fps: 24, loop: false },
  { id: 'biscuitKnead', label: 'Make biscuits', frameCount: 40, fps: 18, loop: false },
];

export const ANIMATION_MAP: Record<AnimationId, AnimationMeta> = {
  ...(Object.fromEntries(ANIMATIONS.map((a) => [a.id, a])) as Record<AnimationId, AnimationMeta>),
  ...(Object.fromEntries(PLAY_ANIMATIONS.map((a) => [a.id, a])) as Record<AnimationId, AnimationMeta>),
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
