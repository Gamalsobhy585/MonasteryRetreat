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
    private int _page = 1;
    private bool _refreshingFilters;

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
        var filtered = AuthorFilter.SelectedValue;
        var authors = await _service.ListAuthorsAsync();
        _refreshingFilters = true;
        AuthorBox.ItemsSource = authors;
        AuthorBox.SelectedValue = selected;
        AuthorFilter.ItemsSource = authors;
        AuthorFilter.SelectedValue = filtered;
        _refreshingFilters = false;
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

        var filtered = CategoryFilter.SelectedValue;
        _refreshingFilters = true;
        CategoryFilter.ItemsSource = categories;
        CategoryFilter.SelectedValue = filtered;
        _refreshingFilters = false;
    }

    private async Task LoadBooksAsync()
    {
        var filter = new BookFilter(
            SearchBox.Text,
            NameSearchBox.Text,
            AuthorFilter.SelectedValue as long?,
            CategoryFilter.SelectedValue as long?);
        var result = await _service.SearchBooksAsync(filter, _page);
        _page = result.Page;

        BooksGrid.ItemsSource = result.Rows;
        EmptyText.Text = filter.IsEmpty
            ? "ابحث بالكود أو الاسم أو المؤلف أو التصنيف لعرض الكتب."
            : "لا توجد كتب مطابقة.";
        EmptyText.Visibility = result.Rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        PageText.Text = $"صفحة {result.Page} من {result.PageCount} ({result.TotalCount} كتاب)";
        PreviousButton.IsEnabled = result.Page > 1;
        NextButton.IsEnabled = result.Page < result.PageCount;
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

    private async void Filter_Changed(object sender, RoutedEventArgs e)
    {
        if (_refreshingFilters) return;
        _page = 1;
        await RunAsync(LoadBooksAsync);
    }

    private void ClearFilters_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Clear();
        NameSearchBox.Clear();
        AuthorFilter.SelectedIndex = -1;
        CategoryFilter.SelectedIndex = -1;
    }

    private async void Previous_Click(object sender, RoutedEventArgs e)
    {
        _page--;
        await RunAsync(LoadBooksAsync);
    }

    private async void Next_Click(object sender, RoutedEventArgs e)
    {
        _page++;
        await RunAsync(LoadBooksAsync);
    }
}
