
using ArbayFarmWinForms.Models;

namespace ArbayFarmWinForms.Forms
{
    internal static class ArbayFarmShell
    {
        internal static readonly Color Primary = Color.FromArgb(0, 43, 18);
        internal static readonly Color Secondary = Color.FromArgb(41, 107, 60);
        internal static readonly Color Background = Color.FromArgb(241, 252, 242);
        internal static readonly Color Surface = Color.White;
        internal static readonly Color SoftGreen = Color.FromArgb(235, 247, 236);
        internal static readonly Color TextMuted = Color.FromArgb(90, 105, 94);

        internal static Panel Build(Form form, Pengguna pengguna, string activePage)
        {
            EnsurePageAccess(pengguna, activePage);

            form.SuspendLayout();
            form.Controls.Clear();

            form.Text = $"{activePage} - Arbay Farm POS";
            form.BackColor = Background;
            form.Font = new Font("Segoe UI", 9F);
            form.AutoScaleMode = AutoScaleMode.Dpi;
            form.AutoScaleDimensions = new SizeF(96F, 96F);
            form.ClientSize = new Size(1264, 681);
            form.MinimumSize = new Size(1080, 650);
            form.StartPosition = FormStartPosition.CenterScreen;
            form.WindowState = FormWindowState.Maximized;

            // SIDEBAR
            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Primary,
                Padding = new Padding(10, 10, 10, 8)
            };

            var brand = MakeLabel("ARBAY FARM POS", 10F, FontStyle.Bold, Color.White);
            brand.SetBounds(14, 12, 190, 28);
            sidebar.Controls.Add(brand);

            // INFORMASI PENGGUNA
            var userPanel = new Panel
            {
                BackColor = Color.FromArgb(19, 66, 36),
                Location = new Point(10, 48),
                Size = new Size(200, 62)
            };

            var name = MakeLabel(pengguna.Nama, 9.5F, FontStyle.Bold, Color.White);
            name.SetBounds(10, 8, 178, 21);

            var role = MakeLabel(
                pengguna.HakAkses(),
                8.5F,
                FontStyle.Regular,
                Color.FromArgb(160, 210, 169));

            role.SetBounds(10, 32, 178, 18);

            userPanel.Controls.Add(name);
            userPanel.Controls.Add(role);
            sidebar.Controls.Add(userPanel);

            // MENU NAVIGASI
            var nav = new[]
            {
                ("Dashboard", "Dashboard"),
                ("Data Produk", "Produk"),
                ("Transaksi Penjualan", "Transaksi"),
                ("Data Pelanggan", "Pelanggan"),
                ("Laporan Penjualan", "Laporan")
            }.Where(item => HasAccessToPage(pengguna, item.Item2));

            int top = 124;

            foreach (var (caption, target) in nav)
            {
                var button = new Button
                {
                    Text = caption,
                    Tag = target,
                    Location = new Point(10, top),
                    Size = new Size(200, 36),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(10, 0, 0, 0),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = target == activePage ? Secondary : Primary,
                    ForeColor = target == activePage
                        ? Color.White
                        : Color.FromArgb(190, 220, 195),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    UseVisualStyleBackColor = false
                };

                button.FlatAppearance.BorderSize = 0;
                button.Click += (_, _) => Navigate(form, pengguna, target);

                sidebar.Controls.Add(button);
                top += 38;
            }

            // TOMBOL LOGOUT
            var logout = new Button
            {
                Text = "Keluar (F10)",
                Dock = DockStyle.Bottom,
                Height = 38,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Primary,
                ForeColor = Color.FromArgb(190, 220, 195),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };

            logout.FlatAppearance.BorderSize = 0;
            logout.Click += (_, _) => Logout(form);

            sidebar.Controls.Add(logout);
            logout.BringToFront();

            // AREA UTAMA
            var main = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Background
            };

            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = SoftGreen,
                Padding = new Padding(18, 0, 18, 0)
            };

            var dbStatus = MakeLabel("●  PostgreSQL", 8.5F, FontStyle.Bold, Secondary);
            dbStatus.Dock = DockStyle.Left;
            dbStatus.TextAlign = ContentAlignment.MiddleLeft;

            var userStatus = MakeLabel(
                $"{pengguna.Nama}   |   {pengguna.HakAkses()}",
                8.5F,
                FontStyle.Bold,
                TextMuted);

            userStatus.Dock = DockStyle.Right;
            userStatus.TextAlign = ContentAlignment.MiddleRight;

            topBar.Controls.Add(userStatus);
            topBar.Controls.Add(dbStatus);

            var content = new Panel
            {
                Name = "pageContent",
                Dock = DockStyle.Fill,
                BackColor = Background,
                Padding = new Padding(20)
            };

            main.Controls.Add(content);
            main.Controls.Add(topBar);

            form.Controls.Add(main);
            form.Controls.Add(sidebar);

            form.ResumeLayout(true);

            return content;
        }

        internal static Panel Build(
            Form form,
            Pengguna pengguna,
            string activePage,
            Panel contentRoot)
        {
            EnsurePageAccess(pengguna, activePage);

            var parent = contentRoot.Parent;
            parent?.SuspendLayout();

            try
            {
                parent?.Controls.Remove(contentRoot);
            }
            finally
            {
                parent?.ResumeLayout(false);
            }

            var content = Build(form, pengguna, activePage);

            content.SuspendLayout();

            try
            {
                contentRoot.Dock = DockStyle.Fill;
                content.Controls.Add(contentRoot);
            }
            finally
            {
                content.ResumeLayout(true);
            }

            return content;
        }

        internal static Label MakeLabel(
            string text,
            float size,
            FontStyle style,
            Color color)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", size, style),
                ForeColor = color,
                AutoEllipsis = true,
                UseCompatibleTextRendering = true
            };
        }

        internal static void AddPageTitle(
            Panel content,
            string title,
            string subtitle)
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Background
            };

            var titleLabel = MakeLabel(title, 19F, FontStyle.Bold, Primary);
            titleLabel.SetBounds(0, 0, 760, 32);

            var subtitleLabel = MakeLabel(subtitle, 9F, FontStyle.Regular, TextMuted);
            subtitleLabel.SetBounds(2, 36, 900, 22);

            header.Controls.Add(subtitleLabel);
            header.Controls.Add(titleLabel);

            content.Controls.Add(header);
            header.BringToFront();
        }

        internal static DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Surface,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,

                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Primary,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold)
                },

                ColumnHeadersHeight = 34,
                RowTemplate = { Height = 36 },

                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9F),
                    SelectionBackColor = Color.FromArgb(188, 239, 196),
                    SelectionForeColor = Primary
                },

                AlternatingRowsDefaultCellStyle =
                    new DataGridViewCellStyle
                    {
                        BackColor = SoftGreen
                    }
            };
        }

        internal static void Navigate(
            Form current,
            Pengguna pengguna,
            string page)
        {
            EnsurePageAccess(pengguna, page);

            Form next = page switch
            {
                "Dashboard" => new FormDashboard(pengguna),
                "Produk" => new FormProduk(pengguna),
                "Transaksi" => new FormTransaksi(pengguna),
                "Pelanggan" => new FormPelanggan(pengguna),
                "Laporan" => new FormLaporan(pengguna),
                _ => throw new InvalidOperationException(
                    $"Halaman tidak dikenal: {page}")
            };

            var host = current.Tag as Form ?? current;
            var content = FindPageContent(host);

            if (content == null)
                return;

            foreach (Control c in content.Controls.Cast<Control>().ToArray())
            {
                content.Controls.Remove(c);
                c.Dispose();
            }

            next.TopLevel = false;
            next.FormBorderStyle = FormBorderStyle.None;
            next.Dock = DockStyle.Fill;
            next.AutoScaleMode = AutoScaleMode.Dpi;
            next.AutoScaleDimensions = new SizeF(96F, 96F);
            next.Tag = host;

            content.Controls.Add(next);
            next.Show();

            host.Text = $"{page} - Arbay Farm POS";
            host.WindowState = FormWindowState.Maximized;

            var sidebar = host.Controls.OfType<Panel>()
                .FirstOrDefault(panel => panel.Dock == DockStyle.Left);

            if (sidebar != null)
            {
                foreach (var button in sidebar.Controls.OfType<Button>())
                {
                    if (button.Tag is string target)
                    {
                        bool isActive = target == page;

                        button.BackColor = isActive ? Secondary : Primary;
                        button.ForeColor = isActive
                            ? Color.White
                            : Color.FromArgb(190, 220, 195);
                    }
                }
            }
        }

        private static void EnsurePageAccess(Pengguna pengguna, string page)
        {
            if (!HasAccessToPage(pengguna, page))
            {
                throw new UnauthorizedAccessException(
                    $"Role {pengguna.HakAkses()} tidak memiliki akses ke halaman {page}.");
            }
        }

        private static bool HasAccessToPage(Pengguna pengguna, string page)
        {
            return pengguna.HakAkses() switch
            {
                "Admin" => true,
                "Kasir" => page is "Dashboard" or "Transaksi",
                var role => throw new InvalidOperationException(
                    $"Role tidak dikenal: {role}")
            };
        }

        private static Panel? FindPageContent(Form host)
        {
            var found = host.Controls.Find("pageContent", true);
            return found.Length > 0 ? found[0] as Panel : null;
        }

        internal static void ConfigureHostedPage(Form page)
        {
            if (page.TopLevel)
                return;

            var content = FindPageContent(page);

            if (content == null || content.Parent is not Panel main)
            {
                throw new InvalidOperationException(
                    "Shell halaman tidak memiliki panel pageContent yang valid.");
            }

            var sidebar = page.Controls.OfType<Panel>()
                .FirstOrDefault(panel => panel.Dock == DockStyle.Left);

            var topBar = main.Controls.OfType<Panel>()
                .FirstOrDefault(panel => panel.Dock == DockStyle.Top);

            if (sidebar == null || topBar == null)
            {
                throw new InvalidOperationException(
                    "Shell halaman tidak memiliki sidebar atau top bar yang valid.");
            }

            sidebar.Visible = false;
            topBar.Visible = false;
            main.Dock = DockStyle.Fill;
            content.Padding = Padding.Empty;
        }

        internal static void Logout(Form current)
        {
            var login = Application.OpenForms
                .OfType<FormLogin>()
                .FirstOrDefault();

            if (login == null)
            {
                login = new FormLogin();
            }

            var host = current.Tag as Form ?? current;

            login.Show();
            host.Close();
        }
    }
}
