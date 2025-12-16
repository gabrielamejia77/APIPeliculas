using APIPeliculas.ViewModels;

namespace APIPeliculas
{
    public partial class MainPage : ContentPage
    {

        PeliculasViewModel viewModel;
        public MainPage()
        {
            InitializeComponent();
            viewModel = new ViewModels.PeliculasViewModel();
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await viewModel.CargarPeliculasIniciales();
        }

    }
}
