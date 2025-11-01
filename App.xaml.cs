using TallerSemana3Gordon.Views; // <-- asegúrate de tener este using

namespace TallerSemana3Gordon;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Arrancar envuelto en NavigationPage
        MainPage = new NavigationPage(new Login());
        // si tu clase se llama LoginPage, usa: new LoginPage()
    }
}
