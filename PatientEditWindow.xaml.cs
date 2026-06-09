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
    public partial class PatientEditWindow : Window
    {
        public Patient Patient { get; private set; }
        private bool _isEditMode;

        public PatientEditWindow()
        {
            // Инициализация компонентов окна (загрузка XAML-разметки)
            InitializeComponent();

            // Устанавливаем флаг режима редактирования в false — окно открыто для добавления нового пациента
            _isEditMode = false;

            // По умолчанию устанавливаем дату рождения: возраст ~30 лет (текущая дата минус 30 лет)
            DpBirthDate.SelectedDate = DateTime.Today.AddYears(-30);
        }

        public PatientEditWindow(Patient patient)
        {
            // Инициализация компонентов окна (загрузка XAML-разметки)
            InitializeComponent();

            // Устанавливаем флаг режима редактирования в true — окно открыто для редактирования существующего пациента
            _isEditMode = true;

            // Сохраняем ссылку на редактируемого пациента в поле класса
            Patient = patient;

            // Заполняем поля формы данными из переданного объекта Patient
            TxtFullName.Text = patient.FullName;           // ФИО пациента
            DpBirthDate.SelectedDate = patient.BirthDate;   // Дата рождения
            TxtOms.Text = patient.OmsPolicy;             // Номер полиса ОМС
            TxtPhone.Text = patient.Phone;                 // Номер телефона
            TxtDiagnosis.Text = patient.Diagnosis;         // Диагноз
        }


        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            if (!_isEditMode)
            {
                // Создание нового пациента — генерируем новый ID
                Patient = new Patient
                {
                    Id = Window1.GetNextId(),
                    FullName = TxtFullName.Text.Trim(),
                    BirthDate = DpBirthDate.SelectedDate.Value,
                    OmsPolicy = TxtOms.Text.Trim(),
                    Phone = TxtPhone.Text.Trim(),
                    Diagnosis = TxtDiagnosis.Text.Trim()
                };
                DialogResult = true;
            }
            else
            {
                // Редактирование — обновляем только данные, ID ОСТАВЛЯЕМ СТАРЫМ
                Patient.FullName = TxtFullName.Text.Trim();
                Patient.BirthDate = DpBirthDate.SelectedDate.Value;
                Patient.OmsPolicy = TxtOms.Text.Trim();
                Patient.Phone = TxtPhone.Text.Trim();
                Patient.Diagnosis = TxtDiagnosis.Text.Trim();
                DialogResult = true;
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private bool ValidateInput()
        {
            bool isValid = true;
            ClearErrorStyles();

            if (string.IsNullOrWhiteSpace(TxtFullName.Text))
            {
                SetErrorStyle(TxtFullName, "ФИО обязательно");
                isValid = false;
            }
            else if (!IsValidName(TxtFullName.Text))
            {
                SetErrorStyle(TxtFullName, "ФИО должно содержать только буквы, пробелы, дефисы и апострофы");
                isValid = false;
            }

            if (DpBirthDate.SelectedDate == null)
            {
                SetErrorStyle(DpBirthDate, "Выберите дату рождения");
                isValid = false;
            }
            else
            {
                var age = (DateTime.Today - DpBirthDate.SelectedDate.Value).Days / 365.25;
                if (age < 0 || age > 120)
                {
                    SetErrorStyle(DpBirthDate, "Возраст должен быть от 0 до 120 лет");
                    isValid = false;
                }
            }

            if (string.IsNullOrWhiteSpace(TxtOms.Text) || !long.TryParse(TxtOms.Text, out _) || TxtOms.Text.Length != 16)
            {
                SetErrorStyle(TxtOms, "Полис ОМС должен содержать ровно 16 цифр");
                isValid = false;
            }

            var phone = TxtPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone) ||
                (!phone.StartsWith("+7") && !phone.StartsWith("8")) ||
                phone.Replace("+", "").Replace("-", "").Replace(" ", "").Length != 11)
            {
                SetErrorStyle(TxtPhone, "Неверный формат телефона");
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

            // Оставляем только буквы (рус/лат), пробелы, дефисы и апострофы
            var cleaned = Regex.Replace(name, @"[^a-zA-Zа-яА-ЯёЁ\s\-']", "");

            // Если после очистки ничего не осталось — вводили только запрещённые символы
            return !string.IsNullOrWhiteSpace(cleaned);
        }

        private void ClearErrorStyles()
        {
            TxtFullName.BorderBrush = null;
            DpBirthDate.BorderBrush = null;
            TxtOms.BorderBrush = null;
            TxtPhone.BorderBrush = null;
            TxtFullName.ToolTip = null;
            DpBirthDate.ToolTip = null;
            TxtOms.ToolTip = null;
            TxtPhone.ToolTip = null;
        }

        private void SetErrorStyle(System.Windows.Controls.Control ctrl, string msg)
        {
            ctrl.BorderBrush = System.Windows.Media.Brushes.Red;
            ctrl.ToolTip = msg;
        }
    }
}
