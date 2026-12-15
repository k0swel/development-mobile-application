namespace WebInterface.Views;

public partial class ReportPage : ContentPage
{
    public ReportPage() => InitializeComponent();

    public void ShowReport(string status, IEnumerable<Batch.Result> rows)
    {
        Summary.Text = status;
        Rows.ItemsSource = rows;
    }
}
