using CommunityToolkit.Mvvm.ComponentModel;

namespace UserControls.CoefsTableControl
{
    [WinRT.GeneratedBindableCustomProperty]
    public partial class Coef : ObservableObject
    {
        public int Index { get; set; }
        private double _value;
        public double Value
        {
            get => _value;
            set => SetProperty(ref _value, value);
        }
    }
}
