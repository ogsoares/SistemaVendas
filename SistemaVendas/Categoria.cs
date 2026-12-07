using CRUD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace SistemaVendas
{
    public class Categoria
    {
        private readonly Conexao conexao = new Conexao();
        public int IdCategoria { get; set; }
        private string nome = string.Empty;
        public string Nome
        {
            get { return nome; }
            set { nome = value.Trim(); }
        }

        public bool Consultar(int idCategoria)
        {
            string sql = "SELECT IdCategoria, Nome " +
                         "FROM Categoria " +
                         "WHERE IdCategoria = @IdCategoria;";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = idCategoria;
                    conn.Open();

                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        if (leitor.Read() == false)
                        {
                            return false;
                        }

                        IdCategoria = Convert.ToInt32(leitor["IdCategoria"]);
                        Nome = leitor["Nome"].ToString();

                        return true;
                    }
                }
            }
        }

        public bool Incluir()
        {
            string sql = "INSERT INTO Categoria (Nome) " +
                         "VALUES (@Nome); " +
                         "SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@Nome", SqlDbType.VarChar, 50).Value = Nome;

                    conn.Open();

                    object resultado = comando.ExecuteScalar();

                    if (resultado == null || resultado == DBNull.Value)
                    {
                        return false;
                    }

                    IdCategoria = Convert.ToInt32(resultado);
                    return true;
                }
            }
        }

        public bool Alterar()
        {
            string sql = "UPDATE Categoria " +
                         "SET Nome = @Nome " +
                         "WHERE IdCategoria = @IdCategoria;";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@Nome", SqlDbType.VarChar, 50).Value = Nome;
                    comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = IdCategoria;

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
            string sql = "DELETE FROM Categoria WHERE IdCategoria = @IdCategoria;";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = IdCategoria;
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

        public DataTable ListarTodas()
        {
            string sql = "SELECT IdCategoria, Nome FROM Categoria ORDER BY IdCategoria ASC;";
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
