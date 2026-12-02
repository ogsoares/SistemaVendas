using System;
using Microsoft.Data.SqlClient;

namespace CRUD
{
    public class Conexao
    {
        private readonly string stringConexao =
            "Server=localhost;" +
            "Database=dbSistemaVendas;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        public SqlConnection CriarConexao()
        {
            return new SqlConnection(stringConexao);
        }
    }
}