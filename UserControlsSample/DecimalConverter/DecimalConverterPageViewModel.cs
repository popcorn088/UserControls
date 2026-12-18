using CommunityToolkit.Mvvm.ComponentModel;

namespace UserControlsSample.DecimalConverter
{
    public class DecimalConverterPageViewModel : ObservableObject
    {
        private decimal _value = 0m;
        public decimal Value
        {
            get => _value;
            set => SetProperty(ref _value, value);
        }
    }
}
