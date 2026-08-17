using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace _17._08_saep.Models
{
    public class Produto
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = "";

        [Range(0.1, 9999999)]
        public decimal Preco { get; set; }

        public int Estoque { get; set; }
    }
}