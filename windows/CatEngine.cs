using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Media;
using System.Reflection;

[assembly: AssemblyTitle("Cat Cursor")]
[assembly: AssemblyProduct("Cat Cursor")]
[assembly: AssemblyDescription("Animated 3D-rigged desktop cat cursor made by R.N. Hettiarachchi (@soul-sapphire)")]
[assembly: AssemblyCompany("R.N. Hettiarachchi (@soul-sapphire)")]
[assembly: AssemblyCopyright("Made by R.N. Hettiarachchi (@soul-sapphire) - https://github.com/soul-sapphire/cat-cursor")]
[assembly: AssemblyVersion("1.1.2.0")]
[assembly: AssemblyFileVersion("1.1.2.0")]

namespace CatCursorWin
{
    public static class CatVersion
    {
        public const string Current = "1.1.2";
        public const string AuthorDisplay = "R.N. Hettiarachchi (@soul-sapphire)";
        public const string AuthorProfileUrl = "https://github.com/soul-sapphire";
        public const string RepoUrl = "https://github.com/soul-sapphire/cat-cursor";
    }
    public enum CatSkin
    {
        Black,
        Orange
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
        Meow,
        Roll,
        YarnPounce,
        YarnBat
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
            new AnimationMeta(AnimationId.BothPaws, "Both paws", 14, 32f, false),
            new AnimationMeta(AnimationId.SpinFall, "Spin and fall", 60, 18f, false),
            new AnimationMeta(AnimationId.PurrTurn, "Purr and turn", 40, 20f, false),
            new AnimationMeta(AnimationId.Stretch, "Stretch", 24, 16f, false),
            new AnimationMeta(AnimationId.Meow, "Meow", 28, 18f, false),
            new AnimationMeta(AnimationId.Roll, "Roll", 16, 20f, true)
        };

        public static AnimationMeta GetMeta(AnimationId id)
        {
            for (int i = 0; i < Animations.Length; i++)
            {
                if (Animations[i].Id == id) return Animations[i];
            }
            if (id == AnimationId.YarnPounce) return new AnimationMeta(AnimationId.YarnPounce, "Yarn pounce", 36, 18f, false);
            if (id == AnimationId.YarnBat) return new AnimationMeta(AnimationId.YarnBat, "Yarn bat", 32, 20f, false);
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
                    float ph = t * (float)(Math.PI * 2.0);
                    float bound = (float)Math.Sin(ph);
                    float liftAll = Math.Max(0f, -(float)Math.Cos(ph)) * 0.22f;
                    p.Pelvis.Y += liftAll + bound * 0.08f;
                    p.MidSpine.Y += liftAll + 0.04f;
                    p.Chest.Y += liftAll - bound * 0.06f;
                    p.Neck.Y += liftAll - bound * 0.04f;
                    ShiftHead(p, 0.12f, liftAll - bound * 0.03f, 0f);
                    p.EarLTip.X -= 0.06f; p.EarLTip.Y -= 0.04f;
                    p.EarRTip.X -= 0.06f; p.EarRTip.Y -= 0.04f;
                    p.BodyPitch = -bound * 0.16f;

                    float frontStride = (float)Math.Sin(ph + 0.4f) * 0.35f;
                    float frontLift = Math.Max(0f, (float)Math.Cos(ph + 0.4f)) * 0.22f + liftAll;
                    float frontStrideR = (float)Math.Sin(ph + 0.7f) * 0.35f;
                    float frontLiftR = Math.Max(0f, (float)Math.Cos(ph + 0.7f)) * 0.22f + liftAll;
                    float backStride = (float)Math.Sin(ph + (float)Math.PI) * 0.35f;
                    float backLift = Math.Max(0f, (float)Math.Cos(ph + (float)Math.PI)) * 0.22f + liftAll;
                    float backStrideR = (float)Math.Sin(ph + (float)Math.PI + 0.3f) * 0.35f;
                    float backLiftR = Math.Max(0f, (float)Math.Cos(ph + (float)Math.PI + 0.3f)) * 0.22f + liftAll;

                    p.FlPaw = new Vec3(0.38f + frontStride, 0.14f + frontLift, -0.18f);
                    p.FlElbow = new Vec3(0.32f + frontStride * 0.5f, 0.36f + frontLift * 0.7f, -0.18f);
                    p.FrPaw = new Vec3(0.42f + frontStrideR, 0.14f + frontLiftR, 0.18f);
                    p.FrElbow = new Vec3(0.34f + frontStrideR * 0.5f, 0.36f + frontLiftR * 0.7f, 0.18f);

                    p.BlPaw = new Vec3(-0.34f + backStride, 0.14f + backLift, -0.20f);
                    p.BlHock = new Vec3(-0.40f + backStride * 0.65f, 0.25f + backLift * 0.75f, -0.20f);
                    p.BlKnee = new Vec3(-0.34f + backStride * 0.35f, 0.37f + backLift * 0.7f, -0.20f);

                    p.BrPaw = new Vec3(-0.30f + backStrideR, 0.14f + backLiftR, 0.20f);
                    p.BrHock = new Vec3(-0.36f + backStrideR * 0.65f, 0.25f + backLiftR * 0.75f, 0.20f);
                    p.BrKnee = new Vec3(-0.32f + backStrideR * 0.35f, 0.37f + backLiftR * 0.7f, 0.20f);

                    p.Tail[0] = new Vec3(-0.54f, 0.62f + liftAll, 0f);
                    p.Tail[1] = new Vec3(-0.76f, 0.70f + liftAll, 0f);
                    p.Tail[2] = new Vec3(-0.98f, 0.80f + liftAll, (float)Math.Sin(ph) * 0.06f);
                    p.Tail[3] = new Vec3(-1.16f, 0.92f + liftAll, (float)Math.Sin(ph + 0.5f) * 0.10f);
                    p.Tail[4] = new Vec3(-1.32f, 1.04f + liftAll, (float)Math.Sin(ph + 1.0f) * 0.13f);
                    p.Tail[5] = new Vec3(-1.45f, 1.16f + liftAll, (float)Math.Sin(ph + 1.5f) * 0.16f);
                    p.Tail[6] = new Vec3(-1.55f, 1.26f + liftAll, (float)Math.Sin(ph + 2.0f) * 0.18f);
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
                    // Snappy strike: fast raise -> forward-down slap -> quick retract
                    float strike;
                    float lift;
                    if (t < 0.18f)
                    {
                        float k = Smoothstep(t / 0.18f);
                        lift = k;
                        strike = k * 0.45f;
                    }
                    else if (t < 0.42f)
                    {
                        float k = Smoothstep((t - 0.18f) / 0.24f);
                        lift = Lerp(1f, 0.25f, k);
                        strike = Lerp(0.45f, 1.0f, k);
                    }
                    else
                    {
                        float k = Smoothstep((t - 0.42f) / 0.58f);
                        lift = Lerp(0.25f, 0f, k);
                        strike = Lerp(1.0f, 0f, k);
                    }

                    p.Pelvis.X -= 0.06f * strike;
                    p.Chest.Y += 0.16f * lift + 0.04f * strike;
                    p.Neck.Y += 0.18f * lift + 0.05f * strike;
                    ShiftHead(p, 0.05f * strike, 0.18f * lift + 0.05f * strike, 0f);
                    p.BodyPitch = 0.20f * strike + 0.10f * lift;
                    p.HeadYaw = side * (0.18f * strike + 0.10f * lift);

                    float pawY = 0.14f + 0.62f * lift - 0.04f * strike;
                    float pawX = 0.36f + 0.58f * strike + 0.18f * lift;
                    float pawZ = side * (0.20f + 0.24f * strike + 0.16f * lift);
                    var raisedPaw = new Vec3(pawX, Math.Max(0.11f, pawY), pawZ);
                    var raisedElbow = new Vec3(Lerp(0.32f, pawX, 0.52f), Lerp(0.36f, Math.Max(0.18f, pawY), 0.50f), side * (0.19f + 0.14f * strike));
                    if (isLeft) { p.FlPaw = raisedPaw; p.FlElbow = raisedElbow; }
                    else { p.FrPaw = raisedPaw; p.FrElbow = raisedElbow; }

                    p.StrikeSide = isLeft ? 1 : 2;
                    p.StrikePawScale = 1f + 0.44f * Math.Max(strike, lift * 0.7f);
                    if (strike > 0.35f || lift > 0.45f) p.SwipeHint = isLeft ? 1 : 2;
                    break;
                }
                case AnimationId.BothPaws:
                {
                    float jump = (float)Math.Sin(Clamp01(t / 0.62f) * Math.PI);
                    float slam = t < 0.28f ? Smoothstep(t / 0.28f) * 0.4f : (t < 0.58f ? Lerp(0.4f, 1.0f, Smoothstep((t - 0.28f) / 0.30f)) : Lerp(1.0f, 0f, Smoothstep((t - 0.58f) / 0.42f)));
                    float liftY = jump * 0.52f;
                    p.Pelvis.Y += liftY * 0.55f;
                    p.MidSpine.Y += liftY * 0.78f;
                    p.Chest.Y += liftY * 1.02f;
                    p.Neck.Y += liftY * 1.08f;
                    ShiftHead(p, 0.06f * slam, liftY * 1.10f, 0f);
                    p.BodyPitch = 0.28f * jump + 0.14f * slam;

                    p.FlShoulder.Y += liftY * 0.9f; p.FrShoulder.Y += liftY * 0.9f;
                    float reachX = 0.42f + 0.48f * slam;
                    float reachY = Math.Max(0.12f, 0.24f + liftY * 1.15f - 0.24f * Math.Max(0f, slam - 0.5f));
                    float spreadZ = 0.28f + 0.38f * jump;
                    p.FlElbow = new Vec3(Lerp(0.32f, reachX, 0.5f), 0.44f + liftY * 0.8f, -spreadZ * 0.65f);
                    p.FlPaw = new Vec3(reachX, reachY, -spreadZ);
                    p.FrElbow = new Vec3(Lerp(0.32f, reachX, 0.5f), 0.44f + liftY * 0.8f, spreadZ * 0.65f);
                    p.FrPaw = new Vec3(reachX, reachY, spreadZ);

                    p.BlHip.Y += liftY * 0.55f; p.BrHip.Y += liftY * 0.55f;
                    p.BlKnee.Y += liftY * 0.50f; p.BrKnee.Y += liftY * 0.50f;
                    p.BlHock.Y += liftY * 0.45f; p.BrHock.Y += liftY * 0.45f;
                    p.BlPaw.Y += liftY * 0.42f; p.BrPaw.Y += liftY * 0.42f;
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

        private static float Clamp01(float v) { return v < 0f ? 0f : (v > 1f ? 1f : v); }
        private static float Lerp(float a, float b, float t) { return a + (b - a) * t; }

        public static void Render(Graphics g, CatSkin skin, CatPose pose, float angleRad, float cx, float cy, float scale, bool showShadow = true, bool showBones = false)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            float yaw = angleRad + pose.YawOffset;
            bool isBlack = skin == CatSkin.Black;

            Color furMain = isBlack ? Color.FromArgb(16, 16, 18) : Color.FromArgb(234, 140, 56);
            Color furStripe = isBlack ? Color.FromArgb(46, 46, 52) : Color.FromArgb(191, 94, 27);
            Color furRim = isBlack ? Color.FromArgb(56, 56, 62) : Color.FromArgb(245, 166, 92);
            Color creamSoft = Color.FromArgb(252, 228, 196);
            float borderPx = Math.Max(2.2f, scale * 0.112f);

            Func<Vec3, Projected> P = pt => Project(pt, yaw, cx, cy, scale);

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

            var pel = P(pose.Pelvis);
            var mid = P(pose.MidSpine);
            var ch = P(pose.Chest);
            var nk = P(pose.Neck);
            var hd = P(pose.Head);
            var eLB = P(pose.EarLBase); var eLT = P(pose.EarLTip);
            var eRB = P(pose.EarRBase); var eRT = P(pose.EarRTip);
            var flS = P(pose.FlShoulder); var flE = P(pose.FlElbow); var flP = P(pose.FlPaw);
            var frS = P(pose.FrShoulder); var frE = P(pose.FrElbow); var frP = P(pose.FrPaw);
            var blH = P(pose.BlHip); var blK = P(pose.BlKnee); var blHk = P(pose.BlHock); var blP = P(pose.BlPaw);
            var brH = P(pose.BrHip); var brK = P(pose.BrKnee); var brHk = P(pose.BrHock); var brP = P(pose.BrPaw);
            var tailP = new Projected[7];
            for (int i = 0; i < 7; i++) tailP[i] = P(pose.Tail[i]);

            var prims = new List<Primitive>();

            // Tail segments (skip loose tail protrusion when tucked tightly into rolling furball)
            if (pose.BallTuck < 0.5f)
            {
                for (int i = 0; i < 6; i++)
                {
                    var t0 = tailP[i];
                    var t1 = tailP[i + 1];
                    float r0 = scale * Lerp(0.115f, 0.078f, i / 6f);
                    float r1 = scale * Lerp(0.115f, 0.078f, (i + 1) / 6f);
                    Color col = (!isBlack && i % 2 == 1) ? furStripe : furMain;
                    prims.Add(new Primitive
                    {
                        Depth = (t0.Depth + t1.Depth) * 0.5f - 0.04f,
                        DrawBorder = (c, b) => DrawCapsule(c, t0, t1, r0 + b, r1 + b, Color.White),
                        DrawFill = c => DrawCapsule(c, t0, t1, r0, r1, col)
                    });
                }
            }

            Action<Projected, Projected, Projected, float, float, float> addFrontLeg = (s, e, p, uR, lR, pR) =>
            {
                prims.Add(new Primitive
                {
                    Depth = (s.Depth + e.Depth) * 0.5f,
                    DrawBorder = (c, b) => DrawCapsule(c, s, e, uR + b, lR + b, Color.White),
                    DrawFill = c => DrawCapsule(c, s, e, uR, lR, furMain)
                });
                prims.Add(new Primitive
                {
                    Depth = (e.Depth + p.Depth) * 0.5f + 0.01f,
                    DrawBorder = (c, b) => DrawCapsule(c, e, p, lR + b, pR + b, Color.White),
                    DrawFill = c =>
                    {
                        DrawCapsule(c, e, p, lR, pR, furMain);
                        if (!isBlack)
                        {
                            // Subtle dark-orange wrist stripe on orange tabby
                            float mx = Lerp(e.Sx, p.Sx, 0.45f), my = Lerp(e.Sy, p.Sy, 0.45f);
                            using (var pen = new Pen(furStripe, Math.Max(1.2f, scale * 0.036f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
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
                    DrawFill = c => DrawCapsule(c, k, hk, kR, pR, furMain)
                });
                prims.Add(new Primitive
                {
                    Depth = (hk.Depth + p.Depth) * 0.5f + 0.01f,
                    DrawBorder = (c, b) => DrawCapsule(c, hk, p, pR + b, pR + b, Color.White),
                    DrawFill = c => DrawCapsule(c, hk, p, pR, pR, furMain)
                });
            };

            if (pose.BallTuck < 0.5f)
            {
                float flScale = (pose.StrikeSide == 1 || pose.StrikeSide == 3) ? pose.StrikePawScale : 1f;
                float frScale = (pose.StrikeSide == 2 || pose.StrikeSide == 3) ? pose.StrikePawScale : 1f;
                addFrontLeg(flS, flE, flP, scale * 0.165f, scale * 0.135f * (1f + (flScale - 1f) * 0.45f), scale * 0.13f * flScale);
                addFrontLeg(frS, frE, frP, scale * 0.165f, scale * 0.135f * (1f + (frScale - 1f) * 0.45f), scale * 0.13f * frScale);
                addBackLeg(blH, blK, blHk, blP, scale * 0.21f, scale * 0.16f, scale * 0.135f);
                addBackLeg(brH, brK, brHk, brP, scale * 0.21f, scale * 0.16f, scale * 0.135f);
            }

            // Torso capsules (adjust chest width for sleek pear-shaped Sit pose)
            float pelR = pose.BallTuck > 0.5f ? scale * 0.46f : scale * Lerp(0.39f, 0.43f, pose.SitBlend);
            float midR = pose.BallTuck > 0.5f ? scale * 0.50f : scale * Lerp(0.41f, 0.37f, pose.SitBlend);
            float chR = pose.BallTuck > 0.5f ? scale * 0.46f : scale * Lerp(0.36f, 0.30f, pose.SitBlend);

            prims.Add(new Primitive
            {
                Depth = (pel.Depth + mid.Depth) * 0.5f,
                DrawBorder = (c, b) => DrawCapsule(c, pel, mid, pelR + b, midR + b, Color.White),
                DrawFill = c =>
                {
                    DrawCapsule(c, pel, mid, pelR, midR, furMain);
                    if (!isBlack)
                    {
                        float dx = mid.Sx - pel.Sx, dy = mid.Sy - pel.Sy;
                        float len = (float)Math.Sqrt(dx * dx + dy * dy) + 0.001f;
                        float nx = -dy / len, ny = dx / len;
                        using (var pen = new Pen(furStripe, Math.Max(1.4f, scale * 0.055f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        {
                            for (int k = 0; k < 2; k++)
                            {
                                float f = 0.28f + k * 0.44f;
                                float sx = Lerp(pel.Sx, mid.Sx, f), sy = Lerp(pel.Sy, mid.Sy, f);
                                c.DrawLine(pen, sx - nx * midR * 0.45f, sy - ny * midR * 0.45f, sx + nx * midR * 0.45f, sy + ny * midR * 0.45f);
                            }
                        }
                    }
                    else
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
                    if (!isBlack)
                    {
                        float dx = ch.Sx - mid.Sx, dy = ch.Sy - mid.Sy;
                        float len = (float)Math.Sqrt(dx * dx + dy * dy) + 0.001f;
                        float nx = -dy / len, ny = dx / len;
                        using (var pen = new Pen(furStripe, Math.Max(1.4f, scale * 0.055f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        {
                            for (int k = 0; k < 2; k++)
                            {
                                float f = 0.25f + k * 0.42f;
                                float sx = Lerp(mid.Sx, ch.Sx, f), sy = Lerp(mid.Sy, ch.Sy, f);
                                c.DrawLine(pen, sx - nx * chR * 0.45f, sy - ny * chR * 0.45f, sx + nx * chR * 0.45f, sy + ny * chR * 0.45f);
                            }
                        }
                        // Soft warm-cream belly patch when chest is facing viewer
                        Vec3 chFwd = CatRig.RotateY(new Vec3(1f, 0f, 0f), yaw);
                        if (chFwd.Z * CosP > -0.2f && pose.BallTuck < 0.5f)
                        {
                            var belly = P(new Vec3(pose.Chest.X + 0.14f, pose.Chest.Y - 0.16f, pose.Chest.Z));
                            using (var br = new SolidBrush(Color.FromArgb(175, creamSoft)))
                                c.FillEllipse(br, belly.Sx - scale * 0.16f, belly.Sy - scale * 0.18f, scale * 0.32f, scale * 0.36f);
                        }
                    }
                    else if (pose.SitBlend > 0.5f)
                    {
                        // Subtle dark-grey front leg crease lines visible in Sit/Loading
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
                DrawFill = c => DrawCapsule(c, ch, nk, chR * 0.85f, scale * 0.28f, furMain)
            });

            // Smooth Ears integrated into Head dome
            float earW = scale * (pose.BallTuck > 0.5f ? 0.16f : 0.22f);
            prims.Add(new Primitive
            {
                Depth = (eLB.Depth + eLT.Depth) * 0.5f,
                DrawBorder = (c, b) => DrawRoundedEar(c, hd, eLB, eLT, earW, b, Color.White),
                DrawFill = c => DrawRoundedEar(c, hd, eLB, eLT, earW, 0f, furMain)
            });
            prims.Add(new Primitive
            {
                Depth = (eRB.Depth + eRT.Depth) * 0.5f,
                DrawBorder = (c, b) => DrawRoundedEar(c, hd, eRB, eRT, earW, b, Color.White),
                DrawFill = c => DrawRoundedEar(c, hd, eRB, eRT, earW, 0f, furMain)
            });

            // Rounded Dome Head
            float headRx = scale * (pose.BallTuck > 0.5f ? 0.50f : 0.49f);
            float headRy = scale * (pose.BallTuck > 0.5f ? 0.48f : 0.45f);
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

                    if (!isBlack)
                    {
                        // 3 forehead tabby stripes
                        if (facingCam > -0.35f)
                        {
                            var browP = P(pose.Head + new Vec3(0.24f, 0.25f, 0f));
                            using (var pen = new Pen(furStripe, Math.Max(1.4f, scale * 0.045f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            {
                                for (int off = -1; off <= 1; off++)
                                {
                                    float topH = off == 0 ? 0.13f : 0.09f;
                                    c.DrawLine(pen, browP.Sx + off * scale * 0.085f, browP.Sy - scale * topH,
                                        browP.Sx + off * scale * 0.075f, browP.Sy + scale * 0.05f);
                                }
                            }
                        }
                        // Cheek stripes on outer left/right cheeks when face visible
                        if (facingCam > 0.05f)
                        {
                            var cheekL = P(pose.Head + new Vec3(0.20f, -0.08f, -0.38f));
                            var cheekR = P(pose.Head + new Vec3(0.20f, -0.08f, 0.38f));
                            using (var pen = new Pen(furStripe, Math.Max(1.1f, scale * 0.032f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            {
                                c.DrawLine(pen, cheekL.Sx - scale * 0.06f, cheekL.Sy - scale * 0.02f, cheekL.Sx + scale * 0.04f, cheekL.Sy);
                                c.DrawLine(pen, cheekL.Sx - scale * 0.05f, cheekL.Sy + scale * 0.05f, cheekL.Sx + scale * 0.04f, cheekL.Sy + scale * 0.05f);
                                c.DrawLine(pen, cheekR.Sx - scale * 0.04f, cheekR.Sy, cheekR.Sx + scale * 0.06f, cheekR.Sy - scale * 0.02f);
                                c.DrawLine(pen, cheekR.Sx - scale * 0.04f, cheekR.Sy + scale * 0.05f, cheekR.Sx + scale * 0.05f, cheekR.Sy + scale * 0.05f);
                            }
                        }
                    }
                    else
                    {
                        // Subtle chin/collar contour stroke on black cat
                        if (facingCam > -0.4f)
                        {
                            using (var pen = new Pen(furRim, Math.Max(1f, scale * 0.022f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                                c.DrawArc(pen, hd.Sx - headRx * 0.85f, hd.Sy - headRy * 0.65f, headRx * 1.70f, headRy * 1.50f, 25f, 110f);
                        }
                    }

                    // Eyes
                    Action<Vec3> drawEye = localOffset =>
                    {
                        Vec3 eyeWorld = pose.Head + localOffset;
                        Vec3 eyeNorm = CatRig.RotateY(new Vec3(0.88f, 0f, localOffset.Z * 1.25f), yaw + pose.HeadYaw);
                        float eyeDot = eyeNorm.Z * CosP + eyeNorm.Y * SinP;
                        if (eyeDot < 0.02f) return;

                        var ep = P(eyeWorld);
                        float squashX = Math.Max(0.42f, Math.Min(1f, 0.44f + eyeDot * 0.66f));
                        float er = scale * 0.112f;

                        if (pose.Eyes == EyeMode.Open)
                        {
                            if (isBlack)
                            {
                                // Signature bright golden-amber rings
                                using (var br = new SolidBrush(Color.FromArgb(242, 180, 46)))
                                    c.FillEllipse(br, ep.Sx - er * squashX, ep.Sy - er, er * 2f * squashX, er * 2f);
                                using (var br = new SolidBrush(Color.FromArgb(14, 14, 16)))
                                    c.FillEllipse(br, ep.Sx - er * 0.56f * squashX, ep.Sy - er * 0.56f, er * 1.12f * squashX, er * 1.12f);
                            }
                            else
                            {
                                // Orange cat: dark oval eyes with thin crisp cream-white ring
                                using (var br = new SolidBrush(Color.FromArgb(255, 248, 238)))
                                    c.FillEllipse(br, ep.Sx - er * 1.04f * squashX, ep.Sy - er * 1.06f, er * 2.08f * squashX, er * 2.12f);
                                using (var br = new SolidBrush(Color.FromArgb(24, 18, 16)))
                                    c.FillEllipse(br, ep.Sx - er * 0.84f * squashX, ep.Sy - er * 0.86f, er * 1.68f * squashX, er * 1.72f);
                            }
                        }
                        else if (pose.Eyes == EyeMode.Happy)
                        {
                            // Upward-curved happy arcs (⌒ ⌒)
                            Color lc = isBlack ? Color.FromArgb(242, 180, 46) : Color.FromArgb(86, 40, 14);
                            using (var pen = new Pen(lc, Math.Max(2f, scale * 0.044f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            {
                                float rx = er * 0.88f * squashX, ry = er * 0.88f;
                                c.DrawArc(pen, ep.Sx - rx, ep.Sy + er * 0.25f - ry, rx * 2f, ry * 2f, 205f, 130f);
                            }
                        }
                        else if (pose.Eyes == EyeMode.Sleep || pose.Eyes == EyeMode.Blink)
                        {
                            // Downward-curved sleep/blink arcs (︶ ︶)
                            Color lc = isBlack ? Color.FromArgb(242, 180, 46) : Color.FromArgb(86, 40, 14);
                            using (var pen = new Pen(lc, Math.Max(2f, scale * 0.044f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            {
                                float rx = er * 0.84f * squashX, ry = er * 0.84f;
                                c.DrawArc(pen, ep.Sx - rx, ep.Sy - er * 0.14f - ry, rx * 2f, ry * 2f, 25f, 130f);
                            }
                        }
                        else
                        {
                            // Drowsy / squint half-closed eyes
                            Color lc = isBlack ? Color.FromArgb(242, 180, 46) : Color.FromArgb(86, 40, 14);
                            using (var pen = new Pen(lc, Math.Max(2f, scale * 0.044f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            {
                                c.DrawLine(pen, ep.Sx - er * 0.72f * squashX, ep.Sy - er * 0.08f, ep.Sx + er * 0.72f * squashX, ep.Sy + er * 0.04f);
                            }
                        }
                    };

                    drawEye(new Vec3(0.37f, -0.05f, -0.20f));
                    drawEye(new Vec3(0.37f, -0.05f, 0.20f));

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

        public static void PlayMeow(float volume, float pitchBoost = 1f)
        {
            if (volume <= 0.02f) return;
            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    float dur = 0.28f;
                    int sr = 22050;
                    double ph = 0.0;
                    byte[] wav = BuildWav(dur, sr, t =>
                    {
                        float u = t / dur;
                        float freq = (u < 0.30f ? 840f + 380f * (u / 0.30f) : 1220f - 440f * ((u - 0.30f) / 0.70f)) * pitchBoost;
                        ph += 2.0 * Math.PI * freq / sr;
                        float env = (float)Math.Pow(Math.Sin(Math.PI * Math.Pow(u, 0.72)), 1.3);
                        float tone = (float)(Math.Sin(ph) * 0.74 + Math.Sin(ph * 2.0) * 0.20 + Math.Sin(ph * 3.0) * 0.06);
                        return tone * env * volume * 0.34f;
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
            if (volume <= 0.02f) return;
            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    float dur = 0.44f;
                    int sr = 22050;
                    byte[] wav = BuildWav(dur, sr, t =>
                    {
                        float u = t / dur;
                        float env = (float)Math.Sin(Math.PI * u);
                        float mod = 0.45f + 0.55f * (float)Math.Sin(2.0 * Math.PI * 24.0 * t);
                        float carrier = (float)(Math.Sin(2.0 * Math.PI * 95.0 * t) * 0.68 + Math.Sin(2.0 * Math.PI * 190.0 * t) * 0.32);
                        return carrier * mod * env * volume * 0.26f;
                    });
                    using (var ms = new MemoryStream(wav))
                    using (var sp = new SoundPlayer(ms))
                        sp.PlaySync();
                }
                catch { }
            });
        }

        public static void PlayPop(float volume)
        {
            if (volume <= 0.02f) return;
            int qVol = Math.Max(1, Math.Min(20, (int)Math.Round(volume * 20f)));
            byte[] cached;
            lock (CacheLock)
            {
                if (!PopCache.TryGetValue(qVol, out cached))
                {
                    float v = qVol / 20f;
                    float dur = 0.050f;
                    int sr = 22050;
                    double ph = 0.0;
                    cached = BuildWav(dur, sr, t =>
                    {
                        float u = t / dur;
                        float freq = 480f - 260f * u;
                        ph += 2.0 * Math.PI * freq / sr;
                        float env = (1f - u) * (1f - u);
                        return (float)Math.Sin(ph) * env * v * 0.18f;
                    });
                    PopCache[qVol] = cached;
                }
            }
            PlayWavAsync(cached);
        }
    }
}
