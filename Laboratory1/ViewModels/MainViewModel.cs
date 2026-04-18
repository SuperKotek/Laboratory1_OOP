using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Laboratory1
{
    public partial class MainViewModel : ObservableObject
    {
        // Библиотека сама создаст свойство TextData (с большой буквы)
        [ObservableProperty]
        private string _textData = "Работаем через CommunityToolkit!";

        [ObservableProperty]
        private double _sliderValue = 50;

        // Вместо создания обработчиков в Code-behind, лучше использовать команды
        [RelayCommand]
        private void ChangeData()
        {
            TextData = "Данные изменены через команду Toolkit!";
        }
    }
}