using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using PhoneBook.Models;

namespace PhoneBook.ViewModels
{

    // Главная ViewModel приложения. Содержит коллекцию контактов,
    // свойства для ввода новых данных и команды для взаимодействия с ними.
    // Выступает посредником между View (MainWindow.xaml) и Model (Contact).

    public class MainViewModel : ObservableObject
    {
        //  Свойства для привязки данных 

        // Коллекция ObservableCollection автоматически уведомляет View
        // о добавлении или удалении элементов, что делает её идеальной для MVVM.
        // Обычный List<T> не имеет такой возможности.

        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name
        {
            get { return _name; }
            set { Set(ref _name, value); }
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get { return _phone; }
            set { Set(ref _phone, value); }
        }

        private Contact _selectedContact;

        // Выбранный в DataGrid контакт. Используется для команды удаления.

        public Contact SelectedContact
        {
            get { return _selectedContact; }
            set { Set(ref _selectedContact, value); }
        }


        // Команда для добавления нового контакта. Не принимает параметров.

        public ICommand AddCommand { get; }

      
        // Команда для удаления выбранного контакта. Принимает параметр типа Contact.

        public ICommand DeleteCommand { get; }

        public MainViewModel()
        {
            Contacts = new ObservableCollection<Contact>();

            // Инициализация команд. Передаем методы-обработчики (execute)
            // и методы проверки доступности (canExecute).
            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
        }


        // Логика добавления контакта. Вызывается командой AddCommand.
        // Валидирует данные перед созданием модели.

        private void AddContact()
        {
            if (!Contact.Validate(Name, Phone))
            {
                // В реальном приложении здесь лучше использовать DialogService,
                // но для простоты лабораторной работы выводим стандартный MessageBox.
                MessageBox.Show("Ошибка: Имя не должно быть пустым, а телефон должен содержать минимум 7 цифр.", "Ошибка валидации");
                return;
            }

            var newContact = new Contact(Name.Trim(), Phone.Trim());
            Contacts.Add(newContact);

            // Очистка полей ввода после успешного добавления
            Name = string.Empty;
            Phone = string.Empty;
        }

 
        // Проверяет, можно ли добавить контакт. Кнопка "Добавить" будет активна,
        // только если оба поля не пусты.
  
        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);
        }


        // Логика удаления. Вызывается командой DeleteCommand.
        // Принимает параметр — контакт для удаления.
   
        // <param name="contact">Контакт, который нужно удалить.</param>
        private void DeleteContact(Contact contact)
        {
            if (contact != null)
            {
                Contacts.Remove(contact);
            }
        }


        // Проверяет, можно ли удалить контакт. Кнопка "Удалить" активна,
        // только если выбран какой-либо контакт в таблице.

        private bool CanDeleteContact(Contact contact)
        {
            return contact != null;
        }
    }
}