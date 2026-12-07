using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaVendas
{
    public static class SessaoUsuario
    {
        public static int IdUsuario { get; set; }
        public static string Nome { get; set; } = string.Empty;
        public static string Prontuario { get; set; } = string.Empty;
        public static string Cargo { get; set; } = string.Empty;

        public static bool EstaLogado => IdUsuario > 0;

        public static void Limpar()
        {
            IdUsuario = 0;
            Nome = string.Empty;
            Prontuario = string.Empty;
            Cargo = string.Empty;
        }
    }
}
