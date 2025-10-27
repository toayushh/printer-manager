using System.Windows.Controls;

namespace PrinterManager.UI.Views;

public partial class AboutPage : Page
{
    public AboutPage()
    {
        InitializeComponent();
    }

    private void OpenChatButton_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        try
        {
            OpenSupportWindow();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error opening support: {ex.Message}");
        }
    }

    private void OpenSupportWindow()
    {
        // Create a new WPF window for support information
        var supportWindow = new System.Windows.Window
        {
            Title = "DoradoImpex Support Center",
            Width = 600,
            Height = 500,
            WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen,
            ResizeMode = System.Windows.ResizeMode.CanResize
        };

        var scrollViewer = new System.Windows.Controls.ScrollViewer
        {
            VerticalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Auto,
            Padding = new System.Windows.Thickness(20)
        };

        var stackPanel = new System.Windows.Controls.StackPanel();

        // Title
        var title = new System.Windows.Controls.TextBlock
        {
            Text = "🎯 DoradoImpex Support Center",
            FontSize = 24,
            FontWeight = System.Windows.FontWeights.Bold,
            Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 120, 212)),
            TextAlignment = System.Windows.TextAlignment.Center,
            Margin = new System.Windows.Thickness(0, 0, 0, 20)
        };
        stackPanel.Children.Add(title);

        // Email Support Section
        AddSupportSection(stackPanel, "📧 Email Support",
            "General Support: support@doradoimpex.com\n" +
            "Technical Issues: tech@doradoimpex.com\n" +
            "Sales Inquiries: sales@doradoimpex.com");

        // Phone Support Section
        AddSupportSection(stackPanel, "📞 Phone Support",
            "US Support: +1 (555) 123-4567\n" +
            "International: +1 (555) 123-4568\n" +
            "Emergency: +1 (555) 123-4569");

        // Support Hours Section
        AddSupportSection(stackPanel, "🕒 Support Hours",
            "Monday - Friday: 9:00 AM - 6:00 PM EST\n" +
            "Saturday: 10:00 AM - 4:00 PM EST\n" +
            "Sunday: Closed");

        scrollViewer.Content = stackPanel;
        supportWindow.Content = scrollViewer;
        supportWindow.Show();
    }

    private void AddSupportSection(System.Windows.Controls.StackPanel parent, string header, string content)
    {
        var border = new System.Windows.Controls.Border
        {
            Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(248, 249, 250)),
            BorderBrush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 120, 212)),
            BorderThickness = new System.Windows.Thickness(3, 0, 0, 0),
            Padding = new System.Windows.Thickness(15),
            Margin = new System.Windows.Thickness(0, 0, 0, 15),
            CornerRadius = new System.Windows.CornerRadius(5)
        };

        var sectionStack = new System.Windows.Controls.StackPanel();

        var headerText = new System.Windows.Controls.TextBlock
        {
            Text = header,
            FontSize = 16,
            FontWeight = System.Windows.FontWeights.SemiBold,
            Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(46, 125, 50)),
            Margin = new System.Windows.Thickness(0, 0, 0, 10)
        };
        sectionStack.Children.Add(headerText);

        var contentText = new System.Windows.Controls.TextBlock
        {
            Text = content,
            FontSize = 14,
            TextWrapping = System.Windows.TextWrapping.Wrap,
            Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 142, 60))
        };
        sectionStack.Children.Add(contentText);

        border.Child = sectionStack;
        parent.Children.Add(border);
    }
}