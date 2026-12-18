using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using UserControls.Enums;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace UserControlsSample.NumericUpDownSample
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class NumericUpDownPage : Page
    {
        private readonly NumericUpDownPageViewModel viewModel;
        public IEnumerable<TextBoxAlignment> TextBoxAlignments { get; private set; } = Enum.GetValues<TextBoxAlignment>();
        public NumericUpDownPage()
        {
            this.InitializeComponent();
            viewModel = new();
            DataContext = viewModel;
        }
    }
}
