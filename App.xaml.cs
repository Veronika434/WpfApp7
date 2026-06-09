using System.Configuration;
using System.Data;
using System.Windows;

namespace WpfApp7
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Вызываем базовую реализацию метода OnStartup для выполнения стандартной инициализации приложения
            base.OnStartup(e);

            // Создаём новый экземпляр окна авторизации (MainWindow)
            var loginWindow = new MainWindow();

            // Отображаем окно авторизации пользователю
            // Это первое окно, которое видит пользователь при запуске приложения
            loginWindow.Show();
        }
    }
}
    
