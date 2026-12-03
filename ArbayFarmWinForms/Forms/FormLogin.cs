
using ArbayFarmWinForms.Services;

namespace ArbayFarmWinForms.Forms
{
    public partial class FormLogin : Form
    {
        private readonly LoginService _loginService = new LoginService();
        private bool _sedangLogin;

        public FormLogin()
        {
            InitializeComponent();

            WindowState = FormWindowState.Maximized;

            txtPassword.PasswordChar = '\u25cf';
            lblError.Visible = false;

            btnLogin.Click += BtnLogin_Click;

            Resize += (_, _) => PusatkanKartu();

            Shown += (_, _) =>
            {
                PusatkanKartu();
                txtUsername.Focus();
            };

            AcceptButton = btnLogin;
        }

        private void PusatkanKartu()
        {
            panel1.Left = Math.Max(
                0,
                (ClientSize.Width - panel1.Width) / 2
            );

            panel1.Top = Math.Max(
                0,
                (ClientSize.Height - lblStatus.Height - panel1.Height) / 2
            );

            lblStatus.BringToFront();
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (_sedangLogin)
                return;

            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrEmpty(txtPassword.Text))
            {
                lblError.Text = "Username dan password wajib diisi.";
                lblError.Visible = true;
                return;
            }

            try
            {
                _sedangLogin = true;
                btnLogin.Enabled = false;

                var pengguna = _loginService.Login(
                    txtUsername.Text.Trim(),
                    txtPassword.Text
                );

                if (pengguna == null)
                {
                    lblError.Text = "Username atau password salah.";
                    lblError.Visible = true;

                    txtPassword.SelectAll();
                    txtPassword.Focus();

                    return;
                }

                lblError.Visible = false;

                var dashboard = new FormDashboard(pengguna);

                dashboard.FormClosed += (_, _) =>
                {
                    txtPassword.Clear();

                    Show();
                    WindowState = FormWindowState.Maximized;

                    btnLogin.Enabled = true;
                    txtUsername.Focus();
                };

                Hide();
                dashboard.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Login Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                _sedangLogin = false;

                if (Visible)
                    btnLogin.Enabled = true;
            }
        }
    }
}
