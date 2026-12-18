using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using UserControls.CoefsTableControl;
using UserControls.Enums;

namespace UserControlsSample.CoefsTableSample
{
    public class CoefsTablePageViewModel : ObservableObject
    {
        private readonly ObservableCollection<Coef> _coefs = [];
        public ObservableCollection<Coef> Coefs
        {
            get => _coefs;
        }
        private string _indexColumnHeader = "Index";
        public string IndexColumnHeader
        {
            get => _indexColumnHeader;
            set => SetProperty(ref _indexColumnHeader, value);
        }
        private string _valueColumnHeader = "Value";
        public string ValueColumnHeader
        {
            get => _valueColumnHeader;
            set => SetProperty(ref _valueColumnHeader, value);
        }
        private string _stringFormat = "F3";
        public string StringFormat
        {
            get => _stringFormat;
            set => SetProperty(ref _stringFormat, value);
        }
        private ColumnVisibility _indexColumnVisibility = ColumnVisibility.Visible;
        public ColumnVisibility IndexColumnVisibility
        {
            get => _indexColumnVisibility;
            set => SetProperty(ref _indexColumnVisibility, value);
        }
        public CoefsTablePageViewModel()
        {
            var random = new Random();
            for (int i = 0; i < 30; i++)
            {
                Coef item = new()
                {
                    Index = i,
                    Value = random.NextDouble(),
                };
                _coefs.Add(item);
            }
        }
    }
}
