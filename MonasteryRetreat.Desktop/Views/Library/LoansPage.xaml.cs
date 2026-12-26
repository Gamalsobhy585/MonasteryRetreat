using System.Windows;
using System.Windows.Controls;
using MonasteryRetreat.Application.Library;

namespace MonasteryRetreat.Desktop.Views.Library;

public partial class LoansPage : UserControl
{
    private readonly ILoanService _service;

    // The database context is shared, so calls must run one at a time.
    private readonly SemaphoreSlim _gate = new(1, 1);

    public LoansPage(ILoanService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        InitializeComponent();
        Loaded += async (_, _) => await RunAsync(async () =>
        {
            await LoadGuestsAsync();
            await LoadLoansAsync();
        });
    }

    private async Task RunAsync(Func<Task> action)
    {
        await _gate.WaitAsync();
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task LoadLoansAsync()
    {
        var loans = await _service.ListAsync(LoanSearchBox.Text, ReturnedCheck.IsChecked == true);
        LoansGrid.ItemsSource = loans;
        EmptyText.Visibility = loans.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private async void GuestSearch_Changed(object sender, TextChangedEventArgs e)
        => await RunAsync(LoadGuestsAsync);

    private async Task LoadGuestsAsync()
    {
        var guests = await _service.FindGuestsAsync(GuestSearchBox.Text);
        GuestBox.ItemsSource = guests;

        // Select automatically only after a search, to avoid picking a wrong guest.
        GuestBox.SelectedIndex =
            GuestSearchBox.Text.Trim().Length > 0 && guests.Count > 0 ? 0 : -1;
    }

    private async void Borrow_Click(object sender, RoutedEventArgs e)
    {
        ContentRoot.IsEnabled = false;
        await RunAsync(async () =>
        {
            await _service.BorrowAsync(CodeBox.Text, GuestBox.SelectedValue as long?);
            CodeBox.Clear();
            await LoadLoansAsync();
        });
        ContentRoot.IsEnabled = true;
    }

    private async void Return_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not LoanRow loan)
            return;

        ContentRoot.IsEnabled = false;
        await RunAsync(async () =>
        {
            await _service.ReturnAsync(loan.Id);
            await LoadLoansAsync();
        });
        ContentRoot.IsEnabled = true;
    }

    private async void Filter_Changed(object sender, RoutedEventArgs e)
        => await RunAsync(LoadLoansAsync);
}
