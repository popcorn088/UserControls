using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using UserControls.ComplexCoefsTable;
using UserControls.Enums;

namespace UserControlsSample.ComplexCoefsTableSample
{
    public class ComplexCoefsTableViewModel : ObservableObject
    {
        public ObservableCollection<ComplexCoef> ComplexCoefs { get; } = [];
        private string _indexColumnHeader = "Index";
        public string IndexColumnHeader
        {
            get => _indexColumnHeader;
            set => SetProperty(ref _indexColumnHeader, value);
        }
        private string _realColumnHeader = "Real";
        public string RealColumnHeader
        {
            get => _realColumnHeader;
            set => SetProperty(ref _realColumnHeader, value);
        }
        private string _imaginaryColumnHeader = "Imaginary";
        public string ImaginaryColumnHeader
        {
            get => _imaginaryColumnHeader;
            set => SetProperty(ref _imaginaryColumnHeader, value);
        }
        private ColumnVisibility _indexColumnVisibility = ColumnVisibility.Visible;
        public ColumnVisibility IndexColumnVisibility
        {
            get => _indexColumnVisibility;
            set => SetProperty(ref _indexColumnVisibility, value);
        }
        private ColumnVisibility _checkBoxColumnVisibility = ColumnVisibility.Visible;
        public ColumnVisibility CheckBoxColumnVisibility
        {
            get => _checkBoxColumnVisibility;
            set => SetProperty(ref _checkBoxColumnVisibility, value);
        }
        public ComplexCoefsTableViewModel()
        {
            ComplexCoefs.CollectionChanged += ComplexCoefsChanged;
            var random = new Random();
            for (int i = 0; i < 20; i++)
            {
                ComplexCoefs.Add(new ComplexCoef()
                {
                    Index = i,
                    Real = random.NextDouble(),
                    Imaginary = random.NextDouble(),
                });
            }
        }

        private void ComplexCoefsChanged(object sender, NotifyCollectionChangedEventArgs e)
        {

        }
    }
}
