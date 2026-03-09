using ContactsApp.Views;

namespace ContactsApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register routes for modal navigation
        Routing.RegisterRoute("contactdetail", typeof(ContactDetailPage));
        Routing.RegisterRoute("contactedit", typeof(ContactEditPage));
        Routing.RegisterRoute("reminderedit", typeof(ReminderEditPage));
        Routing.RegisterRoute("loginpage", typeof(LoginPage));
        Routing.RegisterRoute("registerpage", typeof(RegisterPage));
        Routing.RegisterRoute("chatpage", typeof(ChatPage));
        Routing.RegisterRoute("newsdetail", typeof(NewsDetailPage));

        // Register utility pages for navigation from Utilities tab
        Routing.RegisterRoute("reminderspage", typeof(ReminderListPage));
        Routing.RegisterRoute("weatherpage", typeof(WeatherPage));
        Routing.RegisterRoute("newspage", typeof(NewsListPage));
        Routing.RegisterRoute("flashcardpage", typeof(FlashCardPage));
        Routing.RegisterRoute("cryptopage", typeof(CryptoListPage));
        Routing.RegisterRoute("cryptodetail", typeof(CryptoDetailPage));
        Routing.RegisterRoute("sudoku", typeof(SudokuGamePage));
    }
}
