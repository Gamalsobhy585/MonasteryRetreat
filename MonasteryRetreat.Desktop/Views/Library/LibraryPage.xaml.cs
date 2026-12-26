using System.Windows;
using System.Windows.Controls;
using MonasteryRetreat.Application.Library;

namespace MonasteryRetreat.Desktop.Views.Library;

public partial class LibraryPage : UserControl
{
    private sealed class CategoryChoice
    {
        public long Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public bool IsSelected { get; set; }
    }

    private readonly ILibraryService _service;
    private List<CategoryChoice> _choices = new();
    private long? _editingId;

    // The database context is shared, so calls must run one at a time.
    private readonly SemaphoreSlim _gate = new(1, 1);

    public LibraryPage(ILibraryService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        InitializeComponent();
        Loaded += async (_, _) => await RunAsync(async () =>
        {
            await LoadAuthorsAsync();
            await LoadCategoriesAsync();
            await LoadBooksAsync();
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

    private async Task LoadAuthorsAsync()
    {
        var selected = AuthorBox.SelectedValue;
        AuthorBox.ItemsSource = await _service.ListAuthorsAsync();
        AuthorBox.SelectedValue = selected;
    }

    private async Task LoadCategoriesAsync()
    {
        var selected = _choices.Where(x => x.IsSelected).Select(x => x.Id).ToHashSet();
        var categories = await _service.ListCategoriesAsync();
        _choices = categories
            .Select(x => new CategoryChoice
            {
                Id = x.Id,
                Name = x.Name,
                IsSelected = selected.Contains(x.Id)
            })
            .ToList();
        CategoriesList.ItemsSource = _choices;
    }

    private async Task LoadBooksAsync()
    {
        var books = await _service.ListBooksAsync(SearchBox.Text);
        BooksGrid.ItemsSource = books;
        EmptyText.Visibility = books.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void ShowForm(BookRow? book)
    {
        _editingId = book?.Id;
        FormTitle.Text = book is null ? "إضافة كتاب" : "تعديل كتاب";
        CodeBox.Text = book?.Code ?? string.Empty;
        NameBox.Text = book?.Name ?? string.Empty;
        AuthorBox.SelectedValue = book?.AuthorId;
        foreach (var choice in _choices)
            choice.IsSelected = book?.CategoryIds.Contains(choice.Id) ?? false;
        CategoriesList.Items.Refresh();
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        ContentRoot.IsEnabled = false;
        await RunAsync(async () =>
        {
            await _service.SaveBookAsync(_editingId, new BookInput(
                CodeBox.Text,
                NameBox.Text,
                AuthorBox.SelectedValue as long?,
                _choices.Where(x => x.IsSelected).Select(x => x.Id).ToList()));
            ShowForm(null);
            await LoadBooksAsync();
        });
        ContentRoot.IsEnabled = true;
    }

    private void New_Click(object sender, RoutedEventArgs e) => ShowForm(null);

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not BookRow book)
            return;

        ShowForm(book);
        CodeBox.BringIntoView();
        CodeBox.Focus();
    }

    private async void AddAuthor_Click(object sender, RoutedEventArgs e)
    {
        await RunAsync(async () =>
        {
            await _service.AddAuthorAsync(NewAuthorBox.Text);
            NewAuthorBox.Clear();
            await LoadAuthorsAsync();
        });
    }

    private async void AddCategory_Click(object sender, RoutedEventArgs e)
    {
        await RunAsync(async () =>
        {
            await _service.AddCategoryAsync(CategoryBox.Text);
            CategoryBox.Clear();
            await LoadCategoriesAsync();
        });
    }

    private async void Search_Changed(object sender, TextChangedEventArgs e)
        => await RunAsync(LoadBooksAsync);
}
