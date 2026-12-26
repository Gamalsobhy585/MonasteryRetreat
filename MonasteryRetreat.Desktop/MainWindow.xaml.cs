using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MonasteryRetreat.Desktop.Views.Accommodation;
using MonasteryRetreat.Desktop.Views.Reservations;
using MonasteryRetreat.Desktop.Views.Liturgy;
using MonasteryRetreat.Desktop.Views.Custody;
using MonasteryRetreat.Desktop.Views.Speakers;
using MonasteryRetreat.Desktop.Views.Meals;
using MonasteryRetreat.Desktop.Views.Program;
using MonasteryRetreat.Desktop.Views.Library;

namespace MonasteryRetreat.Desktop;

/// <summary>
/// The application shell: a sidebar and the page currently shown.
/// Closing this window closes the application.
/// </summary>
public partial class MainWindow : Window
{
    private static readonly Brush ActiveBrush =
        (Brush)System.Windows.Application.Current.Resources["GoldBrush"];

    private static readonly Brush InactiveBrush =
        (Brush)System.Windows.Application.Current.Resources["SidebarNavBrush"];

    private readonly NewReservationPage _newReservationPage;
    private readonly ReservationsPage _reservationsPage;
    private readonly AccommodationPage _accommodationPage;
    private readonly LiturgyAssignmentsPage _liturgyPage;
    private readonly CustodyPage _custodyPage;
    private readonly SpeakerDistributionPage _speakersPage;
    private readonly MealsPage _mealsPage;
    private readonly RetreatProgramPage _programPage;
    private readonly LibraryPage _libraryPage;
    private readonly LoansPage _loansPage;

    public MainWindow(
        NewReservationPage newReservationPage,
        ReservationsPage reservationsPage,
        AccommodationPage accommodationPage,
        LiturgyAssignmentsPage liturgyPage,
        CustodyPage custodyPage,
        SpeakerDistributionPage speakersPage,
        MealsPage mealsPage,
        RetreatProgramPage programPage,
        LibraryPage libraryPage,
        LoansPage loansPage)
    {
        _newReservationPage = newReservationPage;
        _reservationsPage = reservationsPage;
        _accommodationPage = accommodationPage;
        _liturgyPage = liturgyPage;
        _custodyPage = custodyPage;
        _speakersPage = speakersPage;
        _mealsPage = mealsPage;
        _programPage = programPage;
        _libraryPage = libraryPage;
        _loansPage = loansPage;

        InitializeComponent();

        // Today's reservations are the first thing staff need to see.
        ShowReservations();
    }

    private void ShowReservations()
    {
        PageHost.Content = _reservationsPage;
        SetActive(ReservationsNavButton);
    }

    private void ShowAccommodation()
    {
        PageHost.Content = _accommodationPage;
        SetActive(AccommodationNavButton);
    }

    private void ShowLiturgy()
    {
        PageHost.Content = _liturgyPage;
        SetActive(LiturgyNavButton);
    }

    private void ShowCustody()
    {
        PageHost.Content = _custodyPage;
        SetActive(CustodyNavButton);
    }

    private void ShowSpeakers()
    {
        PageHost.Content = _speakersPage;
        SetActive(SpeakersNavButton);
    }

    private void ShowMeals()
    {
        PageHost.Content = _mealsPage;
        SetActive(MealsNavButton);
    }

    private void ShowProgram()
    {
        PageHost.Content = _programPage;
        SetActive(ProgramNavButton);
    }

    private void ShowLibrary()
    {
        PageHost.Content = _libraryPage;
        SetActive(LibraryNavButton);
    }

    private void ShowLoans()
    {
        PageHost.Content = _loansPage;
        SetActive(LoansNavButton);
    }

    private void ShowNewReservation()
    {
        PageHost.Content = _newReservationPage;
        SetActive(NewReservationNavButton);
    }

    private void SetActive(Button active)
    {
        ReservationsNavButton.Background =
            ReferenceEquals(active, ReservationsNavButton)
                ? ActiveBrush
                : InactiveBrush;

        AccommodationNavButton.Background =
            ReferenceEquals(active, AccommodationNavButton)
                ? ActiveBrush
                : InactiveBrush;

        LiturgyNavButton.Background =
            ReferenceEquals(active, LiturgyNavButton)
                ? ActiveBrush
                : InactiveBrush;

        CustodyNavButton.Background =
            ReferenceEquals(active, CustodyNavButton)
                ? ActiveBrush
                : InactiveBrush;

        SpeakersNavButton.Background =
            ReferenceEquals(active, SpeakersNavButton)
                ? ActiveBrush
                : InactiveBrush;

        MealsNavButton.Background =
            ReferenceEquals(active, MealsNavButton)
                ? ActiveBrush
                : InactiveBrush;

        ProgramNavButton.Background =
            ReferenceEquals(active, ProgramNavButton)
                ? ActiveBrush
                : InactiveBrush;

        LibraryNavButton.Background =
            ReferenceEquals(active, LibraryNavButton)
                ? ActiveBrush
                : InactiveBrush;

        LoansNavButton.Background =
            ReferenceEquals(active, LoansNavButton)
                ? ActiveBrush
                : InactiveBrush;

        NewReservationNavButton.Background =
            ReferenceEquals(active, NewReservationNavButton)
                ? ActiveBrush
                : InactiveBrush;
    }

    private void ReservationsNav_Click(object sender, RoutedEventArgs e)
        => ShowReservations();

    private void AccommodationNav_Click(object sender, RoutedEventArgs e)
        => ShowAccommodation();

    private void LiturgyNav_Click(object sender, RoutedEventArgs e)
        => ShowLiturgy();

    private void CustodyNav_Click(object sender, RoutedEventArgs e)
        => ShowCustody();

    private void SpeakersNav_Click(object sender, RoutedEventArgs e)
        => ShowSpeakers();

    private void MealsNav_Click(object sender, RoutedEventArgs e)
        => ShowMeals();

    private void ProgramNav_Click(object sender, RoutedEventArgs e)
        => ShowProgram();

    private void LibraryNav_Click(object sender, RoutedEventArgs e)
        => ShowLibrary();

    private void LoansNav_Click(object sender, RoutedEventArgs e)
        => ShowLoans();

    private void NewReservationNav_Click(object sender, RoutedEventArgs e)
        => ShowNewReservation();
}
