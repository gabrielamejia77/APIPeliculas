using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIPeliculas.Models
{
    public class RespuestaPeliculas
    {
        public List<Pelicula> Search { get; set; }
        public string totalResults { get; set; }
        public string Response { get; set; }
    }
}
