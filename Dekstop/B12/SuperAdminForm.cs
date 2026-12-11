using System;
using System.Drawing;
using System.Windows.Forms;

public class SuperAdminForm : Form
{
    private string currentAdminLogin;

    // --- 1. Левая колонка: Управление админами ---
    private TextBox txtNewAdminLogin = new TextBox() { Left = 15, Top = 45, Width = 280, Font = new Font("Segoe UI", 10) };
    private TextBox txtNewAdminPass = new TextBox() { Left = 15, Top = 105, Width = 280, PasswordChar = '*', Font = new Font("Segoe UI", 10) };
    private Button btnAddAdmin = new Button() { Text = "Добавить админа", Left = 15, Top = 145, Width = 280, Height = 35 };
    private ListBox lstAdmins = new ListBox() { Left = 15, Top = 195, Width = 280, Height = 210, Font = new Font("Segoe UI", 10) };
    private Button btnRemoveAdmin = new Button() { Text = "Удалить выбранного админа", Left = 15, Top = 420, Width = 280, Height = 35, BackColor = Color.MistyRose };

    // --- 2. Центральная колонка: Задачи ---
    private TextBox txtTask = new TextBox() { Left = 15, Top = 45, Width = 280, Font = new Font("Segoe UI", 10) };
    private Button btnAddTask = new Button() { Text = "Добавить задачу", Left = 15, Top = 85, Width = 280, Height = 35 };
    private ListBox lstTasks = new ListBox() { Left = 15, Top = 135, Width = 280, Height = 270, Font = new Font("Segoe UI", 10) };
    private Button btnRemoveTask = new Button() { Text = "Удалить выбранную задачу", Left = 15, Top = 420, Width = 280, Height = 35, BackColor = Color.MistyRose };

    // --- 3. Правая колонка: Все пользователи ---
    private DataGridView dgvUsers = new DataGridView() { Left = 15, Top = 45, Width = 340, Height = 360, AllowUserToAddRows = false, ReadOnly = true, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, MultiSelect = false };

    // Кнопки управления в таблице
    private Button btnRefreshUsers = new Button() { Text = "Обновить", Left = 15, Top = 420, Width = 105, Height = 35 };
    private Button btnEditUser = new Button() { Text = "Изменить", Left = 132, Top = 420, Width = 105, Height = 35 };
    private Button btnDeleteUser = new Button() { Text = "Удалить", Left = 249, Top = 420, Width = 106, Height = 35, BackColor = Color.MistyRose };

    public SuperAdminForm(string login)
    {
        currentAdminLogin = login;

        Text = "Панель Супер Админа - " + login;
        ClientSize = new Size(1110, 480);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        GroupBox gbAdmins = new GroupBox() { Text = "Управление администраторами", Left = 15, Top = 15, Width = 310, Height = 460, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        gbAdmins.Controls.Add(new Label() { Text = "Логин нового админа:", Left = 15, Top = 25, Width = 200, Font = new Font("Segoe UI", 9, FontStyle.Regular) });
        gbAdmins.Controls.Add(txtNewAdminLogin);
        gbAdmins.Controls.Add(new Label() { Text = "Пароль:", Left = 15, Top = 85, Width = 200, Font = new Font("Segoe UI", 9, FontStyle.Regular) });
        gbAdmins.Controls.Add(txtNewAdminPass);
        gbAdmins.Controls.Add(btnAddAdmin);
        gbAdmins.Controls.Add(lstAdmins);
        gbAdmins.Controls.Add(btnRemoveAdmin);

        GroupBox gbTasks = new GroupBox() { Text = "Мои задачи", Left = 340, Top = 15, Width = 310, Height = 460, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        gbTasks.Controls.Add(new Label() { Text = "Введите текст задачи:", Left = 15, Top = 25, Width = 200, Font = new Font("Segoe UI", 9, FontStyle.Regular) });
        gbTasks.Controls.Add(txtTask);
        gbTasks.Controls.Add(btnAddTask);
        gbTasks.Controls.Add(lstTasks);
        gbTasks.Controls.Add(btnRemoveTask);

        GroupBox gbAllUsers = new GroupBox() { Text = "Все пользователи (База данных)", Left = 665, Top = 15, Width = 370, Height = 460, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        gbAllUsers.Controls.Add(dgvUsers);
        gbAllUsers.Controls.Add(btnRefreshUsers);
        gbAllUsers.Controls.Add(btnEditUser);
        gbAllUsers.Controls.Add(btnDeleteUser);

        dgvUsers.Columns.Add("Login", "Логин");
        dgvUsers.Columns.Add("Role", "Роль");
        dgvUsers.Columns.Add("Hash", "Хеш пароля");

        Controls.Add(gbAdmins);
        Controls.Add(gbTasks);
        Controls.Add(gbAllUsers);

        // События
        btnAddAdmin.Click += BtnAddAdmin_Click;
        btnRemoveAdmin.Click += BtnRemoveAdmin_Click;
        btnAddTask.Click += BtnAddTask_Click;
        btnRemoveTask.Click += BtnRemoveTask_Click;
        btnRefreshUsers.Click += (s, e) => LoadAllUsers();
        btnEditUser.Click += BtnEditUser_Click;
        btnDeleteUser.Click += BtnDeleteUser_Click;

        LoadAdmins();
        LoadTasks();
        LoadAllUsers();
    }

    private void LoadAllUsers()
    {
        dgvUsers.Rows.Clear();
        var users = Db.GetAllUsersWithRoles();
        foreach (var u in users)
        {
            string shortHash = u[2].Length > 15 ? u[2].Substring(0, 15) + "..." : u[2];
            dgvUsers.Rows.Add(u[0], u[1], shortHash);
        }
    }

    private void BtnEditUser_Click(object sender, EventArgs e)
    {
        if (dgvUsers.SelectedRows.Count == 0)
        {
            MessageBox.Show("Выберите пользователя в таблице справа.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string login = dgvUsers.SelectedRows[0].Cells[0].Value.ToString();

        // Защита встроенных
        if (login == "superadmin" || login == "admin" || login == "user")
        {
            MessageBox.Show("Встроенных пользователей нельзя изменить.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Создаем мини-окно для изменения
        Form editForm = new Form() { Text = "Изменить: " + login, ClientSize = new Size(250, 150), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };

        Label lblPass = new Label() { Text = "Новый пароль:", Left = 10, Top = 15, Width = 100 };
        TextBox txtPass = new TextBox() { Left = 10, Top = 35, Width = 220, PasswordChar = '*' };

        Label lblRole = new Label() { Text = "Роль:", Left = 10, Top = 65, Width = 100 };
        ComboBox cbRole = new ComboBox() { Left = 10, Top = 85, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
        cbRole.Items.AddRange(new string[] { "Пользователь", "Админ" });
        cbRole.SelectedIndex = 0; // По умолчанию

        Button btnSave = new Button() { Text = "Сохранить", Left = 10, Top = 115, Width = 220, Height = 30, DialogResult = DialogResult.OK };

        editForm.Controls.AddRange(new Control[] { lblPass, txtPass, lblRole, cbRole, btnSave });

        if (editForm.ShowDialog() == DialogResult.OK)
        {
            if (txtPass.Text.Length < 4)
            {
                MessageBox.Show("Пароль должен быть не менее 4 символов.", "Ошибка");
                return;
            }

            if (Db.UpdateUser(login, txtPass.Text.Trim(), cbRole.SelectedItem.ToString()))
            {
                MessageBox.Show("Данные обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllUsers(); // Обновляем таблицу
                LoadAdmins();   // Обновляем список админов слева
            }
            else MessageBox.Show("Ошибка обновления.", "Ошибка");
        }
    }

    private void BtnDeleteUser_Click(object sender, EventArgs e)
    {
        if (dgvUsers.SelectedRows.Count == 0)
        {
            MessageBox.Show("Выберите пользователя в таблице справа.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string login = dgvUsers.SelectedRows[0].Cells[0].Value.ToString();

        if (login == "superadmin" || login == "admin" || login == "user")
        {
            MessageBox.Show("Встроенных пользователей нельзя удалить.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (MessageBox.Show("Удалить пользователя " + login + " из базы данных?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            if (Db.RemoveUser(login))
            {
                MessageBox.Show("Пользователь удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllUsers(); // Обновляем таблицу
                LoadAdmins();   // Обновляем список слева
            }
            else MessageBox.Show("Ошибка удаления.", "Ошибка");
        }
    }

    private void LoadAdmins()
    {
        lstAdmins.Items.Clear();
        string[] admins = Db.GetAllAdmins();
        foreach (string a in admins) lstAdmins.Items.Add(a);
    }

    private void BtnAddAdmin_Click(object sender, EventArgs e)
    {
        string login = txtNewAdminLogin.Text.Trim();
        string pass = txtNewAdminPass.Text.Trim();

        if (login.Length < 3 || pass.Length < 4)
        {
            MessageBox.Show("Логин от 3 символов, пароль от 4.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (Db.AddAdmin(login, pass))
        {
            MessageBox.Show("Админ " + login + " успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtNewAdminLogin.Clear();
            txtNewAdminPass.Clear();
            LoadAdmins();
            LoadAllUsers();
        }
        else MessageBox.Show("Ошибка: этот логин уже занят.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void BtnRemoveAdmin_Click(object sender, EventArgs e)
    {
        if (lstAdmins.SelectedItem == null) return;
        string loginToRemove = lstAdmins.SelectedItem.ToString();

        if (MessageBox.Show("Удалить админа " + loginToRemove + "?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            if (Db.RemoveUser(loginToRemove))
            {
                LoadAdmins();
                LoadAllUsers();
            }
        }
    }

    private void BtnAddTask_Click(object sender, EventArgs e)
    {
        string task = txtTask.Text.Trim();
        if (string.IsNullOrEmpty(task)) return;
        Db.AddTask(currentAdminLogin, task);
        txtTask.Clear();
        LoadTasks();
    }

    private void BtnRemoveTask_Click(object sender, EventArgs e)
    {
        if (lstTasks.SelectedItem == null) return;
        string taskToRemove = lstTasks.SelectedItem.ToString();

        if (MessageBox.Show("Удалить задачу?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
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