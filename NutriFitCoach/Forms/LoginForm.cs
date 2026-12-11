using NutriFitCoach.BLL;
using NutriFitCoach.DAL;
using NutriFitCoach.Helpers;
using NutriFitCoach.Models;

namespace NutriFitCoach.Forms
{
    /// <summary>Вхід і реєстрація тренера. Режим перемикається двома RadioButton.</summary>
    public partial class LoginForm : Form
    {
        private readonly UserRepository _users = new();

        public LoginForm()
        {
            InitializeComponent();
            AppTheme.MakeRounded(btnSubmit);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            UpdateMode();
        }

        private void rbMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdateMode();
        }

        /// <summary>У режимі реєстрації показуємо поле імені й зсуваємо кнопку нижче.</summary>
        private void UpdateMode()
        {
            bool register = radioRegister.Checked;
            lblFullName.Visible = register;
            txtFullName.Visible = register;
            btnSubmit.Text = register ? "Зареєструватися" : "Увійти";
            btnSubmit.Top = register ? 396 : 330;
            lblStatus.Top = btnSubmit.Bottom + 12;
            ClientSize = new Size(ClientSize.Width, lblStatus.Bottom + 12);
            lblStatus.Text = "";
            errorProvider1.Clear();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            btnSubmit.Enabled = false;
            try
            {
                if (radioRegister.Checked)
                    await RegisterAsync();
                else
                    await LoginAsync();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
            finally
            {
                btnSubmit.Enabled = true;
            }
        }

        private async Task LoginAsync()
        {
            string username = txtUsername.Text.Trim();
            var errors = Validator.ValidateLogin(username, txtPassword.Text);
            if (!UiHelper.ShowValidation(errorProvider1, errors, Fields())) return;

            var user = await _users.GetByUsernameAsync(username);

            // Однакове повідомлення для обох випадків, щоб не підказувати, який логін існує
            if (user == null || !PasswordHasher.Verify(txtPassword.Text, user.PasswordHash, user.PasswordSalt))
            {
                lblStatus.ForeColor = AppTheme.Danger;
                lblStatus.Text = "Неправильний логін або пароль.";
                return;
            }

            Session.CurrentUser = user;
            OpenMainForm();
        }

        private async Task RegisterAsync()
        {
            string username = txtUsername.Text.Trim();
            var errors = Validator.ValidateRegistration(txtFullName.Text, username, txtPassword.Text);
            if (!UiHelper.ShowValidation(errorProvider1, errors, Fields())) return;

            if (await _users.GetByUsernameAsync(username) != null)
            {
                errorProvider1.SetError(txtUsername, "Такий логін уже зайнятий");
                return;
            }

            var (hash, salt) = PasswordHasher.HashPassword(txtPassword.Text);
            await _users.AddAsync(new User
            {
                Username = username,
                FullName = txtFullName.Text.Trim(),
                PasswordHash = hash,
                PasswordSalt = salt
            });

            radioLogin.Checked = true; // перемикаємось на вхід, логін і пароль залишаються в полях
            lblStatus.ForeColor = AppTheme.Accent;
            lblStatus.Text = "Обліковий запис створено. Натисніть «Увійти».";
        }

        private Dictionary<string, Control> Fields() => new()
        {
            ["FullName"] = txtFullName,
            ["Username"] = txtUsername,
            ["Password"] = txtPassword
        };

        /// <summary>
        /// Ховаємо вікно входу й відкриваємо головне. Після «Вийти» в головному вікні
        /// повертаємось сюди, а якщо головне вікно просто закрили — завершуємо програму.
        /// </summary>
        private void OpenMainForm()
        {
            var main = new MainForm();
            main.FormClosed += (s, e) =>
            {
                if (main.LoggedOut)
                {
                    Session.CurrentUser = null;
                    txtPassword.Clear();
                    lblStatus.Text = "";
                    Show();
                }
                else
                {
                    Close();
                }
            };

            Hide();
            main.Show();
        }
    }
}
