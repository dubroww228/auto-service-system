using System;
using System.Drawing;
using System.Windows.Forms;

public partial class LoginForm : Form
{
    // Элементы управления
    private readonly TextBox txtLogin = new TextBox() { Left = 100, Top = 18, Width = 180 };
    private readonly TextBox txtPassword = new TextBox() { Left = 100, Top = 58, Width = 180, PasswordChar = '*' };

    private readonly Button btnLogin = new Button() { Text = "Войти", Left = 100, Top = 100, Width = 85 };
    private readonly Button btnRegister = new Button() { Text = "Регистрация", Left = 195, Top = 100, Width = 85 };

    private readonly Button btnCheckDb = new Button() { Text = "Проверить подключение", Left = 20, Top = 140, Width = 125 };
    private readonly Button btnResetDb = new Button() { Text = "Сбросить БД", Left = 155, Top = 140, Width = 125 };

    public LoginForm()
    {
        // Настройка самой формы
        Text = "Авторизация";
        ClientSize = new Size(310, 190);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // Добавление элементов на форму
        Controls.AddRange(new Control[]
        {
            new Label { Text = "Логин:",  Left = 20, Top = 20, Width = 80 },
            txtLogin,
            new Label { Text = "Пароль:", Left = 20, Top = 60, Width = 80 },
            txtPassword,
            btnLogin,
            btnRegister,
            btnCheckDb,
            btnResetDb
        });

        // Привязка событий к кнопкам
        btnLogin.Click += BtnLogin_Click;
        btnRegister.Click += BtnRegister_Click;
        btnCheckDb.Click += BtnCheckDb_Click;
        btnResetDb.Click += BtnResetDb_Click;

        // Вход по клавише Enter
        txtLogin.KeyDown += LoginKeyDown;
        txtPassword.KeyDown += LoginKeyDown;
    }

    // ЛОГИКА ВХОДА (С проверкой ролей)
    private void BtnLogin_Click(object sender, EventArgs e)
    {
        string role = Db.Login(txtLogin.Text, txtPassword.Text);

        if (role != null)
        {
            if (role == "Супер Админ")
            {
                SuperAdminForm adminForm = new SuperAdminForm(txtLogin.Text.Trim());
                adminForm.Show();
                this.Hide();
            }
            else if (role == "Админ")
            {
                AdminForm admForm = new AdminForm(txtLogin.Text.Trim());
                admForm.Show();
                this.Hide();
            }
            else if (role == "Пользователь")
            {
                UserForm userForm = new UserForm(txtLogin.Text.Trim());
                userForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Вы успешно вошли!\n\nВаша роль: " + role, "Добро пожаловать",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        else
        {
            MessageBox.Show("Неверный логин или пароль", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // ЛОГИКА РЕГИСТРАЦИИ
    private void LoginKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            btnLogin.PerformClick();
        }
    }

    // ЛОГИКА РЕГИСТРАЦИИ
    private void BtnRegister_Click(object sender, EventArgs e)
    {
        var login = txtLogin.Text.Trim();
        if (login.Length < 3 || txtPassword.Text.Length < 4)
        {
            MessageBox.Show("Логин от 3 символов, пароль от 4.");
            return;
        }

        MessageBox.Show(Db.Register(login, txtPassword.Text)
            ? "Пользователь зарегистрирован! Теперь вы можете войти."
            : "Ошибка: такой логин уже занят.");
    }

    // ПРОВЕРКА БАЗЫ ДАННЫХ
    private void BtnCheckDb_Click(object sender, EventArgs e)
    {
        string result = Db.TestConnection();
        MessageBox.Show(result, "Проверка БД", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // СБРОС БАЗЫ ДАННЫХ (Удаление всех, кроме встроенных)
    private void BtnResetDb_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Вы уверены, что хотите полностью очистить базу данных?\nВсе созданные аккаунты и задачи будут удалены.",
            "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            Db.ResetDatabase();
            MessageBox.Show("База данных очищена!\nВстроенные аккаунты (admin, user, superadmin) остались работать.",
                "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}