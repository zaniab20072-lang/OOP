using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace My_App.Forms
{
    internal static class Theme
    {
        // Color Palette 
        public static Color Background = ColorTranslator.FromHtml("#F6F0FF");
        public static Color Primary = ColorTranslator.FromHtml("#9365E8");
        public static Color PrimaryHover = ColorTranslator.FromHtml("#7C4DDB");
        public static Color Dark = ColorTranslator.FromHtml("#171321");
        public static Color Accent = ColorTranslator.FromHtml("#FF75B5");
        public static Color AccentHover = ColorTranslator.FromHtml("#FF9CCB");
        public static Color Secondary = ColorTranslator.FromHtml("#6E6785");
        public static Color TextColor = ColorTranslator.FromHtml("#171321");

        public static Color Deep = ColorTranslator.FromHtml("#4B2A8A");

        // For normal forms 
        public static void Apply(Form form)
        {
            form.BackColor = Background;
            form.StartPosition = FormStartPosition.CenterScreen;
                                                                                                                                                                   
            form.Paint += (s, e) =>
            {
                if (form.ClientRectangle.Width <= 0 || form.ClientRectangle.Height <= 0) return;
                using (LinearGradientBrush br = new LinearGradientBrush(
                    form.ClientRectangle,
                    Color.FromArgb(228, 214, 252),  
                    Color.FromArgb(252, 208, 232),
                    45f))
                {
                    e.Graphics.FillRectangle(br, form.ClientRectangle);
                }
            };
            form.Resize += (s, e) => form.Invalidate();

            StyleControls(form, false);
        }

        // for menu forms (main menu, etc.)
        public static void ApplyMenu(Form form)
        {
            form.BackColor = Dark;
            form.StartPosition = FormStartPosition.CenterScreen;

            form.Paint += (s, e) =>
            {
                if (form.ClientRectangle.Width <= 0 || form.ClientRectangle.Height <= 0) return;
                using (LinearGradientBrush br = new LinearGradientBrush(
                    form.ClientRectangle, Color.FromArgb(23, 19, 33), Color.FromArgb(88, 45, 150), 60f))
                {
                    e.Graphics.FillRectangle(br, form.ClientRectangle);
                }
            };
            form.Resize += (s, e) =>
            {
                form.Invalidate();
                CenterTitles(form);
            };

            StyleControls(form, true);
            CenterTitles(form);
        }

        // for image changes here 
        public static void ApplyOverImage(Form form)
        {
            form.StartPosition = FormStartPosition.CenterScreen;
            StyleControls(form, true);
        }
        public static void ApplyMenuImage(Form form, Image img, int overlayAlpha)
        {
            form.BackColor = Dark;
            form.StartPosition = FormStartPosition.CenterScreen;

            form.Paint += (s, e) =>
            {
                Rectangle r = form.ClientRectangle;
                if (r.Width <= 0 || r.Height <= 0) return;

                float scale = Math.Max((float)r.Width / img.Width, (float)r.Height / img.Height);
                float w = img.Width * scale;
                float h = img.Height * scale;
                float x = (r.Width - w) / 2;
                float y = (r.Height - h) / 2;

                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.DrawImage(img, x, y, w, h);

                using (SolidBrush overlay = new SolidBrush(Color.FromArgb(overlayAlpha, 23, 19, 33)))
                {
                    e.Graphics.FillRectangle(overlay, r);
                }
            };

            form.Resize += (s, e) =>
            {
                form.Invalidate();
                CenterTitles(form);
            };

            StyleControls(form, true);
            CenterTitles(form);
        }

        private static void CenterTitles(Form form)
        {
            foreach (Control c in form.Controls)
            {
                Label l = c as Label;
                if (l == null) continue;

                bool isTitle = (l.Font.Name == "Georgia");
                bool isTagline = (l.Name == "lblTagline");
                if (!isTitle && !isTagline) continue;

                l.AutoSize = true;

                if (isTitle)
                {
                    // jab tak text form mein na samaye, font chhota karte jao
                    float size = 20f;
                    int maxWidth = form.ClientSize.Width - 40;
                    while (size > 10f)
                    {
                        using (Font f = new Font("Georgia", size, FontStyle.Bold))
                        {
                            if (TextRenderer.MeasureText(l.Text, f).Width <= maxWidth) break;
                        }
                        size -= 1f;
                    }
                    l.Font = new Font("Georgia", size, FontStyle.Bold);
                }

                l.Left = (form.ClientSize.Width - l.Width) / 2;
            }
        }

        private static void StyleControls(Control parent, bool menu)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button) StyleButton((Button)c, menu);
                else if (c is DataGridView) StyleGrid((DataGridView)c);
                else if (c is Label) StyleLabel((Label)c, menu);
                else if (c is TextBox)
                {
                    c.BackColor = Color.White;
                    c.Font = new Font("Segoe UI", 10.5f);
                }
                else if (c is ComboBox)
                {
                    ComboBox cb = (ComboBox)c;
                    cb.Font = new Font("Segoe UI", 10.5f);
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.BackColor = Color.White;
                }

                if (c.HasChildren) StyleControls(c, menu);
            }
        }

        private static void StyleLabel(Label l, bool menu)
        {
            l.BackColor = Color.Transparent;

            if (menu)
            {
                if (l.Name == "lblTagline")
                {
                    l.ForeColor = Accent;
                    l.Font = new Font("Segoe UI", 13f, FontStyle.Italic);
                }
                else if (l.Name == "lblTitle" || l.Font.Size >= 14f)
                {
                    l.ForeColor = Color.White;
                    l.Font = new Font("Georgia", 20f, FontStyle.Bold);
                }
                else
                {
                    l.ForeColor = Color.White;
                    l.Font = new Font("Segoe UI", 11f);
                }
                return;
            }

            if (l.Font.Size >= 14f)
            {
                l.ForeColor = Dark;
                l.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
            }
            else
            {
                l.ForeColor = TextColor;
                l.Font = new Font("Segoe UI", 10.5f);
            }
        }

        private static void StyleButton(Button b, bool menu)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Cursor = Cursors.Hand;
            b.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

            string n = b.Name.ToLower();
            bool isBack = (n == "btnback" || n == "btnlogout" || n == "btnexit" || n == "btnclear");

            if (isBack)
            {
                b.BackColor = Color.FromArgb(90, 82, 115);      
                b.ForeColor = Color.White;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 112, 145);
            }
            else if (menu)
            {
                b.BackColor = Accent;
                b.ForeColor = Dark;
                b.FlatAppearance.MouseOverBackColor = AccentHover;
            }
            
            else
            {
                    b.BackColor = Deep;
                    b.ForeColor = Color.White;
                    b.FlatAppearance.MouseOverBackColor = Primary;  
            }
            

            Round(b, 14);
        }

        private static void StyleGrid(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.EnableHeadersVisualStyles = false;
            g.RowHeadersVisible = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Dark;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Dark;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 36;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10f);
            g.DefaultCellStyle.SelectionBackColor = Accent;
            g.DefaultCellStyle.SelectionForeColor = Dark;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(237, 228, 255);
            g.GridColor = Color.FromArgb(220, 207, 247);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.RowTemplate.Height = 30;
        }

        // Round Corners for Controls   
        public static void Round(Control c, int radius)
        {
            Action apply = () =>
            {
                if (c.Width <= 0 || c.Height <= 0) return;
                int d = Math.Min(radius, c.Height / 2) * 2;
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddArc(0, 0, d, d, 180, 90);
                    path.AddArc(c.Width - d, 0, d, d, 270, 90);
                    path.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
                    path.AddArc(0, c.Height - d, d, d, 90, 90);
                    path.CloseFigure();
                    c.Region = new Region(path);
                }
            };
            apply();
            c.SizeChanged += (s, e) => apply();
        }
    }
}