using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaVendas
{
    public class ItemVenda
    {
        public int IdItem { get; set; }
        public int IdVenda { get; set; }
        public int IdProduto { get; set; }
        public string NomeProduto { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal => Quantidade * PrecoUnitario;
    }
}
