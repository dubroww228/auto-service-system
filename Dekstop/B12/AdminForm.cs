using System;
using System.Drawing;
using System.Windows.Forms;

public class AdminForm : Form
{
    private string currentAdminLogin;

    private TextBox txtNewUserLogin = new TextBox() { Left = 15, Top = 45, Width = 280, Font = new Font("Segoe UI", 10) };
    private TextBox txtNewUserPass = new TextBox() { Left = 15, Top = 105, Width = 280, PasswordChar = '*', Font = new Font("Segoe UI", 10) };
    private Button btnAddUser = new Button() { Text = "Добавить пользователя", Left = 15, Top = 145, Width = 280, Height = 35 };
    private ListBox lstUsers = new ListBox() { Left = 15, Top = 195, Width = 280, Height = 210, Font = new Font("Segoe UI", 10) };
    private Button btnRemoveUser = new Button() { Text = "Удалить выбранного пользователя", Left = 15, Top = 420, Width = 280, Height = 35, BackColor = Color.MistyRose };

    private TextBox txtTask = new TextBox() { Left = 15, Top = 45, Width = 280, Font = new Font("Segoe UI", 10) };
    private Button btnAddTask = new Button() { Text = "Добавить задачу", Left = 15, Top = 85, Width = 280, Height = 35 };
    private ListBox lstTasks = new ListBox() { Left = 15, Top = 135, Width = 280, Height = 270, Font = new Font("Segoe UI", 10) };
    private Button btnRemoveTask = new Button() { Text = "Удалить выбранную задачу", Left = 15, Top = 420, Width = 280, Height = 35, BackColor = Color.MistyRose };

    public AdminForm(string login)
    {
        currentAdminLogin = login;

        Text = "Панель Админа - " + login;
        ClientSize = new Size(660, 480);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        GroupBox gbUsers = new GroupBox() { Text = "Управление пользователями", Left = 15, Top = 15, Width = 310, Height = 460, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        gbUsers.Controls.Add(new Label() { Text = "Логин нового пользователя:", Left = 15, Top = 25, Width = 200, Font = new Font("Segoe UI", 9, FontStyle.Regular) });
        gbUsers.Controls.Add(txtNewUserLogin);
        gbUsers.Controls.Add(new Label() { Text = "Пароль:", Left = 15, Top = 85, Width = 200, Font = new Font("Segoe UI", 9, FontStyle.Regular) });
        gbUsers.Controls.Add(txtNewUserPass);
        gbUsers.Controls.Add(btnAddUser);
        gbUsers.Controls.Add(lstUsers);
        gbUsers.Controls.Add(btnRemoveUser);

        GroupBox gbTasks = new GroupBox() { Text = "Мои задачи", Left = 340, Top = 15, Width = 310, Height = 460, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        gbTasks.Controls.Add(new Label() { Text = "Введите текст задачи:", Left = 15, Top = 25, Width = 200, Font = new Font("Segoe UI", 9, FontStyle.Regular) });
        gbTasks.Controls.Add(txtTask);
        gbTasks.Controls.Add(btnAddTask);
        gbTasks.Controls.Add(lstTasks);
        gbTasks.Controls.Add(btnRemoveTask);

        Controls.Add(gbUsers);
        Controls.Add(gbTasks);

        btnAddUser.Click += BtnAddUser_Click;
        btnRemoveUser.Click += BtnRemoveUser_Click;
        btnAddTask.Click += BtnAddTask_Click;
        btnRemoveTask.Click += BtnRemoveTask_Click;

        LoadUsers();
        LoadTasks();
    }

    private void LoadUsers()
    {
        lstUsers.Items.Clear();
        string[] users = Db.GetAllUsersOnly();
        foreach (string u in users) lstUsers.Items.Add(u);
    }

    private void BtnAddUser_Click(object sender, EventArgs e)
    {
        string login = txtNewUserLogin.Text.Trim();
        string pass = txtNewUserPass.Text.Trim();

        if (login.Length < 3 || pass.Length < 4)
        {
            MessageBox.Show("Логин от 3 символов, пароль от 4.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (Db.Register(login, pass))
        {
            MessageBox.Show("Пользователь " + login + " успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtNewUserLogin.Clear();
            txtNewUserPass.Clear();
            LoadUsers();
        }
        else MessageBox.Show("Ошибка: этот логин уже занят.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void BtnRemoveUser_Click(object sender, EventArgs e)
    {
        if (lstUsers.SelectedItem == null)
        {
            MessageBox.Show("Выберите пользователя из списка.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string loginToRemove = lstUsers.SelectedItem.ToString();

        if (MessageBox.Show("Удалить пользователя " + loginToRemove + "?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            if (Db.RemoveUser(loginToRemove))
            {
                MessageBox.Show("Пользователь удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            else MessageBox.Show("Не удалось удалить.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnAddTask_Click(object sender, EventArgs e)
    {
        string task = txtTask.Text.Trim();
        if (string.IsNullOrEmpty(task))
        {
            MessageBox.Show("Введите текст задачи.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Db.AddTask(currentAdminLogin, task);
        txtTask.Clear();
        LoadTasks();
    }

    private void BtnRemoveTask_Click(object sender, EventArgs e)
    {
        if (lstTasks.SelectedItem == null)
        {
            MessageBox.Show("Выберите задачу из списка.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string taskToRemove = lstTasks.SelectedItem.ToString();

        if (MessageBox.Show("Удалить задачу: \"" + taskToRemove + "\"?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            if (Db.RemoveTask(currentAdminLogin, taskToRemove)) LoadTasks();
        }
    }

    private void LoadTasks()
    {
        lstTasks.Items.Clear();
        string[] tasks = Db.GetTasks(currentAdminLogin);
        foreach (string t in tasks) lstTasks.Items.Add(t);
    }
}