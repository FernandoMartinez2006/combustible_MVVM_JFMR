using IMC_MVVM_JFMR.ViewModels;

namespace IMC_MVVM_JFMR.Views;

public partial class combustiblePage : ContentPage
{
    public combustiblePage()
    {
        // Crea los controles definidos en el XAML.
        InitializeComponent();
        // Conecta la pantalla con sus datos y comandos.
        BindingContext = new combustibleViewModel();
    }
}