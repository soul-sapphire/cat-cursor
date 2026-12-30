using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace CatCursorWin
{
    public static class PreviewRunner
    {
        public static void Main(string[] args)
        {
            string outPath = args.Length > 0 ? args[0] : "cat_preview.png";
            int cols = 5, rows = 4;
            int cellW = 180, cellH = 170;
            using (var bmp = new Bitmap(cols * cellW, rows * cellH, PixelFormat.Format32bppArgb))
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(239, 239, 239));
                var samples = new[]
                {
                    new { Skin = CatSkin.Black, Anim = AnimationId.Walk, T = 0.2f, Ang = (float)(Math.PI * 0.75), Label = "Black Walk SW", Bones = false },
                    new { Skin = CatSkin.Black, Anim = AnimationId.Walk, T = 0.2f, Ang = (float)Math.PI, Label = "Black Walk W", Bones = false },
                    new { Skin = CatSkin.Black, Anim = AnimationId.Sit, T = 0.1f, Ang = (float)(Math.PI * 0.72), Label = "Black Sit", Bones = false },
                    new { Skin = CatSkin.Black, Anim = AnimationId.Meow, T = 0.45f, Ang = (float)(Math.PI * 0.68), Label = "Black Meow", Bones = false },
                    new { Skin = CatSkin.Black, Anim = AnimationId.PurrTurn, T = 0.30f, Ang = (float)(Math.PI * 0.68), Label = "Black Purr Bones", Bones = true },

                    new { Skin = CatSkin.Black, Anim = AnimationId.SpinFall, T = 0.50f, Ang = (float)(Math.PI * 0.75), Label = "Black SpinFall", Bones = false },
                    new { Skin = CatSkin.Black, Anim = AnimationId.Sleep, T = 0.35f, Ang = (float)(Math.PI * 0.72), Label = "Black Sleep", Bones = false },
                    new { Skin = CatSkin.Black, Anim = AnimationId.Stretch, T = 0.50f, Ang = (float)(Math.PI * 0.75), Label = "Black Stretch", Bones = false },
                    new { Skin = CatSkin.Black, Anim = AnimationId.BothPaws, T = 0.42f, Ang = (float)(Math.PI * 0.52), Label = "Black BothPaws", Bones = false },
                    new { Skin = CatSkin.Black, Anim = AnimationId.Loading, T = 0.25f, Ang = (float)(Math.PI * 0.55), Label = "Black Loading", Bones = false },

                    new { Skin = CatSkin.Orange, Anim = AnimationId.Walk, T = 0.2f, Ang = (float)(Math.PI * 0.75), Label = "Orange Walk SW", Bones = false },
                    new { Skin = CatSkin.Orange, Anim = AnimationId.Sit, T = 0.1f, Ang = (float)(Math.PI * 0.72), Label = "Orange Sit", Bones = false },
                    new { Skin = CatSkin.Orange, Anim = AnimationId.Meow, T = 0.45f, Ang = (float)(Math.PI * 0.68), Label = "Orange Meow", Bones = false },
                    new { Skin = CatSkin.Orange, Anim = AnimationId.PurrTurn, T = 0.15f, Ang = (float)(Math.PI * 0.68), Label = "Orange Purr", Bones = false },
                    new { Skin = CatSkin.Orange, Anim = AnimationId.Sleep, T = 0.35f, Ang = (float)(Math.PI * 0.72), Label = "Orange Sleep", Bones = false },

                    new { Skin = CatSkin.Black, Anim = AnimationId.LeftPaw, T = 0.32f, Ang = (float)(Math.PI * 0.72), Label = "Black LeftPaw Hit", Bones = false },
                    new { Skin = CatSkin.Black, Anim = AnimationId.RightPaw, T = 0.28f, Ang = (float)(Math.PI * 0.72), Label = "Black RightPaw Hit", Bones = false },
                    new { Skin = CatSkin.Black, Anim = AnimationId.YarnPounce, T = 0.50f, Ang = (float)(Math.PI * 0.75), Label = "Black YarnPounce", Bones = false },
                    new { Skin = CatSkin.Orange, Anim = AnimationId.YarnBat, T = 0.14f, Ang = (float)(Math.PI * 0.75), Label = "Orange YarnBat", Bones = false },
                    new { Skin = CatSkin.Orange, Anim = AnimationId.BothPaws, T = 0.44f, Ang = (float)(Math.PI * 0.52), Label = "Orange BothPaws", Bones = false },
                };

                using (var fnt = new Font("Segoe UI", 9f))
                using (var br = new SolidBrush(Color.FromArgb(40, 40, 40)))
                {
                    for (int i = 0; i < samples.Length; i++)
                    {
                        int col = i % cols, row = i / cols;
                        float cx = col * cellW + cellW * 0.5f;
                        float cy = row * cellH + cellH * 0.74f;
                        var s = samples[i];
                        var pose = CatRig.Evaluate(s.Anim, s.T);
                        CatRenderer.Render(g, s.Skin, pose, s.Ang, cx, cy, 40f, true, s.Bones);
                        g.DrawString(s.Label, fnt, br, col * cellW + 10, row * cellH + cellH - 22);
                    }
                }
                bmp.Save(outPath, ImageFormat.Png);
            }
        }
    }
}
