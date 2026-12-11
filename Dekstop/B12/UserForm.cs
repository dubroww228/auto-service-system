using System;
using System.Drawing;
using System.Windows.Forms;

public class UserForm : Form
{
    private string currentLogin;

    // Элементы управления
    private TextBox txtTask = new TextBox() { Left = 15, Top = 45, Width = 300, Font = new Font("Segoe UI", 10) };
    private Button btnAddTask = new Button() { Text = "Добавить задачу", Left = 15, Top = 85, Width = 300, Height = 35 };
    private ListBox lstTasks = new ListBox() { Left = 15, Top = 135, Width = 300, Height = 250, Font = new Font("Segoe UI", 10) };
    private Button btnRemoveTask = new Button() { Text = "Удалить выбранную задачу", Left = 15, Top = 400, Width = 300, Height = 35, BackColor = Color.MistyRose };

    public UserForm(string login)
    {
        currentLogin = login;

        Text = "Личный кабинет - " + login;
        ClientSize = new Size(340, 460);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // Группируем все в красивую рамку
        GroupBox gbTasks = new GroupBox() { Text = "Мои задачи", Left = 10, Top = 10, Width = 320, Height = 440, Font = new Font("Segoe UI", 9, FontStyle.Bold) };

        gbTasks.Controls.Add(new Label() { Text = "Введите новую задачу:", Left = 15, Top = 25, Width = 200, Font = new Font("Segoe UI", 9, FontStyle.Regular) });
        gbTasks.Controls.Add(txtTask);
        gbTasks.Controls.Add(btnAddTask);
        gbTasks.Controls.Add(lstTasks);
        gbTasks.Controls.Add(btnRemoveTask);

        Controls.Add(gbTasks);

        // Подключаем кнопки
        btnAddTask.Click += BtnAddTask_Click;
        btnRemoveTask.Click += BtnRemoveTask_Click;

        LoadTasks(); // Загружаем задачи при открытии
    }

    private void BtnAddTask_Click(object sender, EventArgs e)
    {
        string task = txtTask.Text.Trim();
        if (string.IsNullOrEmpty(task))
        {
            MessageBox.Show("Введите текст задачи.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Db.AddTask(currentLogin, task);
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
            if (Db.RemoveTask(currentLogin, taskToRemove))
            {
                LoadTasks();
            }
        }
    }

    private void LoadTasks()
    {
        lstTasks.Items.Clear();
        string[] tasks = Db.GetTasks(currentLogin);
        foreach (string t in tasks)
        {
            lstTasks.Items.Add(t);
        }
    }
}