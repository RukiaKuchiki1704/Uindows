using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace UindowsDemo
{
    public partial class Form1 : Form
    {
        // Maps keys from Form1.cs to the keys you provided in colors.json
        private readonly Dictionary<string, string> colorKeyMap = new Dictionary<string, string>
        {
            {"window_bg", "window_bg"},
            {"sidebar_bg", "window_bg"}, 
            {"headerbar_bg", "header_bg"},
            {"headerbar_fg", "fg"},
            {"accent_bg", "accent_bg"}, 
            {"accent_fg", "fg"},
            {"view_bg", "content_bg"}, 
            {"error_bg", "error_bg"},
            {"card_bg", "card_bg"},
            {"card_fg", "card_fg"}
        };

        private Dictionary<string, int[]> colors = new();
        
        // Declare the Panel references
        private Panel header;
        private Panel mainContainer;

        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            LoadColors();
            BuildDesktop();
        }

        private void LoadColors()
        {
            try
            {
                var jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "colors.json");
                var json = File.ReadAllText(jsonPath);
                colors = JsonSerializer.Deserialize<Dictionary<string, int[]>>(json) ?? new();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading colors.json: " + ex.Message + ". Falling back to default colors.");
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            
            // Apply initial rounded corners
            this.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, this.Width, this.Height, 12, 12));
            
            // Add an event handler so the corners and controls are re-drawn/repositioned if the form is resized
            this.Resize += (s, ev) =>
            {
                // Re-apply region on resize to maintain rounded corners
                this.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, this.Width, this.Height, 12, 12));
                
                // Reposition the header controls dynamically
                if (header != null)
                {
                    // This will force the window controls to calculate their location based on the new Form width
                    AddWindowControls(header, true); 
                    header.BringToFront();
                }
            };
            
            // Ensure header is on top after initial load
            if (header != null) header.BringToFront();
        }

        private void BuildDesktop()
        {
            this.Text = "Uindows Demo";
            this.WindowState = FormWindowState.Normal;
            this.Size = new Size(1000, 700);
            this.CenterToScreen();
            this.BackColor = ColorFromJson("window_bg");

            // 1. Main Layout Container (Added first, but fills the whole space)
            mainContainer = new Panel();
            mainContainer.Dock = DockStyle.Fill;
            mainContainer.BackColor = ColorFromJson("window_bg");
            this.Controls.Add(mainContainer);

            // 1a. Sidebar
            Panel sidebar = new Panel();
            sidebar.Width = 250;
            sidebar.Dock = DockStyle.Left;
            sidebar.BackColor = ColorFromJson("sidebar_bg");
            mainContainer.Controls.Add(sidebar);

            BuildSidebar(sidebar);

            // 1b. Main Content Area
            Panel mainArea = new Panel();
            mainArea.Dock = DockStyle.Fill;
            mainArea.BackColor = ColorFromJson("view_bg");
            mainContainer.Controls.Add(mainArea);
            
            BuildMainSettingsContent(mainArea);
            
            // 2. Header bar (Added LAST to ensure it is rendered on top of the main container)
            header = new Panel();
            header.Height = 50;
            header.Dock = DockStyle.Top;
            header.BackColor = ColorFromJson("header_bg");
            this.Controls.Add(header); 

            // 2a. Header Title
            Label headerTitle = new Label();
            headerTitle.Text = "Settings";
            headerTitle.ForeColor = ColorFromJson("headerbar_fg");
            headerTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            headerTitle.Location = new Point(20, 12);
            headerTitle.AutoSize = true; // Ensure size is correct
            header.Controls.Add(headerTitle);

            // 2b. Window control buttons (Added last to the header, so they are on top of other header elements)
            AddWindowControls(header, false);
            
            // Add custom drag region
            header.MouseDown += Form_MouseDown;
            
            // Final Z-order enforcement
            header.BringToFront(); 
        }

        private void BuildSidebar(Panel sidebar)
        {
            // The sidebar items from the image (using Unicode for simple icons)
            var navItems = new (string Icon, string Text)[]
            {
                // Keeping original codes, relying on Segoe UI Symbol
                ("", "Wi-Fi"),
                ("", "Network"),
                (" bluetooth", "Bluetooth"), 
                ("", "Appearance"),
                ("", "Notifications"),
                ("", "Search"),
                ("", "Multitasking"),
                ("", "Applications"),
                ("", "Privacy"),
                ("", "Online Accounts"),
                ("", "Sharing"),
                ("", "Sound"),
                ("", "Power")
            };

            int yOffset = 20;
            foreach (var item in navItems)
            {
                var panel = CreateSidebarItem(item.Icon, item.Text, yOffset);
                sidebar.Controls.Add(panel);
                yOffset += 40;
            }
        }

        private Panel CreateSidebarItem(string icon, string text, int y)
        {
            Panel itemPanel = new Panel();
            itemPanel.Height = 35;
            itemPanel.Width = 230;
            itemPanel.Location = new Point(10, y);
            itemPanel.BackColor = ColorFromJson("sidebar_bg");
            itemPanel.Cursor = Cursors.Hand;

            // Icon Label
            Label iconLabel = new Label();
            iconLabel.Text = icon;
            // FIX: Use Segoe UI Symbol
            iconLabel.Font = new Font("Segoe UI Symbol", 14); 
            iconLabel.ForeColor = ColorFromJson("headerbar_fg");
            iconLabel.Location = new Point(10, 8);
            iconLabel.AutoSize = true;
            itemPanel.Controls.Add(iconLabel);

            // Text Label
            Label textLabel = new Label();
            textLabel.Text = text;
            textLabel.Font = new Font("Segoe UI", 10);
            textLabel.ForeColor = ColorFromJson("headerbar_fg");
            textLabel.Location = new Point(45, 10);
            textLabel.AutoSize = true;
            itemPanel.Controls.Add(textLabel);
            
            // Apply hover/click styling
            void SetColors(Color bg)
            {
                itemPanel.BackColor = bg;
                iconLabel.BackColor = bg;
                textLabel.BackColor = bg;
            }

            Color defaultBg = ColorFromJson("sidebar_bg");
            Color hoverBg = ColorFromJson("accent_bg");

            SetColors(defaultBg);

            itemPanel.MouseEnter += (s, e) => SetColors(hoverBg);
            itemPanel.MouseLeave += (s, e) => SetColors(defaultBg);
            
            // Transfer mouse events to children
            foreach(Control ctrl in itemPanel.Controls)
            {
                ctrl.MouseEnter += (s, e) => SetColors(hoverBg);
                ctrl.MouseLeave += (s, e) => SetColors(defaultBg);
            }


            // Highlight 'Network' as selected (like in the image)
            if (text == "Network")
            {
                // Ensure highlight styling is correct
                itemPanel.BackColor = hoverBg;
                iconLabel.BackColor = hoverBg;
                textLabel.BackColor = hoverBg;
                
                Panel selectedBar = new Panel();
                selectedBar.Width = 4;
                selectedBar.Height = 35;
                selectedBar.BackColor = ColorFromJson("highlight");
                selectedBar.Dock = DockStyle.Left;
                itemPanel.Controls.Add(selectedBar);
                selectedBar.BringToFront();
            }

            return itemPanel;
        }

        private void BuildMainSettingsContent(Panel mainArea)
        {
            Panel contentHeader = new Panel();
            contentHeader.Height = 50;
            contentHeader.Dock = DockStyle.Top;
            contentHeader.BackColor = ColorFromJson("view_bg");
            mainArea.Controls.Add(contentHeader);

            Label pathLabel = new Label();
            pathLabel.Text = "Settings > Network";
            pathLabel.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            pathLabel.ForeColor = Color.Gray; 
            pathLabel.Location = new Point(20, 15);
            contentHeader.Controls.Add(pathLabel);

            AddSettingSection(mainArea, "Wired", "Cable unplugged", 70);
            AddSettingSection(mainArea, "VPN", "Add a VPN connection", 150);
            
            AddMockCalculator(mainArea);
        }

        private void AddSettingSection(Panel parent, string title, string detail, int y)
        {
            Panel section = new Panel();
            section.Location = new Point(20, y);
            section.Size = new Size(500, 40);
            section.BackColor = ColorFromJson("view_bg");
            
            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            titleLabel.Location = new Point(0, 0);
            titleLabel.AutoSize = true;
            section.Controls.Add(titleLabel);
            
            Label detailLabel = new Label();
            detailLabel.Text = detail;
            detailLabel.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            detailLabel.ForeColor = Color.DarkGray;
            detailLabel.Location = new Point(titleLabel.Right + 10, 3);
            detailLabel.AutoSize = true;
            section.Controls.Add(detailLabel);
            
            Button cog = new Button();
            cog.Text = "⚙";
            cog.Font = new Font("Segoe UI Symbol", 10);
            cog.Location = new Point(460, 0);
            cog.Size = new Size(30, 30);
            cog.FlatStyle = FlatStyle.Flat;
            cog.FlatAppearance.BorderSize = 0;
            cog.BackColor = ColorFromJson("view_bg");
            cog.Click += (s, e) => MessageBox.Show($"Settings for {title}");
            section.Controls.Add(cog);
            
            parent.Controls.Add(section);
        }
        
        private void AddMockCalculator(Panel mainArea)
        {
            Panel calculatorPanel = new Panel();
            calculatorPanel.Size = new Size(300, 400);
            calculatorPanel.Location = new Point(mainArea.Width - 320, 70);
            calculatorPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            calculatorPanel.BackColor = ColorFromJson("card_bg");
            
            Label mockTitle = new Label();
            mockTitle.Text = "Calculato";
            mockTitle.Location = new Point(10, 10);
            mockTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            calculatorPanel.Controls.Add(mockTitle);
            
            Label numberDisplay = new Label();
            numberDisplay.Text = "985";
            numberDisplay.Location = new Point(10, 50);
            numberDisplay.Font = new Font("Segoe UI", 24, FontStyle.Regular);
            numberDisplay.AutoSize = true;
            calculatorPanel.Controls.Add(numberDisplay);
            
            for (int i = 0; i < 9; i++)
            {
                Button btn = new Button();
                btn.Text = (i + 1).ToString();
                btn.Size = new Size(50, 40);
                int row = i / 3;
                int col = i % 3;
                btn.Location = new Point(10 + col * 60, 150 + row * 50);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = ColorFromJson("accent_bg");
                calculatorPanel.Controls.Add(btn);
            }

            mainArea.Controls.Add(calculatorPanel);
        }

        private void AddWindowControls(Panel header, bool isResize)
        {
            int buttonSize = 35;
            int spacing = 5;
            int startX = this.Width - (buttonSize + spacing) * 3 - 5; 
            
            // On resize, only reposition (assuming they are the last three controls added)
            if (isResize && header.Controls.Count >= 3)
            {
                // Assuming the last 3 controls are the window buttons
                // Minimize (Header.Controls[header.Controls.Count - 3])
                // Maximize (Header.Controls[header.Controls.Count - 2])
                // Close (Header.Controls[header.Controls.Count - 1])
                
                int c = header.Controls.Count;
                // Check bounds before accessing
                if (c >= 3)
                {
                    header.Controls[c - 3].Location = new Point(startX, 7); 
                    header.Controls[c - 2].Location = new Point(startX + buttonSize + spacing, 7); 
                    header.Controls[c - 1].Location = new Point(startX + (buttonSize + spacing) * 2, 7);
                }
                return; // Exit if only repositioning
            }
            
            // Initial creation - remove old buttons if present from a previous run or call
            List<Control> buttonsToRemove = new List<Control>();
            foreach (Control ctrl in header.Controls)
            {
                // Assuming the buttons were the only controls with size 35x35
                if (ctrl is Button && ctrl.Size == new Size(35, 35))
                {
                    buttonsToRemove.Add(ctrl);
                }
            }
            foreach (Control ctrl in buttonsToRemove)
            {
                header.Controls.Remove(ctrl);
            }


            Button minimize = CreateHeaderButton("_", startX, ColorFromJson("header_bg"));
            minimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            header.Controls.Add(minimize);

            Button maximize = CreateHeaderButton("⬜", startX + buttonSize + spacing, ColorFromJson("header_bg"));
            maximize.Click += (s, e) => this.WindowState = this.WindowState == FormWindowState.Maximized ?
                FormWindowState.Normal : FormWindowState.Maximized;
            header.Controls.Add(maximize);

            Button close = CreateHeaderButton("X", startX + (buttonSize + spacing) * 2, ColorFromJson("error_bg"));
            close.Click += (s, e) => this.Close();
            header.Controls.Add(close);
            
            // Ensure controls are on top of the header
            minimize.BringToFront();
            maximize.BringToFront();
            close.BringToFront();
        }

        private Button CreateHeaderButton(string text, int x, Color bg)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(35, 35);
            btn.Location = new Point(x, 7);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = bg;
            btn.ForeColor = ColorFromJson("headerbar_fg");
            
            // Use Arial/Segoe UI for basic symbols (_ and X), Segoe UI Symbol for Maximize
            if (text == "⬜")
            {
                btn.Font = new Font("Segoe UI Symbol", 10, FontStyle.Regular);
            }
            else
            {
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }

            Color defaultBg = bg;
            Color hoverBg = defaultBg;
            
            if (text == "X") // Special hover for close button (use the highlight color for background)
            {
                hoverBg = ColorFromJson("error_bg"); 
            }
            else
            {
                // For Minimize/Maximize, just use a slightly different shade of the header_bg
                hoverBg = Color.FromArgb(defaultBg.R - 10, defaultBg.G - 10, defaultBg.B - 10);
            }

            btn.MouseEnter += (s, e) => btn.BackColor = hoverBg;
            btn.MouseLeave += (s, e) => btn.BackColor = defaultBg;
            return btn;
        }

        private Color ColorFromJson(string key)
        {
            string jsonKey = colorKeyMap.ContainsKey(key) ? colorKeyMap[key] : key;

            if (colors.ContainsKey(jsonKey))
            {
                var arr = colors[jsonKey];
                
                if (arr.Length >= 3)
                {
                    // Clamp values to 0-255 to prevent DomainException crash
                    int r = Math.Min(255, Math.Max(0, arr[0]));
                    int g = Math.Min(255, Math.Max(0, arr[1]));
                    int b = Math.Min(255, Math.Max(0, arr[2]));
                    return Color.FromArgb(r, g, b);
                }
            }
            return Color.Gray; 
        }

        // Methods for moving the borderless window
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        
        private void Form_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
        
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect, int nTopRect, int nRightRect, int nBottomRect,
            int nWidthEllipse, int nHeightEllipse
        );
    }
}