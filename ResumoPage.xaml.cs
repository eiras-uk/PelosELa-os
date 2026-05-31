using PelosELaços.Models;

namespace PelosELaços;

public partial class ResumoPage : ContentPage
{
    public ResumoPage(Evento evento)
    {
        InitializeComponent();

        BindingContext = evento;
    }
}