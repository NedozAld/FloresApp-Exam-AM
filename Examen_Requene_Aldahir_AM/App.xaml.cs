using Examen_Requene_Aldahir_AM.Data;
using Examen_Requene_Aldahir_AM.Views;

namespace Examen_Requene_Aldahir_AM;

public partial class App : Application
{
    // Base de datos SQLite local (funciona sin internet)
    public static Database Db { get; private set; } = null!;

    public App()
    {
        InitializeComponent();
        Db = new Database(Path.Combine(FileSystem.AppDataDirectory, "floricola.db3"));
    }

    // NavigationPage permite usar Navigation.PushAsync / PopAsync
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(new CajasPage()));
    }
}
