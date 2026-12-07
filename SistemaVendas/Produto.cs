using CRUD;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaVendas
{
    public class Produto
    {
        private readonly Conexao conexao = new Conexao();
        private string nome = string.Empty;
        public int IdProduto { get; set; }

        public string Nome
        {
            get { return nome; }
            set { nome = value.Trim(); }
        }

        public decimal Preco { get; set; }
        public int IdCategoria { get; set; }

        public bool Consultar(int idProduto)
        {
            string sql = "SELECT IdProduto, Nome, Preco, IdCategoria " +
                         "FROM Produto " +
                         "WHERE IdProduto = @IdProduto;";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@IdProduto", SqlDbType.Int).Value = idProduto;
                    conn.Open();

                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        if (leitor.Read() == false)
                        {
                            return false;
                        }

                        IdProduto = Convert.ToInt32(leitor["IdProduto"]);
                        Nome = leitor["Nome"].ToString();
                        Preco = Convert.ToDecimal(leitor["Preco"]);
                        IdCategoria = Convert.ToInt32(leitor["IdCategoria"]);

                        return true;
                    }
                }

            }
        }

        public bool Incluir()
        {
            string sql = "INSERT INTO Produto (Nome, Preco, IdCategoria) " +
                         "VALUES (@Nome, @Preco, @IdCategoria); " +
                         "SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@Nome", SqlDbType.VarChar, 100).Value = Nome;

                    var paramPreco = comando.Parameters.Add("@Preco", SqlDbType.Decimal);
                    paramPreco.Precision = 10;
                    paramPreco.Scale = 2;
                    paramPreco.Value = Preco;

                    comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = IdCategoria;

                    conn.Open();

                    object resultado = comando.ExecuteScalar();

                    if (resultado == null || resultado == DBNull.Value)
                    {
                        return false;
                    }

                    IdProduto = Convert.ToInt32(resultado);
                    return true;
                }
            }
        }

        public bool Alterar()
        {
            string sql = "UPDATE Produto " +
                         "SET Nome = @Nome, Preco = @Preco, IdCategoria = @IdCategoria " +
                         "WHERE IdProduto = @IdProduto;";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@Nome", SqlDbType.VarChar, 100).Value = Nome;

                    var paramPreco = comando.Parameters.Add("@Preco", SqlDbType.Decimal);
                    paramPreco.Precision = 10;
                    paramPreco.Scale = 2;
                    paramPreco.Value = Preco;

                    comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = IdCategoria;
                    comando.Parameters.Add("@IdProduto", SqlDbType.Int).Value = IdProduto;

                    conn.Open();
                    int linhasAfetadas = comando.ExecuteNonQuery();

                    return linhasAfetadas > 0;
                }
            }
        }

        public bool Excluir()
        {
            string sql = "DELETE FROM Produto WHERE IdProduto = @IdProduto;";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@IdProduto", SqlDbType.Int).Value = IdProduto;
                    conn.Open();

                    int linhasAfetadas = comando.ExecuteNonQuery();

                    if (linhasAfetadas > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }

        public DataTable ListarTodos()
        {
            string sql = "SELECT p.IdProduto, " +
                         "       p.Nome, " +
                         "       p.Preco, " +
                         "       p.IdCategoria, " +
                         "       c.Nome AS NomeCategoria " +
                         "FROM Produto p " +
                         "INNER JOIN Categoria c ON p.IdCategoria = c.IdCategoria " +
                         "ORDER BY p.IdProduto ASC;";

            DataTable dt = new DataTable();

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    conn.Open();
                    da.Fill(dt);
                }
            }

            return dt;
        }
    }
}
