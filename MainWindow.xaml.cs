using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp7
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml (окно авторизации)
    /// </summary>
    public partial class MainWindow : Window
    {
        // Константы с корректными учётными данными для авторизации
        private const string ValidLogin = "medic";
        private const string ValidPassword = "medic";

        /// <summary>
        /// Конструктор класса MainWindow — инициализирует компоненты окна (загружает XAML-разметку)
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик события нажатия кнопки «Войти» (BtnLogin)
        /// Выполняет проверку введённых логина и пароля
        /// </summary>
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            // Получаем введённые пользователем данные и убираем лишние пробелы
            string login = TxtLogin.Text.Trim();
            string password = PwdPassword.Password.Trim();

            // Проверяем соответствие введённых данных сохранённым учётным данным
            if (login == ValidLogin && password == ValidPassword)
            {
                try
                {
                    // Создаём экземпляр главного окна приложения (Window1)
                    var window1 = new Window1();

                    // Устанавливаем новое главное окно приложения
                    // Это необходимо для корректной работы Application.Current.Shutdown()
                    Application.Current.MainWindow = window1;

                    // Открываем главное окно приложения
                    window1.Show();

                    // Скрываем текущее окно авторизации (окно входа)
                    // Визуально пользователь сразу переходит в основное приложение
                    this.Hide();

                    // Гарантированно закрываем окно авторизации через Dispatcher
                    // Это предотвращает возможные проблемы с потоками и гарантирует корректное закрытие окна
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        this.Close();
                    }));
                }
                catch (Exception ex)
                {
                    // Обрабатываем возможные ошибки при открытии главного окна
                    // Показываем пользователю информативное сообщение об ошибке
                    MessageBox.Show(
                        $"Не удалось открыть главное окно:\n{ex.Message}",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error
                    );
                }
            }
            else
            {
                // Если логин или пароль неверны:
                //  Показываем сообщение об ошибке в интерфейсе
                LblError.Text = "Ошибка авторизации. Проверьте логин и пароль";

                //  Очищаем поля ввода для повторного ввода
                TxtLogin.Clear();
                PwdPassword.Clear();

                //  Устанавливаем фокус на поле ввода логина
                //  пользователю не нужно кликать на поле заново
                TxtLogin.Focus();
            }
        }

        /// <summary>
        /// Обработчик события нажатия кнопки «Выход» (BtnExit)
        /// Завершает работу всего приложения
        /// </summary>
        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            // Завершаем работу приложения — закрываются все окна и завершается процесс
            Application.Current.Shutdown();
        }
    }
}
