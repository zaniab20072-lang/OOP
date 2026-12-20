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
            b.BackColor = Color.FromArgb(0, 229, 255);     // chamakdar cyan
            b.ForeColor = Color.FromArgb(11, 11, 43);      // gehra text
            b.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;

            b.FlatAppearance.BorderColor = Color.White;    // safed kinara
            b.FlatAppearance.BorderSize = 3;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 214, 0);   // hover par peela
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 140, 0);   // dabate waqt narangi
        }

        private static void StyleLabel(Label l)
        {
            l.BackColor = Color.Transparent;      // peechay ka background nazar aaye
            l.ForeColor = Color.White;
            l.Font = new Font("Segoe UI", l.Font.Size, FontStyle.Bold);
        }
    }
}
