using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using UserControls.Enums;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace UserControlsSample.CoefsTableSample
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class CoefsTablePage : Page
    {
        private readonly CoefsTablePageViewModel viewModel;
        public IEnumerable<ColumnVisibility> ColumnVisibilities { get; private set; } = Enum.GetValues<ColumnVisibility>().Cast<ColumnVisibility>();
        public CoefsTablePage()
        {
            this.InitializeComponent();
            viewModel = new CoefsTablePageViewModel();
            DataContext = viewModel;
        }
    }
}
