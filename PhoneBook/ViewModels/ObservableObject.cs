using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PhoneBook.ViewModels
{

    // Базовый класс для всех ViewModel. Реализует INotifyPropertyChanged,
    // предоставляя удобный метод Set для установки значений свойств
    // с автоматическим вызовом события PropertyChanged.

    public abstract class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;


        // Вызывает событие PropertyChanged для указанного свойства.

        // <param name="propertyName">Имя изменившегося свойства (подставляется автоматически).</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        // Устанавливает новое значение для поля. Если значение изменилось,
        // вызывает OnPropertyChanged. Упрощает реализацию свойств во ViewModel.

        // <returns>True, если значение было изменено; иначе false.</returns>
        protected bool Set<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}