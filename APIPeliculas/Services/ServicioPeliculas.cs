using APIPeliculas.Models;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace APIPeliculas.Services
{
    public class ServicioPeliculas
    {
        private HttpClient cliente;
        private const string API_KEY = "a1ccabb2";

        public ServicioPeliculas()
        {
            cliente = new HttpClient();
        }

        public async Task<List<Pelicula>> ObtenerPeliculas(string busqueda, int pagina = 1)
        {
            if (string.IsNullOrWhiteSpace(busqueda))
            {
                busqueda = "avengers";
            }

            var url = $"https://www.omdbapi.com/?apikey={API_KEY}&s={Uri.EscapeDataString(busqueda)}&page={pagina}";

            var respuesta = await cliente.GetAsync(url);

            if (!respuesta.IsSuccessStatusCode)
                return new List<Pelicula>();

            var json = await respuesta.Content.ReadAsStringAsync();
            var resultado = JsonSerializer.Deserialize<RespuestaPeliculas>(json);

            return resultado?.Search ?? new List<Pelicula>();
        }
    }
}
