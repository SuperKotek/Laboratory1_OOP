using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratory1
{
    public class MainViewModel : ViewModel
    {
        private string _textData = "Начальное значение";
        public string TextData
        {
            get => _textData;
            set
            {
                _textData = value;
                OnPropertyChanged();
            }
        }

        private double _sliderValue = 50;
        public double SliderValue
        {
            get => _sliderValue;
            set
            {
                _sliderValue = value;
                OnPropertyChanged();
            }
        }
    }
}
