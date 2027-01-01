using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Media;
using System.Reflection;
using System.Text;

[assembly: AssemblyTitle("Cat Cursor")]
[assembly: AssemblyProduct("Cat Cursor")]
[assembly: AssemblyDescription("Animated 3D-rigged desktop cat cursor by R.N. Hettiarachchi")]
[assembly: AssemblyCompany("R.N. Hettiarachchi")]
[assembly: AssemblyCopyright("Made by R.N. Hettiarachchi")]
[assembly: AssemblyVersion("2.0.2.0")]
[assembly: AssemblyFileVersion("2.0.2.0")]

namespace CatCursorWin
{
    public static class CatVersion
    {
        public const string Current = "2.0.2";
        public const string AuthorDisplay = "R.N. Hettiarachchi";
    }

    public enum CatSkin
    {
        Black = 0,
        Orange = 1
    }

    public enum CatBreed
    {
        BombayBlack = 0,
        OrangeTabby = 1,
        Tuxedo = 2,
        Siamese = 3,
        Calico = 4,
        RussianBlue = 5,
        Bengal = 6,
        ScottishFold = 7,
        Ragdoll = 8,
        WhitePersian = 9,
        MaineCoon = 10,
        Sphynx = 11
    }

    public enum CoatPattern
    {
        Solid = 0,
        Tabby = 1,
        Tuxedo = 2,
        SiamesePoint = 3,
        Calico = 4,
        BengalSpots = 5,
        SphynxSkin = 6,
        CowSpots = 7,
        Tortoiseshell = 8,
        Rosettes = 9
    }

    public enum EarStyle
    {
        Classic = 0,
        Folded = 1,
        Tufted = 2,
        LargeFlared = 3
    }

    public enum SockStyle
    {
        None = 0,
        FrontPaws = 1,
        BackPaws = 2,
        AllFour = 3,
        StripedKnee = 4
    }

    public enum DressStyle
    {
        None = 0,
        MaidDress = 1,
        CozySweater = 2,
        PrincessTutu = 3,
        SailorSuit = 4,
        WizardCape = 5,
        AngelWings = 6,
        MiniBackpack = 7,
        CozyHoodie = 8,
        Overalls = 9,
        PumpkinSuit = 10
    }

    public enum CollarStyle
    {
        None = 0,
        Classic = 1,
        Studded = 2,
        RibbonBow = 3,
        CozyScarf = 4,
        FlowerLei = 5,
        Necktie = 6,
        PearlNecklace = 7
    }

    public enum BellStyle
    {
        None = 0,
        GoldBell = 1,
        HeartTag = 2,
        StarCharm = 3,
        SushiCharm = 4,
        FishTag = 5,
        CloverTag = 6
    }

    public enum HatStyle
    {
        None = 0,
        HeadBow = 1,
        TinyCrown = 2,
        Beret = 3,
        FlowerClip = 4,
        RoundGlasses = 5,
        WitchHat = 6,
        Halo = 7,
        Headphones = 8,
        Monocle = 9,
        SantaHat = 10,
        PumpkinHat = 11,
        StrawHat = 12,
        BunnyEars = 13
    }

    public enum TrailStyle
    {
        None = 0,
        PawPrints = 1,
        Sparkles = 2,
        Hearts = 3,
        Blossoms = 4
    }

    public enum VoicePack
    {
        Classic = 0,
        Kitten = 1,
        Chonky = 2,
        TrillOnly = 3,
        Silent = 4
    }

    public enum ToyMode
    {
        Yarn = 0,
        Laser = 1,
        Feather = 2,
        CardboardBox = 3,
        Butterfly = 4,
        PaperPlane = 5,
        ScratchPost = 6,
        FoodBowl = 7
    }

    public enum AuraStyle
    {
        None = 0,
        SparkleStars = 1,
        SleepyMoon = 2,
        RainCloud = 3,
        LoveHearts = 4,
        AutumnLeaves = 5
    }

    public sealed class SavedCatProfile
    {
        public string Name;
        public string ShareCode;

        public SavedCatProfile(string name, string code)
        {
            Name = name;
            ShareCode = code;
        }
    }

    public sealed class CatAppearance
    {
        public CatBreed Breed = CatBreed.BombayBlack;
        public CoatPattern Pattern = CoatPattern.Solid;
        public EarStyle EarStyle = EarStyle.Classic;
        public Color PrimaryColor = Color.FromArgb(16, 16, 18);
        public Color SecondaryColor = Color.FromArgb(56, 56, 62);
        public Color PatchColor = Color.FromArgb(234, 140, 56);
        public Color EyeColor = Color.FromArgb(242, 180, 46);
        public Color EyeRimColor = Color.FromArgb(255, 248, 238);
        public bool UseEyeRim;
        public Color NoseColor = Color.FromArgb(238, 134, 152);
        public SockStyle SockStyle = SockStyle.None;
        public Color SockColor = Color.FromArgb(250, 250, 252);
        public DressStyle DressStyle = DressStyle.None;
        public Color DressColor = Color.FromArgb(236, 128, 166);
        public Color DressTrimColor = Color.FromArgb(255, 250, 252);
        public CollarStyle CollarStyle = CollarStyle.None;
        public Color CollarColor = Color.FromArgb(218, 58, 72);
        public BellStyle BellStyle = BellStyle.None;
        public Color BellColor = Color.FromArgb(245, 198, 54);
        public HatStyle HatStyle = HatStyle.None;
        public Color HatColor = Color.FromArgb(242, 108, 148);
        public bool UseTipColors;
        public Color EarTipColor = Color.FromArgb(245, 214, 184);
        public Color TailTipColor = Color.FromArgb(255, 255, 255);
        public AuraStyle AuraStyle = AuraStyle.None;

        public static string GetBreedName(CatBreed breed)
        {
            switch (breed)
            {
                case CatBreed.BombayBlack: return "Black Bombay";
                case CatBreed.OrangeTabby: return "Orange Tabby";
                case CatBreed.Tuxedo: return "Tuxedo";
                case CatBreed.Siamese: return "Siamese";
                case CatBreed.Calico: return "Calico";
                case CatBreed.RussianBlue: return "Russian Blue";
                case CatBreed.Bengal: return "Bengal";
                case CatBreed.ScottishFold: return "Scottish Fold";
                case CatBreed.Ragdoll: return "Ragdoll";
                case CatBreed.WhitePersian: return "White Persian";
                case CatBreed.MaineCoon: return "Maine Coon";
                case CatBreed.Sphynx: return "Sphynx";
                default: return breed.ToString();
            }
        }

        public static CatAppearance FromBreed(CatBreed breed)
        {
            var a = new CatAppearance { Breed = breed };
            switch (breed)
            {
                case CatBreed.BombayBlack:
                    a.Pattern = CoatPattern.Solid;
                    a.EarStyle = EarStyle.Classic;
                    a.PrimaryColor = Color.FromArgb(16, 16, 18);
                    a.SecondaryColor = Color.FromArgb(56, 56, 62);
                    a.EyeColor = Color.FromArgb(242, 180, 46);
                    a.UseEyeRim = false;
                    a.NoseColor = Color.FromArgb(52, 46, 50);
                    break;
                case CatBreed.OrangeTabby:
                    a.Pattern = CoatPattern.Tabby;
                    a.EarStyle = EarStyle.Classic;
                    a.PrimaryColor = Color.FromArgb(234, 140, 56);
                    a.SecondaryColor = Color.FromArgb(186, 88, 22);
                    a.PatchColor = Color.FromArgb(252, 228, 196);
                    a.EyeColor = Color.FromArgb(24, 18, 16);
                    a.EyeRimColor = Color.FromArgb(255, 248, 238);
                    a.UseEyeRim = true;
                    a.NoseColor = Color.FromArgb(238, 142, 144);
                    break;
                case CatBreed.Tuxedo:
                    a.Pattern = CoatPattern.Tuxedo;
                    a.EarStyle = EarStyle.Classic;
                    a.PrimaryColor = Color.FromArgb(20, 20, 24);
                    a.SecondaryColor = Color.FromArgb(248, 248, 250);
                    a.PatchColor = Color.FromArgb(248, 248, 250);
                    a.EyeColor = Color.FromArgb(72, 208, 110);
                    a.SockStyle = SockStyle.AllFour;
                    a.SockColor = Color.FromArgb(248, 248, 250);
                    a.NoseColor = Color.FromArgb(240, 148, 168);
                    break;
                case CatBreed.Siamese:
                    a.Pattern = CoatPattern.SiamesePoint;
                    a.EarStyle = EarStyle.LargeFlared;
                    a.PrimaryColor = Color.FromArgb(244, 232, 210);
                    a.SecondaryColor = Color.FromArgb(76, 52, 40);
                    a.PatchColor = Color.FromArgb(92, 66, 52);
                    a.EyeColor = Color.FromArgb(62, 162, 252);
                    a.EyeRimColor = Color.FromArgb(250, 248, 255);
                    a.UseEyeRim = true;
                    a.SockStyle = SockStyle.AllFour;
                    a.SockColor = Color.FromArgb(76, 52, 40);
                    a.NoseColor = Color.FromArgb(88, 60, 50);
                    break;
                case CatBreed.Calico:
                    a.Pattern = CoatPattern.Calico;
                    a.EarStyle = EarStyle.Classic;
                    a.PrimaryColor = Color.FromArgb(250, 245, 236);
                    a.SecondaryColor = Color.FromArgb(228, 122, 44);
                    a.PatchColor = Color.FromArgb(34, 32, 36);
                    a.EyeColor = Color.FromArgb(230, 182, 54);
                    a.NoseColor = Color.FromArgb(244, 152, 168);
                    break;
                case CatBreed.RussianBlue:
                    a.Pattern = CoatPattern.Solid;
                    a.EarStyle = EarStyle.Classic;
                    a.PrimaryColor = Color.FromArgb(98, 114, 136);
                    a.SecondaryColor = Color.FromArgb(164, 182, 204);
                    a.EyeColor = Color.FromArgb(68, 214, 116);
                    a.NoseColor = Color.FromArgb(92, 98, 114);
                    break;
                case CatBreed.Bengal:
                    a.Pattern = CoatPattern.BengalSpots;
                    a.EarStyle = EarStyle.Classic;
                    a.PrimaryColor = Color.FromArgb(218, 146, 62);
                    a.SecondaryColor = Color.FromArgb(94, 46, 16);
                    a.PatchColor = Color.FromArgb(252, 228, 192);
                    a.EyeColor = Color.FromArgb(128, 216, 68);
                    a.NoseColor = Color.FromArgb(196, 102, 76);
                    break;
                case CatBreed.ScottishFold:
                    a.Pattern = CoatPattern.Tabby;
                    a.EarStyle = EarStyle.Folded;
                    a.PrimaryColor = Color.FromArgb(176, 182, 192);
                    a.SecondaryColor = Color.FromArgb(108, 114, 128);
                    a.PatchColor = Color.FromArgb(236, 238, 242);
                    a.EyeColor = Color.FromArgb(236, 140, 38);
                    a.NoseColor = Color.FromArgb(228, 148, 162);
                    break;
                case CatBreed.Ragdoll:
                    a.Pattern = CoatPattern.SiamesePoint;
                    a.EarStyle = EarStyle.Tufted;
                    a.PrimaryColor = Color.FromArgb(248, 244, 238);
                    a.SecondaryColor = Color.FromArgb(122, 130, 148);
                    a.PatchColor = Color.FromArgb(255, 252, 248);
                    a.EyeColor = Color.FromArgb(88, 182, 255);
                    a.EyeRimColor = Color.FromArgb(255, 255, 255);
                    a.UseEyeRim = true;
                    a.NoseColor = Color.FromArgb(240, 162, 174);
                    break;
                case CatBreed.WhitePersian:
                    a.Pattern = CoatPattern.Solid;
                    a.EarStyle = EarStyle.Tufted;
                    a.PrimaryColor = Color.FromArgb(246, 246, 250);
                    a.SecondaryColor = Color.FromArgb(218, 220, 228);
                    a.PatchColor = Color.FromArgb(248, 196, 210);
                    a.EyeColor = Color.FromArgb(52, 206, 218);
                    a.EyeRimColor = Color.FromArgb(210, 220, 228);
                    a.UseEyeRim = true;
                    a.NoseColor = Color.FromArgb(244, 152, 174);
                    break;
                case CatBreed.MaineCoon:
                    a.Pattern = CoatPattern.Tabby;
                    a.EarStyle = EarStyle.Tufted;
                    a.PrimaryColor = Color.FromArgb(132, 88, 56);
                    a.SecondaryColor = Color.FromArgb(66, 40, 22);
                    a.PatchColor = Color.FromArgb(228, 206, 182);
                    a.EyeColor = Color.FromArgb(232, 182, 52);
                    a.NoseColor = Color.FromArgb(190, 110, 96);
                    break;
                case CatBreed.Sphynx:
                    a.Pattern = CoatPattern.SphynxSkin;
                    a.EarStyle = EarStyle.LargeFlared;
                    a.PrimaryColor = Color.FromArgb(234, 178, 162);
                    a.SecondaryColor = Color.FromArgb(198, 134, 118);
                    a.PatchColor = Color.FromArgb(246, 204, 194);
                    a.EyeColor = Color.FromArgb(84, 214, 178);
                    a.NoseColor = Color.FromArgb(222, 128, 138);
                    break;
            }
            return a;
        }

        public CatAppearance Clone()
        {
            return (CatAppearance)MemberwiseClone();
        }

        private static string ColorToHex(Color c)
        {
            return c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");
        }

        private static Color HexToColor(string hex, Color fallback)
        {
            if (string.IsNullOrEmpty(hex) || hex.Length < 6) return fallback;
            try
            {
                int r = Convert.ToInt32(hex.Substring(0, 2), 16);
                int g = Convert.ToInt32(hex.Substring(2, 2), 16);
                int b = Convert.ToInt32(hex.Substring(4, 2), 16);
                return Color.FromArgb(r, g, b);
            }
            catch { return fallback; }
        }

        public string Serialize()
        {
            var sb = new StringBuilder();
            sb.Append("breed=").Append((int)Breed).Append(';');
            sb.Append("pattern=").Append((int)Pattern).Append(';');
            sb.Append("ear=").Append((int)EarStyle).Append(';');
            sb.Append("c1=").Append(ColorToHex(PrimaryColor)).Append(';');
            sb.Append("c2=").Append(ColorToHex(SecondaryColor)).Append(';');
            sb.Append("c3=").Append(ColorToHex(PatchColor)).Append(';');
            sb.Append("eye=").Append(ColorToHex(EyeColor)).Append(';');
            sb.Append("eyerim=").Append(UseEyeRim ? "1" : "0").Append(';');
            sb.Append("eyec=").Append(ColorToHex(EyeRimColor)).Append(';');
            sb.Append("nose=").Append(ColorToHex(NoseColor)).Append(';');
            sb.Append("sock=").Append((int)SockStyle).Append(';');
            sb.Append("sockc=").Append(ColorToHex(SockColor)).Append(';');
            sb.Append("dress=").Append((int)DressStyle).Append(';');
            sb.Append("dressc=").Append(ColorToHex(DressColor)).Append(';');
            sb.Append("dresst=").Append(ColorToHex(DressTrimColor)).Append(';');
            sb.Append("collar=").Append((int)CollarStyle).Append(';');
            sb.Append("collarc=").Append(ColorToHex(CollarColor)).Append(';');
            sb.Append("bell=").Append((int)BellStyle).Append(';');
            sb.Append("bellc=").Append(ColorToHex(BellColor)).Append(';');
            sb.Append("hat=").Append((int)HatStyle).Append(';');
            sb.Append("hatc=").Append(ColorToHex(HatColor)).Append(';');
            sb.Append("ut=").Append(UseTipColors ? "1" : "0").Append(';');
            sb.Append("etc=").Append(ColorToHex(EarTipColor)).Append(';');
            sb.Append("ttc=").Append(ColorToHex(TailTipColor)).Append(';');
            sb.Append("aura=").Append((int)AuraStyle);
            return sb.ToString();
        }

        public static CatAppearance Deserialize(string text)
        {
            var a = FromBreed(CatBreed.BombayBlack);
            if (string.IsNullOrEmpty(text)) return a;
            string[] parts = text.Split(';');
            for (int i = 0; i < parts.Length; i++)
            {
                int eq = parts[i].IndexOf('=');
                if (eq <= 0) continue;
                string k = parts[i].Substring(0, eq).Trim();
                string v = parts[i].Substring(eq + 1).Trim();
                int iv;
                if (k == "breed" && int.TryParse(v, out iv) && Enum.IsDefined(typeof(CatBreed), iv)) a.Breed = (CatBreed)iv;
                else if (k == "pattern" && int.TryParse(v, out iv) && Enum.IsDefined(typeof(CoatPattern), iv)) a.Pattern = (CoatPattern)iv;
                else if (k == "ear" && int.TryParse(v, out iv) && Enum.IsDefined(typeof(EarStyle), iv)) a.EarStyle = (EarStyle)iv;
                else if (k == "c1") a.PrimaryColor = HexToColor(v, a.PrimaryColor);
                else if (k == "c2") a.SecondaryColor = HexToColor(v, a.SecondaryColor);
                else if (k == "c3") a.PatchColor = HexToColor(v, a.PatchColor);
                else if (k == "eye") a.EyeColor = HexToColor(v, a.EyeColor);
                else if (k == "eyerim") a.UseEyeRim = (v == "1");
                else if (k == "eyec") a.EyeRimColor = HexToColor(v, a.EyeRimColor);
                else if (k == "nose") a.NoseColor = HexToColor(v, a.NoseColor);
                else if (k == "sock" && int.TryParse(v, out iv) && Enum.IsDefined(typeof(SockStyle), iv)) a.SockStyle = (SockStyle)iv;
                else if (k == "sockc") a.SockColor = HexToColor(v, a.SockColor);
                else if (k == "dress" && int.TryParse(v, out iv) && Enum.IsDefined(typeof(DressStyle), iv)) a.DressStyle = (DressStyle)iv;
                else if (k == "dressc") a.DressColor = HexToColor(v, a.DressColor);
                else if (k == "dresst") a.DressTrimColor = HexToColor(v, a.DressTrimColor);
                else if (k == "collar" && int.TryParse(v, out iv) && Enum.IsDefined(typeof(CollarStyle), iv)) a.CollarStyle = (CollarStyle)iv;
                else if (k == "collarc") a.CollarColor = HexToColor(v, a.CollarColor);
                else if (k == "bell" && int.TryParse(v, out iv) && Enum.IsDefined(typeof(BellStyle), iv)) a.BellStyle = (BellStyle)iv;
                else if (k == "bellc") a.BellColor = HexToColor(v, a.BellColor);
                else if (k == "hat" && int.TryParse(v, out iv) && Enum.IsDefined(typeof(HatStyle), iv)) a.HatStyle = (HatStyle)iv;
                else if (k == "hatc") a.HatColor = HexToColor(v, a.HatColor);
                else if (k == "ut") a.UseTipColors = (v == "1");
                else if (k == "etc") a.EarTipColor = HexToColor(v, a.EarTipColor);
                else if (k == "ttc") a.TailTipColor = HexToColor(v, a.TailTipColor);
                else if (k == "aura" && int.TryParse(v, out iv) && Enum.IsDefined(typeof(AuraStyle), iv)) a.AuraStyle = (AuraStyle)iv;
            }
            return a;
        }

        public static CatAppearance ResolveEffective(CatAppearance src, bool seasonalAutoDress)
        {
            if (src == null) return FromBreed(CatBreed.BombayBlack);
            if (!seasonalAutoDress) return src;
            CatAppearance eff = src.Clone();
            int m = DateTime.Now.Month;
            if (m == 10)
            {
                if (eff.HatStyle == HatStyle.None) { eff.HatStyle = HatStyle.WitchHat; eff.HatColor = Color.FromArgb(52, 34, 96); }
                if (eff.CollarStyle == CollarStyle.None) { eff.CollarStyle = CollarStyle.Classic; eff.CollarColor = Color.FromArgb(240, 124, 36); }
            }
            else if (m == 12 || m == 1)
            {
                if (eff.HatStyle == HatStyle.None) { eff.HatStyle = HatStyle.SantaHat; eff.HatColor = Color.FromArgb(216, 56, 68); }
                if (eff.CollarStyle == CollarStyle.None) { eff.CollarStyle = CollarStyle.CozyScarf; eff.CollarColor = Color.FromArgb(216, 56, 68); }
            }
            else if (m == 2)
            {
                if (eff.HatStyle == HatStyle.None) { eff.HatStyle = HatStyle.HeadBow; eff.HatColor = Color.FromArgb(242, 108, 148); }
                if (eff.BellStyle == BellStyle.None) { eff.BellStyle = BellStyle.HeartTag; eff.BellColor = Color.FromArgb(242, 108, 148); }
            }
            else if (m >= 3 && m <= 5)
            {
                if (eff.HatStyle == HatStyle.None) { eff.HatStyle = HatStyle.FlowerClip; eff.HatColor = Color.FromArgb(244, 136, 178); }
                if (eff.CollarStyle == CollarStyle.None) { eff.CollarStyle = CollarStyle.FlowerLei; eff.CollarColor = Color.FromArgb(244, 160, 196); }
            }
            else if (m >= 6 && m <= 8)
            {
                if (eff.HatStyle == HatStyle.None) { eff.HatStyle = HatStyle.StrawHat; eff.HatColor = Color.FromArgb(72, 152, 244); }
                if (eff.CollarStyle == CollarStyle.None) { eff.CollarStyle = CollarStyle.FlowerLei; eff.CollarColor = Color.FromArgb(242, 184, 48); }
            }
            else
            {
                if (eff.HatStyle == HatStyle.None) { eff.HatStyle = HatStyle.Beret; eff.HatColor = Color.FromArgb(184, 88, 50); }
                if (eff.CollarStyle == CollarStyle.None) { eff.CollarStyle = CollarStyle.CozyScarf; eff.CollarColor = Color.FromArgb(212, 120, 50); }
            }
            return eff;
        }

        public string EncodeShareCode(TrailStyle trail = TrailStyle.None, VoicePack voice = VoicePack.Classic)
        {
            var sb = new StringBuilder();
            sb.Append("breed=").Append(Breed).Append(';');
            sb.Append("pattern=").Append(Pattern).Append(';');
            sb.Append("ear=").Append(EarStyle).Append(';');
            sb.Append("c1=").Append(ColorToHex(PrimaryColor)).Append(';');
            sb.Append("c2=").Append(ColorToHex(SecondaryColor)).Append(';');
            sb.Append("c3=").Append(ColorToHex(PatchColor)).Append(';');
            sb.Append("eye=").Append(ColorToHex(EyeColor)).Append(';');
            sb.Append("eyerim=").Append(UseEyeRim ? "1" : "0").Append(';');
            sb.Append("eyec=").Append(ColorToHex(EyeRimColor)).Append(';');
            sb.Append("nose=").Append(ColorToHex(NoseColor)).Append(';');
            sb.Append("sock=").Append(SockStyle).Append(';');
            sb.Append("sockc=").Append(ColorToHex(SockColor)).Append(';');
            sb.Append("dress=").Append(DressStyle).Append(';');
            sb.Append("dressc=").Append(ColorToHex(DressColor)).Append(';');
            sb.Append("dresst=").Append(ColorToHex(DressTrimColor)).Append(';');
            sb.Append("collar=").Append(CollarStyle).Append(';');
            sb.Append("collarc=").Append(ColorToHex(CollarColor)).Append(';');
            sb.Append("bell=").Append(BellStyle).Append(';');
            sb.Append("bellc=").Append(ColorToHex(BellColor)).Append(';');
            sb.Append("hat=").Append(HatStyle).Append(';');
            sb.Append("hatc=").Append(ColorToHex(HatColor)).Append(';');
            sb.Append("ut=").Append(UseTipColors ? "1" : "0").Append(';');
            sb.Append("etc=").Append(ColorToHex(EarTipColor)).Append(';');
            sb.Append("ttc=").Append(ColorToHex(TailTipColor)).Append(';');
            sb.Append("aura=").Append(AuraStyle).Append(';');
            sb.Append("trail=").Append(trail).Append(';');
            sb.Append("voice=").Append(voice);
            return "CAT1:" + Convert.ToBase64String(Encoding.UTF8.GetBytes(sb.ToString()));
        }

        private static T ParseEnum<T>(string raw, T fallback) where T : struct
        {
            int iv;
            if (int.TryParse(raw, out iv) && Enum.IsDefined(typeof(T), iv)) return (T)(object)iv;
            T parsed;
            if (Enum.TryParse<T>(raw, true, out parsed)) return parsed;
            return fallback;
        }

        public static bool TryDecodeShareCode(string code, out CatAppearance app, out TrailStyle trail, out VoicePack voice)
        {
            app = FromBreed(CatBreed.BombayBlack);
            trail = TrailStyle.None;
            voice = VoicePack.Classic;
            if (string.IsNullOrEmpty(code)) return false;
            string trimmed = code.Trim();
            string payload = trimmed;
            if (trimmed.StartsWith("CAT1:", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    byte[] bytes = Convert.FromBase64String(trimmed.Substring(5).Trim());
                    payload = Encoding.UTF8.GetString(bytes);
                }
                catch { return false; }
            }
            if (payload.IndexOf("breed=", StringComparison.OrdinalIgnoreCase) < 0) return false;
            string[] parts = payload.Split(';');
            for (int i = 0; i < parts.Length; i++)
            {
                int eq = parts[i].IndexOf('=');
                if (eq <= 0) continue;
                string k = parts[i].Substring(0, eq).Trim().ToLowerInvariant();
                string v = parts[i].Substring(eq + 1).Trim();
                if (k == "breed") app.Breed = ParseEnum(v, app.Breed);
                else if (k == "pattern") app.Pattern = ParseEnum(v, app.Pattern);
                else if (k == "ear") app.EarStyle = ParseEnum(v, app.EarStyle);
                else if (k == "c1") app.PrimaryColor = HexToColor(v, app.PrimaryColor);
                else if (k == "c2") app.SecondaryColor = HexToColor(v, app.SecondaryColor);
                else if (k == "c3") app.PatchColor = HexToColor(v, app.PatchColor);
                else if (k == "eye") app.EyeColor = HexToColor(v, app.EyeColor);
                else if (k == "eyerim") app.UseEyeRim = (v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase));
                else if (k == "eyec") app.EyeRimColor = HexToColor(v, app.EyeRimColor);
                else if (k == "nose") app.NoseColor = HexToColor(v, app.NoseColor);
                else if (k == "sock") app.SockStyle = ParseEnum(v, app.SockStyle);
                else if (k == "sockc") app.SockColor = HexToColor(v, app.SockColor);
                else if (k == "dress") app.DressStyle = ParseEnum(v, app.DressStyle);
                else if (k == "dressc") app.DressColor = HexToColor(v, app.DressColor);
                else if (k == "dresst") app.DressTrimColor = HexToColor(v, app.DressTrimColor);
                else if (k == "collar") app.CollarStyle = ParseEnum(v, app.CollarStyle);
                else if (k == "collarc") app.CollarColor = HexToColor(v, app.CollarColor);
                else if (k == "bell") app.BellStyle = ParseEnum(v, app.BellStyle);
                else if (k == "bellc") app.BellColor = HexToColor(v, app.BellColor);
                else if (k == "hat") app.HatStyle = ParseEnum(v, app.HatStyle);
                else if (k == "hatc") app.HatColor = HexToColor(v, app.HatColor);
                else if (k == "ut") app.UseTipColors = (v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase));
                else if (k == "etc") app.EarTipColor = HexToColor(v, app.EarTipColor);
                else if (k == "ttc") app.TailTipColor = HexToColor(v, app.TailTipColor);
                else if (k == "aura") app.AuraStyle = ParseEnum(v, app.AuraStyle);
                else if (k == "trail") trail = ParseEnum(v, trail);
                else if (k == "voice") voice = ParseEnum(v, voice);
            }
            return true;
        }

        public static List<SavedCatProfile> CreateStarterProfiles()
        {
            var list = new List<SavedCatProfile>();

            var royal = FromBreed(CatBreed.WhitePersian);
            royal.DressStyle = DressStyle.PrincessTutu;
            royal.DressColor = Color.FromArgb(244, 134, 178);
            royal.DressTrimColor = Color.White;
            royal.HatStyle = HatStyle.TinyCrown;
            royal.HatColor = Color.FromArgb(245, 198, 54);
            royal.CollarStyle = CollarStyle.PearlNecklace;
            royal.CollarColor = Color.FromArgb(255, 250, 252);
            royal.BellStyle = BellStyle.HeartTag;
            royal.BellColor = Color.FromArgb(242, 108, 148);
            royal.SockStyle = SockStyle.StripedKnee;
            royal.SockColor = Color.FromArgb(255, 245, 250);
            list.Add(new SavedCatProfile("Royal Princess", royal.EncodeShareCode(TrailStyle.Blossoms, VoicePack.Kitten)));

            var witch = FromBreed(CatBreed.BombayBlack);
            witch.DressStyle = DressStyle.WizardCape;
            witch.DressColor = Color.FromArgb(88, 56, 168);
            witch.DressTrimColor = Color.FromArgb(246, 200, 62);
            witch.HatStyle = HatStyle.WitchHat;
            witch.HatColor = Color.FromArgb(52, 34, 96);
            witch.CollarStyle = CollarStyle.Classic;
            witch.CollarColor = Color.FromArgb(148, 72, 214);
            witch.BellStyle = BellStyle.StarCharm;
            witch.BellColor = Color.FromArgb(246, 204, 64);
            list.Add(new SavedCatProfile("Spooky Mage", witch.EncodeShareCode(TrailStyle.Sparkles, VoicePack.Classic)));

            var gamer = FromBreed(CatBreed.OrangeTabby);
            gamer.DressStyle = DressStyle.CozyHoodie;
            gamer.DressColor = Color.FromArgb(88, 152, 128);
            gamer.DressTrimColor = Color.FromArgb(246, 238, 218);
            gamer.HatStyle = HatStyle.Headphones;
            gamer.HatColor = Color.FromArgb(36, 40, 48);
            gamer.BellStyle = BellStyle.SushiCharm;
            gamer.BellColor = Color.FromArgb(244, 114, 72);
            list.Add(new SavedCatProfile("Cozy Gamer", gamer.EncodeShareCode(TrailStyle.PawPrints, VoicePack.Chonky)));

            var angel = FromBreed(CatBreed.Ragdoll);
            angel.DressStyle = DressStyle.AngelWings;
            angel.DressColor = Color.FromArgb(255, 252, 255);
            angel.DressTrimColor = Color.FromArgb(246, 214, 96);
            angel.HatStyle = HatStyle.Halo;
            angel.HatColor = Color.FromArgb(248, 212, 72);
            angel.CollarStyle = CollarStyle.FlowerLei;
            angel.CollarColor = Color.FromArgb(244, 160, 196);
            list.Add(new SavedCatProfile("Cloud Angel", angel.EncodeShareCode(TrailStyle.Hearts, VoicePack.TrillOnly)));

            return list;
        }
    }

    public enum AnimationId
    {
        Idle,
        Walk,
        Run,
        Sit,
        Loading,
        LieDown,
        Sleep,
        WakeUp,
        LeftPaw,
        RightPaw,
        BothPaws,
        SpinFall,
        PurrTurn,
        Stretch,
        Drag,
        Meow,
        Roll,
        YarnPounce,
        YarnBat,
        BunnyKick,
        Zoomies,
        BiscuitKnead,
        EarTwitch,
        FeatherLeap,
        TreatNibble,
        BoxPeek,
        ScratchPost,
        BreakWave
    }

    public enum EyeMode
    {
        Open,
        Blink,
        Happy,
        Sleep,
        Squint
    }

    public struct Vec3
    {
        public float X;
        public float Y;
        public float Z;

        public Vec3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public static Vec3 operator +(Vec3 a, Vec3 b)
        {
            return new Vec3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        public static Vec3 operator -(Vec3 a, Vec3 b)
        {
            return new Vec3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        public static Vec3 Lerp(Vec3 a, Vec3 b, float t)
        {
            return new Vec3(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t, a.Z + (b.Z - a.Z) * t);
        }
    }

    public struct AnimationMeta
    {
        public AnimationId Id;
        public string Label;
        public int FrameCount;
        public float Fps;
        public bool Loop;

        public AnimationMeta(AnimationId id, string label, int frameCount, float fps, bool loop)
        {
            Id = id;
            Label = label;
            FrameCount = frameCount;
            Fps = fps;
            Loop = loop;
        }

        public float DurationSeconds
        {
            get { return FrameCount / Fps; }
        }
    }

    public class CatPose
    {
        public Vec3 Pelvis, MidSpine, Chest, Neck, Head, BrowMid;
        public Vec3 EarLBase, EarLTip, EarRBase, EarRTip;
        public Vec3 FlShoulder, FlElbow, FlPaw;
        public Vec3 FrShoulder, FrElbow, FrPaw;
        public Vec3 BlHip, BlKnee, BlHock, BlPaw;
        public Vec3 BrHip, BrKnee, BrHock, BrPaw;
        public Vec3[] Tail = new Vec3[7];

        public float HeadPitch, HeadYaw, HeadRoll;
        public float BodyPitch, BodyRoll, YawOffset;
        public EyeMode Eyes = EyeMode.Open;
        public float MouthOpen;
        public float BallTuck;
        public float SitBlend;
        public float LoadingPhase = -1f;
        public float MeowBubbleAlpha;
        public float SleepZAlpha;
        public float SleepZProgress;
        public float PurrProgress = -1f;
        public float DizzyProgress = -1f;
        public int SwipeHint; // 0=none, 1=left, 2=right, 3=both
        public float StrikePawScale = 1f;
        public int StrikeSide; // 0=none, 1=left, 2=right, 3=both
    }

    public static class CatRig
    {
        public static readonly AnimationMeta[] Animations = new[]
        {
            new AnimationMeta(AnimationId.Idle, "Idle", 24, 14f, true),
            new AnimationMeta(AnimationId.Walk, "Walk", 16, 18f, true),
            new AnimationMeta(AnimationId.Run, "Run", 12, 20f, true),
            new AnimationMeta(AnimationId.Sit, "Sit", 32, 14f, true),
            new AnimationMeta(AnimationId.Loading, "Loading", 24, 16f, true),
            new AnimationMeta(AnimationId.LieDown, "Lie down", 16, 16f, false),
            new AnimationMeta(AnimationId.Sleep, "Sleep", 24, 10f, true),
            new AnimationMeta(AnimationId.WakeUp, "Wake up", 16, 14f, false),
            new AnimationMeta(AnimationId.LeftPaw, "Left paw", 12, 32f, false),
            new AnimationMeta(AnimationId.RightPaw, "Right paw", 12, 32f, false),
            new AnimationMeta(AnimationId.BothPaws, "Both paws", 16, 28f, false),
            new AnimationMeta(AnimationId.SpinFall, "Spin and fall", 60, 18f, false),
            new AnimationMeta(AnimationId.PurrTurn, "Purr and turn", 40, 20f, false),
            new AnimationMeta(AnimationId.Stretch, "Stretch", 24, 16f, false),
            new AnimationMeta(AnimationId.Drag, "Drag", 14, 24f, true),
            new AnimationMeta(AnimationId.Meow, "Meow", 28, 18f, false),
            new AnimationMeta(AnimationId.Roll, "Roll", 16, 20f, true),
            new AnimationMeta(AnimationId.EarTwitch, "Ear twitch", 14, 24f, false),
            new AnimationMeta(AnimationId.BoxPeek, "Box peek", 24, 16f, true),
            new AnimationMeta(AnimationId.ScratchPost, "Scratch post", 16, 20f, true),
            new AnimationMeta(AnimationId.BreakWave, "Break wave", 28, 18f, false)
        };

        public static readonly AnimationMeta[] PlayAnimations = new[]
        {
            new AnimationMeta(AnimationId.YarnPounce, "Yarn pounce", 36, 18f, false),
            new AnimationMeta(AnimationId.YarnBat, "Yarn bat", 32, 20f, false),
            new AnimationMeta(AnimationId.FeatherLeap, "Feather leap", 24, 22f, false),
            new AnimationMeta(AnimationId.TreatNibble, "Treat nibble", 28, 18f, false),
            new AnimationMeta(AnimationId.Roll, "Roll", 16, 20f, true),
            new AnimationMeta(AnimationId.BunnyKick, "Bunny kick", 36, 20f, false),
            new AnimationMeta(AnimationId.Zoomies, "Zoomies", 44, 24f, false),
            new AnimationMeta(AnimationId.BiscuitKnead, "Make biscuits", 40, 18f, false)
        };

        public static AnimationMeta GetMeta(AnimationId id)
        {
            for (int i = 0; i < Animations.Length; i++)
            {
                if (Animations[i].Id == id) return Animations[i];
            }
            for (int i = 0; i < PlayAnimations.Length; i++)
            {
                if (PlayAnimations[i].Id == id) return PlayAnimations[i];
            }
            return Animations[0];
        }

        public static float GetDurationSeconds(AnimationId id)
        {
            return GetMeta(id).DurationSeconds;
        }

        private static float Clamp01(float v) { return v < 0f ? 0f : (v > 1f ? 1f : v); }
        private static float Lerp(float a, float b, float t) { return a + (b - a) * t; }
        private static float Smoothstep(float t) { float c = Clamp01(t); return c * c * (3f - 2f * c); }

        public static Vec3 RotateX(Vec3 p, float a)
        {
            if (Math.Abs(a) < 1e-5f) return p;
            float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
            return new Vec3(p.X, p.Y * c - p.Z * s, p.Y * s + p.Z * c);
        }

        public static Vec3 RotateY(Vec3 p, float a)
        {
            if (Math.Abs(a) < 1e-5f) return p;
            float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
            return new Vec3(p.X * c - p.Z * s, p.Y, p.X * s + p.Z * c);
        }

        public static Vec3 RotateZ(Vec3 p, float a)
        {
            if (Math.Abs(a) < 1e-5f) return p;
            float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
            return new Vec3(p.X * c - p.Y * s, p.X * s + p.Y * c, p.Z);
        }

        private static CatPose MakeBasePose()
        {
            var p = new CatPose();
            p.Pelvis = new Vec3(-0.32f, 0.56f, 0f);
            p.MidSpine = new Vec3(-0.01f, 0.59f, 0f);
            p.Chest = new Vec3(0.30f, 0.65f, 0f);
            p.Neck = new Vec3(0.38f, 0.90f, 0f);
            p.Head = new Vec3(0.42f, 1.18f, 0f);
            p.BrowMid = new Vec3(0.58f, 1.38f, 0f);

            // Ear bases sit inside upper head dome so they merge smoothly
            p.EarLBase = new Vec3(0.36f, 1.44f, -0.22f);
            p.EarLTip = new Vec3(0.32f, 1.94f, -0.28f);
            p.EarRBase = new Vec3(0.36f, 1.44f, 0.22f);
            p.EarRTip = new Vec3(0.32f, 1.94f, 0.28f);

            p.FlShoulder = new Vec3(0.30f, 0.56f, -0.18f);
            p.FlElbow = new Vec3(0.30f, 0.35f, -0.19f);
            p.FlPaw = new Vec3(0.33f, 0.14f, -0.19f);

            p.FrShoulder = new Vec3(0.30f, 0.56f, 0.18f);
            p.FrElbow = new Vec3(0.30f, 0.35f, 0.19f);
            p.FrPaw = new Vec3(0.33f, 0.14f, 0.19f);

            p.BlHip = new Vec3(-0.32f, 0.52f, -0.19f);
            p.BlKnee = new Vec3(-0.26f, 0.36f, -0.21f);
            p.BlHock = new Vec3(-0.38f, 0.24f, -0.20f);
            p.BlPaw = new Vec3(-0.30f, 0.14f, -0.20f);

            p.BrHip = new Vec3(-0.32f, 0.52f, 0.19f);
            p.BrKnee = new Vec3(-0.26f, 0.36f, 0.21f);
            p.BrHock = new Vec3(-0.38f, 0.24f, 0.20f);
            p.BrPaw = new Vec3(-0.30f, 0.14f, 0.20f);

            p.Tail[0] = new Vec3(-0.54f, 0.60f, 0f);
            p.Tail[1] = new Vec3(-0.70f, 0.70f, 0f);
            p.Tail[2] = new Vec3(-0.80f, 0.90f, 0f);
            p.Tail[3] = new Vec3(-0.83f, 1.14f, 0f);
            p.Tail[4] = new Vec3(-0.82f, 1.38f, 0f);
            p.Tail[5] = new Vec3(-0.78f, 1.58f, 0f);
            p.Tail[6] = new Vec3(-0.72f, 1.74f, 0f);
            return p;
        }

        private static CatPose MakeSitPose(float t, EyeMode eye = EyeMode.Open)
        {
            var p = MakeBasePose();
            float breath = (float)Math.Sin(t * Math.PI * 2.0) * 0.016f;
            p.Pelvis = new Vec3(-0.18f, 0.34f, 0f);
            p.MidSpine = new Vec3(-0.04f, 0.62f + breath * 0.5f, 0f);
            p.Chest = new Vec3(0.10f, 0.88f + breath, 0f);
            p.Neck = new Vec3(0.14f, 1.10f + breath, 0f);
            p.Head = new Vec3(0.18f, 1.36f + breath, 0f);
            p.BrowMid = new Vec3(0.35f, 1.55f + breath, 0f);

            p.EarLBase = new Vec3(0.12f, 1.62f + breath, -0.22f);
            p.EarLTip = new Vec3(0.08f, 2.12f + breath, -0.28f);
            p.EarRBase = new Vec3(0.12f, 1.62f + breath, 0.22f);
            p.EarRTip = new Vec3(0.08f, 2.12f + breath, 0.28f);

            p.FlShoulder = new Vec3(0.14f, 0.74f + breath * 0.5f, -0.17f);
            p.FlElbow = new Vec3(0.19f, 0.44f, -0.16f);
            p.FlPaw = new Vec3(0.22f, 0.14f, -0.15f);
            p.FrShoulder = new Vec3(0.14f, 0.74f + breath * 0.5f, 0.17f);
            p.FrElbow = new Vec3(0.19f, 0.44f, 0.16f);
            p.FrPaw = new Vec3(0.22f, 0.14f, 0.15f);

            p.BlHip = new Vec3(-0.20f, 0.34f, -0.24f);
            p.BlKnee = new Vec3(-0.04f, 0.32f, -0.26f);
            p.BlHock = new Vec3(-0.14f, 0.20f, -0.25f);
            p.BlPaw = new Vec3(-0.02f, 0.14f, -0.24f);
            p.BrHip = new Vec3(-0.20f, 0.34f, 0.24f);
            p.BrKnee = new Vec3(-0.04f, 0.32f, 0.26f);
            p.BrHock = new Vec3(-0.14f, 0.20f, 0.25f);
            p.BrPaw = new Vec3(-0.02f, 0.14f, 0.24f);

            float wag = (float)Math.Sin(t * Math.PI * 2.0) * 0.06f;
            p.Tail[0] = new Vec3(-0.38f, 0.22f, 0f);
            p.Tail[1] = new Vec3(-0.58f, 0.15f, 0.05f + wag * 0.3f);
            p.Tail[2] = new Vec3(-0.78f, 0.13f, 0.12f + wag * 0.6f);
            p.Tail[3] = new Vec3(-0.96f, 0.13f, 0.15f + wag);
            p.Tail[4] = new Vec3(-1.12f, 0.14f, 0.12f + wag * 1.1f);
            p.Tail[5] = new Vec3(-1.24f, 0.16f, 0.06f + wag * 1.2f);
            p.Tail[6] = new Vec3(-1.32f, 0.19f, 0.02f + wag * 1.2f);
            p.Eyes = eye;
            p.SitBlend = 1f;
            return p;
        }

        private static CatPose MakeSleepPose(float t)
        {
            var p = MakeBasePose();
            float breath = (float)Math.Sin(t * Math.PI * 2.0) * 0.022f;
            p.Pelvis = new Vec3(-0.30f, 0.24f, 0f);
            p.MidSpine = new Vec3(-0.02f, 0.29f + breath, 0f);
            p.Chest = new Vec3(0.22f, 0.29f + breath, 0f);
            p.Neck = new Vec3(0.32f, 0.39f + breath * 0.6f, 0f);
            p.Head = new Vec3(0.38f, 0.50f + breath * 0.5f, 0.04f);
            p.BrowMid = new Vec3(0.54f, 0.66f + breath * 0.5f, 0.04f);

            p.EarLBase = new Vec3(0.32f, 0.72f + breath * 0.5f, -0.19f);
            p.EarLTip = new Vec3(0.27f, 1.06f + breath * 0.5f, -0.26f);
            p.EarRBase = new Vec3(0.32f, 0.72f + breath * 0.5f, 0.27f);
            p.EarRTip = new Vec3(0.27f, 1.06f + breath * 0.5f, 0.34f);

            p.FlShoulder = new Vec3(0.24f, 0.25f, -0.18f);
            p.FlElbow = new Vec3(0.38f, 0.16f, -0.18f);
            p.FlPaw = new Vec3(0.50f, 0.12f, -0.14f);
            p.FrShoulder = new Vec3(0.24f, 0.25f, 0.18f);
            p.FrElbow = new Vec3(0.38f, 0.16f, 0.18f);
            p.FrPaw = new Vec3(0.50f, 0.12f, 0.14f);

            p.BlHip = new Vec3(-0.32f, 0.22f, -0.23f);
            p.BlKnee = new Vec3(-0.16f, 0.18f, -0.26f);
            p.BlHock = new Vec3(-0.18f, 0.14f, -0.24f);
            p.BlPaw = new Vec3(-0.06f, 0.12f, -0.22f);
            p.BrHip = new Vec3(-0.32f, 0.22f, 0.23f);
            p.BrKnee = new Vec3(-0.16f, 0.18f, 0.26f);
            p.BrHock = new Vec3(-0.18f, 0.14f, 0.24f);
            p.BrPaw = new Vec3(-0.06f, 0.12f, 0.22f);

            p.Tail[0] = new Vec3(-0.50f, 0.18f, 0f);
            p.Tail[1] = new Vec3(-0.68f, 0.14f, 0.12f);
            p.Tail[2] = new Vec3(-0.68f, 0.13f, 0.34f);
            p.Tail[3] = new Vec3(-0.50f, 0.13f, 0.45f);
            p.Tail[4] = new Vec3(-0.28f, 0.13f, 0.45f);
            p.Tail[5] = new Vec3(-0.10f, 0.13f, 0.38f);
            p.Tail[6] = new Vec3(0.04f, 0.13f, 0.30f);

            p.Eyes = EyeMode.Sleep;
            p.HeadPitch = -0.10f;
            return p;
        }

        private static CatPose MakeStretchPose(float strength)
        {
            var p = MakeBasePose();
            float s = Clamp01(strength);
            p.Pelvis = new Vec3(-0.40f, Lerp(0.56f, 0.72f, s), 0f);
            p.MidSpine = new Vec3(-0.02f, Lerp(0.59f, 0.44f, s), 0f);
            p.Chest = new Vec3(0.36f, Lerp(0.65f, 0.32f, s), 0f);
            p.Neck = new Vec3(0.48f, Lerp(0.90f, 0.50f, s), 0f);
            p.Head = new Vec3(0.54f, Lerp(1.18f, 0.78f, s), 0f);
            p.BrowMid = new Vec3(0.72f, Lerp(1.38f, 0.96f, s), 0f);

            p.EarLBase = new Vec3(0.48f, Lerp(1.44f, 1.04f, s), -0.22f);
            p.EarLTip = new Vec3(0.44f, Lerp(1.94f, 1.50f, s), -0.28f);
            p.EarRBase = new Vec3(0.48f, Lerp(1.44f, 1.04f, s), 0.22f);
            p.EarRTip = new Vec3(0.44f, Lerp(1.94f, 1.50f, s), 0.28f);

            p.FlShoulder = new Vec3(0.36f, 0.32f, -0.17f);
            p.FlElbow = new Vec3(0.58f, 0.20f, -0.17f);
            p.FlPaw = new Vec3(0.84f, 0.12f, -0.16f);
            p.FrShoulder = new Vec3(0.36f, 0.32f, 0.17f);
            p.FrElbow = new Vec3(0.58f, 0.20f, 0.17f);
            p.FrPaw = new Vec3(0.84f, 0.12f, 0.16f);

            p.BlHip = new Vec3(-0.40f, 0.68f, -0.19f);
            p.BlKnee = new Vec3(-0.42f, 0.44f, -0.20f);
            p.BlHock = new Vec3(-0.50f, 0.28f, -0.20f);
            p.BlPaw = new Vec3(-0.44f, 0.14f, -0.20f);
            p.BrHip = new Vec3(-0.40f, 0.68f, 0.19f);
            p.BrKnee = new Vec3(-0.42f, 0.44f, 0.20f);
            p.BrHock = new Vec3(-0.50f, 0.28f, 0.20f);
            p.BrPaw = new Vec3(-0.44f, 0.14f, 0.20f);

            p.Tail[0] = new Vec3(-0.60f, 0.80f, 0f);
            p.Tail[1] = new Vec3(-0.70f, 1.00f, 0f);
            p.Tail[2] = new Vec3(-0.72f, 1.24f, 0f);
            p.Tail[3] = new Vec3(-0.68f, 1.48f, 0f);
            p.Tail[4] = new Vec3(-0.60f, 1.70f, 0f);
            p.Tail[5] = new Vec3(-0.48f, 1.88f, 0f);
            p.Tail[6] = new Vec3(-0.36f, 1.98f, 0f);
            p.HeadPitch = 0.10f * s;
            return p;
        }

        private static CatPose LerpPose(CatPose a, CatPose b, float t)
        {
            float s = Clamp01(t);
            var r = new CatPose();
            r.Pelvis = Vec3.Lerp(a.Pelvis, b.Pelvis, s);
            r.MidSpine = Vec3.Lerp(a.MidSpine, b.MidSpine, s);
            r.Chest = Vec3.Lerp(a.Chest, b.Chest, s);
            r.Neck = Vec3.Lerp(a.Neck, b.Neck, s);
            r.Head = Vec3.Lerp(a.Head, b.Head, s);
            r.BrowMid = Vec3.Lerp(a.BrowMid, b.BrowMid, s);
            r.EarLBase = Vec3.Lerp(a.EarLBase, b.EarLBase, s);
            r.EarLTip = Vec3.Lerp(a.EarLTip, b.EarLTip, s);
            r.EarRBase = Vec3.Lerp(a.EarRBase, b.EarRBase, s);
            r.EarRTip = Vec3.Lerp(a.EarRTip, b.EarRTip, s);
            r.FlShoulder = Vec3.Lerp(a.FlShoulder, b.FlShoulder, s);
            r.FlElbow = Vec3.Lerp(a.FlElbow, b.FlElbow, s);
            r.FlPaw = Vec3.Lerp(a.FlPaw, b.FlPaw, s);
            r.FrShoulder = Vec3.Lerp(a.FrShoulder, b.FrShoulder, s);
            r.FrElbow = Vec3.Lerp(a.FrElbow, b.FrElbow, s);
            r.FrPaw = Vec3.Lerp(a.FrPaw, b.FrPaw, s);
            r.BlHip = Vec3.Lerp(a.BlHip, b.BlHip, s);
            r.BlKnee = Vec3.Lerp(a.BlKnee, b.BlKnee, s);
            r.BlHock = Vec3.Lerp(a.BlHock, b.BlHock, s);
            r.BlPaw = Vec3.Lerp(a.BlPaw, b.BlPaw, s);
            r.BrHip = Vec3.Lerp(a.BrHip, b.BrHip, s);
            r.BrKnee = Vec3.Lerp(a.BrKnee, b.BrKnee, s);
            r.BrHock = Vec3.Lerp(a.BrHock, b.BrHock, s);
            r.BrPaw = Vec3.Lerp(a.BrPaw, b.BrPaw, s);
            for (int i = 0; i < 7; i++) r.Tail[i] = Vec3.Lerp(a.Tail[i], b.Tail[i], s);
            r.HeadPitch = Lerp(a.HeadPitch, b.HeadPitch, s);
            r.HeadYaw = Lerp(a.HeadYaw, b.HeadYaw, s);
            r.HeadRoll = Lerp(a.HeadRoll, b.HeadRoll, s);
            r.BodyPitch = Lerp(a.BodyPitch, b.BodyPitch, s);
            r.BodyRoll = Lerp(a.BodyRoll, b.BodyRoll, s);
            r.YawOffset = Lerp(a.YawOffset, b.YawOffset, s);
            r.Eyes = s < 0.5f ? a.Eyes : b.Eyes;
            r.MouthOpen = Lerp(a.MouthOpen, b.MouthOpen, s);
            r.BallTuck = Lerp(a.BallTuck, b.BallTuck, s);
            r.SitBlend = Lerp(a.SitBlend, b.SitBlend, s);
            r.LoadingPhase = b.LoadingPhase;
            r.MeowBubbleAlpha = Lerp(a.MeowBubbleAlpha, b.MeowBubbleAlpha, s);
            r.SleepZAlpha = Lerp(a.SleepZAlpha, b.SleepZAlpha, s);
            r.SleepZProgress = Lerp(a.SleepZProgress, b.SleepZProgress, s);
            r.PurrProgress = b.PurrProgress;
            r.DizzyProgress = b.DizzyProgress;
            r.SwipeHint = s < 0.5f ? a.SwipeHint : b.SwipeHint;
            return r;
        }

        private static Vec3 Xform(Vec3 pt, Vec3 pivot, float pitch, float roll)
        {
            Vec3 q = pt - pivot;
            q = RotateZ(q, pitch);
            q = RotateX(q, roll);
            return q + pivot;
        }

        private static Vec3 XformHead(Vec3 pt, Vec3 hc, float pitch, float yaw, float roll)
        {
            Vec3 q = pt - hc;
            q = RotateZ(q, pitch);
            q = RotateY(q, yaw);
            q = RotateX(q, roll);
            return q + hc;
        }

        private static void ShiftHead(CatPose p, float dx, float dy, float dz)
        {
            Vec3 d = new Vec3(dx, dy, dz);
            p.Head = p.Head + d;
            p.BrowMid = p.BrowMid + d;
            p.EarLBase = p.EarLBase + d;
            p.EarLTip = p.EarLTip + d;
            p.EarRBase = p.EarRBase + d;
            p.EarRTip = p.EarRTip + d;
        }

        public static CatPose Evaluate(AnimationId id, float tRaw)
        {
            float t = ((tRaw % 1f) + 1f) % 1f;
            CatPose p = MakeBasePose();

            switch (id)
            {
                case AnimationId.Idle:
                {
                    float breath = (float)Math.Sin(t * Math.PI * 2.0) * 0.022f;
                    float sway = (float)Math.Sin(t * Math.PI * 2.0) * 0.13f;
                    p.MidSpine.Y += breath * 0.6f;
                    p.Chest.Y += breath;
                    p.Neck.Y += breath;
                    ShiftHead(p, 0f, breath * 1.1f, 0f);
                    p.HeadYaw = (float)Math.Sin(t * Math.PI * 2.0) * 0.06f;
                    for (int i = 0; i < 7; i++)
                    {
                        float f = i / 6f;
                        p.Tail[i].Z += sway * f * f;
                        p.Tail[i].X += (float)Math.Cos(t * Math.PI * 2.0) * 0.04f * f;
                    }
                    if (t > 0.72f && t < 0.82f) p.Eyes = EyeMode.Blink;
                    break;
                }
                case AnimationId.Walk:
                {
                    float ph = t * (float)(Math.PI * 2.0);
                    float bob = Math.Abs((float)Math.Sin(ph)) * 0.045f;
                    p.Pelvis.Y += bob * 0.7f;
                    p.MidSpine.Y += bob * 0.9f;
                    p.Chest.Y += bob;
                    p.Neck.Y += bob * 0.9f;
                    ShiftHead(p, 0f, bob * 0.8f + (float)Math.Sin(ph * 2f) * 0.012f, 0f);
                    p.HeadRoll = (float)Math.Sin(ph) * 0.04f;

                    float stride = 0.23f, lift = 0.14f;
                    Action<float, float, float, bool, Action<Vec3, Vec3, Vec3>> step = (off, bx, z, isFront, set) =>
                    {
                        float a = ph + off;
                        float sx = (float)Math.Sin(a) * stride;
                        float sy = Math.Max(0f, (float)Math.Cos(a)) * lift;
                        Vec3 paw = new Vec3(bx + sx, 0.14f + sy, z);
                        Vec3 mid = new Vec3(bx + sx * 0.45f + (isFront ? -0.02f : 0.05f), 0.35f + sy * 0.6f, z);
                        Vec3 hock = new Vec3(bx + sx * 0.72f - 0.06f, 0.24f + sy * 0.8f, z);
                        set(paw, mid, hock);
                    };
                    step(0f, 0.32f, -0.18f, true, (paw, mid, hock) => { p.FlPaw = paw; p.FlElbow = mid; });
                    step((float)Math.PI, 0.32f, 0.18f, true, (paw, mid, hock) => { p.FrPaw = paw; p.FrElbow = mid; });
                    step((float)Math.PI + 0.4f, -0.32f, -0.20f, false, (paw, mid, hock) => { p.BlPaw = paw; p.BlKnee = mid; p.BlHock = hock; });
                    step(0.4f, -0.32f, 0.20f, false, (paw, mid, hock) => { p.BrPaw = paw; p.BrKnee = mid; p.BrHock = hock; });

                    for (int i = 0; i < 7; i++)
                    {
                        float f = i / 6f;
                        p.Tail[i].Z += (float)Math.Sin(ph - f * 1.4f) * 0.15f * f;
                        p.Tail[i].Y += bob * 0.8f;
                    }
                    break;
                }
                case AnimationId.Run:
                {
                    // Playful bouncy gallop with joyful air-hang, perked ear bob, and sassy whippy tail
                    float ph = t * (float)(Math.PI * 2.0);
                    float bound = (float)Math.Sin(ph);
                    float airHang = Math.Max(0f, -(float)Math.Cos(ph));
                    float liftAll = airHang * 0.34f + Math.Max(0f, bound) * 0.05f;
                    p.Pelvis.Y += liftAll + bound * 0.11f;
                    p.MidSpine.Y += liftAll + 0.07f;
                    p.Chest.Y += liftAll - bound * 0.09f;
                    p.Neck.Y += liftAll - bound * 0.07f;
                    ShiftHead(p, 0.14f, liftAll - bound * 0.04f + airHang * 0.04f, 0f);
                    p.HeadRoll = (float)Math.Sin(ph) * 0.08f;
                    p.HeadPitch = 0.06f * bound + 0.05f;
                    p.EarLTip.Y += (float)Math.Sin(ph + 0.4f) * 0.07f - 0.02f;
                    p.EarRTip.Y += (float)Math.Sin(ph - 0.2f) * 0.07f - 0.02f;
                    p.EarLTip.X -= 0.05f;
                    p.EarRTip.X -= 0.05f;
                    p.BodyPitch = -bound * 0.22f;

                    float frontStride = (float)Math.Sin(ph + 0.35f) * 0.42f;
                    float frontLift = Math.Max(0f, (float)Math.Cos(ph + 0.35f)) * 0.28f + liftAll;
                    float frontStrideR = (float)Math.Sin(ph + 0.65f) * 0.42f;
                    float frontLiftR = Math.Max(0f, (float)Math.Cos(ph + 0.65f)) * 0.28f + liftAll;
                    float backStride = (float)Math.Sin(ph + (float)Math.PI) * 0.42f;
                    float backLift = Math.Max(0f, (float)Math.Cos(ph + (float)Math.PI)) * 0.28f + liftAll;
                    float backStrideR = (float)Math.Sin(ph + (float)Math.PI + 0.3f) * 0.42f;
                    float backLiftR = Math.Max(0f, (float)Math.Cos(ph + (float)Math.PI + 0.3f)) * 0.28f + liftAll;

                    p.FlPaw = new Vec3(0.40f + frontStride, 0.14f + frontLift, -0.19f);
                    p.FlElbow = new Vec3(0.32f + frontStride * 0.5f, 0.38f + frontLift * 0.7f, -0.19f);
                    p.FrPaw = new Vec3(0.44f + frontStrideR, 0.14f + frontLiftR, 0.19f);
                    p.FrElbow = new Vec3(0.34f + frontStrideR * 0.5f, 0.38f + frontLiftR * 0.7f, 0.19f);

                    p.BlPaw = new Vec3(-0.36f + backStride, 0.14f + backLift, -0.21f);
                    p.BlHock = new Vec3(-0.42f + backStride * 0.65f, 0.26f + backLift * 0.75f, -0.21f);
                    p.BlKnee = new Vec3(-0.35f + backStride * 0.35f, 0.38f + backLift * 0.7f, -0.21f);

                    p.BrPaw = new Vec3(-0.32f + backStrideR, 0.14f + backLiftR, 0.21f);
                    p.BrHock = new Vec3(-0.38f + backStrideR * 0.65f, 0.26f + backLiftR * 0.75f, 0.21f);
                    p.BrKnee = new Vec3(-0.33f + backStrideR * 0.35f, 0.38f + backLiftR * 0.7f, 0.21f);

                    p.Tail[0] = new Vec3(-0.54f, 0.66f + liftAll, 0f);
                    p.Tail[1] = new Vec3(-0.74f, 0.80f + liftAll + bound * 0.05f, (float)Math.Sin(ph) * 0.06f);
                    p.Tail[2] = new Vec3(-0.92f, 0.98f + liftAll + bound * 0.08f, (float)Math.Sin(ph + 0.4f) * 0.13f);
                    p.Tail[3] = new Vec3(-1.06f, 1.18f + liftAll + bound * 0.10f, (float)Math.Sin(ph + 0.9f) * 0.18f);
                    p.Tail[4] = new Vec3(-1.14f, 1.36f + liftAll + bound * 0.10f, (float)Math.Sin(ph + 1.4f) * 0.22f);
                    p.Tail[5] = new Vec3(-1.16f, 1.52f + liftAll + bound * 0.08f, (float)Math.Sin(ph + 1.9f) * 0.24f);
                    p.Tail[6] = new Vec3(-1.12f, 1.66f + liftAll + bound * 0.06f, (float)Math.Sin(ph + 2.4f) * 0.24f);
                    break;
                }
                case AnimationId.Sit:
                {
                    EyeMode eye = (t > 0.76f && t < 0.85f) ? EyeMode.Blink : EyeMode.Open;
                    p = MakeSitPose(t, eye);
                    p.HeadYaw = (float)Math.Sin(t * Math.PI * 2.0) * 0.09f;
                    break;
                }
                case AnimationId.Loading:
                {
                    p = MakeSitPose(t, EyeMode.Open);
                    p.HeadPitch = 0.05f;
                    p.LoadingPhase = t;
                    break;
                }
                case AnimationId.LieDown:
                {
                    var sit = MakeSitPose(0f);
                    var slp = MakeSleepPose(0f);
                    float k = Smoothstep(t);
                    p = LerpPose(sit, slp, k);
                    p.Eyes = k > 0.75f ? EyeMode.Sleep : EyeMode.Open;
                    break;
                }
                case AnimationId.Sleep:
                {
                    p = MakeSleepPose(t);
                    p.SleepZAlpha = 1f;
                    p.SleepZProgress = t;
                    break;
                }
                case AnimationId.WakeUp:
                {
                    var slp = MakeSleepPose(0f);
                    var perk = MakeSleepPose(0f);
                    ShiftHead(perk, 0f, 0.22f, 0f);
                    perk.Eyes = EyeMode.Open;
                    var str = MakeStretchPose(0.92f);
                    str.Eyes = EyeMode.Sleep;
                    var stand = MakeBasePose();
                    if (t < 0.25f)
                    {
                        float k = Smoothstep(t / 0.25f);
                        p = LerpPose(slp, perk, k);
                        p.Eyes = t < 0.10f ? EyeMode.Sleep : EyeMode.Open;
                        p.SleepZAlpha = Math.Max(0f, 1f - t / 0.22f);
                        p.SleepZProgress = t * 2f;
                    }
                    else if (t < 0.65f)
                    {
                        float k = Smoothstep((t - 0.25f) / 0.4f);
                        p = LerpPose(perk, str, k);
                        p.Eyes = k > 0.35f ? EyeMode.Sleep : EyeMode.Open;
                    }
                    else
                    {
                        float k = Smoothstep((t - 0.65f) / 0.35f);
                        p = LerpPose(str, stand, k);
                        p.Eyes = k < 0.45f ? EyeMode.Squint : EyeMode.Open;
                    }
                    break;
                }
                case AnimationId.LeftPaw:
                case AnimationId.RightPaw:
                {
                    bool isLeft = id == AnimationId.LeftPaw;
                    float side = isLeft ? -1f : 1f;
                    // Snappy strike + small playful subtle hop so clicks feel energetic and lively
                    float strike;
                    float lift;
                    if (t < 0.18f)
                    {
                        float k = Smoothstep(t / 0.18f);
                        lift = k;
                        strike = k * 0.45f;
                    }
                    else if (t < 0.44f)
                    {
                        float k = Smoothstep((t - 0.18f) / 0.26f);
                        lift = Lerp(1f, 0.28f, k);
                        strike = Lerp(0.45f, 1.0f, k);
                    }
                    else
                    {
                        float k = Smoothstep((t - 0.44f) / 0.56f);
                        lift = Lerp(0.28f, 0f, k);
                        strike = Lerp(1.0f, 0f, k);
                    }

                    float hop = (float)Math.Sin(Clamp01(t / 0.62f) * Math.PI) * 0.16f;
                    p.Pelvis.X -= 0.06f * strike;
                    p.Pelvis.Y += hop * 0.65f;
                    p.MidSpine.Y += hop * 0.85f;
                    p.Chest.Y += hop + 0.16f * lift + 0.04f * strike;
                    p.Neck.Y += hop + 0.18f * lift + 0.05f * strike;
                    ShiftHead(p, 0.05f * strike, hop + 0.18f * lift + 0.05f * strike, 0f);
                    p.BodyPitch = 0.20f * strike + 0.10f * lift;
                    p.HeadYaw = side * (0.18f * strike + 0.10f * lift);

                    p.BlHip.Y += hop * 0.60f; p.BrHip.Y += hop * 0.60f;
                    p.BlKnee.Y += hop * 0.55f; p.BrKnee.Y += hop * 0.55f;
                    p.BlHock.Y += hop * 0.45f; p.BrHock.Y += hop * 0.45f;
                    p.BlPaw.Y += hop * 0.35f; p.BrPaw.Y += hop * 0.35f;
                    for (int i = 0; i < 7; i++) p.Tail[i].Y += hop * (0.6f + 0.05f * i);

                    float pawY = 0.14f + hop + 0.64f * lift - 0.04f * strike;
                    float pawX = 0.36f + 0.60f * strike + 0.18f * lift;
                    float pawZ = side * (0.20f + 0.24f * strike + 0.16f * lift);
                    var raisedPaw = new Vec3(pawX, Math.Max(0.11f, pawY), pawZ);
                    var raisedElbow = new Vec3(Lerp(0.32f, pawX, 0.52f), Lerp(0.36f, Math.Max(0.18f, pawY), 0.50f), side * (0.19f + 0.14f * strike));
                    if (isLeft)
                    {
                        p.FlPaw = raisedPaw; p.FlElbow = raisedElbow;
                        p.FrPaw.Y += hop * 0.7f; p.FrElbow.Y += hop * 0.7f;
                    }
                    else
                    {
                        p.FrPaw = raisedPaw; p.FrElbow = raisedElbow;
                        p.FlPaw.Y += hop * 0.7f; p.FlElbow.Y += hop * 0.7f;
                    }

                    p.StrikeSide = isLeft ? 1 : 2;
                    p.StrikePawScale = 1f + 0.44f * Math.Max(strike, lift * 0.7f);
                    if (strike > 0.35f || lift > 0.45f) p.SwipeHint = isLeft ? 1 : 2;
                    break;
                }
                case AnimationId.BothPaws:
                {
                    // Subtle joyful middle-click hop: soft spring crouch -> buoyant upward jump -> soft landing
                    float crouch = t < 0.14f ? Smoothstep(t / 0.14f) : (t < 0.24f ? Lerp(1f, 0f, (t - 0.14f) / 0.10f) : 0f);
                    float jump = t >= 0.14f ? (float)Math.Sin(Clamp01((t - 0.14f) / 0.64f) * Math.PI) : 0f;
                    float slam = t < 0.26f ? Smoothstep(t / 0.26f) * 0.35f : (t < 0.56f ? Lerp(0.35f, 1.0f, Smoothstep((t - 0.26f) / 0.30f)) : Lerp(1.0f, 0f, Smoothstep((t - 0.56f) / 0.44f)));
                    float liftY = jump * 0.46f - crouch * 0.09f;

                    p.Pelvis.Y += liftY * 0.72f;
                    p.MidSpine.Y += liftY * 0.90f;
                    p.Chest.Y += liftY * 1.08f;
                    p.Neck.Y += liftY * 1.12f;
                    ShiftHead(p, 0.05f * slam, liftY * 1.14f, 0f);
                    p.EarLTip.Y += jump * 0.07f;
                    p.EarRTip.Y += jump * 0.07f;
                    p.BodyPitch = 0.22f * jump + 0.10f * slam - 0.08f * crouch;

                    p.FlShoulder.Y += liftY * 0.95f; p.FrShoulder.Y += liftY * 0.95f;
                    float reachX = 0.40f + 0.42f * slam;
                    float reachY = Math.Max(0.12f, 0.22f + liftY * 1.18f + 0.14f * jump - 0.20f * Math.Max(0f, slam - 0.55f));
                    float spreadZ = 0.24f + 0.34f * jump;
                    p.FlElbow = new Vec3(Lerp(0.32f, reachX, 0.5f), 0.42f + liftY * 0.85f, -spreadZ * 0.65f);
                    p.FlPaw = new Vec3(reachX, reachY, -spreadZ);
                    p.FrElbow = new Vec3(Lerp(0.32f, reachX, 0.5f), 0.42f + liftY * 0.85f, spreadZ * 0.65f);
                    p.FrPaw = new Vec3(reachX, reachY, spreadZ);

                    p.BlHip.Y += liftY * 0.72f; p.BrHip.Y += liftY * 0.72f;
                    p.BlKnee.Y += liftY * 0.68f; p.BrKnee.Y += liftY * 0.68f;
                    p.BlHock.Y += liftY * 0.62f; p.BrHock.Y += liftY * 0.62f;
                    p.BlPaw.Y += Math.Max(-0.02f, liftY * 0.58f); p.BrPaw.Y += Math.Max(-0.02f, liftY * 0.58f);
                    for (int i = 0; i < 7; i++)
                    {
                        p.Tail[i].Y += liftY * (0.7f + 0.04f * i);
                        p.Tail[i].Z += (float)Math.Sin(t * Math.PI * 3.0 + i * 0.4f) * 0.06f * jump;
                    }
                    p.Eyes = (jump > 0.35f) ? EyeMode.Happy : EyeMode.Open;
                    p.StrikeSide = 3;
                    p.StrikePawScale = 1f + 0.38f * Math.Max(jump, slam);
                    if (jump > 0.28f || slam > 0.45f) p.SwipeHint = 3;
                    break;
                }
                case AnimationId.SpinFall:
                {
                    var fallen = MakeBasePose();
                    fallen.Pelvis = new Vec3(-0.34f, 0.24f, 0f);
                    fallen.MidSpine = new Vec3(-0.02f, 0.23f, 0f);
                    fallen.Chest = new Vec3(0.28f, 0.26f, 0f);
                    fallen.Neck = new Vec3(0.42f, 0.29f, 0f);
                    fallen.Head = new Vec3(0.56f, 0.35f, 0f);
                    fallen.BrowMid = new Vec3(0.70f, 0.24f, 0f);
                    fallen.EarLBase = new Vec3(0.62f, 0.26f, -0.20f);
                    fallen.EarLTip = new Vec3(0.86f, 0.12f, -0.26f);
                    fallen.EarRBase = new Vec3(0.62f, 0.26f, 0.20f);
                    fallen.EarRTip = new Vec3(0.86f, 0.12f, 0.26f);
                    fallen.FlShoulder = new Vec3(0.28f, 0.36f, -0.17f);
                    fallen.FlElbow = new Vec3(0.28f, 0.58f, -0.19f);
                    fallen.FlPaw = new Vec3(0.26f, 0.80f, -0.20f);
                    fallen.FrShoulder = new Vec3(0.28f, 0.36f, 0.17f);
                    fallen.FrElbow = new Vec3(0.32f, 0.58f, 0.19f);
                    fallen.FrPaw = new Vec3(0.34f, 0.82f, 0.20f);
                    fallen.BlHip = new Vec3(-0.34f, 0.34f, -0.18f);
                    fallen.BlKnee = new Vec3(-0.34f, 0.52f, -0.20f);
                    fallen.BlHock = new Vec3(-0.32f, 0.68f, -0.20f);
                    fallen.BlPaw = new Vec3(-0.30f, 0.82f, -0.20f);
                    fallen.BrHip = new Vec3(-0.34f, 0.34f, 0.18f);
                    fallen.BrKnee = new Vec3(-0.30f, 0.52f, 0.20f);
                    fallen.BrHock = new Vec3(-0.28f, 0.68f, 0.20f);
                    fallen.BrPaw = new Vec3(-0.26f, 0.82f, 0.20f);
                    fallen.Tail[0] = new Vec3(-0.56f, 0.22f, 0f);
                    fallen.Tail[1] = new Vec3(-0.74f, 0.20f, 0.04f);
                    fallen.Tail[2] = new Vec3(-0.92f, 0.20f, 0.07f);
                    fallen.Tail[3] = new Vec3(-1.08f, 0.21f, 0.05f);
                    fallen.Tail[4] = new Vec3(-1.22f, 0.23f, 0.02f);
                    fallen.Tail[5] = new Vec3(-1.34f, 0.25f, 0f);
                    fallen.Tail[6] = new Vec3(-1.42f, 0.27f, 0f);
                    fallen.Eyes = EyeMode.Squint;

                    if (t < 0.13f)
                    {
                        float k = t / 0.13f;
                        p.YawOffset = k * (float)(Math.PI * 2.0);
                        p.BodyRoll = (float)Math.Sin(k * Math.PI) * 0.32f;
                    }
                    else if (t < 0.88f)
                    {
                        float dazedT = (t - 0.13f) / 0.75f;
                        float k = Smoothstep(Math.Min(1f, dazedT / 0.08f));
                        p = LerpPose(MakeBasePose(), fallen, k);
                        float kick = (float)Math.Sin(dazedT * Math.PI * 12.0) * 0.06f;
                        p.FlPaw.Y += kick; p.FrPaw.Y -= kick;
                        p.BlPaw.Y -= kick; p.BrPaw.Y += kick;
                        p.BodyRoll = (float)Math.Sin(dazedT * Math.PI * 8.0) * 0.05f;
                        p.DizzyProgress = dazedT;
                    }
                    else
                    {
                        float k = Smoothstep((t - 0.88f) / 0.12f);
                        p = LerpPose(fallen, MakeBasePose(), k);
                    }
                    break;
                }
                case AnimationId.PurrTurn:
                {
                    p.YawOffset = t * (float)(Math.PI * 2.0);
                    float bounce = Math.Abs((float)Math.Sin(t * Math.PI * 4.0)) * 0.045f;
                    p.Pelvis.Y += bounce; p.MidSpine.Y += bounce; p.Chest.Y += bounce; p.Neck.Y += bounce;
                    ShiftHead(p, 0f, bounce, 0f);
                    p.HeadRoll = (float)Math.Sin(t * Math.PI * 4.0) * 0.09f;
                    p.Eyes = EyeMode.Happy;
                    p.PurrProgress = t;
                    for (int i = 0; i < 7; i++)
                    {
                        p.Tail[i].Z += (float)Math.Sin(t * Math.PI * 6.0 + i * 0.5f) * 0.08f * (i / 6f);
                    }
                    break;
                }
                case AnimationId.Stretch:
                {
                    float k = (float)Math.Sin(Clamp01(t) * Math.PI);
                    p = MakeStretchPose(Smoothstep(k));
                    p.Eyes = k > 0.45f ? EyeMode.Happy : EyeMode.Open;
                    break;
                }
                case AnimationId.Drag:
                {
                    float ph = t * (float)(Math.PI * 2.0);
                    float pushBlend = 0.5f - 0.5f * (float)Math.Cos(ph); // 0=gather forward, 1=full rear kick
                    float heave = Smoothstep(pushBlend);
                    p.Pelvis = new Vec3(-0.36f + heave * 0.06f, 0.48f + heave * 0.05f, 0f);
                    p.MidSpine = new Vec3(0.00f + heave * 0.05f, 0.46f + heave * 0.03f, 0f);
                    p.Chest = new Vec3(0.34f + heave * 0.04f, 0.43f + heave * 0.02f, 0f);
                    p.Neck = new Vec3(0.45f + heave * 0.03f, 0.62f, 0f);
                    p.Head = new Vec3(0.51f + heave * 0.03f, 0.82f, 0f);
                    p.BrowMid = new Vec3(0.69f + heave * 0.03f, 1.01f, 0f);
                    p.EarLBase = new Vec3(0.45f + heave * 0.03f, 1.07f, -0.22f);
                    p.EarLTip = new Vec3(0.42f + heave * 0.03f, 1.51f, -0.28f);
                    p.EarRBase = new Vec3(0.45f + heave * 0.03f, 1.07f, 0.22f);
                    p.EarRTip = new Vec3(0.42f + heave * 0.03f, 1.51f, 0.28f);

                    // Outstretched front paws hold onto the dragged file/cursor
                    p.FlShoulder = new Vec3(0.34f + heave * 0.04f, 0.38f, -0.17f);
                    p.FlElbow = new Vec3(0.54f + heave * 0.03f, 0.24f, -0.17f);
                    p.FlPaw = new Vec3(0.84f + heave * 0.03f, 0.15f + heave * 0.02f, -0.14f);
                    p.FrShoulder = new Vec3(0.34f + heave * 0.04f, 0.38f, 0.17f);
                    p.FrElbow = new Vec3(0.54f + heave * 0.03f, 0.24f, 0.17f);
                    p.FrPaw = new Vec3(0.84f + heave * 0.03f, 0.15f + heave * 0.02f, 0.14f);

                    // Back legs coil forward under belly then push forcefully straight back behind
                    for (int side = 0; side < 2; side++)
                    {
                        float a = ph + (side == 0 ? 0f : 0.42f);
                        float sz = side == 0 ? -0.20f : 0.20f;
                        float kick = -(float)Math.Cos(a); // -1=gathered forward, +1=extended far back pushing
                        float gatherLift = Math.Max(0f, -(float)Math.Sin(a)) * 0.14f;
                        float pushFlick = Math.Max(0f, kick - 0.15f) * 0.24f;

                        Vec3 hip = new Vec3(-0.36f + heave * 0.06f, 0.46f + heave * 0.04f, sz);
                        Vec3 knee = new Vec3(-0.34f - kick * 0.24f, 0.39f + gatherLift * 0.4f - Math.Max(0f, kick) * 0.05f, sz * 1.04f);
                        Vec3 hock = new Vec3(-0.46f - kick * 0.38f, 0.28f + gatherLift * 0.7f + pushFlick * 0.55f, sz);
                        Vec3 paw = new Vec3(-0.48f - kick * 0.50f, 0.13f + gatherLift + pushFlick, sz * 0.95f);

                        if (side == 0)
                        {
                            p.BlHip = hip; p.BlKnee = knee; p.BlHock = hock; p.BlPaw = paw;
                        }
                        else
                        {
                            p.BrHip = hip; p.BrKnee = knee; p.BrHock = hock; p.BrPaw = paw;
                        }
                    }

                    float wag = (float)Math.Sin(ph) * 0.07f;
                    p.Tail[0] = new Vec3(-0.54f + heave * 0.04f, 0.58f + heave * 0.04f, 0f);
                    p.Tail[1] = new Vec3(-0.70f + heave * 0.03f, 0.70f + heave * 0.05f, wag * 0.3f);
                    p.Tail[2] = new Vec3(-0.82f + heave * 0.02f, 0.86f + heave * 0.05f, wag * 0.6f);
                    p.Tail[3] = new Vec3(-0.88f, 1.04f + heave * 0.04f, wag * 0.8f);
                    p.Tail[4] = new Vec3(-0.88f, 1.22f + heave * 0.03f, wag * 0.9f);
                    p.Tail[5] = new Vec3(-0.82f, 1.36f + heave * 0.02f, wag * 0.8f);
                    p.Tail[6] = new Vec3(-0.72f, 1.44f + heave * 0.02f, wag * 0.6f);

                    p.HeadPitch = -0.06f;
                    p.BodyPitch = heave * 0.08f;
                    p.Eyes = EyeMode.Open;
                    break;
                }
                case AnimationId.Meow:
                {
                    float ph = (float)Math.Sin(Clamp01(t / 0.85f) * Math.PI);
                    ShiftHead(p, 0f, ph * 0.05f, 0f);
                    p.HeadPitch = ph * 0.14f;
                    p.Eyes = ph > 0.28f ? EyeMode.Happy : EyeMode.Open;
                    p.MouthOpen = Clamp01((float)Math.Sin(Clamp01((t - 0.08f) / 0.65f) * Math.PI) * 1.15f);
                    p.MeowBubbleAlpha = Clamp01((float)Math.Sin(Clamp01((t - 0.04f) / 0.86f) * Math.PI) * 1.45f);
                    break;
                }
                case AnimationId.Roll:
                {
                    p.BallTuck = 1f;
                    p.BodyPitch = -t * (float)(Math.PI * 2.0);
                    p.Pelvis = new Vec3(-0.14f, 0.48f, 0f);
                    p.MidSpine = new Vec3(0f, 0.52f, 0f);
                    p.Chest = new Vec3(0.14f, 0.48f, 0f);
                    p.Neck = new Vec3(0.16f, 0.56f, 0f);
                    p.Head = new Vec3(0.06f, 0.56f, 0f);
                    p.BrowMid = new Vec3(0.18f, 0.68f, 0f);
                    p.EarLBase = new Vec3(0.02f, 0.80f, -0.20f);
                    p.EarLTip = new Vec3(-0.04f, 1.12f, -0.25f);
                    p.EarRBase = new Vec3(0.02f, 0.80f, 0.20f);
                    p.EarRTip = new Vec3(-0.04f, 1.12f, 0.25f);
                    p.FlShoulder = new Vec3(0.12f, 0.44f, -0.16f);
                    p.FlElbow = new Vec3(0.14f, 0.34f, -0.16f);
                    p.FlPaw = new Vec3(0.12f, 0.28f, -0.16f);
                    p.FrShoulder = new Vec3(0.12f, 0.44f, 0.16f);
                    p.FrElbow = new Vec3(0.14f, 0.34f, 0.16f);
                    p.FrPaw = new Vec3(0.12f, 0.28f, 0.16f);
                    p.BlHip = new Vec3(-0.14f, 0.44f, -0.16f);
                    p.BlKnee = new Vec3(-0.14f, 0.34f, -0.16f);
                    p.BlHock = new Vec3(-0.14f, 0.30f, -0.16f);
                    p.BlPaw = new Vec3(-0.12f, 0.28f, -0.16f);
                    p.BrHip = new Vec3(-0.14f, 0.44f, 0.16f);
                    p.BrKnee = new Vec3(-0.14f, 0.34f, 0.16f);
                    p.BrHock = new Vec3(-0.14f, 0.30f, 0.16f);
                    p.BrPaw = new Vec3(-0.12f, 0.28f, 0.16f);
                    p.Tail[0] = new Vec3(-0.24f, 0.48f, 0f);
                    p.Tail[1] = new Vec3(-0.34f, 0.56f, 0f);
                    p.Tail[2] = new Vec3(-0.30f, 0.72f, 0f);
                    p.Tail[3] = new Vec3(-0.16f, 0.82f, 0f);
                    p.Tail[4] = new Vec3(0.02f, 0.82f, 0f);
                    p.Tail[5] = new Vec3(0.16f, 0.74f, 0f);
                    p.Tail[6] = new Vec3(0.24f, 0.62f, 0f);
                    p.Eyes = EyeMode.Open;
                    break;
                }
                case AnimationId.YarnPounce:
                {
                    // Crouch & butt-wiggle -> leap/pounce onto yarn -> happy hop
                    if (t < 0.34f)
                    {
                        float k = Smoothstep(t / 0.20f);
                        float wig = (float)Math.Sin((t / 0.34f) * Math.PI * 5.0) * 0.09f;
                        p.Pelvis.Y -= 0.12f * k; p.Pelvis.Z += wig;
                        p.MidSpine.Y -= 0.16f * k; p.MidSpine.Z += wig * 0.5f;
                        p.Chest.Y -= 0.22f * k;
                        p.Neck.Y -= 0.22f * k;
                        ShiftHead(p, 0.08f * k, -0.22f * k, 0f);
                        p.Tail[1].Z += wig; p.Tail[3].Z -= wig; p.Tail[6].Z += wig * 1.4f;
                        p.Eyes = EyeMode.Open;
                    }
                    else if (t < 0.68f)
                    {
                        float ph = (t - 0.34f) / 0.34f;
                        float hop = (float)Math.Sin(ph * Math.PI);
                        p.Pelvis.Y += hop * 0.36f; p.MidSpine.Y += hop * 0.44f;
                        p.Chest.Y += hop * 0.52f; p.Neck.Y += hop * 0.54f;
                        ShiftHead(p, 0.18f * hop, hop * 0.54f, 0f);
                        p.FlPaw = new Vec3(0.68f + 0.16f * hop, 0.26f + 0.40f * hop, -0.26f);
                        p.FrPaw = new Vec3(0.68f + 0.16f * hop, 0.26f + 0.40f * hop, 0.26f);
                        p.FlElbow = new Vec3(0.50f, 0.42f + 0.30f * hop, -0.24f);
                        p.FrElbow = new Vec3(0.50f, 0.42f + 0.30f * hop, 0.24f);
                        p.StrikeSide = 3;
                        p.StrikePawScale = 1.35f;
                        p.SwipeHint = 3;
                        p.Eyes = EyeMode.Happy;
                    }
                    else
                    {
                        float k = Smoothstep((t - 0.68f) / 0.32f);
                        p = LerpPose(MakeStretchPose(0.5f), MakeBasePose(), k);
                        p.Eyes = EyeMode.Happy;
                    }
                    break;
                }
                case AnimationId.YarnBat:
                {
                    // Rapid alternating left-right playful paw bats at the yarn
                    float cyc = (t * 4f) % 2f;
                    bool hitLeft = cyc < 1f;
                    float localT = cyc % 1f;
                    float swat = (float)Math.Sin(localT * Math.PI);
                    p.Chest.Y += 0.10f;
                    p.Neck.Y += 0.10f;
                    ShiftHead(p, 0.04f, 0.10f, 0f);
                    p.HeadPitch = -0.10f;
                    p.HeadRoll = (hitLeft ? -1f : 1f) * 0.08f * swat;
                    p.Eyes = EyeMode.Happy;
                    if (hitLeft)
                    {
                        p.FlPaw = new Vec3(0.46f + 0.42f * swat, 0.16f + 0.38f * swat, -0.22f - 0.14f * swat);
                        p.FlElbow = new Vec3(0.38f + 0.18f * swat, 0.38f + 0.18f * swat, -0.22f);
                        p.StrikeSide = 1;
                        p.SwipeHint = swat > 0.3f ? 1 : 0;
                    }
                    else
                    {
                        p.FrPaw = new Vec3(0.46f + 0.42f * swat, 0.16f + 0.38f * swat, 0.22f + 0.14f * swat);
                        p.FrElbow = new Vec3(0.38f + 0.18f * swat, 0.38f + 0.18f * swat, 0.22f);
                        p.StrikeSide = 2;
                        p.SwipeHint = swat > 0.3f ? 2 : 0;
                    }
                    p.StrikePawScale = 1f + 0.36f * swat;
                    for (int i = 0; i < 7; i++) p.Tail[i].Z += (float)Math.Sin(t * Math.PI * 8.0 + i * 0.4f) * 0.10f * (i / 6f);
                    break;
                }
                case AnimationId.BunnyKick:
                {
                    var bellyUp = MakeBasePose();
                    bellyUp.Pelvis = new Vec3(-0.30f, 0.25f, 0f);
                    bellyUp.MidSpine = new Vec3(0f, 0.24f, 0f);
                    bellyUp.Chest = new Vec3(0.26f, 0.28f, 0f);
                    bellyUp.Neck = new Vec3(0.38f, 0.34f, 0f);
                    bellyUp.Head = new Vec3(0.48f, 0.44f, 0f);
                    bellyUp.BrowMid = new Vec3(0.64f, 0.34f, 0f);
                    bellyUp.EarLBase = new Vec3(0.54f, 0.36f, -0.20f);
                    bellyUp.EarLTip = new Vec3(0.76f, 0.22f, -0.26f);
                    bellyUp.EarRBase = new Vec3(0.54f, 0.36f, 0.20f);
                    bellyUp.EarRTip = new Vec3(0.76f, 0.22f, 0.26f);
                    bellyUp.FlShoulder = new Vec3(0.26f, 0.38f, -0.17f);
                    bellyUp.FlElbow = new Vec3(0.34f, 0.56f, -0.16f);
                    bellyUp.FlPaw = new Vec3(0.48f, 0.72f, -0.12f);
                    bellyUp.FrShoulder = new Vec3(0.26f, 0.38f, 0.17f);
                    bellyUp.FrElbow = new Vec3(0.34f, 0.56f, 0.16f);
                    bellyUp.FrPaw = new Vec3(0.48f, 0.72f, 0.12f);
                    bellyUp.BlHip = new Vec3(-0.30f, 0.36f, -0.18f);
                    bellyUp.BlKnee = new Vec3(-0.18f, 0.56f, -0.19f);
                    bellyUp.BlHock = new Vec3(-0.08f, 0.68f, -0.18f);
                    bellyUp.BlPaw = new Vec3(0.06f, 0.78f, -0.16f);
                    bellyUp.BrHip = new Vec3(-0.30f, 0.36f, 0.18f);
                    bellyUp.BrKnee = new Vec3(-0.18f, 0.56f, 0.19f);
                    bellyUp.BrHock = new Vec3(-0.08f, 0.68f, 0.18f);
                    bellyUp.BrPaw = new Vec3(0.06f, 0.78f, 0.16f);
                    bellyUp.Tail[0] = new Vec3(-0.52f, 0.22f, 0f);
                    bellyUp.Tail[1] = new Vec3(-0.72f, 0.20f, 0.08f);
                    bellyUp.Tail[2] = new Vec3(-0.90f, 0.22f, 0.14f);
                    bellyUp.Tail[3] = new Vec3(-1.06f, 0.26f, 0.10f);
                    bellyUp.Tail[4] = new Vec3(-1.20f, 0.30f, 0.02f);
                    bellyUp.Tail[5] = new Vec3(-1.30f, 0.34f, -0.06f);
                    bellyUp.Tail[6] = new Vec3(-1.38f, 0.36f, -0.12f);
                    bellyUp.Eyes = EyeMode.Happy;

                    float blend = t < 0.16f ? Smoothstep(t / 0.16f) : (t > 0.84f ? Smoothstep((1f - t) / 0.16f) : 1f);
                    p = LerpPose(MakeBasePose(), bellyUp, blend);
                    float kickCycle = (float)Math.Sin(t * Math.PI * 10.0);
                    float kickCycle2 = (float)Math.Cos(t * Math.PI * 10.0);
                    p.BlPaw.X += kickCycle * 0.20f * blend; p.BlPaw.Y += kickCycle2 * 0.12f * blend;
                    p.BrPaw.X -= kickCycle * 0.20f * blend; p.BrPaw.Y -= kickCycle2 * 0.12f * blend;
                    p.BlHock.X += kickCycle * 0.10f * blend; p.BrHock.X -= kickCycle * 0.10f * blend;
                    p.BodyRoll = (float)Math.Sin(t * Math.PI * 6.0) * 0.14f * blend;
                    p.PurrProgress = t;
                    p.Eyes = EyeMode.Happy;
                    break;
                }
                case AnimationId.Zoomies:
                {
                    float ph = t * (float)(Math.PI * 4.0);
                    p.YawOffset = t * (float)(Math.PI * 4.0);
                    float hop = Math.Abs((float)Math.Sin(ph)) * 0.26f;
                    p.Pelvis.Y += hop; p.MidSpine.Y += hop + 0.04f;
                    p.Chest.Y += hop; p.Neck.Y += hop;
                    ShiftHead(p, 0.10f, hop + 0.04f, 0f);
                    p.HeadRoll = (float)Math.Sin(ph) * 0.12f;
                    float str = (float)Math.Sin(ph * 1.5f) * 0.38f;
                    p.FlPaw = new Vec3(0.42f + str, 0.18f + hop * 1.2f, -0.22f);
                    p.FrPaw = new Vec3(0.42f - str, 0.18f + hop * 1.2f, 0.22f);
                    p.BlPaw = new Vec3(-0.34f - str, 0.16f + hop * 1.1f, -0.22f);
                    p.BrPaw = new Vec3(-0.34f + str, 0.16f + hop * 1.1f, 0.22f);
                    for (int i = 0; i < 7; i++)
                    {
                        p.Tail[i].Y += hop + 0.10f * (i / 6f);
                        p.Tail[i].Z += (float)Math.Cos(ph + i * 0.5f) * 0.18f * (i / 6f);
                    }
                    p.Eyes = EyeMode.Happy;
                    p.SwipeHint = (t % 0.25f) < 0.12f ? 3 : 0;
                    break;
                }
                case AnimationId.BiscuitKnead:
                {
                    p = MakeSitPose(t, EyeMode.Happy);
                    float cyc = (float)Math.Sin(t * Math.PI * 6.0);
                    float pushL = Math.Max(0f, cyc);
                    float pushR = Math.Max(0f, -cyc);
                    p.FlElbow = new Vec3(0.24f + pushL * 0.08f, 0.40f + pushL * 0.06f, -0.15f);
                    p.FlPaw = new Vec3(0.32f + pushL * 0.12f, 0.14f + (1f - pushL) * 0.14f, -0.14f);
                    p.FrElbow = new Vec3(0.24f + pushR * 0.08f, 0.40f + pushR * 0.06f, 0.15f);
                    p.FrPaw = new Vec3(0.32f + pushR * 0.12f, 0.14f + (1f - pushR) * 0.14f, 0.14f);
                    p.HeadRoll = cyc * 0.07f;
                    p.HeadPitch = -0.06f;
                    p.PurrProgress = t;
                    break;
                }
                case AnimationId.EarTwitch:
                {
                    float twitch = (float)Math.Sin(t * Math.PI * 5.0);
                    p.HeadRoll = (float)Math.Sin(t * Math.PI * 2.0) * 0.16f;
                    p.HeadPitch = (float)Math.Sin(t * Math.PI) * 0.08f;
                    p.HeadYaw = (float)Math.Sin(t * Math.PI * 2.0) * 0.12f;
                    p.EarLTip.Y -= Math.Max(0f, twitch) * 0.16f;
                    p.EarLTip.Z -= Math.Max(0f, twitch) * 0.08f;
                    p.EarRTip.Y -= Math.Max(0f, -twitch) * 0.16f;
                    p.EarRTip.Z += Math.Max(0f, -twitch) * 0.08f;
                    for (int i = 0; i < 7; i++) p.Tail[i].Z += (float)Math.Sin(t * Math.PI * 3.0 + i * 0.4f) * 0.09f * (i / 6f);
                    break;
                }
                case AnimationId.FeatherLeap:
                {
                    float arc = (float)Math.Sin(Clamp01(t) * Math.PI);
                    float lift = arc * 0.46f;
                    float bat = (float)Math.Sin(t * Math.PI * 6.0);
                    p.BodyPitch = 0.62f * arc;
                    p.Pelvis.Y += lift * 0.72f; p.MidSpine.Y += lift * 0.85f; p.Chest.Y += lift; p.Neck.Y += lift;
                    ShiftHead(p, 0f, lift, 0f);
                    p.FlShoulder.Y += lift;
                    p.FlElbow = new Vec3(0.46f, 0.86f + lift + bat * 0.14f, -0.22f);
                    p.FlPaw = new Vec3(0.58f, 1.18f + lift + bat * 0.20f, -0.18f);
                    p.FrShoulder.Y += lift;
                    p.FrElbow = new Vec3(0.46f, 0.86f + lift - bat * 0.14f, 0.22f);
                    p.FrPaw = new Vec3(0.58f, 1.18f + lift - bat * 0.20f, 0.18f);
                    p.BlHip.Y += lift * 0.72f; p.BlKnee.Y += lift * 0.52f; p.BlHock.Y += lift * 0.42f; p.BlPaw.Y += lift * 0.36f;
                    p.BrHip.Y += lift * 0.72f; p.BrKnee.Y += lift * 0.52f; p.BrHock.Y += lift * 0.42f; p.BrPaw.Y += lift * 0.36f;
                    for (int i = 0; i < 7; i++) p.Tail[i].Y += lift * 0.7f;
                    p.Eyes = EyeMode.Happy;
                    p.SwipeHint = 3;
                    p.StrikePawScale = 1.32f;
                    break;
                }
                case AnimationId.TreatNibble:
                {
                    float nom = Math.Abs((float)Math.Sin(t * Math.PI * 5.0));
                    p.Pelvis.Y -= 0.08f; p.MidSpine.Y -= 0.10f; p.Chest.Y -= 0.16f; p.Neck.Y -= 0.22f;
                    float zOff = (float)Math.Sin(t * Math.PI * 4.0) * 0.04f;
                    p.Head = new Vec3(0.52f, 0.68f - nom * 0.10f, zOff);
                    p.BrowMid = new Vec3(0.66f, 0.85f - nom * 0.10f, zOff);
                    p.EarLBase = new Vec3(0.45f, 0.90f - nom * 0.10f, -0.22f);
                    p.EarLTip = new Vec3(0.40f, 1.36f - nom * 0.10f, -0.28f);
                    p.EarRBase = new Vec3(0.45f, 0.90f - nom * 0.10f, 0.22f);
                    p.EarRTip = new Vec3(0.40f, 1.36f - nom * 0.10f, 0.28f);
                    p.HeadPitch = -0.34f - nom * 0.12f;
                    p.MouthOpen = nom * 0.75f;
                    p.Eyes = EyeMode.Happy;
                    p.PurrProgress = t;
                    for (int i = 0; i < 7; i++) p.Tail[i].Z += (float)Math.Sin(t * Math.PI * 4.0 + i * 0.5f) * 0.11f * (i / 6f);
                    break;
                }
                case AnimationId.BoxPeek:
                {
                    p = MakeSitPose(t, EyeMode.Open);
                    float pop = 0.5f + 0.5f * (float)Math.Sin(t * Math.PI * 2.0);
                    float liftY = (pop - 0.5f) * 0.18f;
                    p.Neck.Y += liftY * 0.5f;
                    ShiftHead(p, 0f, liftY, 0f);
                    p.HeadYaw = (float)Math.Sin(t * Math.PI * 2.0) * 0.24f;
                    p.FlElbow = new Vec3(0.32f, 0.54f + liftY * 0.4f, -0.17f);
                    p.FlPaw = new Vec3(0.48f, 0.56f + liftY * 0.5f, -0.16f);
                    p.FrElbow = new Vec3(0.32f, 0.54f + liftY * 0.4f, 0.17f);
                    p.FrPaw = new Vec3(0.48f, 0.56f + liftY * 0.5f, 0.16f);
                    break;
                }
                case AnimationId.ScratchPost:
                {
                    p = MakeSitPose(t, EyeMode.Happy);
                    float rake = (float)Math.Sin(t * Math.PI * 4.0);
                    float liftL = 0.5f + 0.5f * rake;
                    float liftR = 0.5f - 0.5f * rake;
                    p.Pelvis = new Vec3(-0.22f, 0.36f, 0f);
                    p.MidSpine = new Vec3(-0.02f, 0.64f, 0f);
                    p.Chest = new Vec3(0.18f, 0.90f, 0f);
                    p.Neck = new Vec3(0.24f, 1.12f, 0f);
                    p.Head = new Vec3(0.28f, 1.36f, 0f);
                    p.BrowMid = new Vec3(0.44f, 1.54f, 0f);
                    p.EarLBase = new Vec3(0.22f, 1.62f, -0.22f); p.EarLTip = new Vec3(0.18f, 2.10f, -0.28f);
                    p.EarRBase = new Vec3(0.22f, 1.62f, 0.22f); p.EarRTip = new Vec3(0.18f, 2.10f, 0.28f);
                    p.FlShoulder = new Vec3(0.20f, 0.86f, -0.17f);
                    p.FlElbow = new Vec3(0.42f, 0.98f + liftL * 0.16f, -0.17f);
                    p.FlPaw = new Vec3(0.62f, 1.02f + liftL * 0.26f, -0.14f);
                    p.FrShoulder = new Vec3(0.20f, 0.86f, 0.17f);
                    p.FrElbow = new Vec3(0.42f, 0.98f + liftR * 0.16f, 0.17f);
                    p.FrPaw = new Vec3(0.62f, 1.02f + liftR * 0.26f, 0.14f);
                    p.HeadPitch = 0.16f;
                    p.PurrProgress = t;
                    break;
                }
                case AnimationId.BreakWave:
                {
                    p = MakeSitPose(t, EyeMode.Happy);
                    float wave = (float)Math.Sin(t * Math.PI * 6.0);
                    float raise = (float)Math.Sin(Clamp01(t / 0.92f) * Math.PI);
                    p.FlElbow = new Vec3(0.30f, 0.88f + raise * 0.24f, -0.24f);
                    p.FlPaw = new Vec3(0.36f, 1.24f + raise * 0.36f, -0.26f + wave * 0.16f);
                    p.HeadRoll = wave * 0.09f;
                    p.MeowBubbleAlpha = Clamp01((float)Math.Sin(Clamp01(t / 0.92f) * Math.PI) * 1.45f);
                    p.PurrProgress = t;
                    break;
                }
            }

            Vec3 pivot = new Vec3(0f, 0.52f, 0f);
            p.Pelvis = Xform(p.Pelvis, pivot, p.BodyPitch, p.BodyRoll);
            p.MidSpine = Xform(p.MidSpine, pivot, p.BodyPitch, p.BodyRoll);
            p.Chest = Xform(p.Chest, pivot, p.BodyPitch, p.BodyRoll);
            p.Neck = Xform(p.Neck, pivot, p.BodyPitch, p.BodyRoll);
            p.Head = Xform(p.Head, pivot, p.BodyPitch, p.BodyRoll);
            p.BrowMid = Xform(p.BrowMid, pivot, p.BodyPitch, p.BodyRoll);
            p.EarLBase = Xform(p.EarLBase, pivot, p.BodyPitch, p.BodyRoll);
            p.EarLTip = Xform(p.EarLTip, pivot, p.BodyPitch, p.BodyRoll);
            p.EarRBase = Xform(p.EarRBase, pivot, p.BodyPitch, p.BodyRoll);
            p.EarRTip = Xform(p.EarRTip, pivot, p.BodyPitch, p.BodyRoll);
            p.FlShoulder = Xform(p.FlShoulder, pivot, p.BodyPitch, p.BodyRoll);
            p.FlElbow = Xform(p.FlElbow, pivot, p.BodyPitch, p.BodyRoll);
            p.FlPaw = Xform(p.FlPaw, pivot, p.BodyPitch, p.BodyRoll);
            p.FrShoulder = Xform(p.FrShoulder, pivot, p.BodyPitch, p.BodyRoll);
            p.FrElbow = Xform(p.FrElbow, pivot, p.BodyPitch, p.BodyRoll);
            p.FrPaw = Xform(p.FrPaw, pivot, p.BodyPitch, p.BodyRoll);
            p.BlHip = Xform(p.BlHip, pivot, p.BodyPitch, p.BodyRoll);
            p.BlKnee = Xform(p.BlKnee, pivot, p.BodyPitch, p.BodyRoll);
            p.BlHock = Xform(p.BlHock, pivot, p.BodyPitch, p.BodyRoll);
            p.BlPaw = Xform(p.BlPaw, pivot, p.BodyPitch, p.BodyRoll);
            p.BrHip = Xform(p.BrHip, pivot, p.BodyPitch, p.BodyRoll);
            p.BrKnee = Xform(p.BrKnee, pivot, p.BodyPitch, p.BodyRoll);
            p.BrHock = Xform(p.BrHock, pivot, p.BodyPitch, p.BodyRoll);
            p.BrPaw = Xform(p.BrPaw, pivot, p.BodyPitch, p.BodyRoll);
            for (int i = 0; i < 7; i++) p.Tail[i] = Xform(p.Tail[i], pivot, p.BodyPitch, p.BodyRoll);

            if (Math.Abs(p.HeadPitch) > 1e-4f || Math.Abs(p.HeadYaw) > 1e-4f || Math.Abs(p.HeadRoll) > 1e-4f)
            {
                Vec3 hc = p.Head;
                p.BrowMid = XformHead(p.BrowMid, hc, p.HeadPitch, p.HeadYaw, p.HeadRoll);
                p.EarLBase = XformHead(p.EarLBase, hc, p.HeadPitch, p.HeadYaw, p.HeadRoll);
                p.EarLTip = XformHead(p.EarLTip, hc, p.HeadPitch, p.HeadYaw, p.HeadRoll);
                p.EarRBase = XformHead(p.EarRBase, hc, p.HeadPitch, p.HeadYaw, p.HeadRoll);
                p.EarRTip = XformHead(p.EarRTip, hc, p.HeadPitch, p.HeadYaw, p.HeadRoll);
            }
            return p;
        }
    }

    public static class CatRenderer
    {
        private const float CamPitch = 0.44f;
        private static readonly float CosP = (float)Math.Cos(CamPitch);
        private static readonly float SinP = (float)Math.Sin(CamPitch);

        private struct Projected
        {
            public float Sx, Sy, Depth;
        }

        private class Primitive
        {
            public float Depth;
            public Action<Graphics, float> DrawBorder;
            public Action<Graphics> DrawFill;
        }

        private static Projected Project(Vec3 pt, float yaw, float cx, float cy, float scale)
        {
            Vec3 r = CatRig.RotateY(pt, yaw);
            return new Projected
            {
                Sx = cx + r.X * scale,
                Sy = cy - r.Y * CosP * scale + r.Z * SinP * scale,
                Depth = r.Z * CosP + r.Y * SinP
            };
        }

        private static void DrawCapsule(Graphics g, Projected a, Projected b, float rA, float rB, Color color)
        {
            float dx = b.Sx - a.Sx;
            float dy = b.Sy - a.Sy;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            using (var brush = new SolidBrush(color))
            {
                if (len < 0.2f)
                {
                    float r = Math.Max(rA, rB);
                    g.FillEllipse(brush, a.Sx - r, a.Sy - r, r * 2f, r * 2f);
                    return;
                }
                float nx = -dy / len;
                float ny = dx / len;
                using (var path = new GraphicsPath())
                {
                    float angDeg = (float)(Math.Atan2(ny, nx) * 180.0 / Math.PI);
                    path.AddLine(a.Sx + nx * rA, a.Sy + ny * rA, b.Sx + nx * rB, b.Sy + ny * rB);
                    path.AddArc(b.Sx - rB, b.Sy - rB, rB * 2f, rB * 2f, angDeg, -180f);
                    path.AddLine(b.Sx - nx * rB, b.Sy - ny * rB, a.Sx - nx * rA, a.Sy - ny * rA);
                    path.AddArc(a.Sx - rA, a.Sy - rA, rA * 2f, rA * 2f, angDeg + 180f, -180f);
                    path.CloseFigure();
                    g.FillPath(brush, path);
                }
            }
        }

        private static void DrawWing(Graphics g, Projected wBase, Projected wTip, Color fillCol, Color trimCol, float scale, float pad, bool drawTrim)
        {
            float dx = wTip.Sx - wBase.Sx, dy = wTip.Sy - wBase.Sy;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            float rMin = scale * 0.14f + pad;
            if (len < 3f)
            {
                using (var br = new SolidBrush(fillCol))
                    g.FillEllipse(br, wBase.Sx - rMin, wBase.Sy - rMin, rMin * 2f, rMin * 2f);
                return;
            }
            float ux = dx / len, uy = dy / len;
            float nx = -uy, ny = ux;
            float w = scale * 0.24f + pad;
            PointF midOut = new PointF(Lerp(wBase.Sx, wTip.Sx, 0.45f) + nx * w, Lerp(wBase.Sy, wTip.Sy, 0.45f) + ny * w);
            PointF tipPt = new PointF(wTip.Sx + ux * pad * 0.7f, wTip.Sy + uy * pad * 0.7f);
            PointF midIn = new PointF(Lerp(wBase.Sx, wTip.Sx, 0.58f) - nx * (w * 0.55f), Lerp(wBase.Sy, wTip.Sy, 0.58f) - ny * (w * 0.55f));
            PointF basePt = new PointF(wBase.Sx - ux * pad * 0.4f, wBase.Sy - uy * pad * 0.4f);

            using (var br = new SolidBrush(fillCol))
            using (var path = new GraphicsPath())
            {
                path.AddCurve(new[] { basePt, midOut, tipPt, midIn }, 0.55f);
                path.CloseFigure();
                g.FillPath(br, path);
            }
            if (drawTrim)
            {
                using (var pen = new Pen(trimCol, Math.Max(1.2f, scale * 0.032f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    for (int k = 1; k <= 3; k++)
                    {
                        float f = k * 0.24f;
                        float fx = Lerp(wBase.Sx, wTip.Sx, f);
                        float fy = Lerp(wBase.Sy, wTip.Sy, f);
                        g.DrawLine(pen, fx, fy, fx + (ux * 0.4f - nx * 0.6f) * scale * 0.14f, fy + (uy * 0.4f - ny * 0.6f) * scale * 0.14f);
                    }
                }
            }
        }

        public struct TrailParticle
        {
            public float X, Y, Age, Life, Scale, Angle;
            public int Seed;
        }

        public static void DrawTrailParticles(Graphics g, TrailStyle style, IList<TrailParticle> particles, Color accentColor)
        {
            if (style == TrailStyle.None || particles == null) return;
            for (int i = 0; i < particles.Count; i++)
            {
                TrailParticle pt = particles[i];
                float t = Clamp01(pt.Age / Math.Max(0.05f, pt.Life));
                int alpha = (int)(Math.Sin((1f - t) * Math.PI * 0.5f) * 210);
                if (alpha <= 4) continue;
                float r = pt.Scale * (1f - t * 0.3f);

                if (style == TrailStyle.PawPrints)
                {
                    var st = g.Save();
                    g.TranslateTransform(pt.X, pt.Y);
                    g.RotateTransform(pt.Angle);
                    using (var br = new SolidBrush(Color.FromArgb(alpha, 56, 56, 62)))
                    {
                        g.FillEllipse(br, -r * 0.55f, -r * 0.25f, r * 1.1f, r * 0.85f);
                        for (int d = -1; d <= 1; d++)
                            g.FillEllipse(br, d * r * 0.45f - r * 0.18f, -r * 0.72f + Math.Abs(d) * r * 0.14f, r * 0.36f, r * 0.40f);
                    }
                    g.Restore(st);
                }
                else if (style == TrailStyle.Sparkles)
                {
                    Color sc = (pt.Seed % 2 == 0) ? Color.FromArgb(alpha, 246, 200, 62) : Color.FromArgb(alpha, accentColor);
                    var pts = new PointF[8];
                    for (int k = 0; k < 8; k++)
                    {
                        float rr = (k % 2 == 0) ? r * 1.1f : r * 0.32f;
                        float a = k * (float)(Math.PI / 4.0) + pt.Angle * 0.02f;
                        pts[k] = new PointF(pt.X + (float)Math.Cos(a) * rr, pt.Y + (float)Math.Sin(a) * rr);
                    }
                    using (var br = new SolidBrush(sc)) g.FillPolygon(br, pts);
                }
                else if (style == TrailStyle.Hearts)
                {
                    Color hc = (pt.Seed % 2 == 0) ? Color.FromArgb(alpha, 242, 112, 152) : Color.FromArgb(alpha, 246, 184, 72);
                    using (var br = new SolidBrush(hc))
                    using (var path = new GraphicsPath())
                    {
                        path.AddBezier(pt.X, pt.Y + r * 0.8f, pt.X - r * 1.15f, pt.Y - r * 0.05f, pt.X - r * 0.55f, pt.Y - r * 0.9f, pt.X, pt.Y - r * 0.22f);
                        path.AddBezier(pt.X, pt.Y - r * 0.22f, pt.X + r * 0.55f, pt.Y - r * 0.9f, pt.X + r * 1.15f, pt.Y - r * 0.05f, pt.X, pt.Y + r * 0.8f);
                        g.FillPath(br, path);
                    }
                }
                else if (style == TrailStyle.Blossoms)
                {
                    using (var pBr = new SolidBrush(Color.FromArgb(alpha, 250, 182, 206)))
                    using (var cBr = new SolidBrush(Color.FromArgb(alpha, 252, 224, 108)))
                    {
                        for (int k = 0; k < 5; k++)
                        {
                            float a = k * (float)(Math.PI * 2.0 / 5.0) + pt.Seed * 0.4f;
                            float px = pt.X + (float)Math.Cos(a) * r * 0.65f;
                            float py = pt.Y + (float)Math.Sin(a) * r * 0.65f;
                            g.FillEllipse(pBr, px - r * 0.42f, py - r * 0.42f, r * 0.84f, r * 0.84f);
                        }
                        g.FillEllipse(cBr, pt.X - r * 0.28f, pt.Y - r * 0.28f, r * 0.56f, r * 0.56f);
                    }
                }
            }
        }

        public static void DrawToyProp(Graphics g, ToyMode toy, float x, float y, float scale, float animAngle, bool isTreat)
        {
            if (isTreat)
            {
                // Cute golden fish treat snack
                using (var sh = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
                    g.FillEllipse(sh, x - 14f * scale, y + 6f * scale, 28f * scale, 9f * scale);
                var st = g.Save();
                g.TranslateTransform(x, y);
                using (var fill = new SolidBrush(Color.FromArgb(246, 152, 82)))
                using (var rim = new Pen(Color.White, 2f * scale))
                using (var tail = new SolidBrush(Color.FromArgb(236, 122, 62)))
                using (var eye = new SolidBrush(Color.FromArgb(34, 24, 18)))
                {
                    PointF[] fin = { new PointF(-9f * scale, 0f), new PointF(-18f * scale, -7f * scale), new PointF(-18f * scale, 7f * scale) };
                    g.FillPolygon(tail, fin);
                    g.DrawPolygon(rim, fin);
                    g.FillEllipse(fill, -11f * scale, -8f * scale, 24f * scale, 16f * scale);
                    g.DrawEllipse(rim, -11f * scale, -8f * scale, 24f * scale, 16f * scale);
                    g.FillEllipse(eye, 5f * scale, -3f * scale, 3.2f * scale, 3.2f * scale);
                }
                g.Restore(st);
                return;
            }

            if (toy == ToyMode.Laser)
            {
                using (var aura = new SolidBrush(Color.FromArgb(90, 255, 48, 56)))
                using (var core = new SolidBrush(Color.FromArgb(255, 255, 62, 68)))
                using (var glint = new SolidBrush(Color.FromArgb(230, 255, 232, 232)))
                {
                    g.FillEllipse(aura, x - 12f * scale, y - 12f * scale, 24f * scale, 24f * scale);
                    g.FillEllipse(core, x - 6f * scale, y - 6f * scale, 12f * scale, 12f * scale);
                    g.FillEllipse(glint, x - 2.5f * scale, y - 2.5f * scale, 5f * scale, 5f * scale);
                }
            }
            else if (toy == ToyMode.Feather)
            {
                var st = g.Save();
                g.TranslateTransform(x, y);
                float sway = (float)Math.Sin(animAngle) * 18f;
                g.RotateTransform(sway);
                using (var stickPen = new Pen(Color.FromArgb(148, 112, 74), 2.5f * scale) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                using (var stringPen = new Pen(Color.FromArgb(180, 90, 90, 96), 1.4f * scale))
                using (var f1 = new SolidBrush(Color.FromArgb(242, 108, 152)))
                using (var f2 = new SolidBrush(Color.FromArgb(88, 198, 224)))
                using (var f3 = new SolidBrush(Color.FromArgb(250, 206, 72)))
                {
                    g.DrawLine(stickPen, 16f * scale, -44f * scale, 4f * scale, -18f * scale);
                    g.DrawBezier(stringPen, 4f * scale, -18f * scale, 0f, -10f * scale, 2f * scale, -4f * scale, 0f, 0f);
                    g.FillEllipse(f2, -13f * scale, -3f * scale, 16f * scale, 8f * scale);
                    g.FillEllipse(f1, -9f * scale, -7f * scale, 18f * scale, 9f * scale);
                    g.FillEllipse(f3, -3f * scale, -2f * scale, 15f * scale, 7f * scale);
                }
                g.Restore(st);
            }
            else if (toy == ToyMode.CardboardBox)
            {
                DrawCardboardBox(g, x, y, scale, true);
            }
            else if (toy == ToyMode.Butterfly)
            {
                var st = g.Save();
                g.TranslateTransform(x, y);
                float flap = 0.35f + 0.65f * Math.Abs((float)Math.Cos(animAngle));
                using (var sh = new SolidBrush(Color.FromArgb(24, 0, 0, 0)))
                    g.FillEllipse(sh, -12f * scale, 16f * scale, 24f * scale, 7f * scale);
                using (var rim = new Pen(Color.White, 2f * scale))
                using (var wingA = new SolidBrush(Color.FromArgb(116, 178, 250)))
                using (var wingB = new SolidBrush(Color.FromArgb(246, 198, 72)))
                using (var bodyBr = new SolidBrush(Color.FromArgb(40, 38, 46)))
                {
                    float wW = 14f * scale * flap;
                    g.FillEllipse(wingA, -wW - 2f * scale, -11f * scale, wW + 2f * scale, 12f * scale);
                    g.DrawEllipse(rim, -wW - 2f * scale, -11f * scale, wW + 2f * scale, 12f * scale);
                    g.FillEllipse(wingA, 2f * scale, -11f * scale, wW + 2f * scale, 12f * scale);
                    g.DrawEllipse(rim, 2f * scale, -11f * scale, wW + 2f * scale, 12f * scale);
                    g.FillEllipse(wingB, -wW * 0.78f - 1f * scale, 0f, wW * 0.8f + 1f * scale, 9f * scale);
                    g.FillEllipse(wingB, 1f * scale, 0f, wW * 0.8f + 1f * scale, 9f * scale);
                    g.FillEllipse(bodyBr, -2.5f * scale, -8f * scale, 5f * scale, 16f * scale);
                }
                g.Restore(st);
            }
            else if (toy == ToyMode.PaperPlane)
            {
                var st = g.Save();
                g.TranslateTransform(x, y);
                g.RotateTransform(animAngle * (float)(180.0 / Math.PI));
                using (var topBr = new SolidBrush(Color.FromArgb(250, 250, 252)))
                using (var shadeBr = new SolidBrush(Color.FromArgb(212, 224, 240)))
                using (var pen = new Pen(Color.FromArgb(72, 132, 214), 1.8f * scale) { LineJoin = LineJoin.Round })
                {
                    PointF[] upper = { new PointF(18f * scale, 0f), new PointF(-14f * scale, -11f * scale), new PointF(-7f * scale, -2f * scale) };
                    PointF[] lower = { new PointF(18f * scale, 0f), new PointF(-7f * scale, 2f * scale), new PointF(-14f * scale, 11f * scale) };
                    PointF[] fold = { new PointF(18f * scale, 0f), new PointF(-7f * scale, -2f * scale), new PointF(-9f * scale, 4f * scale), new PointF(-7f * scale, 2f * scale) };
                    g.FillPolygon(topBr, upper); g.DrawPolygon(pen, upper);
                    g.FillPolygon(shadeBr, fold);
                    g.FillPolygon(topBr, lower); g.DrawPolygon(pen, lower);
                }
                g.Restore(st);
            }
            else if (toy == ToyMode.ScratchPost)
            {
                using (var sh = new SolidBrush(Color.FromArgb(28, 0, 0, 0)))
                    g.FillEllipse(sh, x - 26f * scale, y + 12f * scale, 52f * scale, 16f * scale);
                using (var baseBr = new SolidBrush(Color.FromArgb(228, 186, 132)))
                using (var sisalBr = new SolidBrush(Color.FromArgb(212, 166, 98)))
                using (var topBr = new SolidBrush(Color.FromArgb(242, 206, 152)))
                using (var pen = new Pen(Color.White, 2f * scale))
                using (var rope = new Pen(Color.FromArgb(164, 120, 62), 1.4f * scale))
                using (var ball = new SolidBrush(Color.FromArgb(240, 112, 146)))
                {
                    g.FillEllipse(baseBr, x - 22f * scale, y + 6f * scale, 44f * scale, 18f * scale);
                    g.DrawEllipse(pen, x - 22f * scale, y + 6f * scale, 44f * scale, 18f * scale);
                    g.FillRectangle(sisalBr, x - 7f * scale, y - 42f * scale, 14f * scale, 52f * scale);
                    g.DrawRectangle(pen, x - 7f * scale, y - 42f * scale, 14f * scale, 52f * scale);
                    for (int ry = -34; ry <= 4; ry += 7) g.DrawLine(rope, x - 6f * scale, y + ry * scale, x + 6f * scale, y + (ry + 3) * scale);
                    g.FillEllipse(topBr, x - 16f * scale, y - 48f * scale, 32f * scale, 12f * scale);
                    g.DrawEllipse(pen, x - 16f * scale, y - 48f * scale, 32f * scale, 12f * scale);
                    g.DrawLine(rope, x + 12f * scale, y - 40f * scale, x + 16f * scale, y - 24f * scale);
                    g.FillEllipse(ball, x + 12f * scale, y - 24f * scale, 9f * scale, 9f * scale);
                }
            }
            else if (toy == ToyMode.FoodBowl)
            {
                using (var sh = new SolidBrush(Color.FromArgb(28, 0, 0, 0)))
                    g.FillEllipse(sh, x - 26f * scale, y + 6f * scale, 52f * scale, 16f * scale);
                using (var bowlBr = new SolidBrush(Color.FromArgb(240, 134, 162)))
                using (var rim = new Pen(Color.White, 2f * scale))
                using (var kib = new SolidBrush(Color.FromArgb(148, 86, 44)))
                using (var water = new SolidBrush(Color.FromArgb(118, 212, 246)))
                {
                    g.FillEllipse(bowlBr, x - 24f * scale, y - 4f * scale, 24f * scale, 18f * scale);
                    g.DrawEllipse(rim, x - 24f * scale, y - 4f * scale, 24f * scale, 18f * scale);
                    g.FillEllipse(bowlBr, x, y - 4f * scale, 24f * scale, 18f * scale);
                    g.DrawEllipse(rim, x, y - 4f * scale, 24f * scale, 18f * scale);
                    g.FillEllipse(water, x + 4f * scale, y - 1f * scale, 16f * scale, 10f * scale);
                    g.FillEllipse(kib, x - 20f * scale, y - 1f * scale, 16f * scale, 10f * scale);
                    g.FillEllipse(new SolidBrush(Color.FromArgb(196, 126, 68)), x - 16f * scale, y - 2f * scale, 6f * scale, 4f * scale);
                }
            }
            else
            {
                using (var shadow = new SolidBrush(Color.FromArgb(26, 0, 0, 0)))
                    g.FillEllipse(shadow, x - 16f * scale, y + 10f * scale, 34f * scale, 12f * scale);
                using (var tailPen = new Pen(Color.FromArgb(228, 174, 42), 2.2f * scale) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawBezier(tailPen, x + 4f * scale, y + 14f * scale, x + 12f * scale, y + 22f * scale, x + 18f * scale, y + 16f * scale, x + 24f * scale, y + 23f * scale);
                var yState = g.Save();
                g.TranslateTransform(x, y);
                g.RotateTransform(animAngle * (float)(180.0 / Math.PI));
                using (var yarnBr = new SolidBrush(Color.FromArgb(234, 180, 44)))
                using (var yarnBorder = new Pen(Color.White, 3f * scale))
                {
                    g.DrawEllipse(yarnBorder, -17f * scale, -17f * scale, 34f * scale, 34f * scale);
                    g.FillEllipse(yarnBr, -17f * scale, -17f * scale, 34f * scale, 34f * scale);
                }
                using (var strandPen = new Pen(Color.FromArgb(190, 134, 18), 1.4f * scale))
                {
                    g.DrawArc(strandPen, -14f * scale, -10f * scale, 28f * scale, 20f * scale, 20, 140);
                    g.DrawArc(strandPen, -12f * scale, -14f * scale, 24f * scale, 26f * scale, 120, 140);
                    g.DrawArc(strandPen, -14f * scale, -6f * scale, 26f * scale, 18f * scale, 210, 130);
                }
                g.Restore(yState);
            }
        }

        public static void DrawCardboardBox(Graphics g, float x, float y, float scale, bool backWall)
        {
            float w = 58f * scale, h = 34f * scale;
            Color carton = backWall ? Color.FromArgb(198, 150, 98) : Color.FromArgb(218, 170, 114);
            Color dark = Color.FromArgb(164, 118, 70);
            Color flap = Color.FromArgb(232, 188, 134);
            if (backWall)
            {
                using (var sh = new SolidBrush(Color.FromArgb(28, 0, 0, 0)))
                    g.FillEllipse(sh, x - w * 0.56f, y + h * 0.30f, w * 1.12f, h * 0.45f);
                using (var br = new SolidBrush(dark))
                using (var pen = new Pen(Color.White, 2.2f * scale))
                {
                    g.FillRectangle(br, x - w * 0.5f, y - h * 0.5f, w, h * 0.85f);
                    g.DrawRectangle(pen, x - w * 0.5f, y - h * 0.5f, w, h * 0.85f);
                }
            }
            else
            {
                using (var br = new SolidBrush(carton))
                using (var fbr = new SolidBrush(flap))
                using (var pen = new Pen(dark, 1.5f * scale))
                {
                    g.FillRectangle(br, x - w * 0.5f, y - h * 0.12f, w, h * 0.68f);
                    g.DrawRectangle(pen, x - w * 0.5f, y - h * 0.12f, w, h * 0.68f);
                    PointF[] leftFlap = { new PointF(x - w * 0.5f, y - h * 0.12f), new PointF(x - w * 0.62f, y + h * 0.08f), new PointF(x - w * 0.12f, y + h * 0.08f), new PointF(x, y - h * 0.12f) };
                    PointF[] rightFlap = { new PointF(x, y - h * 0.12f), new PointF(x + w * 0.12f, y + h * 0.08f), new PointF(x + w * 0.62f, y + h * 0.08f), new PointF(x + w * 0.5f, y - h * 0.12f) };
                    g.FillPolygon(fbr, leftFlap); g.DrawPolygon(pen, leftFlap);
                    g.FillPolygon(fbr, rightFlap); g.DrawPolygon(pen, rightFlap);
                }
            }
        }

        private static void DrawRoundedEar(Graphics g, Projected headCenter, Projected earBase, Projected earTip, float baseWidth, float pad, Color color)
        {
            // Anchor base from inside the head toward earBase so ears never detach in any rotation
            float bx = Lerp(headCenter.Sx, earBase.Sx, 0.72f);
            float by = Lerp(headCenter.Sy, earBase.Sy, 0.72f);
            float dx = earTip.Sx - bx;
            float dy = earTip.Sy - by;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len < 1f)
            {
                using (var br = new SolidBrush(color))
                    g.FillEllipse(br, bx - baseWidth - pad, by - baseWidth - pad, (baseWidth + pad) * 2f, (baseWidth + pad) * 2f);
                return;
            }
            float ux = dx / len, uy = dy / len;
            float nx = -uy, ny = ux;
            float w = baseWidth + pad;
            float tipX = earTip.Sx + ux * pad * 0.9f;
            float tipY = earTip.Sy + uy * pad * 0.9f;

            PointF pL = new PointF(bx + nx * w - ux * pad * 0.35f, by + ny * w - uy * pad * 0.35f);
            PointF pR = new PointF(bx - nx * w - ux * pad * 0.35f, by - ny * w - uy * pad * 0.35f);
            PointF cL1 = new PointF(bx + nx * w * 0.85f + ux * len * 0.35f, by + ny * w * 0.85f + uy * len * 0.35f);
            PointF cL2 = new PointF(tipX + nx * (w * 0.24f + pad * 0.3f) - ux * len * 0.14f, tipY + ny * (w * 0.24f + pad * 0.3f) - uy * len * 0.14f);
            PointF cR1 = new PointF(tipX - nx * (w * 0.24f + pad * 0.3f) - ux * len * 0.14f, tipY - ny * (w * 0.24f + pad * 0.3f) - uy * len * 0.14f);
            PointF cR2 = new PointF(bx - nx * w * 0.85f + ux * len * 0.35f, by - ny * w * 0.85f + uy * len * 0.35f);

            using (var brush = new SolidBrush(color))
            using (var path = new GraphicsPath())
            {
                path.AddBezier(pL, cL1, cL2, new PointF(tipX, tipY));
                path.AddBezier(new PointF(tipX, tipY), cR1, cR2, pR);
                path.CloseFigure();
                g.FillPath(brush, path);
            }
        }

        private static Vec3 Cross3(Vec3 a, Vec3 b)
        {
            return new Vec3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
        }

        private static Vec3 Norm3(Vec3 v, Vec3 fallback)
        {
            float len = (float)Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
            if (len < 1e-4f) return fallback;
            return new Vec3(v.X / len, v.Y / len, v.Z / len);
        }

        private static void DrawSkirt(Graphics g, Projected top, Projected hem, float topR, float hemR, Color fillCol, Color trimCol, float scale, float pad, bool drawTrim)
        {
            float dx = hem.Sx - top.Sx;
            float dy = hem.Sy - top.Sy;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            float tR = topR + pad;
            float hR = hemR + pad;

            if (len < 2.5f)
            {
                using (var smallBr = new SolidBrush(fillCol))
                    g.FillEllipse(smallBr, hem.Sx - hR, hem.Sy - hR * 0.90f, hR * 2f, hR * 1.80f);
                if (drawTrim)
                {
                    using (var pen = new Pen(trimCol, Math.Max(1.4f, scale * 0.042f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        g.DrawArc(pen, hem.Sx - hR * 0.90f, hem.Sy - hR * 0.80f, hR * 1.80f, hR * 1.60f, 15f, 150f);
                }
                return;
            }

            float ux = dx / len, uy = dy / len;
            float nx = -uy, ny = ux;
            PointF tl = new PointF(top.Sx + nx * tR, top.Sy + ny * tR);
            PointF tr = new PointF(top.Sx - nx * tR, top.Sy - ny * tR);
            PointF bl = new PointF(hem.Sx + nx * hR, hem.Sy + ny * hR);
            PointF br = new PointF(hem.Sx - nx * hR, hem.Sy - ny * hR);

            using (var fillBr = new SolidBrush(fillCol))
            using (var path = new GraphicsPath())
            {
                path.AddBezier(tl, new PointF(Lerp(tl.X, bl.X, 0.35f), Lerp(tl.Y, bl.Y, 0.35f)),
                    new PointF(Lerp(tl.X, bl.X, 0.72f) + nx * scale * 0.04f, Lerp(tl.Y, bl.Y, 0.72f) + ny * scale * 0.04f), bl);
                // Ruffled scalloped lower hem from bl -> br
                int scallops = 4;
                for (int i = 0; i < scallops; i++)
                {
                    float u0 = i / (float)scallops;
                    float u1 = (i + 1) / (float)scallops;
                    float uc = (u0 + u1) * 0.5f;
                    PointF p0 = new PointF(Lerp(bl.X, br.X, u0) + ux * (float)Math.Sin(u0 * Math.PI) * hR * 0.24f,
                                           Lerp(bl.Y, br.Y, u0) + uy * (float)Math.Sin(u0 * Math.PI) * hR * 0.24f);
                    PointF p1 = new PointF(Lerp(bl.X, br.X, u1) + ux * (float)Math.Sin(u1 * Math.PI) * hR * 0.24f,
                                           Lerp(bl.Y, br.Y, u1) + uy * (float)Math.Sin(u1 * Math.PI) * hR * 0.24f);
                    PointF ctrl = new PointF(Lerp(bl.X, br.X, uc) + ux * (hR * 0.36f + (float)Math.Sin(uc * Math.PI) * hR * 0.26f),
                                             Lerp(bl.Y, br.Y, uc) + uy * (hR * 0.36f + (float)Math.Sin(uc * Math.PI) * hR * 0.26f));
                    path.AddBezier(p0, ctrl, ctrl, p1);
                }
                path.AddBezier(br, new PointF(Lerp(tr.X, br.X, 0.72f) - nx * scale * 0.04f, Lerp(tr.Y, br.Y, 0.72f) - ny * scale * 0.04f),
                    new PointF(Lerp(tr.X, br.X, 0.35f), Lerp(tr.Y, br.Y, 0.35f)), tr);
                path.CloseFigure();
                g.FillPath(fillBr, path);

                if (drawTrim)
                {
                    if (len >= scale * 0.16f)
                    {
                        using (var foldPen = new Pen(BlendColor(fillCol, ContrastStroke(fillCol), 0.36f), Math.Max(1.0f, scale * 0.022f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        {
                            for (int f = -1; f <= 1; f++)
                            {
                                float wOff = f * 0.40f;
                                float sx = top.Sx + nx * tR * wOff;
                                float sy = top.Sy + ny * tR * wOff;
                                float ex = hem.Sx + nx * hR * wOff * 1.12f;
                                float ey = hem.Sy + ny * hR * wOff * 1.12f;
                                g.DrawLine(foldPen, Lerp(sx, ex, 0.26f), Lerp(sy, ey, 0.26f), Lerp(sx, ex, 0.78f), Lerp(sy, ey, 0.78f));
                            }
                        }
                    }
                    using (var trimPen = new Pen(trimCol, Math.Max(1.4f, scale * 0.042f)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                    {
                        float tHemR = hR * 0.94f;
                        PointF tbl = new PointF(hem.Sx + nx * tHemR, hem.Sy + ny * tHemR);
                        PointF tbr = new PointF(hem.Sx - nx * tHemR, hem.Sy - ny * tHemR);
                        for (int i = 0; i < scallops; i++)
                        {
                            float u0 = i / (float)scallops;
                            float u1 = (i + 1) / (float)scallops;
                            float uc = (u0 + u1) * 0.5f;
                            PointF p0 = new PointF(Lerp(tbl.X, tbr.X, u0) + ux * (float)Math.Sin(u0 * Math.PI) * tHemR * 0.22f,
                                                   Lerp(tbl.Y, tbr.Y, u0) + uy * (float)Math.Sin(u0 * Math.PI) * tHemR * 0.22f);
                            PointF p1 = new PointF(Lerp(tbl.X, tbr.X, u1) + ux * (float)Math.Sin(u1 * Math.PI) * tHemR * 0.22f,
                                                   Lerp(tbl.Y, tbr.Y, u1) + uy * (float)Math.Sin(u1 * Math.PI) * tHemR * 0.22f);
                            PointF ctrl = new PointF(Lerp(tbl.X, tbr.X, uc) + ux * (tHemR * 0.34f + (float)Math.Sin(uc * Math.PI) * tHemR * 0.24f),
                                                     Lerp(tbl.Y, tbr.Y, uc) + uy * (tHemR * 0.34f + (float)Math.Sin(uc * Math.PI) * tHemR * 0.24f));
                            g.DrawBezier(trimPen, p0, ctrl, ctrl, p1);
                        }
                    }
                }
            }
        }

        private static float Clamp01(float v) { return v < 0f ? 0f : (v > 1f ? 1f : v); }
        private static float Lerp(float a, float b, float t) { return a + (b - a) * t; }

        private static Color BlendColor(Color a, Color b, float t)
        {
            float s = Clamp01(t);
            return Color.FromArgb(
                (int)Lerp(a.A, b.A, s),
                (int)Lerp(a.R, b.R, s),
                (int)Lerp(a.G, b.G, s),
                (int)Lerp(a.B, b.B, s));
        }

        private static Color AdjustBrightness(Color c, float factor)
        {
            int r = Math.Max(0, Math.Min(255, (int)(c.R * factor)));
            int g = Math.Max(0, Math.Min(255, (int)(c.G * factor)));
            int b = Math.Max(0, Math.Min(255, (int)(c.B * factor)));
            return Color.FromArgb(c.A, r, g, b);
        }

        private static Color ContrastStroke(Color c)
        {
            int lum = (c.R * 299 + c.G * 587 + c.B * 114) / 1000;
            return lum < 80 ? BlendColor(c, Color.White, 0.32f) : AdjustBrightness(c, 0.62f);
        }

        public static void Render(Graphics g, CatSkin skin, CatPose pose, float angleRad, float cx, float cy, float scale, bool showShadow = true, bool showBones = false)
        {
            CatBreed breed = skin == CatSkin.Black ? CatBreed.BombayBlack : CatBreed.OrangeTabby;
            Render(g, CatAppearance.FromBreed(breed), pose, angleRad, cx, cy, scale, showShadow, showBones);
        }

        public static void Render(Graphics g, CatAppearance app, CatPose pose, float angleRad, float cx, float cy, float scale, bool showShadow = true, bool showBones = false)
        {
            if (app == null) app = CatAppearance.FromBreed(CatBreed.BombayBlack);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            float yaw = angleRad + pose.YawOffset;
            Color furMain = app.PrimaryColor;
            Color furSec = app.SecondaryColor;
            Color furPatch = app.PatchColor;
            Color furRim = ContrastStroke(furMain);
            float borderPx = Math.Max(2.2f, scale * 0.112f);
            bool isDarkCoat = (furMain.R * 299 + furMain.G * 587 + furMain.B * 114) / 1000 < 75;

            // Derive smooth orthonormal bone bases from live pose joints (never drift/double-rotate!)
            Vec3 torsoFwd = Norm3(pose.Chest - pose.Pelvis, new Vec3(1f, 0f, 0f));
            Vec3 torsoLR = Norm3(pose.FrShoulder - pose.FlShoulder, new Vec3(0f, 0f, 1f));
            Vec3 torsoUp = Norm3(Cross3(torsoLR, torsoFwd), new Vec3(0f, 1f, 0f));

            Vec3 neckAxis = Norm3(pose.Neck - pose.Chest, torsoUp);
            Vec3 neckFront = Norm3(Cross3(neckAxis, torsoLR), torsoFwd);

            Vec3 headRight = Norm3(pose.EarRBase - pose.EarLBase, torsoLR);
            Vec3 earMid = Vec3.Lerp(pose.EarLBase, pose.EarRBase, 0.5f);
            Vec3 headTopRaw = Norm3(earMid - pose.Head, torsoUp);
            Vec3 headFwd = Norm3(Cross3(headTopRaw, headRight), torsoFwd);
            Vec3 headTop = Norm3(Cross3(headRight, headFwd), torsoUp);

            Func<Vec3, Projected> P = pt => Project(pt, yaw, cx, cy, scale);
            Func<Vec3, Projected> PH = localPt =>
            {
                Vec3 wp = pose.Head
                    + new Vec3(headFwd.X * localPt.X + headTop.X * localPt.Y + headRight.X * localPt.Z,
                               headFwd.Y * localPt.X + headTop.Y * localPt.Y + headRight.Y * localPt.Z,
                               headFwd.Z * localPt.X + headTop.Z * localPt.Y + headRight.Z * localPt.Z);
                return P(wp);
            };

            // Soft ambient studio ground shadow
            if (showShadow)
            {
                Vec3 pr = CatRig.RotateY(pose.Pelvis, yaw);
                Vec3 cr = CatRig.RotateY(pose.Chest, yaw);
                float pelSx = cx + pr.X * scale, pelSy = cy + pr.Z * SinP * scale;
                float chSx = cx + cr.X * scale, chSy = cy + cr.Z * SinP * scale;
                float avgH = Math.Max(0f, (pose.Pelvis.Y + pose.Chest.Y) * 0.5f - 0.5f);
                float hScale = Math.Max(0.55f, 1f - avgH * 0.32f);
                int alphaBase = (int)Math.Max(9f, 24f - avgH * 8f);

                float midX = (pelSx + chSx) * 0.5f;
                float midY = (pelSy + chSy) * 0.5f + scale * 0.05f;
                float dist = (float)Math.Sqrt((chSx - pelSx) * (chSx - pelSx) + (chSy - pelSy) * (chSy - pelSy));
                float rx = Math.Max(scale * 0.34f, dist * 0.70f + scale * 0.34f) * hScale;
                float ry = Math.Max(scale * 0.30f, scale * 0.26f) * hScale;
                float rotDeg = (float)(Math.Atan2(chSy - pelSy, chSx - pelSx) * 180.0 / Math.PI);

                var st = g.Save();
                g.TranslateTransform(midX, midY);
                g.RotateTransform(rotDeg);
                using (var br1 = new SolidBrush(Color.FromArgb((int)(alphaBase * 0.55f), 0, 0, 0)))
                    g.FillEllipse(br1, -rx * 1.24f, -ry * 1.24f, rx * 2.48f, ry * 2.48f);
                using (var br2 = new SolidBrush(Color.FromArgb(alphaBase, 0, 0, 0)))
                    g.FillEllipse(br2, -rx * 0.88f, -ry * 0.88f, rx * 1.76f, ry * 1.76f);
                g.Restore(st);
            }

            // Adjust ear tips for breed / custom EarStyle
            Vec3 eLTWorld = pose.EarLTip;
            Vec3 eRTWorld = pose.EarRTip;
            if (app.EarStyle == EarStyle.Folded && pose.BallTuck < 0.5f)
            {
                eLTWorld = Vec3.Lerp(pose.EarLBase, pose.Head, 0.15f) + new Vec3(0.08f, 0.06f, -0.26f);
                eRTWorld = Vec3.Lerp(pose.EarRBase, pose.Head, 0.15f) + new Vec3(0.08f, 0.06f, 0.26f);
            }
            else if (app.EarStyle == EarStyle.LargeFlared && pose.BallTuck < 0.5f)
            {
                eLTWorld = pose.EarLTip + new Vec3(-0.02f, 0.10f, -0.15f);
                eRTWorld = pose.EarRTip + new Vec3(-0.02f, 0.10f, 0.15f);
            }
            else if (app.EarStyle == EarStyle.Tufted && pose.BallTuck < 0.5f)
            {
                eLTWorld = pose.EarLTip + new Vec3(0f, 0.06f, -0.03f);
                eRTWorld = pose.EarRTip + new Vec3(0f, 0.06f, 0.03f);
            }

            var pel = P(pose.Pelvis);
            var mid = P(pose.MidSpine);
            var ch = P(pose.Chest);
            var nk = P(pose.Neck);
            var hd = P(pose.Head);
            var eLB = P(pose.EarLBase); var eLT = P(eLTWorld);
            var eRB = P(pose.EarRBase); var eRT = P(eRTWorld);
            var flS = P(pose.FlShoulder); var flE = P(pose.FlElbow); var flP = P(pose.FlPaw);
            var frS = P(pose.FrShoulder); var frE = P(pose.FrElbow); var frP = P(pose.FrPaw);
            var blH = P(pose.BlHip); var blK = P(pose.BlKnee); var blHk = P(pose.BlHock); var blP = P(pose.BlPaw);
            var brH = P(pose.BrHip); var brK = P(pose.BrKnee); var brHk = P(pose.BrHock); var brP = P(pose.BrPaw);
            var tailP = new Projected[7];
            for (int i = 0; i < 7; i++) tailP[i] = P(pose.Tail[i]);

            var prims = new List<Primitive>();

            // Tail segments
            if (pose.BallTuck < 0.5f)
            {
                float tailBaseW = app.Pattern == CoatPattern.SphynxSkin ? 0.082f : (app.EarStyle == EarStyle.Tufted ? 0.145f : 0.115f);
                float tailTipW = app.Pattern == CoatPattern.SphynxSkin ? 0.042f : (app.EarStyle == EarStyle.Tufted ? 0.105f : 0.078f);
                for (int i = 0; i < 6; i++)
                {
                    var t0 = tailP[i];
                    var t1 = tailP[i + 1];
                    float r0 = scale * Lerp(tailBaseW, tailTipW, i / 6f);
                    float r1 = scale * Lerp(tailBaseW, tailTipW, (i + 1) / 6f);
                    Color col = furMain;
                    if (app.Pattern == CoatPattern.Tabby && i % 2 == 1) col = furSec;
                    else if (app.Pattern == CoatPattern.SiamesePoint && i >= 2) col = furSec;
                    else if (app.Pattern == CoatPattern.Calico) col = (i == 2 || i == 3) ? furSec : (i >= 4 ? furPatch : furMain);
                    else if (app.Pattern == CoatPattern.BengalSpots && i % 2 == 1) col = furSec;
                    else if (app.Pattern == CoatPattern.Rosettes && i % 2 == 1) col = furSec;
                    else if (app.Pattern == CoatPattern.Tuxedo && i == 5) col = furSec;
                    else if (app.Pattern == CoatPattern.CowSpots && (i == 2 || i == 4)) col = furSec;
                    else if (app.Pattern == CoatPattern.Tortoiseshell) col = (i % 3 == 1) ? furSec : (i % 3 == 2 ? furPatch : furMain);
                    if (app.UseTipColors && i == 5) col = app.TailTipColor;

                    prims.Add(new Primitive
                    {
                        Depth = (t0.Depth + t1.Depth) * 0.5f - 0.04f,
                        DrawBorder = (c, b) => DrawCapsule(c, t0, t1, r0 + b, r1 + b, Color.White),
                        DrawFill = c => DrawCapsule(c, t0, t1, r0, r1, col)
                    });
                }
            }

            bool sockFront = app.SockStyle == SockStyle.FrontPaws || app.SockStyle == SockStyle.AllFour || app.SockStyle == SockStyle.StripedKnee;
            bool sockBack = app.SockStyle == SockStyle.BackPaws || app.SockStyle == SockStyle.AllFour || app.SockStyle == SockStyle.StripedKnee;
            bool stripedSock = app.SockStyle == SockStyle.StripedKnee;

            Action<Projected, Projected, Projected, float, float, float> addFrontLeg = (s, e, p, uR, lR, pR) =>
            {
                Color upperCol = (app.Pattern == CoatPattern.SphynxSkin) ? furMain : furMain;
                prims.Add(new Primitive
                {
                    Depth = (s.Depth + e.Depth) * 0.5f,
                    DrawBorder = (c, b) => DrawCapsule(c, s, e, uR + b, lR + b, Color.White),
                    DrawFill = c => DrawCapsule(c, s, e, uR, lR, upperCol)
                });
                prims.Add(new Primitive
                {
                    Depth = (e.Depth + p.Depth) * 0.5f + 0.01f,
                    DrawBorder = (c, b) => DrawCapsule(c, e, p, lR + b, pR + b, Color.White),
                    DrawFill = c =>
                    {
                        DrawCapsule(c, e, p, lR, pR, furMain);
                        if (sockFront)
                        {
                            // Keep upper ankle in furMain and paint crisp cute lower sock boot (prevents foreshortening flash)
                            var sockStart = new Projected { Sx = Lerp(e.Sx, p.Sx, 0.52f), Sy = Lerp(e.Sy, p.Sy, 0.52f), Depth = Lerp(e.Depth, p.Depth, 0.52f) };
                            float sockStartR = Lerp(lR, pR, 0.52f) * 1.04f;
                            DrawCapsule(c, sockStart, p, sockStartR, pR * 1.03f, app.SockColor);
                            if (stripedSock)
                            {
                                Color cuff = ContrastStroke(app.SockColor);
                                using (var pen = new Pen(cuff, Math.Max(1.3f, scale * 0.038f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                                    c.DrawLine(pen, sockStart.Sx - sockStartR * 0.72f, sockStart.Sy, sockStart.Sx + sockStartR * 0.72f, sockStart.Sy);
                            }
                        }
                        else if (app.Pattern == CoatPattern.SiamesePoint)
                        {
                            var pointStart = new Projected { Sx = Lerp(e.Sx, p.Sx, 0.45f), Sy = Lerp(e.Sy, p.Sy, 0.45f), Depth = Lerp(e.Depth, p.Depth, 0.45f) };
                            DrawCapsule(c, pointStart, p, Lerp(lR, pR, 0.45f), pR, furSec);
                        }
                        if ((app.Pattern == CoatPattern.Tabby || app.Pattern == CoatPattern.BengalSpots) && !sockFront)
                        {
                            float mx = Lerp(e.Sx, p.Sx, 0.45f), my = Lerp(e.Sy, p.Sy, 0.45f);
                            using (var pen = new Pen(furSec, Math.Max(1.2f, scale * 0.036f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                                c.DrawLine(pen, mx - lR * 0.55f, my, mx + lR * 0.55f, my);
                        }
                    }
                });
            };

            Action<Projected, Projected, Projected, Projected, float, float, float> addBackLeg = (h, k, hk, p, uR, kR, pR) =>
            {
                prims.Add(new Primitive
                {
                    Depth = (h.Depth + k.Depth) * 0.5f,
                    DrawBorder = (c, b) => DrawCapsule(c, h, k, uR + b, kR + b, Color.White),
                    DrawFill = c => DrawCapsule(c, h, k, uR, kR, furMain)
                });
                prims.Add(new Primitive
                {
                    Depth = (k.Depth + hk.Depth) * 0.5f + 0.005f,
                    DrawBorder = (c, b) => DrawCapsule(c, k, hk, kR + b, pR + b, Color.White),
                    DrawFill = c =>
                    {
                        Color midCol = (sockBack && stripedSock) ? app.SockColor : furMain;
                        DrawCapsule(c, k, hk, kR, pR, midCol);
                    }
                });
                prims.Add(new Primitive
                {
                    Depth = (hk.Depth + p.Depth) * 0.5f + 0.01f,
                    DrawBorder = (c, b) => DrawCapsule(c, hk, p, pR + b, pR + b, Color.White),
                    DrawFill = c =>
                    {
                        Color footCol = sockBack ? app.SockColor : (app.Pattern == CoatPattern.SiamesePoint ? furSec : furMain);
                        DrawCapsule(c, hk, p, pR * (sockBack ? 1.05f : 1f), pR * (sockBack ? 1.05f : 1f), footCol);
                        if (sockBack && stripedSock)
                        {
                            Color cuff = ContrastStroke(app.SockColor);
                            using (var pen = new Pen(cuff, Math.Max(1.2f, scale * 0.036f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                                c.DrawLine(pen, hk.Sx - pR * 0.65f, hk.Sy, hk.Sx + pR * 0.65f, hk.Sy);
                        }
                    }
                });
            };

            if (pose.BallTuck < 0.5f)
            {
                float legSlim = app.Pattern == CoatPattern.SphynxSkin ? 0.86f : (app.EarStyle == EarStyle.Tufted ? 1.08f : 1.0f);
                float flScale = (pose.StrikeSide == 1 || pose.StrikeSide == 3) ? pose.StrikePawScale : 1f;
                float frScale = (pose.StrikeSide == 2 || pose.StrikeSide == 3) ? pose.StrikePawScale : 1f;
                addFrontLeg(flS, flE, flP, scale * 0.165f * legSlim, scale * 0.135f * legSlim * (1f + (flScale - 1f) * 0.45f), scale * 0.13f * flScale);
                addFrontLeg(frS, frE, frP, scale * 0.165f * legSlim, scale * 0.135f * legSlim * (1f + (frScale - 1f) * 0.45f), scale * 0.13f * frScale);
                addBackLeg(blH, blK, blHk, blP, scale * 0.21f * legSlim, scale * 0.16f * legSlim, scale * 0.135f);
                addBackLeg(brH, brK, brHk, brP, scale * 0.21f * legSlim, scale * 0.16f * legSlim, scale * 0.135f);
            }

            // Torso capsules (adjust chest width for sleek pear-shaped Sit pose)
            float bodyFluff = app.EarStyle == EarStyle.Tufted ? 1.08f : (app.Pattern == CoatPattern.SphynxSkin ? 0.92f : 1.0f);
            float pelR = pose.BallTuck > 0.5f ? scale * 0.46f : scale * Lerp(0.39f, 0.43f, pose.SitBlend) * bodyFluff;
            float midR = pose.BallTuck > 0.5f ? scale * 0.50f : scale * Lerp(0.41f, 0.37f, pose.SitBlend) * bodyFluff;
            float chR = pose.BallTuck > 0.5f ? scale * 0.46f : scale * Lerp(0.36f, 0.30f, pose.SitBlend) * bodyFluff;

            prims.Add(new Primitive
            {
                Depth = (pel.Depth + mid.Depth) * 0.5f,
                DrawBorder = (c, b) => DrawCapsule(c, pel, mid, pelR + b, midR + b, Color.White),
                DrawFill = c =>
                {
                    DrawCapsule(c, pel, mid, pelR, midR, furMain);
                    if (app.Pattern == CoatPattern.Tabby)
                    {
                        float dx = mid.Sx - pel.Sx, dy = mid.Sy - pel.Sy;
                        float len = (float)Math.Sqrt(dx * dx + dy * dy) + 0.001f;
                        float nx = -dy / len, ny = dx / len;
                        using (var pen = new Pen(furSec, Math.Max(1.4f, scale * 0.055f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        {
                            for (int k = 0; k < 2; k++)
                            {
                                float f = 0.28f + k * 0.44f;
                                float sx = Lerp(pel.Sx, mid.Sx, f), sy = Lerp(pel.Sy, mid.Sy, f);
                                c.DrawLine(pen, sx - nx * midR * 0.48f, sy - ny * midR * 0.48f, sx + nx * midR * 0.48f, sy + ny * midR * 0.48f);
                            }
                        }
                    }
                    else if (app.Pattern == CoatPattern.Calico)
                    {
                        using (var b1 = new SolidBrush(furSec))
                        using (var b2 = new SolidBrush(furPatch))
                        {
                            c.FillEllipse(b1, pel.Sx - pelR * 0.55f, pel.Sy - pelR * 0.42f, pelR * 0.95f, pelR * 0.80f);
                            c.FillEllipse(b2, mid.Sx - midR * 0.25f, mid.Sy - midR * 0.36f, midR * 0.72f, midR * 0.65f);
                        }
                    }
                    else if (app.Pattern == CoatPattern.BengalSpots || app.Pattern == CoatPattern.Rosettes)
                    {
                        using (var pen = new Pen(furSec, Math.Max(1.3f, scale * 0.036f)))
                        using (var fill = new SolidBrush(BlendColor(furMain, app.Pattern == CoatPattern.Rosettes ? furPatch : furSec, 0.42f)))
                        {
                            float[] fs = { 0.25f, 0.65f };
                            float[] offs = { -0.26f, 0.24f };
                            float rMul = app.Pattern == CoatPattern.Rosettes ? 0.34f : 0.26f;
                            for (int k = 0; k < 2; k++)
                            {
                                float sx = Lerp(pel.Sx, mid.Sx, fs[k]) + midR * offs[k];
                                float sy = Lerp(pel.Sy, mid.Sy, fs[k]) - midR * 0.14f;
                                float sr = midR * rMul;
                                c.FillEllipse(fill, sx - sr, sy - sr, sr * 2f, sr * 1.7f);
                                c.DrawEllipse(pen, sx - sr, sy - sr, sr * 2f, sr * 1.7f);
                            }
                        }
                    }
                    else if (app.Pattern == CoatPattern.CowSpots)
                    {
                        using (var s1 = new SolidBrush(furSec))
                        using (var s2 = new SolidBrush(furPatch))
                        {
                            c.FillEllipse(s1, pel.Sx - pelR * 0.56f, pel.Sy - pelR * 0.44f, pelR * 0.96f, pelR * 0.78f);
                            c.FillEllipse(s2, mid.Sx - midR * 0.30f, mid.Sy - midR * 0.48f, midR * 0.72f, midR * 0.60f);
                        }
                    }
                    else if (app.Pattern == CoatPattern.Tortoiseshell)
                    {
                        using (var s1 = new SolidBrush(Color.FromArgb(205, furSec)))
                        using (var s2 = new SolidBrush(Color.FromArgb(205, furPatch)))
                        {
                            c.FillEllipse(s1, pel.Sx - pelR * 0.55f, pel.Sy - pelR * 0.38f, pelR * 0.85f, pelR * 0.72f);
                            c.FillEllipse(s2, Lerp(pel.Sx, mid.Sx, 0.55f) - midR * 0.45f, Lerp(pel.Sy, mid.Sy, 0.55f) - midR * 0.25f, midR * 0.82f, midR * 0.68f);
                        }
                    }
                    else if (app.Pattern == CoatPattern.SphynxSkin)
                    {
                        using (var pen = new Pen(Color.FromArgb(145, furSec), Math.Max(1f, scale * 0.025f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        {
                            c.DrawArc(pen, pel.Sx - pelR * 0.55f, pel.Sy - pelR * 0.35f, pelR * 1.1f, pelR * 0.75f, 20f, 95f);
                            c.DrawArc(pen, mid.Sx - midR * 0.45f, mid.Sy - midR * 0.30f, midR * 0.9f, midR * 0.6f, 15f, 100f);
                        }
                    }
                    else if (isDarkCoat)
                    {
                        using (var pen = new Pen(furRim, Math.Max(1f, scale * 0.022f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            c.DrawArc(pen, pel.Sx - pelR * 0.72f, pel.Sy - pelR * 0.55f, pelR * 1.44f, pelR * 1.15f, 15f, 110f);
                    }
                }
            });

            prims.Add(new Primitive
            {
                Depth = (mid.Depth + ch.Depth) * 0.5f + 0.02f,
                DrawBorder = (c, b) => DrawCapsule(c, mid, ch, midR + b, chR + b, Color.White),
                DrawFill = c =>
                {
                    DrawCapsule(c, mid, ch, midR, chR, furMain);
                    Vec3 chFwd = CatRig.RotateY(new Vec3(1f, 0f, 0f), yaw);
                    if (app.Pattern == CoatPattern.Tabby)
                    {
                        float dx = ch.Sx - mid.Sx, dy = ch.Sy - mid.Sy;
                        float len = (float)Math.Sqrt(dx * dx + dy * dy) + 0.001f;
                        float nx = -dy / len, ny = dx / len;
                        using (var pen = new Pen(furSec, Math.Max(1.4f, scale * 0.055f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        {
                            for (int k = 0; k < 2; k++)
                            {
                                float f = 0.25f + k * 0.42f;
                                float sx = Lerp(mid.Sx, ch.Sx, f), sy = Lerp(mid.Sy, ch.Sy, f);
                                c.DrawLine(pen, sx - nx * chR * 0.48f, sy - ny * chR * 0.48f, sx + nx * chR * 0.48f, sy + ny * chR * 0.48f);
                            }
                        }
                        if (chFwd.Z * CosP > -0.2f && pose.BallTuck < 0.5f)
                        {
                            var belly = P(new Vec3(pose.Chest.X + 0.14f, pose.Chest.Y - 0.16f, pose.Chest.Z));
                            using (var br = new SolidBrush(Color.FromArgb(185, furPatch)))
                                c.FillEllipse(br, belly.Sx - scale * 0.17f, belly.Sy - scale * 0.19f, scale * 0.34f, scale * 0.38f);
                        }
                    }
                    else if (app.Pattern == CoatPattern.Tuxedo && chFwd.Z * CosP > -0.28f && pose.BallTuck < 0.5f)
                    {
                        var bib = P(new Vec3(pose.Chest.X + 0.15f, pose.Chest.Y - 0.14f, pose.Chest.Z));
                        using (var br = new SolidBrush(furSec))
                            c.FillEllipse(br, bib.Sx - chR * 0.52f, bib.Sy - chR * 0.65f, chR * 1.04f, chR * 1.28f);
                    }
                    else if (app.Pattern == CoatPattern.Calico)
                    {
                        using (var br = new SolidBrush(furSec))
                            c.FillEllipse(br, ch.Sx - chR * 0.42f, ch.Sy - chR * 0.32f, chR * 0.72f, chR * 0.68f);
                    }
                    else if (app.Pattern == CoatPattern.BengalSpots || app.Pattern == CoatPattern.Rosettes)
                    {
                        using (var pen = new Pen(furSec, Math.Max(1.3f, scale * 0.036f)))
                        using (var fill = new SolidBrush(BlendColor(furMain, app.Pattern == CoatPattern.Rosettes ? furPatch : furSec, 0.42f)))
                        {
                            float sr = chR * (app.Pattern == CoatPattern.Rosettes ? 0.34f : 0.28f);
                            c.FillEllipse(fill, ch.Sx - sr, ch.Sy - sr * 0.5f, sr * 1.9f, sr * 1.5f);
                            c.DrawEllipse(pen, ch.Sx - sr, ch.Sy - sr * 0.5f, sr * 1.9f, sr * 1.5f);
                        }
                        if (chFwd.Z * CosP > -0.2f && pose.BallTuck < 0.5f)
                        {
                            var belly = P(new Vec3(pose.Chest.X + 0.14f, pose.Chest.Y - 0.16f, pose.Chest.Z));
                            using (var br = new SolidBrush(Color.FromArgb(180, furPatch)))
                                c.FillEllipse(br, belly.Sx - scale * 0.17f, belly.Sy - scale * 0.18f, scale * 0.32f, scale * 0.36f);
                        }
                    }
                    else if (app.Pattern == CoatPattern.CowSpots || app.Pattern == CoatPattern.Tortoiseshell)
                    {
                        using (var s1 = new SolidBrush(furSec))
                        using (var s2 = new SolidBrush(furPatch))
                        {
                            c.FillEllipse(s1, ch.Sx - chR * 0.45f, ch.Sy - chR * 0.28f, chR * 0.78f, chR * 0.68f);
                            if (app.Pattern == CoatPattern.Tortoiseshell)
                                c.FillEllipse(s2, mid.Sx - midR * 0.18f, mid.Sy - midR * 0.30f, midR * 0.65f, midR * 0.58f);
                        }
                    }
                    else if (isDarkCoat && pose.SitBlend > 0.5f)
                    {
                        using (var pen = new Pen(furRim, Math.Max(1f, scale * 0.022f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        {
                            c.DrawLine(pen, flE.Sx - scale * 0.07f, flE.Sy - scale * 0.12f, flP.Sx - scale * 0.07f, flP.Sy + scale * 0.02f);
                            c.DrawLine(pen, frE.Sx + scale * 0.06f, frE.Sy - scale * 0.10f, frP.Sx + scale * 0.06f, frP.Sy + scale * 0.02f);
                        }
                    }
                }
            });

            prims.Add(new Primitive
            {
                Depth = (ch.Depth + nk.Depth) * 0.5f + 0.02f,
                DrawBorder = (c, b) => DrawCapsule(c, ch, nk, chR * 0.85f + b, scale * 0.28f + b, Color.White),
                DrawFill = c =>
                {
                    DrawCapsule(c, ch, nk, chR * 0.85f, scale * 0.28f, furMain);
                    if (app.EarStyle == EarStyle.Tufted && app.Pattern == CoatPattern.Tabby)
                    {
                        using (var ruffBr = new SolidBrush(furPatch))
                            c.FillEllipse(ruffBr, ch.Sx - scale * 0.22f, ch.Sy - scale * 0.10f, scale * 0.44f, scale * 0.24f);
                    }
                    else if (app.Pattern == CoatPattern.Tuxedo)
                    {
                        Vec3 chFwd = CatRig.RotateY(new Vec3(1f, 0f, 0f), yaw);
                        if (chFwd.Z * CosP > -0.25f)
                        {
                            using (var br = new SolidBrush(furSec))
                                c.FillEllipse(br, nk.Sx - scale * 0.15f, nk.Sy - scale * 0.04f, scale * 0.30f, scale * 0.24f);
                        }
                    }
                }
            });

            // Cute Dresses & Outfits (locked tightly to torso segments so zero Z-fighting!)
            float dPelMid = (pel.Depth + mid.Depth) * 0.5f;
            float dMidCh = (mid.Depth + ch.Depth) * 0.5f + 0.02f;
            float dChNk = (ch.Depth + nk.Depth) * 0.5f + 0.02f;

            if (app.DressStyle != DressStyle.None && pose.BallTuck < 0.5f)
            {
                Vec3 waistWorld = Vec3.Lerp(pose.Pelvis, pose.MidSpine, 0.38f);
                Vec3 chestTopWorld = Vec3.Lerp(pose.Chest, pose.Neck, 0.14f);
                var waist = P(waistWorld);
                var chestTop = P(chestTopWorld);
                Color dc = app.DressColor;
                Color dt = app.DressTrimColor;

                if (app.DressStyle == DressStyle.CozySweater || app.DressStyle == DressStyle.SailorSuit)
                {
                    float wR = Lerp(pelR, midR, 0.38f) * 1.07f;
                    float mR = midR * 1.08f;
                    float cR = chR * 1.08f;

                    prims.Add(new Primitive
                    {
                        Depth = dPelMid + 0.005f,
                        DrawBorder = (c, b) => DrawCapsule(c, waist, mid, wR + b, mR + b, Color.White),
                        DrawFill = c =>
                        {
                            DrawCapsule(c, waist, mid, wR, mR, dc);
                            float dx = mid.Sx - waist.Sx, dy = mid.Sy - waist.Sy;
                            float len = (float)Math.Sqrt(dx * dx + dy * dy) + 0.001f;
                            float nx = -dy / len, ny = dx / len;
                            using (var pen = new Pen(dt, Math.Max(1.8f, scale * 0.050f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                                c.DrawLine(pen, waist.Sx - nx * wR * 0.72f, waist.Sy - ny * wR * 0.72f, waist.Sx + nx * wR * 0.72f, waist.Sy + ny * wR * 0.72f);
                        }
                    });
                    prims.Add(new Primitive
                    {
                        Depth = dMidCh + 0.005f,
                        DrawBorder = (c, b) => DrawCapsule(c, mid, chestTop, mR + b, cR + b, Color.White),
                        DrawFill = c =>
                        {
                            DrawCapsule(c, mid, chestTop, mR, cR, dc);
                            float dx = chestTop.Sx - mid.Sx, dy = chestTop.Sy - mid.Sy;
                            float len = (float)Math.Sqrt(dx * dx + dy * dy) + 0.001f;
                            float nx = -dy / len, ny = dx / len;
                            float f = app.DressStyle == DressStyle.SailorSuit ? 0.76f : 0.34f;
                            float rr = Lerp(mR, cR, f) * 0.78f;
                            float sx = Lerp(mid.Sx, chestTop.Sx, f), sy = Lerp(mid.Sy, chestTop.Sy, f);
                            using (var pen = new Pen(dt, Math.Max(1.7f, scale * 0.048f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                                c.DrawLine(pen, sx - nx * rr, sy - ny * rr, sx + nx * rr, sy + ny * rr);
                        }
                    });
                }
                else if (app.DressStyle == DressStyle.MaidDress || app.DressStyle == DressStyle.PrincessTutu)
                {
                    float mR = midR * 1.07f;
                    float cR = chR * 1.06f;
                    // Upper bodice locked above mid->ch
                    prims.Add(new Primitive
                    {
                        Depth = dMidCh + 0.005f,
                        DrawBorder = (c, b) => DrawCapsule(c, mid, chestTop, mR + b, cR + b, Color.White),
                        DrawFill = c =>
                        {
                            DrawCapsule(c, mid, chestTop, mR, cR, dc);
                            Vec3 fwd = CatRig.RotateY(new Vec3(1f, 0f, 0f), yaw);
                            if (app.DressStyle == DressStyle.MaidDress && fwd.Z * CosP > -0.25f)
                            {
                                var ap = P(pose.Chest + new Vec3(torsoFwd.X * 0.10f - torsoUp.X * 0.04f,
                                                                 torsoFwd.Y * 0.10f - torsoUp.Y * 0.04f,
                                                                 torsoFwd.Z * 0.10f - torsoUp.Z * 0.04f));
                                using (var abr = new SolidBrush(dt))
                                    c.FillEllipse(abr, ap.Sx - scale * 0.15f, ap.Sy - scale * 0.15f, scale * 0.30f, scale * 0.30f);
                            }
                        }
                    });
                    // Cohesive 1-piece flared skirt locked above hips (never inverts facing away)
                    Vec3 skirtTopW = Vec3.Lerp(pose.Pelvis, pose.MidSpine, 0.50f);
                    Vec3 skirtHemW = pose.Pelvis - new Vec3(torsoFwd.X * 0.05f + torsoUp.X * 0.24f,
                                                            torsoFwd.Y * 0.05f + torsoUp.Y * 0.24f,
                                                            torsoFwd.Z * 0.05f + torsoUp.Z * 0.24f);
                    var skTop = P(skirtTopW);
                    var skHem = P(skirtHemW);
                    float topR = mR * 1.04f;
                    float hemR = pelR * (app.DressStyle == DressStyle.PrincessTutu ? 1.44f : 1.36f);

                    prims.Add(new Primitive
                    {
                        Depth = (dPelMid + pel.Depth) * 0.5f + 0.028f,
                        DrawBorder = (c, b) => DrawSkirt(c, skTop, skHem, topR, hemR, Color.White, Color.White, scale, b, false),
                        DrawFill = c =>
                        {
                            DrawSkirt(c, skTop, skHem, topR, hemR, dc, dt, scale, 0f, true);
                            Vec3 fwd = CatRig.RotateY(new Vec3(1f, 0f, 0f), yaw);
                            if (app.DressStyle == DressStyle.MaidDress && fwd.Z * CosP > -0.25f)
                            {
                                var apS = P(skirtTopW + new Vec3(torsoFwd.X * 0.12f, torsoFwd.Y * 0.12f, torsoFwd.Z * 0.12f));
                                using (var abr = new SolidBrush(dt))
                                    c.FillEllipse(abr, apS.Sx - scale * 0.16f, apS.Sy - scale * 0.11f, scale * 0.32f, scale * 0.22f);
                            }
                        }
                    });
                }
                else if (app.DressStyle == DressStyle.WizardCape)
                {
                    var capeNeck = P(Vec3.Lerp(pose.Chest, pose.Neck, 0.46f));
                    var capeTail = P(pose.Pelvis - new Vec3(torsoFwd.X * 0.26f - torsoUp.X * 0.04f,
                                                            torsoFwd.Y * 0.26f - torsoUp.Y * 0.04f,
                                                            torsoFwd.Z * 0.26f - torsoUp.Z * 0.04f));
                    Vec3 chFwd = CatRig.RotateY(new Vec3(1f, 0f, 0f), yaw);
                    float capeDepth = (chFwd.Z * CosP < 0.05f)
                        ? (Math.Max(dPelMid, dMidCh) + 0.032f)
                        : (Math.Min(dPelMid, Math.Min(blH.Depth, brH.Depth)) - 0.08f);
                    prims.Add(new Primitive
                    {
                        Depth = capeDepth,
                        DrawBorder = (c, b) => DrawSkirt(c, capeNeck, capeTail, scale * 0.28f, scale * 0.48f, Color.White, Color.White, scale, b, false),
                        DrawFill = c => DrawSkirt(c, capeNeck, capeTail, scale * 0.28f, scale * 0.48f, dc, dt, scale, 0f, true)
                    });
                }
                else if (app.DressStyle == DressStyle.AngelWings)
                {
                    var wBaseL = P(pose.Chest + new Vec3(torsoUp.X * 0.14f - torsoLR.X * 0.18f - torsoFwd.X * 0.06f, torsoUp.Y * 0.14f - torsoLR.Y * 0.18f - torsoFwd.Y * 0.06f, torsoUp.Z * 0.14f - torsoLR.Z * 0.18f - torsoFwd.Z * 0.06f));
                    var wTipL = P(pose.MidSpine + new Vec3(torsoUp.X * 0.42f - torsoLR.X * 0.54f - torsoFwd.X * 0.44f, torsoUp.Y * 0.42f - torsoLR.Y * 0.54f - torsoFwd.Y * 0.44f, torsoUp.Z * 0.42f - torsoLR.Z * 0.54f - torsoFwd.Z * 0.44f));
                    var wBaseR = P(pose.Chest + new Vec3(torsoUp.X * 0.14f + torsoLR.X * 0.18f - torsoFwd.X * 0.06f, torsoUp.Y * 0.14f + torsoLR.Y * 0.18f - torsoFwd.Y * 0.06f, torsoUp.Z * 0.14f + torsoLR.Z * 0.18f - torsoFwd.Z * 0.06f));
                    var wTipR = P(pose.MidSpine + new Vec3(torsoUp.X * 0.42f + torsoLR.X * 0.54f - torsoFwd.X * 0.44f, torsoUp.Y * 0.42f + torsoLR.Y * 0.54f - torsoFwd.Y * 0.44f, torsoUp.Z * 0.42f + torsoLR.Z * 0.54f - torsoFwd.Z * 0.44f));
                    prims.Add(new Primitive
                    {
                        Depth = wBaseL.Depth + 0.020f,
                        DrawBorder = (c, b) => DrawWing(c, wBaseL, wTipL, Color.White, Color.White, scale, b, false),
                        DrawFill = c => DrawWing(c, wBaseL, wTipL, dc, dt, scale, 0f, true)
                    });
                    prims.Add(new Primitive
                    {
                        Depth = wBaseR.Depth + 0.020f,
                        DrawBorder = (c, b) => DrawWing(c, wBaseR, wTipR, Color.White, Color.White, scale, b, false),
                        DrawFill = c => DrawWing(c, wBaseR, wTipR, dc, dt, scale, 0f, true)
                    });
                }
                else if (app.DressStyle == DressStyle.MiniBackpack)
                {
                    var bpBot = P(Vec3.Lerp(pose.Pelvis, pose.MidSpine, 0.55f) + new Vec3(torsoUp.X * 0.22f, torsoUp.Y * 0.22f, torsoUp.Z * 0.22f));
                    var bpTop = P(pose.Chest + new Vec3(torsoUp.X * 0.22f - torsoFwd.X * 0.12f, torsoUp.Y * 0.22f - torsoFwd.Y * 0.12f, torsoUp.Z * 0.22f - torsoFwd.Z * 0.12f));
                    Vec3 chFwd = CatRig.RotateY(new Vec3(1f, 0f, 0f), yaw);
                    float bpDepth = (chFwd.Z * CosP < 0.10f)
                        ? (Math.Max(dPelMid, dMidCh) + 0.032f)
                        : (Math.Min(dPelMid, pel.Depth) - 0.05f);
                    float packR = scale * 0.26f;
                    prims.Add(new Primitive
                    {
                        Depth = bpDepth,
                        DrawBorder = (c, b) => DrawCapsule(c, bpBot, bpTop, packR + b, packR * 0.92f + b, Color.White),
                        DrawFill = c =>
                        {
                            DrawCapsule(c, bpBot, bpTop, packR, packR * 0.92f, dc);
                            float px = Lerp(bpBot.Sx, bpTop.Sx, 0.42f);
                            float py = Lerp(bpBot.Sy, bpTop.Sy, 0.42f);
                            using (var br = new SolidBrush(dt))
                                c.FillEllipse(br, px - scale * 0.12f, py - scale * 0.09f, scale * 0.24f, scale * 0.18f);
                        }
                    });
                }
                else if (app.DressStyle == DressStyle.CozyHoodie || app.DressStyle == DressStyle.Overalls)
                {
                    float wR = Lerp(pelR, midR, 0.38f) * 1.07f;
                    float mR = midR * 1.08f;
                    float cR = chR * (app.DressStyle == DressStyle.Overalls ? 0.98f : 1.08f);
                    prims.Add(new Primitive
                    {
                        Depth = dPelMid + 0.005f,
                        DrawBorder = (c, b) => DrawCapsule(c, waist, mid, wR + b, mR + b, Color.White),
                        DrawFill = c =>
                        {
                            DrawCapsule(c, waist, mid, wR, mR, dc);
                            if (app.DressStyle == DressStyle.CozyHoodie)
                            {
                                var pk = P(pose.MidSpine - new Vec3(torsoUp.X * 0.04f, torsoUp.Y * 0.04f, torsoUp.Z * 0.04f));
                                using (var br = new SolidBrush(AdjustBrightness(dc, 0.85f)))
                                    c.FillEllipse(br, pk.Sx - scale * 0.15f, pk.Sy - scale * 0.08f, scale * 0.30f, scale * 0.16f);
                            }
                        }
                    });
                    prims.Add(new Primitive
                    {
                        Depth = dMidCh + 0.005f,
                        DrawBorder = (c, b) => DrawCapsule(c, mid, chestTop, mR + b, cR + b, Color.White),
                        DrawFill = c =>
                        {
                            DrawCapsule(c, mid, chestTop, mR, cR, dc);
                            if (app.DressStyle == DressStyle.Overalls)
                            {
                                using (var pen = new Pen(dt, Math.Max(1.6f, scale * 0.045f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                                {
                                    c.DrawLine(pen, mid.Sx - mR * 0.38f, mid.Sy, chestTop.Sx - cR * 0.35f, chestTop.Sy);
                                    c.DrawLine(pen, mid.Sx + mR * 0.38f, mid.Sy, chestTop.Sx + cR * 0.35f, chestTop.Sy);
                                }
                                using (var btnBr = new SolidBrush(Color.FromArgb(244, 198, 66)))
                                {
                                    float br = scale * 0.040f;
                                    c.FillEllipse(btnBr, chestTop.Sx - cR * 0.35f - br, chestTop.Sy - br, br * 2f, br * 2f);
                                    c.FillEllipse(btnBr, chestTop.Sx + cR * 0.35f - br, chestTop.Sy - br, br * 2f, br * 2f);
                                }
                            }
                        }
                    });
                    if (app.DressStyle == DressStyle.CozyHoodie)
                    {
                        var hoodC = P(Vec3.Lerp(pose.Chest, pose.Neck, 0.55f) - new Vec3(torsoFwd.X * 0.16f - torsoUp.X * 0.08f, torsoFwd.Y * 0.16f - torsoUp.Y * 0.08f, torsoFwd.Z * 0.16f - torsoUp.Z * 0.08f));
                        float hR = scale * 0.24f;
                        prims.Add(new Primitive
                        {
                            Depth = Math.Min(dChNk, ch.Depth) + 0.015f,
                            DrawBorder = (c, b) => DrawCapsule(c, ch, hoodC, hR + b, hR * 0.9f + b, Color.White),
                            DrawFill = c => DrawCapsule(c, ch, hoodC, hR, hR * 0.9f, dt)
                        });
                    }
                }
                else if (app.DressStyle == DressStyle.PumpkinSuit)
                {
                    float wR = Lerp(pelR, midR, 0.38f) * 1.24f;
                    float mR = midR * 1.28f;
                    float cR = chR * 1.15f;
                    prims.Add(new Primitive
                    {
                        Depth = dPelMid + 0.006f,
                        DrawBorder = (c, b) => DrawCapsule(c, waist, mid, wR + b, mR + b, Color.White),
                        DrawFill = c => DrawCapsule(c, waist, mid, wR, mR, dc)
                    });
                    prims.Add(new Primitive
                    {
                        Depth = dMidCh + 0.006f,
                        DrawBorder = (c, b) => DrawCapsule(c, mid, chestTop, mR + b, cR + b, Color.White),
                        DrawFill = c =>
                        {
                            DrawCapsule(c, mid, chestTop, mR, cR, dc);
                            using (var pen = new Pen(ContrastStroke(dc), Math.Max(1.3f, scale * 0.032f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            {
                                for (int r = -1; r <= 1; r++)
                                    c.DrawLine(pen, waist.Sx + r * mR * 0.42f, waist.Sy, chestTop.Sx + r * cR * 0.38f, chestTop.Sy);
                            }
                            using (var leafPen = new Pen(dt, Math.Max(1.8f, scale * 0.055f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                                c.DrawArc(leafPen, chestTop.Sx - cR * 0.7f, chestTop.Sy - cR * 0.28f, cR * 1.4f, cR * 0.56f, 10f, 160f);
                        }
                    });
                }
            }

            // Bone-aligned Collars & Swinging Bells/Charms
            if ((app.CollarStyle != CollarStyle.None || app.BellStyle != BellStyle.None) && pose.BallTuck < 0.5f)
            {
                Vec3 colBase = Vec3.Lerp(pose.Chest, pose.Neck, 0.26f);
                var colL = P(colBase - new Vec3(torsoLR.X * 0.24f - neckFront.X * 0.04f, torsoLR.Y * 0.24f - neckFront.Y * 0.04f, torsoLR.Z * 0.24f - neckFront.Z * 0.04f));
                var colR = P(colBase + new Vec3(torsoLR.X * 0.24f + neckFront.X * 0.04f, torsoLR.Y * 0.24f + neckFront.Y * 0.04f, torsoLR.Z * 0.24f + neckFront.Z * 0.04f));
                var colFront = P(colBase + new Vec3(neckFront.X * 0.29f - neckAxis.X * 0.03f, neckFront.Y * 0.29f - neckAxis.Y * 0.03f, neckFront.Z * 0.29f - neckAxis.Z * 0.03f));
                var colBack = P(colBase - new Vec3(neckFront.X * 0.22f - neckAxis.X * 0.02f, neckFront.Y * 0.22f - neckAxis.Y * 0.02f, neckFront.Z * 0.22f - neckAxis.Z * 0.02f));

                if (app.CollarStyle != CollarStyle.None)
                {
                    float bandR = app.CollarStyle == CollarStyle.CozyScarf ? scale * 0.105f : (app.CollarStyle == CollarStyle.PearlNecklace ? scale * 0.048f : scale * 0.068f);
                    if (app.CollarStyle == CollarStyle.PearlNecklace || app.CollarStyle == CollarStyle.FlowerLei)
                    {
                        int count = 5;
                        for (int ci = 0; ci < count; ci++)
                        {
                            float frac = ci / (float)(count - 1);
                            float lrOff = (frac - 0.5f) * 0.48f;
                            float fwdOff = 0.29f - Math.Abs(frac - 0.5f) * 0.44f;
                            var bPt = P(colBase + new Vec3(neckFront.X * fwdOff + torsoLR.X * lrOff - neckAxis.X * 0.03f,
                                                           neckFront.Y * fwdOff + torsoLR.Y * lrOff - neckAxis.Y * 0.03f,
                                                           neckFront.Z * fwdOff + torsoLR.Z * lrOff - neckAxis.Z * 0.03f));
                            float prR = scale * (app.CollarStyle == CollarStyle.FlowerLei ? 0.095f : 0.062f);
                            int beadIdx = ci;
                            prims.Add(new Primitive
                            {
                                Depth = Math.Max(bPt.Depth, dChNk) + 0.030f,
                                DrawBorder = (c, b) =>
                                {
                                    using (var wb = new SolidBrush(Color.White))
                                        c.FillEllipse(wb, bPt.Sx - (prR + b * 0.55f), bPt.Sy - (prR + b * 0.55f), (prR + b * 0.55f) * 2f, (prR + b * 0.55f) * 2f);
                                },
                                DrawFill = c =>
                                {
                                    if (app.CollarStyle == CollarStyle.PearlNecklace)
                                    {
                                        using (var pb = new SolidBrush(app.CollarColor))
                                        using (var gl = new SolidBrush(Color.FromArgb(215, 255, 255, 255)))
                                        {
                                            c.FillEllipse(pb, bPt.Sx - prR, bPt.Sy - prR, prR * 2f, prR * 2f);
                                            c.FillEllipse(gl, bPt.Sx - prR * 0.48f, bPt.Sy - prR * 0.52f, prR * 0.42f, prR * 0.42f);
                                        }
                                    }
                                    else
                                    {
                                        Color petalCol = beadIdx % 2 == 0 ? app.CollarColor : BlendColor(app.CollarColor, Color.White, 0.45f);
                                        using (var fb = new SolidBrush(petalCol))
                                        using (var ctr = new SolidBrush(Color.FromArgb(248, 212, 64)))
                                        {
                                            for (int k = 0; k < 5; k++)
                                            {
                                                float a = k * (float)(Math.PI * 2.0 / 5.0);
                                                c.FillEllipse(fb, bPt.Sx + (float)Math.Cos(a) * prR * 0.52f - prR * 0.44f, bPt.Sy + (float)Math.Sin(a) * prR * 0.52f - prR * 0.44f, prR * 0.88f, prR * 0.88f);
                                            }
                                            c.FillEllipse(ctr, bPt.Sx - prR * 0.34f, bPt.Sy - prR * 0.34f, prR * 0.68f, prR * 0.68f);
                                        }
                                    }
                                }
                            });
                        }
                    }
                    else
                    {
                        prims.Add(new Primitive
                        {
                            Depth = (colL.Depth + colFront.Depth) * 0.5f + 0.025f,
                            DrawBorder = (c, b) => DrawCapsule(c, colL, colFront, bandR + b * 0.65f, bandR + b * 0.65f, Color.White),
                            DrawFill = c => DrawCapsule(c, colL, colFront, bandR, bandR, app.CollarColor)
                        });
                        prims.Add(new Primitive
                        {
                            Depth = (colFront.Depth + colR.Depth) * 0.5f + 0.025f,
                            DrawBorder = (c, b) => DrawCapsule(c, colFront, colR, bandR + b * 0.65f, bandR + b * 0.65f, Color.White),
                            DrawFill = c => DrawCapsule(c, colFront, colR, bandR, bandR, app.CollarColor)
                        });
                    }

                    if (colFront.Depth >= colBack.Depth - 0.14f)
                    {
                        float fDepth = Math.Max(colFront.Depth, dChNk) + 0.034f;
                        if (app.CollarStyle == CollarStyle.Studded)
                        {
                            prims.Add(new Primitive
                            {
                                Depth = fDepth,
                                DrawBorder = (c, b) => { },
                                DrawFill = c =>
                                {
                                    using (var stBr = new SolidBrush(Color.FromArgb(245, 246, 250)))
                                    {
                                        float sr = scale * 0.032f;
                                        c.FillEllipse(stBr, colFront.Sx - sr, colFront.Sy - sr, sr * 2f, sr * 2f);
                                        c.FillEllipse(stBr, Lerp(colL.Sx, colFront.Sx, 0.5f) - sr * 0.8f, Lerp(colL.Sy, colFront.Sy, 0.5f) - sr * 0.8f, sr * 1.6f, sr * 1.6f);
                                        c.FillEllipse(stBr, Lerp(colR.Sx, colFront.Sx, 0.5f) - sr * 0.8f, Lerp(colR.Sy, colFront.Sy, 0.5f) - sr * 0.8f, sr * 1.6f, sr * 1.6f);
                                    }
                                }
                            });
                        }
                        else if (app.CollarStyle == CollarStyle.RibbonBow)
                        {
                            float bw = scale * 0.15f, bh = scale * 0.095f;
                            PointF[] lw = { new PointF(colFront.Sx, colFront.Sy), new PointF(colFront.Sx - bw, colFront.Sy - bh), new PointF(colFront.Sx - bw, colFront.Sy + bh) };
                            PointF[] rw = { new PointF(colFront.Sx, colFront.Sy), new PointF(colFront.Sx + bw, colFront.Sy - bh), new PointF(colFront.Sx + bw, colFront.Sy + bh) };
                            prims.Add(new Primitive
                            {
                                Depth = fDepth,
                                DrawBorder = (c, b) =>
                                {
                                    using (var wp = new Pen(Color.White, b * 1.5f) { LineJoin = LineJoin.Round })
                                    {
                                        c.DrawPolygon(wp, lw);
                                        c.DrawPolygon(wp, rw);
                                    }
                                },
                                DrawFill = c =>
                                {
                                    using (var br = new SolidBrush(app.CollarColor))
                                    using (var pen = new Pen(ContrastStroke(app.CollarColor), Math.Max(1.2f, scale * 0.028f)))
                                    {
                                        c.FillPolygon(br, lw); c.DrawPolygon(pen, lw);
                                        c.FillPolygon(br, rw); c.DrawPolygon(pen, rw);
                                        c.FillEllipse(br, colFront.Sx - scale * 0.048f, colFront.Sy - scale * 0.048f, scale * 0.096f, scale * 0.096f);
                                    }
                                }
                            });
                        }
                        else if (app.CollarStyle == CollarStyle.CozyScarf)
                        {
                            var tailEnd = P(colBase + new Vec3(neckFront.X * 0.34f - neckAxis.X * 0.30f + torsoLR.X * 0.10f,
                                                               neckFront.Y * 0.34f - neckAxis.Y * 0.30f + torsoLR.Y * 0.10f,
                                                               neckFront.Z * 0.34f - neckAxis.Z * 0.30f + torsoLR.Z * 0.10f));
                            prims.Add(new Primitive
                            {
                                Depth = fDepth,
                                DrawBorder = (c, b) => DrawCapsule(c, colFront, tailEnd, bandR * 0.9f + b * 0.65f, bandR * 0.72f + b * 0.65f, Color.White),
                                DrawFill = c => DrawCapsule(c, colFront, tailEnd, bandR * 0.9f, bandR * 0.72f, AdjustBrightness(app.CollarColor, 0.88f))
                            });
                        }
                        else if (app.CollarStyle == CollarStyle.Necktie)
                        {
                            var tieEnd = P(colBase + new Vec3(neckFront.X * 0.32f - neckAxis.X * 0.38f, neckFront.Y * 0.32f - neckAxis.Y * 0.38f, neckFront.Z * 0.32f - neckAxis.Z * 0.38f));
                            float tdx = tieEnd.Sx - colFront.Sx, tdy = tieEnd.Sy - colFront.Sy;
                            float tlen = (float)Math.Sqrt(tdx * tdx + tdy * tdy) + 0.001f;
                            float ux = tdx / tlen, uy = tdy / tlen;
                            float nx = -uy, ny = ux;
                            float tw = scale * 0.085f;
                            PointF[] tiePts =
                            {
                                new PointF(colFront.Sx, colFront.Sy),
                                new PointF(Lerp(colFront.Sx, tieEnd.Sx, 0.70f) - nx * tw, Lerp(colFront.Sy, tieEnd.Sy, 0.70f) - ny * tw),
                                new PointF(tieEnd.Sx + ux * scale * 0.04f, tieEnd.Sy + uy * scale * 0.04f),
                                new PointF(Lerp(colFront.Sx, tieEnd.Sx, 0.70f) + nx * tw, Lerp(colFront.Sy, tieEnd.Sy, 0.70f) + ny * tw)
                            };
                            prims.Add(new Primitive
                            {
                                Depth = fDepth,
                                DrawBorder = (c, b) =>
                                {
                                    using (var wp = new Pen(Color.White, b * 1.4f) { LineJoin = LineJoin.Round })
                                    using (var wb = new SolidBrush(Color.White))
                                    { c.FillPolygon(wb, tiePts); c.DrawPolygon(wp, tiePts); }
                                },
                                DrawFill = c =>
                                {
                                    using (var br = new SolidBrush(app.CollarColor))
                                    using (var stPen = new Pen(BlendColor(app.CollarColor, Color.White, 0.55f), Math.Max(1.2f, scale * 0.025f)))
                                    {
                                        c.FillPolygon(br, tiePts);
                                        c.DrawLine(stPen, Lerp(colFront.Sx, tieEnd.Sx, 0.4f) - nx * tw * 0.5f, Lerp(colFront.Sy, tieEnd.Sy, 0.4f) - ny * tw * 0.5f,
                                            Lerp(colFront.Sx, tieEnd.Sx, 0.55f) + nx * tw * 0.6f, Lerp(colFront.Sy, tieEnd.Sy, 0.55f) + ny * tw * 0.6f);
                                    }
                                }
                            });
                        }
                    }
                }

                if (app.BellStyle != BellStyle.None && colFront.Depth >= colBack.Depth - 0.14f)
                {
                    var bellPos = P(colBase + new Vec3(neckFront.X * 0.34f - neckAxis.X * 0.16f, neckFront.Y * 0.34f - neckAxis.Y * 0.16f, neckFront.Z * 0.34f - neckAxis.Z * 0.16f));
                    float br = scale * 0.105f;
                    prims.Add(new Primitive
                    {
                        Depth = Math.Max(colFront.Depth, dChNk) + 0.042f,
                        DrawBorder = (c, b) =>
                        {
                            using (var wb = new SolidBrush(Color.White))
                                c.FillEllipse(wb, bellPos.Sx - (br + b * 0.6f), bellPos.Sy - (br + b * 0.6f), (br + b * 0.6f) * 2f, (br + b * 0.6f) * 2f);
                        },
                        DrawFill = c =>
                        {
                            if (app.BellStyle == BellStyle.GoldBell)
                            {
                                using (var bBr = new SolidBrush(app.BellColor))
                                using (var rim = new Pen(ContrastStroke(app.BellColor), Math.Max(1.2f, scale * 0.026f)))
                                using (var gl = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
                                using (var dark = new SolidBrush(Color.FromArgb(55, 38, 12)))
                                {
                                    c.FillEllipse(bBr, bellPos.Sx - br, bellPos.Sy - br, br * 2f, br * 2f);
                                    c.DrawEllipse(rim, bellPos.Sx - br, bellPos.Sy - br, br * 2f, br * 2f);
                                    c.FillEllipse(gl, bellPos.Sx - br * 0.48f, bellPos.Sy - br * 0.56f, br * 0.45f, br * 0.35f);
                                    c.FillEllipse(dark, bellPos.Sx - br * 0.22f, bellPos.Sy + br * 0.25f, br * 0.44f, br * 0.38f);
                                }
                            }
                            else if (app.BellStyle == BellStyle.HeartTag)
                            {
                                float hs = br * 1.15f;
                                using (var hb = new SolidBrush(app.BellColor))
                                using (var path = new GraphicsPath())
                                {
                                    path.AddBezier(bellPos.Sx, bellPos.Sy + hs * 0.8f, bellPos.Sx - hs * 1.15f, bellPos.Sy - hs * 0.05f, bellPos.Sx - hs * 0.55f, bellPos.Sy - hs * 0.9f, bellPos.Sx, bellPos.Sy - hs * 0.22f);
                                    path.AddBezier(bellPos.Sx, bellPos.Sy - hs * 0.22f, bellPos.Sx + hs * 0.55f, bellPos.Sy - hs * 0.9f, bellPos.Sx + hs * 1.15f, bellPos.Sy - hs * 0.05f, bellPos.Sx, bellPos.Sy + hs * 0.8f);
                                    c.FillPath(hb, path);
                                }
                            }
                            else if (app.BellStyle == BellStyle.SushiCharm)
                            {
                                using (var rice = new SolidBrush(Color.FromArgb(250, 250, 252)))
                                using (var salmon = new SolidBrush(app.BellColor))
                                using (var nori = new SolidBrush(Color.FromArgb(30, 32, 36)))
                                {
                                    c.FillEllipse(rice, bellPos.Sx - br * 1.15f, bellPos.Sy - br * 0.55f, br * 2.3f, br * 1.3f);
                                    c.FillEllipse(salmon, bellPos.Sx - br * 1.10f, bellPos.Sy - br * 0.85f, br * 2.2f, br * 0.95f);
                                    c.FillRectangle(nori, bellPos.Sx - br * 0.25f, bellPos.Sy - br * 0.85f, br * 0.5f, br * 1.55f);
                                }
                            }
                            else if (app.BellStyle == BellStyle.FishTag)
                            {
                                using (var fb = new SolidBrush(app.BellColor))
                                using (var eye = new SolidBrush(Color.White))
                                {
                                    PointF[] fin = { new PointF(bellPos.Sx - br * 0.7f, bellPos.Sy), new PointF(bellPos.Sx - br * 1.45f, bellPos.Sy - br * 0.65f), new PointF(bellPos.Sx - br * 1.45f, bellPos.Sy + br * 0.65f) };
                                    c.FillPolygon(fb, fin);
                                    c.FillEllipse(fb, bellPos.Sx - br * 0.95f, bellPos.Sy - br * 0.68f, br * 2.1f, br * 1.36f);
                                    c.FillEllipse(eye, bellPos.Sx + br * 0.48f, bellPos.Sy - br * 0.22f, br * 0.28f, br * 0.28f);
                                }
                            }
                            else if (app.BellStyle == BellStyle.CloverTag)
                            {
                                using (var cb = new SolidBrush(app.BellColor))
                                using (var pen = new Pen(AdjustBrightness(app.BellColor, 0.75f), Math.Max(1.2f, scale * 0.025f)))
                                {
                                    for (int k = 0; k < 4; k++)
                                    {
                                        float a = k * (float)(Math.PI * 0.5) + (float)(Math.PI * 0.25);
                                        float lx = bellPos.Sx + (float)Math.Cos(a) * br * 0.52f;
                                        float ly = bellPos.Sy + (float)Math.Sin(a) * br * 0.52f;
                                        c.FillEllipse(cb, lx - br * 0.56f, ly - br * 0.56f, br * 1.12f, br * 1.12f);
                                    }
                                    c.DrawLine(pen, bellPos.Sx, bellPos.Sy + br * 0.4f, bellPos.Sx + br * 0.2f, bellPos.Sy + br * 1.25f);
                                }
                            }
                            else
                            {
                                var pts = new PointF[10];
                                for (int k = 0; k < 10; k++)
                                {
                                    float rr = (k % 2 == 0) ? br * 1.25f : br * 0.52f;
                                    float a = k * (float)(Math.PI / 5.0) - (float)(Math.PI / 2.0);
                                    pts[k] = new PointF(bellPos.Sx + (float)Math.Cos(a) * rr, bellPos.Sy + (float)Math.Sin(a) * rr);
                                }
                                using (var sb = new SolidBrush(app.BellColor))
                                    c.FillPolygon(sb, pts);
                            }
                        }
                    });
                }
            }

            // Ears integrated into Head dome
            Color earColL = furMain;
            Color earColR = furMain;
            if (app.Pattern == CoatPattern.SiamesePoint) { earColL = furSec; earColR = furSec; }
            else if (app.Pattern == CoatPattern.Calico || app.Pattern == CoatPattern.Tortoiseshell) { earColL = furSec; earColR = furPatch; }
            else if (app.Pattern == CoatPattern.CowSpots) { earColL = furSec; }

            float earW = scale * (pose.BallTuck > 0.5f ? 0.16f : (app.EarStyle == EarStyle.LargeFlared ? 0.26f : (app.EarStyle == EarStyle.Folded ? 0.24f : 0.22f)));
            prims.Add(new Primitive
            {
                Depth = (eLB.Depth + eLT.Depth) * 0.5f,
                DrawBorder = (c, b) => DrawRoundedEar(c, hd, eLB, eLT, earW, b, Color.White),
                DrawFill = c =>
                {
                    DrawRoundedEar(c, hd, eLB, eLT, earW, 0f, earColL);
                    if (app.UseTipColors && pose.BallTuck < 0.5f)
                    {
                        var tipB = new Projected { Sx = Lerp(eLB.Sx, eLT.Sx, 0.54f), Sy = Lerp(eLB.Sy, eLT.Sy, 0.54f) };
                        DrawRoundedEar(c, tipB, tipB, eLT, earW * 0.44f, 0f, app.EarTipColor);
                    }
                    if (app.EarStyle == EarStyle.Tufted)
                    {
                        float ux = (eLT.Sx - hd.Sx), uy = (eLT.Sy - hd.Sy);
                        float ul = (float)Math.Sqrt(ux * ux + uy * uy) + 0.001f;
                        using (var pen = new Pen(furSec, Math.Max(1.4f, scale * 0.042f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            c.DrawLine(pen, eLT.Sx, eLT.Sy, eLT.Sx + (ux / ul) * scale * 0.14f, eLT.Sy + (uy / ul) * scale * 0.14f);
                    }
                    else if (app.EarStyle == EarStyle.LargeFlared || app.Pattern == CoatPattern.Solid)
                    {
                        Vec3 hFwd = CatRig.RotateY(new Vec3(1f, 0f, 0f), yaw + pose.HeadYaw);
                        if (hFwd.Z * CosP > -0.1f && app.EarStyle == EarStyle.LargeFlared)
                            DrawRoundedEar(c, hd, eLB, eLT, earW * 0.52f, -scale * 0.03f, app.NoseColor);
                    }
                }
            });
            prims.Add(new Primitive
            {
                Depth = (eRB.Depth + eRT.Depth) * 0.5f,
                DrawBorder = (c, b) => DrawRoundedEar(c, hd, eRB, eRT, earW, b, Color.White),
                DrawFill = c =>
                {
                    DrawRoundedEar(c, hd, eRB, eRT, earW, 0f, earColR);
                    if (app.UseTipColors && pose.BallTuck < 0.5f)
                    {
                        var tipB = new Projected { Sx = Lerp(eRB.Sx, eRT.Sx, 0.54f), Sy = Lerp(eRB.Sy, eRT.Sy, 0.54f) };
                        DrawRoundedEar(c, tipB, tipB, eRT, earW * 0.44f, 0f, app.EarTipColor);
                    }
                    if (app.EarStyle == EarStyle.Tufted)
                    {
                        float ux = (eRT.Sx - hd.Sx), uy = (eRT.Sy - hd.Sy);
                        float ul = (float)Math.Sqrt(ux * ux + uy * uy) + 0.001f;
                        using (var pen = new Pen(furSec, Math.Max(1.4f, scale * 0.042f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            c.DrawLine(pen, eRT.Sx, eRT.Sy, eRT.Sx + (ux / ul) * scale * 0.14f, eRT.Sy + (uy / ul) * scale * 0.14f);
                    }
                    else if (app.EarStyle == EarStyle.LargeFlared)
                    {
                        Vec3 hFwd = CatRig.RotateY(new Vec3(1f, 0f, 0f), yaw + pose.HeadYaw);
                        if (hFwd.Z * CosP > -0.1f)
                            DrawRoundedEar(c, hd, eRB, eRT, earW * 0.52f, -scale * 0.03f, app.NoseColor);
                    }
                }
            });

            // Rounded Dome Head
            float headScaleMod = app.EarStyle == EarStyle.LargeFlared ? 0.94f : (app.EarStyle == EarStyle.Tufted ? 1.04f : 1.0f);
            float headRx = scale * (pose.BallTuck > 0.5f ? 0.50f : 0.49f) * headScaleMod;
            float headRy = scale * (pose.BallTuck > 0.5f ? 0.48f : 0.45f) * headScaleMod;
            prims.Add(new Primitive
            {
                Depth = hd.Depth + 0.06f,
                DrawBorder = (c, b) =>
                {
                    using (var br = new SolidBrush(Color.White))
                        c.FillEllipse(br, hd.Sx - (headRx + b), hd.Sy - (headRy + b), (headRx + b) * 2f, (headRy + b) * 2f);
                },
                DrawFill = c =>
                {
                    using (var br = new SolidBrush(furMain))
                        c.FillEllipse(br, hd.Sx - headRx, hd.Sy - headRy, headRx * 2f, headRy * 2f);

                    Vec3 headForward = CatRig.RotateY(new Vec3(1f, 0f, 0f), yaw + pose.HeadYaw);
                    float facingCam = headForward.Z * CosP + (pose.HeadPitch * 0.5f) * SinP;

                    if (app.Pattern == CoatPattern.SiamesePoint && facingCam > -0.35f)
                    {
                        var maskP = P(pose.Head + new Vec3(0.32f, -0.06f, 0f));
                        using (var mbr = new SolidBrush(Color.FromArgb(225, furSec)))
                            c.FillEllipse(mbr, maskP.Sx - headRx * 0.62f, maskP.Sy - headRy * 0.52f, headRx * 1.24f, headRy * 1.04f);
                    }
                    else if (app.Pattern == CoatPattern.Tuxedo && facingCam > -0.15f)
                    {
                        var muz = P(pose.Head + new Vec3(0.38f, -0.19f, 0f));
                        using (var wbr = new SolidBrush(furSec))
                            c.FillEllipse(wbr, muz.Sx - headRx * 0.46f, muz.Sy - headRy * 0.28f, headRx * 0.92f, headRy * 0.56f);
                    }
                    else if (app.Pattern == CoatPattern.Calico || app.Pattern == CoatPattern.CowSpots || app.Pattern == CoatPattern.Tortoiseshell)
                    {
                        var pTop = P(pose.Head + new Vec3(0.08f, 0.26f, -0.22f));
                        using (var cbr = new SolidBrush(furSec))
                            c.FillEllipse(cbr, pTop.Sx - headRx * 0.44f, pTop.Sy - headRy * 0.34f, headRx * 0.88f, headRy * 0.68f);
                        if (app.Pattern == CoatPattern.Tortoiseshell)
                        {
                            var pTop2 = P(pose.Head + new Vec3(0.12f, 0.18f, 0.20f));
                            using (var cbr2 = new SolidBrush(furPatch))
                                c.FillEllipse(cbr2, pTop2.Sx - headRx * 0.30f, pTop2.Sy - headRy * 0.25f, headRx * 0.60f, headRy * 0.50f);
                        }
                    }

                    if (app.Pattern == CoatPattern.Tabby || app.Pattern == CoatPattern.BengalSpots || app.Pattern == CoatPattern.Rosettes)
                    {
                        // Crown/forehead tabby stripes (also slightly visible from above/behind!)
                        var browP = P(pose.Head + new Vec3(0.16f, 0.28f, 0f));
                        using (var pen = new Pen(furSec, Math.Max(1.4f, scale * 0.045f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        {
                            for (int off = -1; off <= 1; off++)
                            {
                                float topH = off == 0 ? 0.13f : 0.09f;
                                c.DrawLine(pen, browP.Sx + off * scale * 0.085f, browP.Sy - scale * topH,
                                    browP.Sx + off * scale * 0.075f, browP.Sy + scale * 0.05f);
                            }
                        }
                        if (facingCam > 0.05f)
                        {
                            var cheekL = P(pose.Head + new Vec3(0.20f, -0.08f, -0.38f));
                            var cheekR = P(pose.Head + new Vec3(0.20f, -0.08f, 0.38f));
                            using (var pen = new Pen(furSec, Math.Max(1.1f, scale * 0.032f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            {
                                c.DrawLine(pen, cheekL.Sx - scale * 0.06f, cheekL.Sy - scale * 0.02f, cheekL.Sx + scale * 0.04f, cheekL.Sy);
                                c.DrawLine(pen, cheekL.Sx - scale * 0.05f, cheekL.Sy + scale * 0.05f, cheekL.Sx + scale * 0.04f, cheekL.Sy + scale * 0.05f);
                                c.DrawLine(pen, cheekR.Sx - scale * 0.04f, cheekR.Sy, cheekR.Sx + scale * 0.06f, cheekR.Sy - scale * 0.02f);
                                c.DrawLine(pen, cheekR.Sx - scale * 0.04f, cheekR.Sy + scale * 0.05f, cheekR.Sx + scale * 0.05f, cheekR.Sy + scale * 0.05f);
                            }
                        }
                    }
                    else if (app.Pattern == CoatPattern.SphynxSkin && facingCam > -0.35f)
                    {
                        var browP = P(pose.Head + new Vec3(0.22f, 0.24f, 0f));
                        using (var pen = new Pen(Color.FromArgb(145, furSec), Math.Max(1f, scale * 0.028f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        {
                            c.DrawLine(pen, browP.Sx - scale * 0.12f, browP.Sy - scale * 0.02f, browP.Sx + scale * 0.12f, browP.Sy - scale * 0.02f);
                            c.DrawLine(pen, browP.Sx - scale * 0.09f, browP.Sy + scale * 0.04f, browP.Sx + scale * 0.09f, browP.Sy + scale * 0.04f);
                        }
                    }
                    else if (isDarkCoat && facingCam > -0.4f)
                    {
                        using (var pen = new Pen(furRim, Math.Max(1f, scale * 0.022f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            c.DrawArc(pen, hd.Sx - headRx * 0.85f, hd.Sy - headRy * 0.65f, headRx * 1.70f, headRy * 1.50f, 25f, 110f);
                    }

                    // Eyes
                    Color arcEyeColor = isDarkCoat ? app.EyeColor : AdjustBrightness(app.EyeColor, 0.62f);
                    if (app.UseEyeRim && (app.EyeColor.R + app.EyeColor.G + app.EyeColor.B) / 3 < 70)
                        arcEyeColor = Color.FromArgb(86, 40, 14);

                    Action<Vec3> drawEye = localOffset =>
                    {
                        Vec3 eyeWorld = pose.Head + localOffset;
                        Vec3 eyeNorm = CatRig.RotateY(new Vec3(0.88f, 0f, localOffset.Z * 1.25f), yaw + pose.HeadYaw);
                        float eyeDot = eyeNorm.Z * CosP + eyeNorm.Y * SinP;
                        if (eyeDot < 0.02f) return;

                        var ep = P(eyeWorld);
                        float squashX = Math.Max(0.42f, Math.Min(1f, 0.44f + eyeDot * 0.66f));
                        float er = scale * 0.114f;

                        if (pose.Eyes == EyeMode.Open)
                        {
                            if (app.UseEyeRim)
                            {
                                using (var rim = new SolidBrush(app.EyeRimColor))
                                    c.FillEllipse(rim, ep.Sx - er * 1.06f * squashX, ep.Sy - er * 1.08f, er * 2.12f * squashX, er * 2.16f);
                                using (var iris = new SolidBrush(app.EyeColor))
                                    c.FillEllipse(iris, ep.Sx - er * 0.86f * squashX, ep.Sy - er * 0.88f, er * 1.72f * squashX, er * 1.76f);
                                if ((app.EyeColor.R + app.EyeColor.G + app.EyeColor.B) / 3 > 70)
                                {
                                    using (var pup = new SolidBrush(Color.FromArgb(16, 16, 18)))
                                        c.FillEllipse(pup, ep.Sx - er * 0.45f * squashX, ep.Sy - er * 0.52f, er * 0.90f * squashX, er * 1.04f);
                                }
                            }
                            else
                            {
                                using (var iris = new SolidBrush(app.EyeColor))
                                    c.FillEllipse(iris, ep.Sx - er * squashX, ep.Sy - er, er * 2f * squashX, er * 2f);
                                using (var pup = new SolidBrush(Color.FromArgb(14, 14, 16)))
                                    c.FillEllipse(pup, ep.Sx - er * 0.56f * squashX, ep.Sy - er * 0.56f, er * 1.12f * squashX, er * 1.12f);
                            }
                            // Subtle specular sparkle when eyes are open
                            using (var glint = new SolidBrush(Color.FromArgb(205, 255, 255, 255)))
                                c.FillEllipse(glint, ep.Sx - er * 0.42f * squashX, ep.Sy - er * 0.48f, er * 0.34f * squashX, er * 0.34f);
                        }
                        else if (pose.Eyes == EyeMode.Happy)
                        {
                            using (var pen = new Pen(arcEyeColor, Math.Max(2f, scale * 0.044f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            {
                                float rx = er * 0.88f * squashX, ry = er * 0.88f;
                                c.DrawArc(pen, ep.Sx - rx, ep.Sy + er * 0.25f - ry, rx * 2f, ry * 2f, 205f, 130f);
                            }
                        }
                        else if (pose.Eyes == EyeMode.Sleep || pose.Eyes == EyeMode.Blink)
                        {
                            using (var pen = new Pen(arcEyeColor, Math.Max(2f, scale * 0.044f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            {
                                float rx = er * 0.84f * squashX, ry = er * 0.84f;
                                c.DrawArc(pen, ep.Sx - rx, ep.Sy - er * 0.14f - ry, rx * 2f, ry * 2f, 25f, 130f);
                            }
                        }
                        else
                        {
                            using (var pen = new Pen(arcEyeColor, Math.Max(2f, scale * 0.044f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                                c.DrawLine(pen, ep.Sx - er * 0.72f * squashX, ep.Sy - er * 0.08f, ep.Sx + er * 0.72f * squashX, ep.Sy + er * 0.04f);
                        }
                    };

                    drawEye(new Vec3(0.37f, -0.05f, -0.20f));
                    drawEye(new Vec3(0.37f, -0.05f, 0.20f));

                    // Cute subtle kitty nose when facing viewer
                    if (facingCam > 0.10f)
                    {
                        var np = P(pose.Head + new Vec3(0.45f, -0.11f, 0f));
                        float nr = scale * 0.042f;
                        using (var nbr = new SolidBrush(app.NoseColor))
                            c.FillEllipse(nbr, np.Sx - nr * 1.1f, np.Sy - nr * 0.7f, nr * 2.2f, nr * 1.4f);
                    }

                    // Round glasses & Monocle overlay over eyes
                    if ((app.HatStyle == HatStyle.RoundGlasses || app.HatStyle == HatStyle.Monocle) && facingCam > -0.05f)
                    {
                        var el = P(pose.Head + new Vec3(0.38f, -0.05f, -0.20f));
                        var erp = P(pose.Head + new Vec3(0.38f, -0.05f, 0.20f));
                        float squashX = Clamp01(0.44f + facingCam * 0.66f);
                        if (squashX < 0.45f) squashX = 0.45f;
                        float gr = scale * 0.128f;
                        float grX = gr * squashX;
                        using (var gpen = new Pen(app.HatColor, Math.Max(1.6f, scale * 0.040f)))
                        {
                            if (app.HatStyle == HatStyle.Monocle)
                            {
                                c.DrawEllipse(gpen, erp.Sx - grX, erp.Sy - gr, grX * 2f, gr * 2f);
                                var chainEnd = P(pose.Head + new Vec3(0.24f, -0.28f, 0.34f));
                                using (var chainPen = new Pen(app.HatColor, Math.Max(1.1f, scale * 0.022f)) { DashStyle = DashStyle.Dot })
                                    c.DrawBezier(chainPen, erp.Sx + grX * 0.8f, erp.Sy + gr * 0.5f, erp.Sx + scale * 0.06f, erp.Sy + scale * 0.16f, chainEnd.Sx, chainEnd.Sy, chainEnd.Sx, chainEnd.Sy + scale * 0.08f);
                            }
                            else
                            {
                                c.DrawEllipse(gpen, el.Sx - grX, el.Sy - gr, grX * 2f, gr * 2f);
                                c.DrawEllipse(gpen, erp.Sx - grX, erp.Sy - gr, grX * 2f, gr * 2f);
                                float spanX = erp.Sx - el.Sx;
                                if (Math.Abs(spanX) > grX * 1.8f)
                                {
                                    float dir = spanX >= 0f ? 1f : -1f;
                                    c.DrawLine(gpen, el.Sx + dir * grX * 0.85f, el.Sy, erp.Sx - dir * grX * 0.85f, erp.Sy);
                                }
                            }
                        }
                    }

                    // Open Meow mouth
                    if (pose.MouthOpen > 0.05f && facingCam > -0.25f)
                    {
                        var mp = P(pose.Head + new Vec3(0.42f, -0.17f, 0f));
                        float mr = scale * 0.078f * pose.MouthOpen;
                        using (var br = new SolidBrush(Color.FromArgb(217, 72, 92)))
                            c.FillEllipse(br, mp.Sx - mr * 0.9f, mp.Sy - mr * 1.15f, mr * 1.8f, mr * 2.3f);
                        using (var br2 = new SolidBrush(Color.FromArgb(247, 138, 152)))
                            c.FillEllipse(br2, mp.Sx - mr * 0.55f, mp.Sy + mr * 0.1f, mr * 1.1f, mr * 0.85f);
                    }

                    // Loading dots on forehead
                    if (pose.LoadingPhase >= 0f && facingCam > -0.3f)
                    {
                        var lp = P(pose.Head + new Vec3(0.34f, 0.21f, 0f));
                        float ringR = scale * 0.095f;
                        float dotR = scale * 0.024f;
                        for (int i = 0; i < 8; i++)
                        {
                            float ang = (i / 8f) * (float)(Math.PI * 2.0) + pose.LoadingPhase * (float)(Math.PI * 2.0);
                            float fade = ((i / 8f + 1f - pose.LoadingPhase) % 1f + 1f) % 1f;
                            int al = (int)(65 + fade * 190);
                            using (var br = new SolidBrush(Color.FromArgb(al, 255, 250, 236)))
                                c.FillEllipse(br, lp.Sx + (float)Math.Cos(ang) * ringR - dotR, lp.Sy + (float)Math.Sin(ang) * ringR - dotR, dotR * 2f, dotR * 2f);
                        }
                    }
                }
            });

            // Head accessories (Bow, Crown, Beret, Flower Clip, WitchHat, Halo, Headphones, Santa/Pumpkin/Straw/Bunny)
            if (app.HatStyle != HatStyle.None && app.HatStyle != HatStyle.RoundGlasses && app.HatStyle != HatStyle.Monocle && pose.BallTuck < 0.5f)
            {
                var hdTopRef = PH(new Vec3(0f, 0.5f, 0f));
                float tdx = hdTopRef.Sx - hd.Sx, tdy = hdTopRef.Sy - hd.Sy;
                float tlen = (float)Math.Sqrt(tdx * tdx + tdy * tdy);
                float hUx = tlen > 1f ? tdx / tlen : 0f;
                float hUy = tlen > 1f ? tdy / tlen : -1f;
                float hRx = -hUy, hRy = hUx;
                float rotDeg = (float)(Math.Atan2(hRy, hRx) * 180.0 / Math.PI);
                float crownDepth = Math.Max(hd.Depth, Math.Max(eLB.Depth, eRB.Depth)) + 0.085f;

                if (app.HatStyle == HatStyle.HeadBow)
                {
                    var hp = PH(new Vec3(0.06f, 0.44f, -0.22f));
                    float bw = scale * 0.18f, bh = scale * 0.10f;
                    PointF[] lw = { new PointF(hp.Sx, hp.Sy), new PointF(hp.Sx - hRx * bw + hUx * bh, hp.Sy - hRy * bw + hUy * bh), new PointF(hp.Sx - hRx * bw * 0.9f - hUx * bh, hp.Sy - hRy * bw * 0.9f - hUy * bh) };
                    PointF[] rw = { new PointF(hp.Sx, hp.Sy), new PointF(hp.Sx + hRx * bw + hUx * bh, hp.Sy + hRy * bw + hUy * bh), new PointF(hp.Sx + hRx * bw * 0.9f - hUx * bh, hp.Sy + hRy * bw * 0.9f - hUy * bh) };
                    prims.Add(new Primitive
                    {
                        Depth = Math.Max(hd.Depth + 0.08f, hp.Depth + 0.04f),
                        DrawBorder = (c, b) => { using (var wp = new Pen(Color.White, b * 1.8f) { LineJoin = LineJoin.Round }) { c.DrawPolygon(wp, lw); c.DrawPolygon(wp, rw); } },
                        DrawFill = c =>
                        {
                            using (var br = new SolidBrush(app.HatColor))
                            using (var br2 = new SolidBrush(BlendColor(app.HatColor, Color.White, 0.35f)))
                            { c.FillPolygon(br, lw); c.FillPolygon(br, rw); c.FillEllipse(br2, hp.Sx - scale * 0.05f, hp.Sy - scale * 0.05f, scale * 0.10f, scale * 0.10f); }
                        }
                    });
                }
                else if (app.HatStyle == HatStyle.TinyCrown)
                {
                    var cp = PH(new Vec3(0.02f, 0.45f, 0f));
                    float cw = scale * 0.21f, chH = scale * 0.20f;
                    PointF[] cPts =
                    {
                        new PointF(cp.Sx - hRx * cw - hUx * chH * 0.32f, cp.Sy - hRy * cw - hUy * chH * 0.32f),
                        new PointF(cp.Sx - hRx * cw * 1.05f + hUx * chH * 0.52f, cp.Sy - hRy * cw * 1.05f + hUy * chH * 0.52f),
                        new PointF(cp.Sx - hRx * cw * 0.42f + hUx * chH * 0.10f, cp.Sy - hRy * cw * 0.42f + hUy * chH * 0.10f),
                        new PointF(cp.Sx + hUx * chH * 0.78f, cp.Sy + hUy * chH * 0.78f),
                        new PointF(cp.Sx + hRx * cw * 0.42f + hUx * chH * 0.10f, cp.Sy + hRy * cw * 0.42f + hUy * chH * 0.10f),
                        new PointF(cp.Sx + hRx * cw * 1.05f + hUx * chH * 0.52f, cp.Sy + hRy * cw * 1.05f + hUy * chH * 0.52f),
                        new PointF(cp.Sx + hRx * cw - hUx * chH * 0.32f, cp.Sy + hRy * cw - hUy * chH * 0.32f)
                    };
                    prims.Add(new Primitive
                    {
                        Depth = Math.Max(crownDepth, cp.Depth + 0.04f),
                        DrawBorder = (c, b) => { using (var wb = new SolidBrush(Color.White)) using (var wp = new Pen(Color.White, b * 1.75f) { LineJoin = LineJoin.Round }) { c.FillPolygon(wb, cPts); c.DrawPolygon(wp, cPts); } },
                        DrawFill = c => { using (var br = new SolidBrush(app.HatColor)) using (var gem = new SolidBrush(Color.FromArgb(240, 72, 128))) { c.FillPolygon(br, cPts); c.FillEllipse(gem, cp.Sx - scale * 0.036f, cp.Sy - scale * 0.036f, scale * 0.072f, scale * 0.072f); } }
                    });
                }
                else if (app.HatStyle == HatStyle.Beret)
                {
                    var bp = PH(new Vec3(-0.02f, 0.43f, 0.06f));
                    float rx = scale * 0.32f, ry = scale * 0.15f;
                    prims.Add(new Primitive
                    {
                        Depth = Math.Max(crownDepth, bp.Depth + 0.04f),
                        DrawBorder = (c, b) => { var st = c.Save(); c.TranslateTransform(bp.Sx, bp.Sy); c.RotateTransform(rotDeg); using (var wb = new SolidBrush(Color.White)) c.FillEllipse(wb, -(rx + b), -(ry + b), (rx + b) * 2f, (ry + b) * 2f); c.Restore(st); },
                        DrawFill = c => { var st = c.Save(); c.TranslateTransform(bp.Sx, bp.Sy); c.RotateTransform(rotDeg); using (var br = new SolidBrush(app.HatColor)) using (var stem = new Pen(ContrastStroke(app.HatColor), Math.Max(1.6f, scale * 0.04f)) { StartCap = LineCap.Round, EndCap = LineCap.Round }) { c.FillEllipse(br, -rx, -ry, rx * 2f, ry * 2f); c.DrawLine(stem, 0f, -ry * 0.7f, scale * 0.04f, -ry * 1.25f); } c.Restore(st); }
                    });
                }
                else if (app.HatStyle == HatStyle.FlowerClip)
                {
                    var fp = PH(new Vec3(0.10f, 0.39f, -0.25f));
                    float prR = scale * 0.082f;
                    prims.Add(new Primitive
                    {
                        Depth = Math.Max(hd.Depth + 0.08f, fp.Depth + 0.04f),
                        DrawBorder = (c, b) => { using (var wb = new SolidBrush(Color.White)) c.FillEllipse(wb, fp.Sx - (prR * 2f + b), fp.Sy - (prR * 2f + b), (prR * 2f + b) * 2f, (prR * 2f + b) * 2f); },
                        DrawFill = c =>
                        {
                            using (var pBr = new SolidBrush(app.HatColor))
                            using (var ctr = new SolidBrush(Color.FromArgb(250, 212, 64)))
                            {
                                for (int k = 0; k < 5; k++)
                                {
                                    float a = k * (float)(Math.PI * 2.0 / 5.0);
                                    c.FillEllipse(pBr, fp.Sx + (float)Math.Cos(a) * prR * 0.95f - prR, fp.Sy + (float)Math.Sin(a) * prR * 0.95f - prR, prR * 2f, prR * 2f);
                                }
                                c.FillEllipse(ctr, fp.Sx - prR * 0.65f, fp.Sy - prR * 0.65f, prR * 1.3f, prR * 1.3f);
                            }
                        }
                    });
                }
                else if (app.HatStyle == HatStyle.WitchHat)
                {
                    var wp = PH(new Vec3(0.0f, 0.44f, 0f));
                    float brimRx = scale * 0.42f, brimRy = scale * 0.14f, cw = scale * 0.23f, cH = scale * 0.48f;
                    PointF[] cone =
                    {
                        new PointF(wp.Sx - hRx * cw, wp.Sy - hRy * cw),
                        new PointF(wp.Sx + hUx * cH + hRx * cw * 0.55f, wp.Sy + hUy * cH + hRy * cw * 0.55f),
                        new PointF(wp.Sx + hRx * cw, wp.Sy + hRy * cw)
                    };
                    prims.Add(new Primitive
                    {
                        Depth = Math.Max(crownDepth, wp.Depth + 0.04f),
                        DrawBorder = (c, b) =>
                        {
                            var st = c.Save(); c.TranslateTransform(wp.Sx, wp.Sy); c.RotateTransform(rotDeg);
                            using (var wb = new SolidBrush(Color.White)) c.FillEllipse(wb, -(brimRx + b), -(brimRy + b), (brimRx + b) * 2f, (brimRy + b) * 2f);
                            c.Restore(st);
                            using (var wpPen = new Pen(Color.White, b * 1.8f) { LineJoin = LineJoin.Round }) using (var wb = new SolidBrush(Color.White)) { c.FillPolygon(wb, cone); c.DrawPolygon(wpPen, cone); }
                        },
                        DrawFill = c =>
                        {
                            var st = c.Save(); c.TranslateTransform(wp.Sx, wp.Sy); c.RotateTransform(rotDeg);
                            using (var hbr = new SolidBrush(app.HatColor)) c.FillEllipse(hbr, -brimRx, -brimRy, brimRx * 2f, brimRy * 2f);
                            c.Restore(st);
                            using (var hbr = new SolidBrush(app.HatColor))
                            using (var band = new Pen(Color.FromArgb(245, 198, 62), Math.Max(1.8f, scale * 0.055f)))
                            {
                                c.FillPolygon(hbr, cone);
                                c.DrawLine(band, Lerp(cone[0].X, cone[1].X, 0.14f), Lerp(cone[0].Y, cone[1].Y, 0.14f), Lerp(cone[2].X, cone[1].X, 0.14f), Lerp(cone[2].Y, cone[1].Y, 0.14f));
                            }
                        }
                    });
                }
                else if (app.HatStyle == HatStyle.Halo)
                {
                    var haloP = PH(new Vec3(0.02f, 0.72f, 0f));
                    float rx = scale * 0.27f, ry = scale * 0.088f;
                    prims.Add(new Primitive
                    {
                        Depth = Math.Max(crownDepth, haloP.Depth + 0.04f),
                        DrawBorder = (c, b) =>
                        {
                            var st = c.Save(); c.TranslateTransform(haloP.Sx, haloP.Sy); c.RotateTransform(rotDeg);
                            using (var aura = new Pen(Color.FromArgb(145, 255, 246, 175), b * 2.2f)) c.DrawEllipse(aura, -rx, -ry, rx * 2f, ry * 2f);
                            c.Restore(st);
                        },
                        DrawFill = c =>
                        {
                            var st = c.Save(); c.TranslateTransform(haloP.Sx, haloP.Sy); c.RotateTransform(rotDeg);
                            using (var hp = new Pen(app.HatColor, Math.Max(2.2f, scale * 0.070f)))
                            using (var hi = new Pen(Color.FromArgb(230, 255, 252, 224), Math.Max(1.0f, scale * 0.026f)))
                            { c.DrawEllipse(hp, -rx, -ry, rx * 2f, ry * 2f); c.DrawEllipse(hi, -rx, -ry, rx * 2f, ry * 2f); }
                            c.Restore(st);
                        }
                    });
                }
                else if (app.HatStyle == HatStyle.Headphones)
                {
                    var cupL = PH(new Vec3(0.02f, 0.04f, -0.46f));
                    var cupR = PH(new Vec3(0.02f, 0.04f, 0.46f));
                    var archTop = PH(new Vec3(0.02f, 0.56f, 0f));
                    float cupRad = scale * 0.175f;
                    prims.Add(new Primitive
                    {
                        Depth = hd.Depth + 0.068f,
                        DrawBorder = (c, b) =>
                        {
                            using (var wp = new Pen(Color.White, scale * 0.08f + b * 1.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                                c.DrawCurve(wp, new[] { new PointF(cupL.Sx, cupL.Sy), new PointF(archTop.Sx, archTop.Sy), new PointF(cupR.Sx, cupR.Sy) }, 0.65f);
                        },
                        DrawFill = c =>
                        {
                            using (var bp = new Pen(app.HatColor, scale * 0.075f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                                c.DrawCurve(bp, new[] { new PointF(cupL.Sx, cupL.Sy), new PointF(archTop.Sx, archTop.Sy), new PointF(cupR.Sx, cupR.Sy) }, 0.65f);
                        }
                    });
                    foreach (var cupPt in new[] { cupL, cupR })
                    {
                        var cpt = cupPt;
                        prims.Add(new Primitive
                        {
                            Depth = cpt.Depth + 0.072f,
                            DrawBorder = (c, b) => { using (var wb = new SolidBrush(Color.White)) c.FillEllipse(wb, cpt.Sx - (cupRad + b), cpt.Sy - (cupRad + b), (cupRad + b) * 2f, (cupRad + b) * 2f); },
                            DrawFill = c =>
                            {
                                using (var br = new SolidBrush(app.HatColor))
                                using (var pad = new SolidBrush(BlendColor(app.HatColor, Color.White, 0.35f)))
                                {
                                    c.FillEllipse(br, cpt.Sx - cupRad, cpt.Sy - cupRad, cupRad * 2f, cupRad * 2f);
                                    c.FillEllipse(pad, cpt.Sx - cupRad * 0.56f, cpt.Sy - cupRad * 0.56f, cupRad * 1.12f, cupRad * 1.12f);
                                }
                            }
                        });
                    }
                }
                else if (app.HatStyle == HatStyle.SantaHat)
                {
                    var sp = PH(new Vec3(0.02f, 0.44f, 0f));
                    float bw = scale * 0.27f;
                    PointF tip = new PointF(sp.Sx + hUx * scale * 0.36f + hRx * scale * 0.28f, sp.Sy + hUy * scale * 0.36f + hRy * scale * 0.28f);
                    PointF[] cone = { new PointF(sp.Sx - hRx * bw, sp.Sy - hRy * bw), tip, new PointF(sp.Sx + hRx * bw, sp.Sy + hRy * bw) };
                    float cuffR = scale * 0.085f, pomR = scale * 0.088f;
                    prims.Add(new Primitive
                    {
                        Depth = Math.Max(crownDepth, sp.Depth + 0.04f),
                        DrawBorder = (c, b) =>
                        {
                            using (var wb = new SolidBrush(Color.White))
                            using (var wp = new Pen(Color.White, b * 1.8f) { LineJoin = LineJoin.Round })
                            {
                                c.FillPolygon(wb, cone); c.DrawPolygon(wp, cone);
                                DrawCapsule(c, new Projected { Sx = cone[0].X, Sy = cone[0].Y }, new Projected { Sx = cone[2].X, Sy = cone[2].Y }, cuffR + b, cuffR + b, Color.White);
                                c.FillEllipse(wb, tip.X - (pomR + b), tip.Y - (pomR + b), (pomR + b) * 2f, (pomR + b) * 2f);
                            }
                        },
                        DrawFill = c =>
                        {
                            using (var br = new SolidBrush(app.HatColor))
                            using (var white = new SolidBrush(Color.FromArgb(252, 252, 255)))
                            {
                                c.FillPolygon(br, cone);
                                DrawCapsule(c, new Projected { Sx = cone[0].X, Sy = cone[0].Y }, new Projected { Sx = cone[2].X, Sy = cone[2].Y }, cuffR, cuffR, Color.FromArgb(252, 252, 255));
                                c.FillEllipse(white, tip.X - pomR, tip.Y - pomR, pomR * 2f, pomR * 2f);
                            }
                        }
                    });
                }
                else if (app.HatStyle == HatStyle.PumpkinHat)
                {
                    var pp = PH(new Vec3(0.02f, 0.44f, 0f));
                    float rx = scale * 0.27f, ry = scale * 0.19f;
                    Color pCol = (app.HatColor.R > 220 && app.HatColor.G < 140) ? Color.FromArgb(236, 126, 38) : app.HatColor;
                    prims.Add(new Primitive
                    {
                        Depth = Math.Max(crownDepth, pp.Depth + 0.04f),
                        DrawBorder = (c, b) => { var st = c.Save(); c.TranslateTransform(pp.Sx, pp.Sy); c.RotateTransform(rotDeg); using (var wb = new SolidBrush(Color.White)) c.FillEllipse(wb, -(rx + b), -(ry + b), (rx + b) * 2f, (ry + b) * 2f); c.Restore(st); },
                        DrawFill = c =>
                        {
                            var st = c.Save(); c.TranslateTransform(pp.Sx, pp.Sy); c.RotateTransform(rotDeg);
                            using (var br = new SolidBrush(pCol))
                            using (var rib = new Pen(AdjustBrightness(pCol, 0.72f), Math.Max(1.3f, scale * 0.030f)))
                            using (var stem = new Pen(Color.FromArgb(72, 136, 56), Math.Max(2.2f, scale * 0.065f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            {
                                c.FillEllipse(br, -rx, -ry, rx * 2f, ry * 2f);
                                c.DrawEllipse(rib, -rx * 0.45f, -ry * 0.96f, rx * 0.90f, ry * 1.92f);
                                c.DrawLine(stem, 0f, -ry * 0.85f, scale * 0.05f, -ry * 1.45f);
                            }
                            c.Restore(st);
                        }
                    });
                }
                else if (app.HatStyle == HatStyle.StrawHat)
                {
                    var sp = PH(new Vec3(0.02f, 0.44f, 0f));
                    float brimRx = scale * 0.44f, brimRy = scale * 0.14f, crRx = scale * 0.28f, crRy = scale * 0.16f;
                    Color straw = BlendColor(app.HatColor, Color.FromArgb(242, 212, 132), 0.55f);
                    prims.Add(new Primitive
                    {
                        Depth = Math.Max(crownDepth, sp.Depth + 0.04f),
                        DrawBorder = (c, b) =>
                        {
                            var st = c.Save(); c.TranslateTransform(sp.Sx, sp.Sy); c.RotateTransform(rotDeg);
                            using (var wb = new SolidBrush(Color.White))
                            { c.FillEllipse(wb, -(brimRx + b), -(brimRy + b), (brimRx + b) * 2f, (brimRy + b) * 2f); c.FillEllipse(wb, -(crRx + b), -crRy * 1.6f - b, (crRx + b) * 2f, (crRy + b) * 2f); }
                            c.Restore(st);
                        },
                        DrawFill = c =>
                        {
                            var st = c.Save(); c.TranslateTransform(sp.Sx, sp.Sy); c.RotateTransform(rotDeg);
                            using (var sBr = new SolidBrush(straw))
                            using (var band = new Pen(app.HatColor, Math.Max(2f, scale * 0.052f)))
                            {
                                c.FillEllipse(sBr, -brimRx, -brimRy, brimRx * 2f, brimRy * 2f);
                                c.FillEllipse(sBr, -crRx, -crRy * 1.5f, crRx * 2f, crRy * 1.7f);
                                c.DrawArc(band, -crRx * 0.96f, -crRy * 0.7f, crRx * 1.92f, crRy * 0.8f, 0f, 180f);
                            }
                            c.Restore(st);
                        }
                    });
                }
                else if (app.HatStyle == HatStyle.BunnyEars)
                {
                    foreach (float sideZ in new[] { -0.16f, 0.16f })
                    {
                        var earB = PH(new Vec3(-0.04f, 0.42f, sideZ));
                        var earT = new Projected { Sx = earB.Sx + hUx * scale * 0.48f + hRx * sideZ * scale * 0.35f, Sy = earB.Sy + hUy * scale * 0.48f + hRy * sideZ * scale * 0.35f, Depth = earB.Depth };
                        float erW = scale * 0.092f;
                        prims.Add(new Primitive
                        {
                            Depth = Math.Max(hd.Depth + 0.07f, earB.Depth + 0.03f),
                            DrawBorder = (c, b) => DrawCapsule(c, earB, earT, erW + b, erW * 0.85f + b, Color.White),
                            DrawFill = c =>
                            {
                                DrawCapsule(c, earB, earT, erW, erW * 0.85f, app.HatColor);
                                var innerB = new Projected { Sx = Lerp(earB.Sx, earT.Sx, 0.18f), Sy = Lerp(earB.Sy, earT.Sy, 0.18f) };
                                var innerT = new Projected { Sx = Lerp(earB.Sx, earT.Sx, 0.84f), Sy = Lerp(earB.Sy, earT.Sy, 0.84f) };
                                DrawCapsule(c, innerB, innerT, erW * 0.45f, erW * 0.38f, Color.FromArgb(248, 174, 198));
                            }
                        });
                    }
                }
            }

            prims.Sort((a, b) => a.Depth.CompareTo(b.Depth));
            foreach (var pr in prims) pr.DrawBorder(g, borderPx);
            foreach (var pr in prims) pr.DrawFill(g);

            // Paw swipe motion ticks (pronounced on click strikes)
            if (pose.SwipeHint != 0)
            {
                float lw = Math.Max(1.8f, scale * 0.042f);
                using (var pen = new Pen(Color.FromArgb(145, 24, 24, 26), lw) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                using (var accent = new Pen(Color.FromArgb(170, 236, 192, 52), lw * 0.9f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    Action<Projected, float> drawLines = (pt, dir) =>
                    {
                        for (int i = -1; i <= 1; i++)
                        {
                            float dx1 = dir * scale * 0.18f, dy1 = i * scale * 0.11f;
                            float dx2 = dir * scale * 0.42f, dy2 = i * scale * 0.18f;
                            g.DrawLine(pen, pt.Sx + dx1, pt.Sy + dy1, pt.Sx + dx2, pt.Sy + dy2);
                        }
                        if (pose.StrikePawScale > 1.15f)
                        {
                            float rHit = scale * 0.24f;
                            g.DrawArc(accent, pt.Sx - rHit, pt.Sy - rHit, rHit * 2f, rHit * 2f, dir < 0 ? 110f : -70f, 140f);
                        }
                    };
                    if (pose.SwipeHint == 1 || pose.SwipeHint == 3) drawLines(flP, -1f);
                    if (pose.SwipeHint == 2 || pose.SwipeHint == 3) drawLines(frP, 1f);
                }
            }

            // MEOW! speech bubble
            if (pose.MeowBubbleAlpha > 0.05f)
            {
                int al = (int)(255 * Clamp01(pose.MeowBubbleAlpha));
                float bx = hd.Sx - scale * 0.25f;
                float by = hd.Sy - scale * 1.12f;
                float bw = scale * 1.34f, bh = scale * 0.54f;
                using (var br = new SolidBrush(Color.FromArgb(al, 255, 255, 255)))
                using (var pen = new Pen(Color.FromArgb(al, 24, 24, 26), Math.Max(1.5f, scale * 0.038f)))
                using (var txtBr = new SolidBrush(Color.FromArgb(al, 24, 24, 26)))
                {
                    float r1 = scale * 0.048f, r2 = scale * 0.072f;
                    g.FillEllipse(br, bx + scale * 0.16f - r1, by + scale * 0.50f - r1, r1 * 2f, r1 * 2f);
                    g.DrawEllipse(pen, bx + scale * 0.16f - r1, by + scale * 0.50f - r1, r1 * 2f, r1 * 2f);
                    g.FillEllipse(br, bx + scale * 0.08f - r2, by + scale * 0.36f - r2, r2 * 2f, r2 * 2f);
                    g.DrawEllipse(pen, bx + scale * 0.08f - r2, by + scale * 0.36f - r2, r2 * 2f, r2 * 2f);

                    using (var path = new GraphicsPath())
                    {
                        float rx = bx - bw * 0.5f, ry = by - bh * 0.5f, rad = bh;
                        path.AddArc(rx, ry, rad, rad, 90, 180);
                        path.AddArc(rx + bw - rad, ry, rad, rad, 270, 180);
                        path.CloseFigure();
                        g.FillPath(br, path);
                        g.DrawPath(pen, path);
                    }
                    using (var fnt = new Font("Segoe UI", Math.Max(7f, scale * 0.24f), FontStyle.Bold))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        g.DrawString("MEOW!", fnt, txtBr, bx, by + scale * 0.02f, sf);
                    }
                }
            }

            // Sleep Zs
            if (pose.SleepZAlpha > 0.05f)
            {
                for (int i = 0; i < 2; i++)
                {
                    float pz = (pose.SleepZProgress + i * 0.5f) % 1f;
                    int al = (int)(255 * Clamp01(pose.SleepZAlpha * (float)Math.Sin(pz * Math.PI)));
                    float zx = hd.Sx + scale * (0.26f + i * 0.15f + pz * 0.16f);
                    float zy = hd.Sy - scale * (0.54f + pz * 0.44f);
                    using (var br = new SolidBrush(Color.FromArgb(al, 59, 59, 64)))
                    using (var fnt = new Font("Segoe UI", Math.Max(7f, scale * (0.22f - i * 0.04f)), FontStyle.Bold))
                        g.DrawString("Z", fnt, br, zx, zy);
                }
            }

            // Purr vibration & floating golden hearts
            if (pose.PurrProgress >= 0f)
            {
                float pp = pose.PurrProgress;
                using (var pen = new Pen(Color.FromArgb(80, 0, 0, 0), Math.Max(1.5f, scale * 0.034f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    foreach (int side in new[] { -1, 1 })
                    {
                        for (int b = 0; b < 2; b++)
                        {
                            float rx = hd.Sx + side * scale * (0.72f + b * 0.16f);
                            float ry = hd.Sy + scale * 0.25f;
                            float rr = scale * (0.32f + b * 0.12f);
                            g.DrawArc(pen, rx - rr, ry - rr, rr * 2f, rr * 2f, side > 0 ? -25f : 155f, 50f);
                        }
                    }
                }
                float[] oxs = { -0.58f, 0.54f, 0.12f };
                float[] dels = { 0.05f, 0.28f, 0.52f };
                for (int i = 0; i < 3; i++)
                {
                    float hp = Clamp01((pp - dels[i]) / 0.55f);
                    if (hp <= 0f || hp >= 1f) continue;
                    int al = (int)(255 * Math.Sin(hp * Math.PI));
                    float hx = hd.Sx + oxs[i] * scale;
                    float hy = hd.Sy - scale * (0.70f + hp * 0.56f);
                    float hs = scale * 0.14f;
                    using (var br = new SolidBrush(Color.FromArgb(al, 242, 184, 48)))
                    using (var path = new GraphicsPath())
                    {
                        path.AddBezier(hx, hy + hs * 0.65f, hx - hs * 1.1f, hy - hs * 0.1f, hx - hs * 0.55f, hy - hs * 0.9f, hx, hy - hs * 0.25f);
                        path.AddBezier(hx, hy - hs * 0.25f, hx + hs * 0.55f, hy - hs * 0.9f, hx + hs * 1.1f, hy - hs * 0.1f, hx, hy + hs * 0.65f);
                        g.FillPath(br, path);
                    }
                }
            }

            // Dizzy stars
            if (pose.DizzyProgress >= 0f)
            {
                float dp = pose.DizzyProgress;
                for (int i = 0; i < 4; i++)
                {
                    float ang = dp * (float)(Math.PI * 10.0) + (i / 4f) * (float)(Math.PI * 2.0);
                    float sx = hd.Sx + (float)Math.Cos(ang) * scale * 0.46f;
                    float sy = hd.Sy - scale * 0.50f + (float)Math.Sin(ang) * scale * 0.12f;
                    float r = scale * 0.088f;
                    var pts = new PointF[8];
                    for (int k = 0; k < 8; k++)
                    {
                        float rr = (k % 2 == 0) ? r : r * 0.36f;
                        float a = k * (float)(Math.PI / 4.0);
                        pts[k] = new PointF(sx + (float)Math.Cos(a) * rr, sy + (float)Math.Sin(a) * rr);
                    }
                    using (var br = new SolidBrush(Color.FromArgb(242, 184, 48)))
                        g.FillPolygon(br, pts);
                }
            }

            if (app.AuraStyle != AuraStyle.None)
            {
                float auraT = (Environment.TickCount & 0xFFFFFF) * 0.001f;
                if (app.AuraStyle == AuraStyle.SparkleStars)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float ang = auraT * 1.9f + i * 2.094f;
                        float sx = hd.Sx + (float)Math.Cos(ang) * scale * 0.72f;
                        float sy = hd.Sy - scale * 0.62f + (float)Math.Sin(ang * 1.4f) * scale * 0.16f;
                        float sr = scale * (0.075f + 0.025f * (float)Math.Sin(auraT * 4f + i));
                        PointF[] spts = new PointF[8];
                        for (int k = 0; k < 8; k++)
                        {
                            float rr = (k % 2 == 0) ? sr : sr * 0.34f;
                            float a = k * (float)(Math.PI / 4.0);
                            spts[k] = new PointF(sx + (float)Math.Cos(a) * rr, sy + (float)Math.Sin(a) * rr);
                        }
                        using (var sb = new SolidBrush(i % 2 == 0 ? Color.FromArgb(230, 248, 206, 68) : Color.FromArgb(220, app.HatColor)))
                            g.FillPolygon(sb, spts);
                    }
                }
                else if (app.AuraStyle == AuraStyle.SleepyMoon)
                {
                    float mx = hd.Sx - scale * 0.62f;
                    float my = hd.Sy - scale * 0.85f + (float)Math.Sin(auraT * 2.1f) * scale * 0.06f;
                    float mr = scale * 0.16f;
                    using (var moonBr = new SolidBrush(Color.FromArgb(235, 248, 212, 82)))
                    using (var cutBr = new SolidBrush(Color.FromArgb(239, 239, 239)))
                    {
                        g.FillEllipse(moonBr, mx - mr, my - mr, mr * 2f, mr * 2f);
                        g.FillEllipse(cutBr, mx - mr * 0.35f, my - mr * 1.08f, mr * 1.7f, mr * 1.7f);
                    }
                }
                else if (app.AuraStyle == AuraStyle.RainCloud)
                {
                    float cxC = hd.Sx + scale * 0.05f;
                    float cyC = hd.Sy - scale * 1.05f + (float)Math.Sin(auraT * 2.2f) * scale * 0.04f;
                    using (var clBr = new SolidBrush(Color.FromArgb(225, 214, 228, 246)))
                    using (var drPen = new Pen(Color.FromArgb(200, 96, 178, 244), Math.Max(1.3f, scale * 0.036f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    {
                        g.FillEllipse(clBr, cxC - scale * 0.28f, cyC - scale * 0.10f, scale * 0.56f, scale * 0.22f);
                        g.FillEllipse(clBr, cxC - scale * 0.18f, cyC - scale * 0.20f, scale * 0.28f, scale * 0.22f);
                        g.FillEllipse(clBr, cxC - scale * 0.02f, cyC - scale * 0.16f, scale * 0.24f, scale * 0.18f);
                        for (int d = -1; d <= 1; d++)
                        {
                            float dropF = ((auraT * 1.8f + (d + 1) * 0.33f) % 1f);
                            float dx = cxC + d * scale * 0.14f;
                            float dy = cyC + scale * (0.14f + dropF * 0.24f);
                            g.DrawLine(drPen, dx, dy, dx - scale * 0.03f, dy + scale * 0.08f);
                        }
                    }
                }
                else if (app.AuraStyle == AuraStyle.LoveHearts)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float pH = ((auraT * 0.85f + i * 0.5f) % 1f);
                        int al = (int)(Math.Sin(pH * Math.PI) * 220);
                        float hx = hd.Sx + (i == 0 ? -0.52f : 0.52f) * scale;
                        float hy = hd.Sy - scale * (0.58f + pH * 0.42f);
                        float hs = scale * 0.12f;
                        using (var hb = new SolidBrush(Color.FromArgb(al, 244, 108, 152)))
                        using (var path = new GraphicsPath())
                        {
                            path.AddBezier(hx, hy + hs * 0.65f, hx - hs * 1.1f, hy - hs * 0.1f, hx - hs * 0.55f, hy - hs * 0.9f, hx, hy - hs * 0.25f);
                            path.AddBezier(hx, hy - hs * 0.25f, hx + hs * 0.55f, hy - hs * 0.9f, hx + hs * 1.1f, hy - hs * 0.1f, hx, hy + hs * 0.65f);
                            g.FillPath(hb, path);
                        }
                    }
                }
                else if (app.AuraStyle == AuraStyle.AutumnLeaves)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float pL = ((auraT * 0.72f + i * 0.33f) % 1f);
                        int al = (int)(Math.Sin(pL * Math.PI) * 220);
                        float lx = hd.Sx + (float)Math.Sin(auraT * 2.5f + i * 2f) * scale * 0.52f;
                        float ly = hd.Sy - scale * (0.98f - pL * 0.75f);
                        Color lc = i == 0 ? Color.FromArgb(al, 234, 124, 48) : (i == 1 ? Color.FromArgb(al, 214, 72, 56) : Color.FromArgb(al, 240, 178, 52));
                        using (var lb = new SolidBrush(lc))
                            g.FillEllipse(lb, lx - scale * 0.08f, ly - scale * 0.05f, scale * 0.16f, scale * 0.10f);
                    }
                }
            }

            // Mechanism Skeleton Overlay (Show Bones)
            if (showBones)
            {
                var brow = P(pose.BrowMid);
                float lineW = Math.Max(1.5f, scale * 0.032f);
                float dotR = Math.Max(2.5f, scale * 0.050f);

                Action<Projected, Projected, Color> drawBone = (a, b, col) =>
                {
                    using (var pen = new Pen(col, lineW) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        g.DrawLine(pen, a.Sx, a.Sy, b.Sx, b.Sy);
                };
                Action<Projected, Color> drawJoint = (pt, col) =>
                {
                    using (var br = new SolidBrush(col))
                        g.FillEllipse(br, pt.Sx - dotR, pt.Sy - dotR, dotR * 2f, dotR * 2f);
                };

                Color cSpine = Color.FromArgb(245, 197, 66);
                Color cHead = Color.FromArgb(96, 232, 128);
                Color cFl = Color.FromArgb(68, 212, 236);
                Color cFr = Color.FromArgb(86, 152, 255);
                Color cBl = Color.FromArgb(255, 107, 139);
                Color cBr = Color.FromArgb(255, 155, 106);
                Color cTail1 = Color.FromArgb(179, 120, 255);
                Color cTail2 = Color.FromArgb(216, 184, 255);

                drawBone(pel, mid, cSpine); drawBone(mid, ch, cSpine);
                drawBone(ch, nk, cSpine); drawBone(nk, hd, cSpine);

                drawBone(hd, brow, cHead); drawBone(brow, eLT, cHead);
                drawBone(brow, eRT, cHead); drawBone(eLT, hd, cHead); drawBone(eRT, hd, cHead);

                drawBone(ch, flS, cFl); drawBone(flS, flE, cFl); drawBone(flE, flP, cFl);
                drawBone(ch, frS, cFr); drawBone(frS, frE, cFr); drawBone(frE, frP, cFr);

                drawBone(pel, blH, cBl); drawBone(blH, blK, cBl); drawBone(blK, blHk, cBl); drawBone(blHk, blP, cBl);
                drawBone(pel, brH, cBr); drawBone(brH, brK, cBr); drawBone(brK, brHk, cBr); drawBone(brHk, brP, cBr);

                drawBone(pel, tailP[0], cTail1);
                for (int i = 0; i < 6; i++) drawBone(tailP[i], tailP[i + 1], i < 3 ? cTail1 : cTail2);

                drawJoint(pel, cSpine); drawJoint(mid, cSpine); drawJoint(ch, cSpine); drawJoint(nk, cSpine); drawJoint(hd, cSpine);
                drawJoint(brow, cHead); drawJoint(eLT, cHead); drawJoint(eRT, cHead);
                drawJoint(flS, cFl); drawJoint(flE, cFl); drawJoint(flP, cFl);
                drawJoint(frS, cFr); drawJoint(frE, cFr); drawJoint(frP, cFr);
                drawJoint(blH, cBl); drawJoint(blK, cBl); drawJoint(blHk, cBl); drawJoint(blP, cBl);
                drawJoint(brH, cBr); drawJoint(brK, cBr); drawJoint(brHk, cBr); drawJoint(brP, cBr);
                for (int i = 0; i < 7; i++) drawJoint(tailP[i], i < 4 ? cTail1 : cTail2);
            }
        }

        public static Bitmap CreateCatLogoBitmap(int size)
        {
            var bmp = new Bitmap(size, size, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                float s = size / 36f;

                using (var path = new GraphicsPath())
                {
                    path.AddBezier(7f * s, 23f * s, 4f * s, 20f * s, 4f * s, 12f * s, 6f * s, 4f * s);
                    path.AddLine(6f * s, 4f * s, 12f * s, 9.5f * s);
                    path.AddBezier(15f * s, 8.5f * s, 21f * s, 8.5f * s, 24f * s, 9.5f * s, 24f * s, 9.5f * s);
                    path.AddLine(24f * s, 9.5f * s, 30f * s, 4f * s);
                    path.AddBezier(32f * s, 12f * s, 32f * s, 20f * s, 29f * s, 23f * s, 29f * s, 23f * s);
                    path.AddBezier(25f * s, 27f * s, 11f * s, 27f * s, 7f * s, 23f * s, 7f * s, 23f * s);
                    path.CloseFigure();

                    using (var whitePen = new Pen(Color.White, 3.2f * s) { LineJoin = LineJoin.Round })
                        g.DrawPath(whitePen, path);
                    using (var fill = new SolidBrush(Color.FromArgb(18, 18, 20)))
                        g.FillPath(fill, path);
                }

                // Curled little logo tail
                using (var tailPen = new Pen(Color.FromArgb(18, 18, 20), 2.8f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawBezier(tailPen, 25f * s, 25f * s, 31f * s, 27f * s, 33f * s, 22f * s, 31f * s, 20f * s);

                using (var gold = new SolidBrush(Color.FromArgb(242, 180, 46)))
                using (var dark = new SolidBrush(Color.FromArgb(16, 16, 18)))
                {
                    g.FillEllipse(gold, 10.8f * s, 14.5f * s, 5.4f * s, 5.8f * s);
                    g.FillEllipse(dark, 12.1f * s, 15.9f * s, 2.8f * s, 3.0f * s);
                    g.FillEllipse(gold, 19.8f * s, 14.5f * s, 5.4f * s, 5.8f * s);
                    g.FillEllipse(dark, 21.1f * s, 15.9f * s, 2.8f * s, 3.0f * s);
                }
            }
            return bmp;
        }
    }

    public static class CatSounds
    {
        private static readonly object CacheLock = new object();
        private static readonly Dictionary<int, byte[]> PopCache = new Dictionary<int, byte[]>();

        private static byte[] BuildWav(float durationSec, int sampleRate, Func<float, float> sampleFn)
        {
            int count = (int)(durationSec * sampleRate);
            int dataBytes = count * 2;
            using (var ms = new MemoryStream(44 + dataBytes))
            using (var bw = new BinaryWriter(ms))
            {
                bw.Write(new[] { 'R', 'I', 'F', 'F' });
                bw.Write(36 + dataBytes);
                bw.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                bw.Write(16);
                bw.Write((short)1);
                bw.Write((short)1);
                bw.Write(sampleRate);
                bw.Write(sampleRate * 2);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(new[] { 'd', 'a', 't', 'a' });
                bw.Write(dataBytes);
                for (int i = 0; i < count; i++)
                {
                    float t = i / (float)sampleRate;
                    float s = Math.Max(-1f, Math.Min(1f, sampleFn(t)));
                    bw.Write((short)(s * 32000f));
                }
                return ms.ToArray();
            }
        }

        private static void PlayWavAsync(byte[] wav)
        {
            if (wav == null) return;
            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    using (var ms = new MemoryStream(wav))
                    using (var sp = new SoundPlayer(ms))
                        sp.PlaySync();
                }
                catch { }
            });
        }

        private static float Lerp(float a, float b, float t) { return a + (b - a) * t; }
        private static int _meowIdx;
        private static readonly float[] MeowPresets = new[] { 1.0f, 1.12f, 0.92f };
        private static readonly Dictionary<int, byte[]> PurrCache = new Dictionary<int, byte[]>();
        private static readonly Dictionary<int, byte[]> NibbleCache = new Dictionary<int, byte[]>();
        public static VoicePack CurrentVoicePack = VoicePack.Classic;

        public static void PlayMeow(float volume, float pitchBoost = 1f)
        {
            if (volume <= 0.02f || CurrentVoicePack == VoicePack.Silent) return;
            if (CurrentVoicePack == VoicePack.TrillOnly)
            {
                PlayTrill(volume);
                return;
            }
            VoicePack pack = CurrentVoicePack;
            float voiceMul = pack == VoicePack.Kitten ? 1.38f : (pack == VoicePack.Chonky ? 0.72f : 1.0f);
            float dur = pack == VoicePack.Kitten ? 0.27f : (pack == VoicePack.Chonky ? 0.43f : 0.34f);
            float pVar = MeowPresets[(_meowIdx++) % MeowPresets.Length] * pitchBoost * voiceMul;
            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    int sr = 22050;
                    double ph = 0.0;
                    byte[] wav = BuildWav(dur, sr, t =>
                    {
                        float u = t / dur;
                        float bend = u < 0.26f ? Lerp(720f, 1140f, u / 0.26f) : Lerp(1140f, 640f, (u - 0.26f) / 0.74f);
                        float vibrato = 1f + (float)Math.Sin(2.0 * Math.PI * 6.5 * t) * 0.018f;
                        float freq = bend * vibrato * pVar;
                        ph += 2.0 * Math.PI * freq / sr;
                        float env = (float)(Math.Pow(Math.Sin(Math.PI * Math.Pow(u, 0.65)), 1.15) * (u < 0.06f ? u / 0.06f : 1.0));
                        float tone = (float)(Math.Sin(ph) * 0.64 + Math.Sin(ph * 2.0) * 0.24 + Math.Sin(ph * 3.0) * 0.09 + Math.Sin(ph * 4.0) * 0.03);
                        return tone * env * volume * 0.32f;
                    });
                    using (var ms = new MemoryStream(wav))
                    using (var sp = new SoundPlayer(ms))
                        sp.PlaySync();
                }
                catch { }
            });
        }

        public static void PlayTrill(float volume)
        {
            if (volume <= 0.02f || CurrentVoicePack == VoicePack.Silent) return;
            float voiceMul = CurrentVoicePack == VoicePack.Kitten ? 1.28f : (CurrentVoicePack == VoicePack.Chonky ? 0.78f : 1.0f);
            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    float dur = 0.21f;
                    int sr = 22050;
                    double ph = 0.0;
                    byte[] wav = BuildWav(dur, sr, t =>
                    {
                        float u = t / dur;
                        float freq = Lerp(520f * voiceMul, 960f * voiceMul, u * u) * (1f + (float)Math.Sin(2.0 * Math.PI * 26.0 * t) * 0.045f);
                        ph += 2.0 * Math.PI * freq / sr;
                        float env = (float)Math.Sin(Math.PI * u);
                        float roll = 0.68f + 0.32f * (float)Math.Sin(2.0 * Math.PI * 28.0 * t);
                        float tone = (float)(Math.Sin(ph) * 0.72 + Math.Sin(ph * 2.0) * 0.28);
                        return tone * roll * env * volume * 0.26f;
                    });
                    using (var ms = new MemoryStream(wav))
                    using (var sp = new SoundPlayer(ms))
                        sp.PlaySync();
                }
                catch { }
            });
        }

        public static void PlayPurr(float volume)
        {
            PlayPurrScaled(volume, 1f);
        }

        public static void PlayAsmrPurr(float volume)
        {
            PlayPurrScaled(volume, 0.42f);
        }

        private static void PlayPurrScaled(float volume, float softFactor)
        {
            float effVol = volume * softFactor;
            if (effVol <= 0.015f || CurrentVoicePack == VoicePack.Silent) return;
            VoicePack pack = CurrentVoicePack;
            int qVol = Math.Max(1, Math.Min(20, (int)Math.Round(effVol * 20f)));
            int key = qVol + ((int)pack << 8);
            byte[] cached;
            lock (CacheLock)
            {
                if (!PurrCache.TryGetValue(key, out cached))
                {
                    float v = qVol / 20f;
                    float dur = 0.90f;
                    int sr = 22050;
                    double ph = 0.0;
                    uint seed = 0x51A7u;
                    float purrPitch = pack == VoicePack.Kitten ? 1.18f : (pack == VoicePack.Chonky ? 0.78f : 1.0f);
                    cached = BuildWav(dur, sr, t =>
                    {
                        float u = t / dur;
                        // Two-lobe inhale + exhale natural cat purr cadence
                        float breathLobe = u < 0.45f
                            ? (float)Math.Sin(Math.PI * (u / 0.45f)) * 0.82f
                            : (float)Math.Sin(Math.PI * ((u - 0.45f) / 0.55f)) * 1.0f;
                        float fade = (u < 0.05f ? u / 0.05f : (u > 0.92f ? (1f - u) / 0.08f : 1f));
                        float f0 = (64f + 8f * (float)Math.Sin(Math.PI * u * 2.0)) * purrPitch;
                        ph += 2.0 * Math.PI * f0 / sr;
                        float flutter = 0.42f + 0.58f * (0.5f + 0.5f * (float)Math.Sin(2.0 * Math.PI * 26.5 * t));
                        seed = seed * 1664525u + 1013904223u;
                        float softBreath = ((seed >> 16) / 65535f - 0.5f) * 0.07f;
                        float carrier = (float)(Math.Sin(ph) * 0.56 + Math.Sin(ph * 2.0) * 0.28 + Math.Sin(ph * 3.0) * 0.12 + softBreath);
                        return carrier * flutter * breathLobe * fade * v * 0.30f;
                    });
                    PurrCache[key] = cached;
                }
            }
            PlayWavAsync(cached);
        }

        public static void PlayPop(float volume)
        {
            if (volume <= 0.02f || CurrentVoicePack == VoicePack.Silent) return;
            int qVol = Math.Max(1, Math.Min(20, (int)Math.Round(volume * 20f)));
            byte[] cached;
            lock (CacheLock)
            {
                if (!PopCache.TryGetValue(qVol, out cached))
                {
                    float v = qVol / 20f;
                    float dur = 0.048f;
                    int sr = 22050;
                    double ph = 0.0;
                    cached = BuildWav(dur, sr, t =>
                    {
                        float u = t / dur;
                        float freq = 510f - 280f * (float)Math.Sqrt(u);
                        ph += 2.0 * Math.PI * freq / sr;
                        float env = (u < 0.12f ? u / 0.12f : 1f) * (1f - u) * (1f - u);
                        float body = (float)(Math.Sin(ph) * 0.80 + Math.Sin(ph * 2.0) * 0.20);
                        return body * env * v * 0.20f;
                    });
                    PopCache[qVol] = cached;
                }
            }
            PlayWavAsync(cached);
        }

        public static void PlayNibble(float volume)
        {
            if (volume <= 0.02f || CurrentVoicePack == VoicePack.Silent) return;
            int qVol = Math.Max(1, Math.Min(20, (int)Math.Round(volume * 20f)));
            byte[] cached;
            lock (CacheLock)
            {
                if (!NibbleCache.TryGetValue(qVol, out cached))
                {
                    float v = qVol / 20f;
                    float dur = 0.28f;
                    int sr = 22050;
                    double ph = 0.0;
                    cached = BuildWav(dur, sr, t =>
                    {
                        int beat = (int)(t / 0.095f);
                        float localT = t - beat * 0.095f;
                        if (beat >= 3 || localT > 0.048f) return 0f;
                        float u = localT / 0.048f;
                        float freq = (540f + beat * 65f) - 290f * u;
                        ph += 2.0 * Math.PI * freq / sr;
                        float env = (float)Math.Sin(Math.PI * u);
                        return (float)Math.Sin(ph) * env * v * 0.22f;
                    });
                    NibbleCache[qVol] = cached;
                }
            }
            PlayWavAsync(cached);
        }
    }
}
