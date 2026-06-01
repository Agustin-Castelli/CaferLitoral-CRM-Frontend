using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public class ArticuloDTO
    {
        public string CodArt { get; set; }
        public string DesArt { get; set; }
        public decimal Precio { get; set; }
        public int Inactivo { get; set; }
    }
}
