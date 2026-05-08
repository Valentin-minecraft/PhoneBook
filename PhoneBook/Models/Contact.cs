using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace PhoneBook.Models
{

    // Модель "Контакт". Содержит бизнес-данные (имя и телефон)
    // и логику их валидации. Реализует INotifyPropertyChanged
    // для уведомления ViewModel об изменениях своих свойств.
    
    public class Contact : INotifyPropertyChanged
    {
        private string _name;
        private string _phone;

        public event PropertyChangedEventHandler PropertyChanged;

        // Конструктор модели. Принимает имя и телефон, сразу проводя их валидацию.
        // Если данные некорректны, выбрасывается исключение — это предотвращает
        // создание невалидного объекта в системе.

        public Contact(string name, string phone)
        {
            // Валидация до присвоения. Если данные плохие, объект не создастся.
            if (!Validate(name, phone))
                throw new ArgumentException("Некорректное имя или номер телефона.");

            _name = name;
            _phone = phone;
        }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(); // Оповещаем ViewModel (а через неё и View) об изменении
                }
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                if (_phone != value)
                {
                    _phone = value;
                    OnPropertyChanged();
                }
            }
        }

   
        // Статический метод валидации. Проверяет бизнес-правила:
        // - Имя не должно быть пустым.
        // - Телефон должен быть в международном формате (+7XXXXXXXXXX) или локальном.

        public static bool Validate(string name, string phone)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            // Простая проверка: номер должен начинаться с '+' и содержать только цифры после него,
            // либо быть просто набором цифр без '+'. Длина не менее 7 цифр.
            // Регулярное выражение: допускает опциональный '+', затем минимум 7 цифр.
            var phoneRegex = new Regex(@"^\+?\d{7,}$");
            return phoneRegex.IsMatch(phone);
        }


        // Вспомогательный метод для вызова события PropertyChanged.
        // Атрибут [CallerMemberName] позволяет не передавать имя свойства вручную.

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}