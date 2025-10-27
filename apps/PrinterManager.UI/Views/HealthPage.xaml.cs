using System.Windows.Controls;
using PrinterManager.UI.ViewModels;

namespace PrinterManager.UI.Views;

public partial class HealthPage : Page
{
    public HealthPage()
    {
        InitializeComponent();
        DataContext = new HealthViewModel();
    }
}
