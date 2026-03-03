using System;
using System.Drawing;
using System.Windows.Forms;

namespace CinemaApp
{
    public partial class LoginForm : Form
    {
        private DatabaseHelper dbHelper;
        private TextBox txtUsername, txtPassword, txtRegUsername, txtRegPassword, txtRegEmail, txtRegFullName, txtRegPhone;
        private Button btnLogin, btnRegister, btnSwitchToRegister, btnSwitchToLogin;
        private Panel loginPanel, registerPanel;
        private Label lblError;

        public LoginForm()
        {
            InitializeComponent();
            this.Text = "Киноафиша - Вход";
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(11, 7, 25);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            dbHelper = new DatabaseHelper();

            if (!dbHelper.TestConnection())
            {
                MessageBox.Show("Ошибка подключения к базе данных!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1);
            }

            SetupForm();
            ShowLoginPanel();
        }


        private void SetupForm()
        {
            // Заголовок
            Label lblTitle = new Label
            {
                Text = "🍿 КИНОАФИША",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(500, 60),
                Location = new Point(0, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);
        }

        private void ShowLoginPanel()
        {
            if (loginPanel != null) loginPanel.Dispose();
            if (registerPanel != null) registerPanel.Dispose();

            loginPanel = new Panel
            {
                Size = new Size(400, 350),
                Location = new Point((this.ClientSize.Width - 400) / 2, 120),
                BackColor = Color.FromArgb(20, 15, 40),
                BorderStyle = BorderStyle.None
            };

            Label lblLogin = new Label
            {
                Text = "Вход в систему",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(167, 139, 250),
                Size = new Size(400, 40),
                Location = new Point(0, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            loginPanel.Controls.Add(lblLogin);

            Label lblUser = new Label
            {
                Text = "Имя пользователя:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                Location = new Point(50, 70),
                AutoSize = true
            };
            loginPanel.Controls.Add(lblUser);

            txtUsername = new TextBox
            {
                Location = new Point(50, 95),
                Size = new Size(300, 30),
                BackColor = Color.FromArgb(30, 25, 50),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            loginPanel.Controls.Add(txtUsername);

            Label lblPass = new Label
            {
                Text = "Пароль:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                Location = new Point(50, 135),
                AutoSize = true
            };
            loginPanel.Controls.Add(lblPass);

            txtPassword = new TextBox
            {
                Location = new Point(50, 160),
                Size = new Size(300, 30),
                BackColor = Color.FromArgb(30, 25, 50),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '*'
            };
            loginPanel.Controls.Add(txtPassword);

            btnLogin = new Button
            {
                Text = "Войти",
                Location = new Point(50, 210),
                Size = new Size(300, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(139, 92, 246),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnLogin.Click += BtnLogin_Click;
            loginPanel.Controls.Add(btnLogin);

            btnSwitchToRegister = new Button
            {
                Text = "Нет аккаунта? Зарегистрироваться",
                Location = new Point(50, 260),
                Size = new Size(300, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(167, 139, 250),
                Font = new Font("Segoe UI", 9)
            };
            btnSwitchToRegister.Click += (s, e) => ShowRegisterPanel();
            loginPanel.Controls.Add(btnSwitchToRegister);

            lblError = new Label
            {
                ForeColor = Color.Red,
                Location = new Point(50, 300),
                Size = new Size(300, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            loginPanel.Controls.Add(lblError);

            this.Controls.Add(loginPanel);
        }

        private void ShowRegisterPanel()
        {
            if (loginPanel != null) loginPanel.Visible = false;
            if (registerPanel != null) registerPanel.Dispose();

            registerPanel = new Panel
            {
                Size = new Size(400, 500),
                Location = new Point((this.ClientSize.Width - 400) / 2, 120),
                BackColor = Color.FromArgb(20, 15, 40)
            };

            Label lblReg = new Label
            {
                Text = "Регистрация",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(236, 72, 153),
                Size = new Size(400, 40),
                Location = new Point(0, 10),
                TextAlign = ContentAlignment.MiddleCenter
            };
            registerPanel.Controls.Add(lblReg);

            // Поля регистрации
            string[] labels = { "Имя пользователя:", "Пароль:", "Email:", "Полное имя:", "Телефон:" };
            int y = 60;

            txtRegUsername = CreateRegTextBox(labels[0], y, false);
            registerPanel.Controls.Add(txtRegUsername);
            y += 45;

            txtRegPassword = CreateRegTextBox(labels[1], y, true);
            registerPanel.Controls.Add(txtRegPassword);
            y += 45;

            txtRegEmail = CreateRegTextBox(labels[2], y, false);
            registerPanel.Controls.Add(txtRegEmail);
            y += 45;

            txtRegFullName = CreateRegTextBox(labels[3], y, false);
            registerPanel.Controls.Add(txtRegFullName);
            y += 45;

            txtRegPhone = CreateRegTextBox(labels[4], y, false);
            registerPanel.Controls.Add(txtRegPhone);
            y += 50;

            btnRegister = new Button
            {
                Text = "Зарегистрироваться",
                Location = new Point(50, y),
                Size = new Size(300, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(236, 72, 153),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnRegister.Click += BtnRegister_Click;
            registerPanel.Controls.Add(btnRegister);
            y += 50;

            btnSwitchToLogin = new Button
            {
                Text = "Уже есть аккаунт? Войти",
                Location = new Point(50, y),
                Size = new Size(300, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(167, 139, 250),
                Font = new Font("Segoe UI", 9)
            };
            btnSwitchToLogin.Click += (s, e) => { registerPanel.Visible = false; loginPanel.Visible = true; };
            registerPanel.Controls.Add(btnSwitchToLogin);

            this.Controls.Add(registerPanel);
            registerPanel.BringToFront();
        }

        private TextBox CreateRegTextBox(string labelText, int y, bool isPassword)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.White,
                Location = new Point(50, y),
                AutoSize = true
            };
            registerPanel.Controls.Add(lbl);

            TextBox txt = new TextBox
            {
                Location = new Point(50, y + 20),
                Size = new Size(300, 25),
                BackColor = Color.FromArgb(30, 25, 50),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            if (isPassword) txt.PasswordChar = '*';
            return txt;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                lblError.Text = "Заполните все поля!";
                return;
            }

            var user = dbHelper.Login(txtUsername.Text, txtPassword.Text);
            if (user != null)
            {
                if (user.Role == "Admin")
                {
                    var adminForm = new AdminForm(user);
                    adminForm.Show();
                    this.Hide();
                }
                else
                {
                    var mainForm = new MainForm(user);
                    mainForm.Show();
                    this.Hide();
                }
            }
            else
            {
                lblError.Text = "Неверное имя пользователя или пароль!";
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtRegUsername.Text) || string.IsNullOrEmpty(txtRegPassword.Text) ||
                string.IsNullOrEmpty(txtRegEmail.Text) || string.IsNullOrEmpty(txtRegFullName.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = new User
            {
                Username = txtRegUsername.Text,
                Password = txtRegPassword.Text,
                Email = txtRegEmail.Text,
                FullName = txtRegFullName.Text,
                Phone = txtRegPhone.Text
            };

            if (dbHelper.Register(user))
            {
                MessageBox.Show("Регистрация успешна! Теперь вы можете войти.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                registerPanel.Visible = false;
                loginPanel.Visible = true;
            }
            else
            {
                MessageBox.Show("Ошибка при регистрации. Возможно, такой пользователь уже существует.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}