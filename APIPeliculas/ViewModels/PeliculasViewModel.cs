using APIPeliculas.Models;
using APIPeliculas.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace APIPeliculas.ViewModels
{
    public class PeliculasViewModel : INotifyPropertyChanged
    {
        private readonly ServicioPeliculas servicio;
        private int paginaActual = 1;
        private bool cargando = false;

        public ObservableCollection<Pelicula> ListaPeliculas { get; }

        private string textoBusqueda = "avengers";
        public string TextoBusqueda
        {
            get => textoBusqueda;
            set
            {
                if (textoBusqueda != value)
                {
                    textoBusqueda = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand BuscarCommand { get; }
        public ICommand CargarMasCommand { get; }

        public PeliculasViewModel()
        {
            servicio = new ServicioPeliculas();
            ListaPeliculas = new ObservableCollection<Pelicula>();

            BuscarCommand = new Command(async () => await BuscarPeliculas());
            CargarMasCommand = new Command(async () => await CargarMasPeliculas());

            // 🔹 Carga inicial
            _ = BuscarPeliculas();
        }

        private async Task BuscarPeliculas()
        {
            if (string.IsNullOrWhiteSpace(TextoBusqueda))
                return;

            paginaActual = 1;
            ListaPeliculas.Clear();

            var peliculas = await servicio.ObtenerPeliculas(TextoBusqueda, paginaActual);

            foreach (var pelicula in peliculas)
                ListaPeliculas.Add(pelicula);
        }

        public async Task CargarPeliculasIniciales()
        {
            paginaActual = 1;
            ListaPeliculas.Clear();

            var peliculas = await servicio.ObtenerPeliculas(TextoBusqueda, paginaActual);

            foreach (var pelicula in peliculas)
                ListaPeliculas.Add(pelicula);
        }



        public async Task CargarMasPeliculas()
        {
            if (cargando || string.IsNullOrWhiteSpace(TextoBusqueda))
                return;

            cargando = true;
            paginaActual++;

            var peliculas = await servicio.ObtenerPeliculas(TextoBusqueda, paginaActual);

            foreach (var pelicula in peliculas)
                ListaPeliculas.Add(pelicula);

            cargando = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string propiedad = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
        }
    }
}


