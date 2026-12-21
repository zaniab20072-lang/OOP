using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Game_Project
{
    internal class GlowLabel : Label
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;

            // Text hamesha beech mein
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;

            // 1) Neeche halka cyan glow (text ko thora thora idhar udhar draw karke)
            using (Brush glow = new SolidBrush(Color.FromArgb(40, 0, 229, 255)))
            {
                for (int dx = -4; dx <= 4; dx += 2)
                {
                    for (int dy = -4; dy <= 4; dy += 2)
                    {
                        g.DrawString(Text, Font, glow, new RectangleF(dx, dy, Width, Height), sf);
                    }
                }
            }

            // 2) Upar safed se cyan gradient wala text
            RectangleF rect = new RectangleF(0, 0, Width, Height);
            using (LinearGradientBrush br = new LinearGradientBrush(rect, Color.White, Color.FromArgb(0, 229, 255), 90f))
            {
                g.DrawString(Text, Font, br, rect, sf);
            }
        }
    }
}