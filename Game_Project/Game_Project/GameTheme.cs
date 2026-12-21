using System;
using System.Collections.Generic;
using System.Text;

namespace Game_Project
{
    internal static class GameTheme
    {
        // Form ke saare buttons aur labels ko style karta hai
        public static void Apply(Form form)
        {
            form.StartPosition = FormStartPosition.CenterScreen;
            form.BackgroundImageLayout = ImageLayout.Stretch;    // image poore form mein aaye
            form.FormBorderStyle = FormBorderStyle.FixedSingle;  // size badal kar image na bigre
            form.MaximizeBox = false;

            for (int i = 0; i < form.Controls.Count; i++)
            {
                Button? b = form.Controls[i] as Button; //? to remove warnings
                if (b != null)
                {
                    StyleButton(b);
                }

                Label? l = form.Controls[i] as Label;
                if (l != null)
                {
                    StyleLabel(l);
                }
            }
        }

        private static void StyleButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = Color.FromArgb(10, 12, 45);      // gehra neela
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;

            b.FlatAppearance.BorderColor = Color.FromArgb(0, 229, 255);   // neon cyan kinara
            b.FlatAppearance.BorderSize = 3;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(147, 51, 234);   // hover par purple
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 46, 147);   // dabate waqt gulabi
        }

        private static void StyleLabel(Label l)
        {
            l.BackColor = Color.Transparent;      // peechay ka background nazar aaye
            l.ForeColor = Color.White;
            l.Font = new Font("Segoe UI", l.Font.Size, FontStyle.Bold);
        }
    }
}
