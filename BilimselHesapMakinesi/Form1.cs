using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BilimselHesapMakinesi
{
    public partial class Form1 : Form
    {
        private MenuStrip menuStrip;
        private bool isDarkMode = true;
        private bool isTurkish = true;

        public Form1()
        {
            InitializeComponent();
            this.MouseDown += Form1_MouseDown; // Form sürükleme
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Form ayarlarý
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Width = 600;
            this.Height = 600;

            // Yuvarlak köþeler
            int radius = 30;
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            path.AddArc(new Rectangle(this.Width - radius, 0, radius, radius), 270, 90);
            path.AddArc(new Rectangle(this.Width - radius, this.Height - radius, radius, radius), 0, 90);
            path.AddArc(new Rectangle(0, this.Height - radius, radius, radius), 90, 90);
            path.CloseFigure();
            this.Region = new Region(path);

            // MenüStrip oluþtur
            menuStrip = new MenuStrip();
            menuStrip.Dock = DockStyle.Top;
            menuStrip.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            menuStrip.Padding = new Padding(0, 5, 0, 5);
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // Menü ve renkleri ayarla
            SetMenuColors();
            BuildMenu();
        }

        private void SetMenuColors()
        {
            menuStrip.Renderer = new CustomMenuRenderer(
                isDarkMode ? ColorTranslator.FromHtml("#17161B") : ColorTranslator.FromHtml("#EDE8F5"),
                isDarkMode ? ColorTranslator.FromHtml("#28272C") : ColorTranslator.FromHtml("#B2A6D9"),
                isDarkMode ? ColorTranslator.FromHtml("#F1F1F3") : ColorTranslator.FromHtml("#2D2C38")
            );
        }

        private void BuildMenu()
        {
            menuStrip.Items.Clear();

            Color btnNormal = isDarkMode ? ColorTranslator.FromHtml("#17161B") : ColorTranslator.FromHtml("#EDE8F5");
            Color btnHover = isDarkMode ? ColorTranslator.FromHtml("#28272C") : ColorTranslator.FromHtml("#B2A6D9");
            Color btnFore = isDarkMode ? ColorTranslator.FromHtml("#F1F1F3") : ColorTranslator.FromHtml("#2D2C38");

            // 1. Tür
            ToolStripMenuItem tur = new ToolStripMenuItem(isTurkish ? "Tür" : "Type");
            tur.DropDownItems.Add(isTurkish ? "Temel" : "Basic");
            tur.DropDownItems.Add(isTurkish ? "Bilimsel" : "Scientific");
            tur.DropDownItems.Add(isTurkish ? "Grafik" : "Graph");
            tur.DropDownItems.Add(isTurkish ? "Fonksiyon" : "Function");
            menuStrip.Items.Add(tur);

            // 2. Görünüm
            ToolStripMenuItem gorunum = new ToolStripMenuItem(isTurkish ? "Görünüm" : "Appearance");

            ToolStripMenuItem tema = new ToolStripMenuItem(isTurkish ? "Tema" : "Theme");
            ToolStripMenuItem acik = new ToolStripMenuItem(isTurkish ? "Açýk" : "Light");
            ToolStripMenuItem koyu = new ToolStripMenuItem(isTurkish ? "Koyu" : "Dark");
            acik.Click += (s, e) => { isDarkMode = false; SetMenuColors(); BuildMenu(); };
            koyu.Click += (s, e) => { isDarkMode = true; SetMenuColors(); BuildMenu(); };
            tema.DropDownItems.Add(acik);
            tema.DropDownItems.Add(koyu);

            ToolStripMenuItem dil = new ToolStripMenuItem(isTurkish ? "Dil" : "Language");
            ToolStripMenuItem turkce = new ToolStripMenuItem("Türkçe");
            ToolStripMenuItem ingilizce = new ToolStripMenuItem("English");
            turkce.Click += (s, e) => { isTurkish = true; BuildMenu(); };
            ingilizce.Click += (s, e) => { isTurkish = false; BuildMenu(); };
            dil.DropDownItems.Add(turkce);
            dil.DropDownItems.Add(ingilizce);

            gorunum.DropDownItems.Add(tema);
            gorunum.DropDownItems.Add(dil);
            menuStrip.Items.Add(gorunum);

            // 3. Ayarlar
            ToolStripMenuItem ayarlar = new ToolStripMenuItem(isTurkish ? "Ayarlar" : "Settings");
            ayarlar.Click += (s, e) => { MessageBox.Show(isTurkish ? "Ayarlar týklandý!" : "Settings clicked!"); };
            menuStrip.Items.Add(ayarlar);

            // 4. Yardým
            ToolStripMenuItem yardim = new ToolStripMenuItem(isTurkish ? "Yardým" : "Help");
            yardim.Click += (s, e) => { MessageBox.Show(isTurkish ? "Yardým týklandý!" : "Help clicked!"); };
            menuStrip.Items.Add(yardim);

            // 5. Kullanýcý
            ToolStripMenuItem kullanici = new ToolStripMenuItem(isTurkish ? "Kullanýcý" : "User");
            kullanici.Click += (s, e) => { MessageBox.Show(isTurkish ? "Kullanýcý týklandý!" : "User clicked!"); };
            menuStrip.Items.Add(kullanici);

            // Saðdaki X butonu
            ToolStripButton btnKapat = new ToolStripButton("X");
            btnKapat.Alignment = ToolStripItemAlignment.Right;
            btnKapat.ForeColor = btnFore;
            btnKapat.BackColor = btnNormal;
            btnKapat.Font = new Font(menuStrip.Font, FontStyle.Bold);
            btnKapat.AutoSize = false;
            btnKapat.Size = new Size(50, menuStrip.Height);
            btnKapat.Margin = new Padding(0, 0, 15, 0);
            btnKapat.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnKapat.MouseEnter += (s, e) => { btnKapat.BackColor = btnHover; };
            btnKapat.MouseLeave += (s, e) => { btnKapat.BackColor = btnNormal; };
            btnKapat.Click += (s, e) => { this.Close(); };
            menuStrip.Items.Add(btnKapat);

            // Saðdaki _ butonu
            ToolStripButton btnKucult = new ToolStripButton("_");
            btnKucult.Alignment = ToolStripItemAlignment.Right;
            btnKucult.ForeColor = btnFore;
            btnKucult.BackColor = btnNormal;
            btnKucult.Font = new Font(menuStrip.Font, FontStyle.Bold);
            btnKucult.AutoSize = false;
            btnKucult.Size = new Size(50, menuStrip.Height);
            btnKucult.Margin = new Padding(0, 0, 15, 0);
            btnKucult.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnKucult.MouseEnter += (s, e) => { btnKucult.BackColor = btnHover; };
            btnKucult.MouseLeave += (s, e) => { btnKucult.BackColor = btnNormal; };
            btnKucult.Click += (s, e) => { this.WindowState = FormWindowState.Minimized; };
            menuStrip.Items.Add(btnKucult);
        }

        // Form sürükleme
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;
        [DllImport("User32.dll")] public static extern bool ReleaseCapture();
        [DllImport("User32.dll")] public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }
    }

    // Menü renderer
    public class CustomMenuRenderer : ToolStripProfessionalRenderer
    {
        private Color normalColor;
        private Color hoverColor;
        private Color foreColor;

        public CustomMenuRenderer(Color normal, Color hover, Color fore) : base(new CustomColors(normal, hover))
        {
            normalColor = normal;
            hoverColor = hover;
            foreColor = fore;
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected)
                e.Graphics.FillRectangle(new SolidBrush(hoverColor), e.Item.ContentRectangle);
            else
                e.Graphics.FillRectangle(new SolidBrush(normalColor), e.Item.ContentRectangle);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = foreColor;
            base.OnRenderItemText(e);
        }
    }

    public class CustomColors : ProfessionalColorTable
    {
        private Color normal;
        private Color hover;
        public CustomColors(Color normal, Color hover)
        {
            this.normal = normal;
            this.hover = hover;
        }
        public override Color MenuItemSelected => hover;
        public override Color MenuItemSelectedGradientBegin => hover;
        public override Color MenuItemSelectedGradientEnd => hover;
        public override Color MenuStripGradientBegin => normal;
        public override Color MenuStripGradientEnd => normal;
    }
}
