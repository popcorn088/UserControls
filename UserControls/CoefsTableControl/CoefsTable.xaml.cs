using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Windows.ApplicationModel.DataTransfer;
using Windows.System;
using Windows.UI.Core;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace UserControls.CoefsTableControl
{
    public sealed partial class CoefsTable : UserControl
    {
        public static readonly DependencyProperty CoefsProperty
            = DependencyProperty.Register(
                nameof(Coefs),
                typeof(ObservableCollection<Coef>),
                typeof(CoefsTable),
                new PropertyMetadata(new ObservableCollection<Coef>()));
        public ObservableCollection<Coef> Coefs
        {
            get => (ObservableCollection<Coef>)this.GetValue(CoefsProperty);
            set => this.SetValue(CoefsProperty, value);
        }
        public static readonly DependencyProperty IndexColumnHeaderProperty
            = DependencyProperty.Register(
                nameof(IndexColumnHeader),
                typeof(string),
                typeof(CoefsTable),
                new PropertyMetadata("Index", new PropertyChangedCallback(OnIndexColumnHeaderPropertyChanged)));

        private static void OnIndexColumnHeaderPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CoefsTable coefsTable)
            {
                coefsTable.indexColumn.Header = e.NewValue;
            }
        }

        public string IndexColumnHeader
        {
            get => (string)this.GetValue(IndexColumnHeaderProperty);
            set => this.SetValue(IndexColumnHeaderProperty, value);
        }
        public static readonly DependencyProperty ValueColumnHeaderProperty
            = DependencyProperty.Register(
                nameof(ValueColumnHeader),
                typeof(string),
                typeof(CoefsTable),
                new PropertyMetadata("Value", new PropertyChangedCallback(OnValueColumnHeaderPropertyChanged)));
        private static void OnValueColumnHeaderPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CoefsTable coefsTable)
            {
                coefsTable.valueColumn.Header = e.NewValue;
            }
        }
        public string ValueColumnHeader
        {
            get => (string)this.GetValue(ValueColumnHeaderProperty);
            set => this.SetValue(ValueColumnHeaderProperty, value);
        }
        public static readonly DependencyProperty IndexColumnVisibilityProperty
            = DependencyProperty.Register(
                nameof(IndexColumnVisibility),
                typeof(Visibility),
                typeof(CoefsTable),
                new PropertyMetadata(Visibility.Visible, new PropertyChangedCallback(IndexColumnVisibilityPropertyChanged)));

        private static void IndexColumnVisibilityPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CoefsTable coefsTable)
            {
                coefsTable.indexColumn.Visibility = (Visibility)e.NewValue;
            }
        }

        public Visibility IndexColumnVisibility
        {
            get => (Visibility)this.GetValue(IndexColumnVisibilityProperty);
            set => this.SetValue(IndexColumnVisibilityProperty, value);
        }
        public static readonly DependencyProperty StringFormatProperty
            = DependencyProperty.Register(
                nameof(StringFormat),
                typeof(string),
                typeof(CoefsTable),
                new PropertyMetadata(string.Empty));
        public string StringFormat
        {
            get => (string)this.GetValue(StringFormatProperty);
            set => this.SetValue(StringFormatProperty, value);
        }
        public static readonly DependencyProperty ValueAlignmentProperty
            = DependencyProperty.Register(
                nameof(ValueAlignment),
                typeof(TextAlignment),
                typeof(CoefsTable),
                new PropertyMetadata(TextAlignment.Left));
        public TextAlignment ValueAlignment
        {
            get => (TextAlignment)GetValue(ValueAlignmentProperty);
            set => SetValue(ValueAlignmentProperty, value);
        }

        public FlyoutBase DataGridContextFlyout
        {
            get => CoefsDataGrid.ContextFlyout;
            set => CoefsDataGrid.ContextFlyout = value;
        }
        public static readonly DependencyProperty IsReadOnlyProperty
            = DependencyProperty.Register(
                nameof(IsReadOnly),
                typeof(bool),
                typeof(bool),
                new PropertyMetadata(false, OnIsReadOnlyPropertyChanged));

        private static void OnIsReadOnlyPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CoefsTable coefsTable)
            {
                coefsTable.valueColumn.IsReadOnly = (bool)e.NewValue;
            }
        }

        public bool IsReadOnly
        {
            get => (bool)GetValue(IsReadOnlyProperty);
            set => SetValue(IsReadOnlyProperty, value);
        }

        private static readonly string[] separator = ["\t", ","];

        public CoefsTable()
        {
            this.InitializeComponent();
        }

        private void AddClicked(object sender, RoutedEventArgs e)
        {
            var coef = new Coef
            {
                Index = Coefs.Count(),
                Value = 0,
            };
            Coefs.Add(coef);
        }

        private void RemoveClicked(object sender, RoutedEventArgs e)
        {
            List<Coef> coefList = new();
            foreach (Coef coef in Coefs)
            {
                if (coef.IsSelected == true)
                {
                    coefList.Add(coef);
                }
            }

            foreach (Coef coef in coefList)
            {
                ///Coefs.Remove(coef);
            }
        }

        private static bool IsKeyDown(VirtualKey key)
        {
            return InputKeyboardSource.GetKeyStateForCurrentThread(key).HasFlag(CoreVirtualKeyStates.Down);
        }

        private async void CoefsDataGridKeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
        {
            if (IsKeyDown(VirtualKey.Control) && IsKeyDown(VirtualKey.V) && !IsReadOnly)
            {
                if (sender is DataGrid dataGrid)
                {
                    if (dataGrid is null)
                    {
                        return;
                    }

                    if (dataGrid.SelectedItem is Coef coef)
                    {
                        var selectedIndex = Coefs.IndexOf(coef);
                        var list = GetFromClipboard();

                        for (int i = 0; i < list.Result.Count; i++)
                        {
                            if (decimal.TryParse(list.Result[i], out decimal dec) && (selectedIndex + i < Coefs.Count))
                            {
                                Coefs[selectedIndex + i].Value = dec;
                            }
                        }
                    }
                }
            }
        }

        private async static Task<List<string>> GetFromClipboard()
        {
            var dataPackageView = Clipboard.GetContent();
            if (dataPackageView.Contains(StandardDataFormats.Text) is true)
            {
                var clipboardStr = await dataPackageView.GetTextAsync();
                var lines = clipboardStr.Split(new string[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                var list = new List<string>();
                foreach (var line in lines)
                {
                    var str = line.Split(separator, StringSplitOptions.RemoveEmptyEntries)[0];
                    list.Add(str);
                }

                return list;
            }

            return null;
        }
    }
}
