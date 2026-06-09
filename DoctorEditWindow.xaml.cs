using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для DoctorEditWindow.xaml
    /// </summary>
    public partial class DoctorEditWindow : Window
    {
        public Doctor Doctor { get; private set; }
        private bool _isEditMode;
        private Window1 _mainWindow;

        // Конструктор для добавления нового врача
        public DoctorEditWindow(Window1 mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            _isEditMode = false;

            // Создаём новый объект Doctor для режима «Добавить»
            Doctor = new Doctor();
        }

        // Конструктор для редактирования существующего врача
        public DoctorEditWindow(Window1 mainWindow, Doctor doctor)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            _isEditMode = true;
            Doctor = doctor;

            // Заполняем поля данными существующего врача
            TxtFullName.Text = doctor.FullName;
            TxtSpecialization.Text = doctor.Specialization;
            TxtOffice.Text = doctor.Office;
            TxtSchedule.Text = doctor.Schedule;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            // Заполняем объект (работает и для нового, и для редактируемого врача)
            Doctor.FullName = TxtFullName.Text.Trim();
            Doctor.Specialization = TxtSpecialization.Text.Trim();
            Doctor.Office = TxtOffice.Text.Trim();
            Doctor.Schedule = TxtSchedule.Text.Trim();

            // Для нового врача задаём ID только после заполнения данных
            if (!_isEditMode)
            {
                Doctor.Id = Window1.GetNextDoctorId();
            }

            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private bool ValidateInput()
        {
            bool isValid = true;
            ClearErrorStyles();

            // Валидация ФИО
            if (string.IsNullOrWhiteSpace(TxtFullName.Text))
            {
                SetErrorStyle(TxtFullName, "ФИО врача обязательно");
                isValid = false;
            }
            else if (!IsValidName(TxtFullName.Text))
            {
                SetErrorStyle(TxtFullName, "ФИО должно содержать только буквы, пробелы, дефисы и апострофы");
                isValid = false;
            }

            // Валидация специализации
            if (string.IsNullOrWhiteSpace(TxtSpecialization.Text))
            {
                SetErrorStyle(TxtSpecialization, "Специализация обязательна");
                isValid = false;
            }

            // Валидация кабинета (только цифры)
            var office = TxtOffice.Text.Trim();
            if (string.IsNullOrEmpty(office) || !int.TryParse(office, out _))
            {
                SetErrorStyle(TxtOffice, "Номер кабинета должен быть числом");
                isValid = false;
            }

            // Валидация графика (просто обязательность)
            if (string.IsNullOrWhiteSpace(TxtSchedule.Text))
            {
                SetErrorStyle(TxtSchedule, "График приёма обязателен");
                isValid = false;
            }

            if (!isValid)
            {
                MessageBox.Show("Исправьте ошибки в форме перед сохранением.", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            return isValid;
        }

        private bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            var regex = new Regex(@"^[a-zA-Zа-яА-ЯёЁ\s\-']+$"); //какие символы можно использовать
            return regex.IsMatch(name.Trim());
        }

        private void ClearErrorStyles()
        {
            TxtFullName.BorderBrush = null;
            TxtSpecialization.BorderBrush = null;
            TxtOffice.BorderBrush = null;
            TxtSchedule.BorderBrush = null;
            TxtFullName.ToolTip = null;
            TxtSpecialization.ToolTip = null;
            TxtOffice.ToolTip = null;
            TxtSchedule.ToolTip = null;
        }

        private void SetErrorStyle(Control ctrl, string msg)
        {
            ctrl.BorderBrush = Brushes.Red;
            ((FrameworkElement)ctrl).ToolTip = msg;
        }
    }
}