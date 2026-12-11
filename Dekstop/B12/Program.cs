using System;
using System.Windows.Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        // Проверка подключения к БД при старте
        Db.Init();
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new LoginForm());
    }
}