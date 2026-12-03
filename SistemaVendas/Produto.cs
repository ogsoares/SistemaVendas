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
        private string preco = string.Empty;

        public int IdProduto { get; set; }

        public string Nome
        {
            get { return nome; }
            set { nome = value.Trim().ToUpper(); }
        }

        public string Preco
        {
            get { return preco; }
            set { preco = value.Trim(); }
        }

        public string Telefone { get; set; } = string.Empty;

        public bool Incluir()
        {
            string sql = "INSERT INTO Produto (Nome, Preco) " +
                         "VALUES (@Nome, @Preco); " +
                         "SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@Nome", SqlDbType.VarChar, 50).Value = Nome;
                    comando.Parameters.Add("@Preco", SqlDbType.Decimal, 18).Value = decimal.Parse(Preco);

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

        public bool Consultar(int idProduto)
        {
            string sql = "SELECT IdProduto, Nome, Preco " +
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
                        Preco = leitor["Preco"].ToString();

                        return true;
                    }
                }
                      
            }
        }

        public bool Alterar()
        {
            string sql = "UPDATE Produto " +
                         "SET Nome = @Nome, Preco = @Preco " +
                         "WHERE IdProduto = @IdProduto;";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@Nome", SqlDbType.VarChar, 50).Value = Nome;
                    comando.Parameters.Add("@Preco", SqlDbType.Decimal, 18).Value = decimal.Parse(Preco);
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
    }
}
