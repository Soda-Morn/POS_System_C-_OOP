using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MartPOS
{
    // Theme: keep all colors and drawing in one place, so every page looks the same
    internal class Theme
    {
        public static Color Navy = Color.FromArgb(31, 41, 55);
        public static Color NavyHover = Color.FromArgb(55, 65, 81);
        public static Color Back = Color.FromArgb(243, 244, 246);
        public static Color Border = Color.FromArgb(229, 231, 235);
        public static Color Text = Color.FromArgb(17, 24, 39);
        public static Color Gray = Color.FromArgb(107, 114, 128);
        public static Color LightGray = Color.FromArgb(156, 163, 175);
        public static Color Soft = Color.FromArgb(249, 250, 251);

        public static Color Green = Color.FromArgb(22, 163, 74);
        public static Color Red = Color.FromArgb(220, 38, 38);
        public static Color Orange = Color.FromArgb(234, 88, 12);
        public static Color Blue = Color.FromArgb(37, 99, 235);

        public static Color LightGreen = Color.FromArgb(220, 252, 231);
        public static Color LightRed = Color.FromArgb(254, 226, 226);
        public static Color LightOrange = Color.FromArgb(255, 237, 213);
        public static Color LightBlue = Color.FromArgb(219, 234, 254);

        // Icon codes from the Windows font "Segoe MDL2 Assets"
        public const string IconDashboard = "";
        public const string IconCart = "";
        public const string IconBox = "";
        public const string IconPeople = "";
        public const string IconHistory = "";
        public const string IconLogout = "";
        public const string IconSearch = "";
        public const string IconRefresh = "";
        public const string IconAdd = "";
        public const string IconMinus = "";
        public const string IconDelete = "";
        public const string IconEdit = "";
        public const string IconCheck = "";
        public const string IconClose = "";
        public const string IconPrint = "";
        public const string IconCard = "";
        public const string IconBank = "";
        public const string IconShop = "";
        public const string IconCalendar = "";
        public const string IconUser = "";
        public const string IconPercent = "";
        public const string IconTrend = "";
        public const string IconReceipt = "";
        public const string IconWarning = "";
        public const string IconTag = "";
        public const string IconLock = "";

        // Draw an icon into a small picture
        public static Bitmap Icon(string code, Color color, int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            Graphics g = Graphics.FromImage(bmp);
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            Font font = new Font("Segoe MDL2 Assets", size * 0.7f, GraphicsUnit.Pixel);
            StringFormat center = new StringFormat();
            center.Alignment = StringAlignment.Center;
            center.LineAlignment = StringAlignment.Center;
            g.DrawString(code, font, new SolidBrush(color), new RectangleF(0, 0, size, size), center);
            g.Dispose();
            return bmp;
        }

        // ---------- Category colors and icons ----------
        public static string CategoryIcon(string category)
        {
            if (category == "Drinks")
            {
                return ""; // cup
            }
            else if (category == "Snacks")
            {
                return ""; // snack
            }
            else if (category == "Food")
            {
                return ""; // shopping bag
            }
            else if (category == "Household")
            {
                return ""; // home
            }
            else if (category == "Personal Care")
            {
                return ""; // heart
            }
            return IconTag;
        }

        public static Color CategoryBack(string category)
        {
            if (category == "Drinks")
            {
                return Color.FromArgb(224, 242, 254);
            }
            else if (category == "Snacks")
            {
                return Color.FromArgb(255, 237, 213);
            }
            else if (category == "Food")
            {
                return Color.FromArgb(220, 252, 231);
            }
            else if (category == "Household")
            {
                return Color.FromArgb(237, 233, 254);
            }
            else if (category == "Personal Care")
            {
                return Color.FromArgb(252, 231, 243);
            }
            return Color.FromArgb(243, 244, 246);
        }

        public static Color CategoryFore(string category)
        {
            if (category == "Drinks")
            {
                return Color.FromArgb(3, 105, 161);
            }
            else if (category == "Snacks")
            {
                return Color.FromArgb(194, 65, 12);
            }
            else if (category == "Food")
            {
                return Color.FromArgb(21, 128, 61);
            }
            else if (category == "Household")
            {
                return Color.FromArgb(109, 40, 217);
            }
            else if (category == "Personal Care")
            {
                return Color.FromArgb(190, 24, 93);
            }
            return Gray;
        }

        // ---------- Product picture ----------
        // 1. Use the photo the user chose
        // 2. Or use Images\P001.jpg (or .png) next to the .exe
        // 3. If there is no photo, draw a soft box with the category icon
        public static Image ProductImage(Product p, int width, int height)
        {
            string path = p.ImagePath;
            if (path == "" || File.Exists(path) == false)
            {
                path = Application.StartupPath + "\\Images\\" + p.ProductId + ".jpg";
            }
            if (File.Exists(path) == false)
            {
                path = Application.StartupPath + "\\Images\\" + p.ProductId + ".png";
            }
            if (File.Exists(path))
            {
                return LoadPhoto(path, width, height);
            }

            Bitmap bmp = new Bitmap(width, height);
            Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.Clear(CategoryBack(p.Category));

            // A white circle in the middle, and the icon on it
            int circle = Math.Min(width, height) * 62 / 100;
            Rectangle rc = new Rectangle((width - circle) / 2, (height - circle) / 2, circle, circle);
            g.FillEllipse(new SolidBrush(Color.FromArgb(150, Color.White)), rc);
            Font font = new Font("Segoe MDL2 Assets", circle * 0.45f, GraphicsUnit.Pixel);
            StringFormat center = new StringFormat();
            center.Alignment = StringAlignment.Center;
            center.LineAlignment = StringAlignment.Center;
            g.DrawString(CategoryIcon(p.Category), font, new SolidBrush(CategoryFore(p.Category)), rc, center);
            g.Dispose();
            return bmp;
        }

        // Load the photo and cut it to fill the box (like "cover"), so the file is not locked
        private static Image LoadPhoto(string path, int width, int height)
        {
            Image photo = Image.FromFile(path);
            Bitmap bmp = new Bitmap(width, height);
            Graphics g = Graphics.FromImage(bmp);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            double scale = Math.Max((double)width / photo.Width, (double)height / photo.Height);
            int w = (int)(photo.Width * scale);
            int h = (int)(photo.Height * scale);
            g.DrawImage(photo, (width - w) / 2, (height - h) / 2, w, h);
            g.Dispose();
            photo.Dispose();
            return bmp;
        }

        // ---------- Rounded corners ----------
        public static GraphicsPath RoundPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Make a control round (and keep it round when the size changes)
        public static void MakeRound(Control c)
        {
            SetRegion(c, null);
            c.Resize += SetRegion;
        }

        private static void SetRegion(object sender, EventArgs e)
        {
            Control c = (Control)sender;
            if (c.Width > 0 && c.Height > 0)
            {
                c.Region = new Region(RoundPath(new Rectangle(0, 0, c.Width, c.Height), 8));
                c.Invalidate();
            }
        }

        // Round + gray border line (for cards, panels and white buttons)
        public static void MakeCard(Control c)
        {
            MakeRound(c);
            c.Paint += DrawBorder;
        }

        private static void DrawBorder(object sender, PaintEventArgs e)
        {
            Control c = (Control)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Pen pen = new Pen(Border, 1.5f);
            e.Graphics.DrawPath(pen, RoundPath(new Rectangle(0, 0, c.Width - 1, c.Height - 1), 8));
            pen.Dispose();
        }

        // ---------- Buttons ----------
        public static void DarkButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = NavyHover;
            b.FlatAppearance.MouseDownBackColor = Text;
            b.BackColor = Navy;
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
            MakeRound(b);
        }

        public static void WhiteButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Soft;
            b.FlatAppearance.MouseDownBackColor = Back;
            b.BackColor = Color.White;
            b.ForeColor = Text;
            b.Cursor = Cursors.Hand;
            MakeCard(b);
        }

        // ---------- Money ----------
        public static string Money(double value)
        {
            return "$" + value.ToString("#,##0.00");
        }

        // ---------- Table ----------
        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Border;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 40;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Soft;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Gray;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Soft;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Text;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dgv.DefaultCellStyle.SelectionForeColor = Text;
            dgv.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
        }

        // Color the status cell like a small badge
        public static void StatusCell(DataGridViewCell cell, string status)
        {
            cell.Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            if (status == "Out of stock" || status == "Expired" || status == "Void")
            {
                cell.Style.ForeColor = Red;
            }
            else if (status == "Low stock")
            {
                cell.Style.ForeColor = Orange;
            }
            else if (status == "VIP")
            {
                cell.Style.ForeColor = Blue;
            }
            else
            {
                cell.Style.ForeColor = Green;
            }
            cell.Style.SelectionForeColor = cell.Style.ForeColor;
        }
    }
}
