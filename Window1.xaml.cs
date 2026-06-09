using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp7
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        // Счетчики ID (раздельно для пациентов и врачей)
        private static int _nextId = 1;
        private static int _nextDoctorId = 1;

        // Списки данных
        private List<Patient> _patients = new List<Patient>();
        private List<Doctor> _doctors = new List<Doctor>();

        // Хранит текущую загруженную тему для корректной замены
        private ResourceDictionary _currentTheme;

        public Window1()
        {
            InitializeComponent();
            LoadMockData();      // Загрузка пациентов
            LoadMockDoctors();   // Загрузка врачей
            InitializeDoctorIdCounter(); // Синхронизация счётчика с существующими данными
            RefreshGrid();
            RefreshDoctorsGrid();

            // Загружаем светлую тему по умолчанию при старте
            LoadTheme("Light");
        }

        /// <summary>
        /// Инициализирует счётчик ID врачей на основе существующих записей
        /// </summary>
        private void InitializeDoctorIdCounter()
        {
            if (_doctors.Count == 0)
            {
                _nextDoctorId = 1;
            }
            else
            {
                int maxId = _doctors.Max(d => d.Id);
                _nextDoctorId = maxId + 1;
            }
        }

        // Метод получения следующего ID для пациентов
        public static int GetNextId() => _nextId++;

        // Метод получения следующего ID для врачей
        public static int GetNextDoctorId() => _nextDoctorId++;

        // Загрузка тестовых данных для пациентов
        private void LoadMockData()
        {
            _patients.Add(new Patient { Id = 1, FullName = "Иванов Иван Иванович", BirthDate = new DateTime(1985, 5, 20), OmsPolicy = "1234567890123456", Phone = "+79991112233", Diagnosis = "ОРВИ" });
            _patients.Add(new Patient { Id = 2, FullName = "Петрова Анна Сергеевна", BirthDate = new DateTime(1990, 11, 10), OmsPolicy = "6543210987654321", Phone = "89998887766", Diagnosis = "Гипертония" });
        }

        // Загрузка тестовых данных для врачей
        private void LoadMockDoctors()
        {
            _doctors.Add(new Doctor { Id = 1, FullName = "Смирнов С.С.", Specialization = "Терапевт", Office = "101", Schedule = "Пн-Пт 8:00-17:00" });
            _doctors.Add(new Doctor { Id = 2, FullName = "Кузнецова К.К.", Specialization = "Окулист", Office = "103", Schedule = "Вт-Сб 9:00-18:00" });
        }

        // Обновление сетки пациентов
        private void RefreshGrid()
        {
            DgPatients.ItemsSource = null;
            DgPatients.ItemsSource = _patients;
        }

        // Обновление сетки врачей
        private void RefreshDoctorsGrid()
        {
            DgDoctors.ItemsSource = null;
            DgDoctors.ItemsSource = _doctors;
        }

        // обработчик для пациентов
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var window = new PatientEditWindow();
            if (window.ShowDialog() == true)
            {
                _patients.Add(window.Patient);
                RefreshGrid();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = DgPatients.SelectedItem as Patient;
            if (selected == null)
            {
                MessageBox.Show("Выберите пациента для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var window = new PatientEditWindow(selected);
            if (window.ShowDialog() == true)
            {
                RefreshGrid();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = DgPatients.SelectedItem as Patient;
            if (selected == null)
            {
                MessageBox.Show("Выберите пациента для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить запись о пациенте {selected.FullName}?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _patients.Remove(selected);
                RefreshGrid();
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshGrid();
        }

        // обработчик для врачей
        private void BtnAddDoctor_Click(object sender, RoutedEventArgs e)
        {
            var window = new DoctorEditWindow(this);
            if (window.ShowDialog() == true)
            {
                _doctors.Add(window.Doctor);
                RefreshDoctorsGrid();
            }
        }

        private void BtnEditDoctor_Click(object sender, RoutedEventArgs e)
        {
            var selected = DgDoctors.SelectedItem as Doctor;
            if (selected == null)
            {
                MessageBox.Show("Выберите врача для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var window = new DoctorEditWindow(this, selected);
            if (window.ShowDialog() == true)
            {
                RefreshDoctorsGrid();
            }
        }

        private void BtnDeleteDoctor_Click(object sender, RoutedEventArgs e)
        {
            var selected = DgDoctors.SelectedItem as Doctor;
            if (selected == null)
            {
                MessageBox.Show("Выберите врача для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить запись о враче {selected.FullName}?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _doctors.Remove(selected);
                RefreshDoctorsGrid();
            }
        }

        private void BtnRefreshDoctor_Click(object sender, RoutedEventArgs e)
        {
            RefreshDoctorsGrid();
        }

        

        // Метод для загрузки и применения темы
        private void LoadTheme(string themeName)
        {
            try
            {
                // Формируем путь к файлу темы (папка Themes)
                var themeUri = new Uri($"Themes/{themeName}Theme.xaml", UriKind.Relative);

                // Загружаем словарь ресурсов из файла
                var newTheme = Application.LoadComponent(themeUri) as ResourceDictionary;

                if (_currentTheme != null)
                {
                    // Удаляем старую тему, если она была загружена
                    Application.Current.Resources.MergedDictionaries.Remove(_currentTheme);
                }

                // Добавляем новую тему
                Application.Current.Resources.MergedDictionaries.Add(newTheme);

                // Сохраняем ссылку на текущую тему
                _currentTheme = newTheme;

                // Опционально: логируем успешную загрузку темы для отладки
                Console.WriteLine($"Тема '{themeName}' успешно загружена");
            }
            catch (UriFormatException)
            {
                MessageBox.Show(
                    $"Неверный формат пути к файлу темы: Themes/{themeName}Theme.xaml",
                    "Ошибка загрузки темы",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
            }
            catch (System.IO.FileNotFoundException)
            {
                MessageBox.Show(
                $"Файл темы не найден: Themes/{themeName}Theme.xaml\n" +
                "Убедитесь, что файл существует в папке Themes и имеет Build Action = Resource",
                "Ошибка загрузки темы",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Неожиданная ошибка при загрузке темы: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Обработчик события смены темы в ComboBox
        private void ThemeSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Проверяем, что событие вызвано корректным выбором и элемент существует
            if (ThemeSelector.SelectedItem is ComboBoxItem selectedItem)
            {
                // Определяем имя файла темы по тексту в выпадающем списке
                string theme = selectedItem.Content.ToString() switch
                {
                    "Светлая" => "Light",
                    "Тёмная" => "Dark",
                    _ => "Light" // По умолчанию светлая тема
                };

                // Загружаем выбранную тему
                LoadTheme(theme);
            }
        }
    }
}