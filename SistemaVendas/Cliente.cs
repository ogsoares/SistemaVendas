using CRUD;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaVendas
{
    public class Cliente
    {
        private readonly Conexao conexao = new Conexao();
        public int IdCliente { get; set; }
        private string nome = string.Empty;
        public string Nome 
        {
            get { return nome; }
            set { nome = value.Trim().ToUpper(); }
        }

        public string Cpf
        {
            get { return Cpf; }
            set
            {
                // Remove pontos, barras e espaços ao final
                Cpf = value.Replace(".", "").Replace("/", "").Trim();
            }
        }

        public string Rg {
            get { return Rg; }
            set
            {
                // Remove pontos, barras e espaços ao final
                Rg = value.Replace(".", "").Replace("/", "").Trim();
            }
        }

        public string Uf { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Rua { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Complemento { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public double Credito { get; set; } = 0.00;

        public bool Consultar(int idCliente)
        {
            string sql = "SELECT IdCliente, Nome, Cpf, Telefone, Uf, Email, Cep, Estado, Cidade, Bairro, Rua, Numero, Complemento, Status, Credito" +
                         "FROM Cliente " +
                         "WHERE IdCliente = @IdCliente;";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente;
                    conn.Open();

                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        if (leitor.Read() == false)
                        {
                            return false;
                        }

                        IdCliente = Convert.ToInt32(leitor["IdCliente"]);
                        Nome = leitor["Nome"].ToString();

                        if (leitor["Telefone"] == DBNull.Value)
                        {
                            Telefone = string.Empty;
                        }
                        else
                        {
                            Telefone = leitor["Telefone"].ToString();
                        }

                        Uf = leitor["Uf"].ToString();
                        Email = leitor["Email"].ToString();
                        Cep = leitor["Cep"].ToString();
                        Estado = leitor["Estado"].ToString();
                        Cidade = leitor["Cidade"].ToString();
                        Bairro = leitor["Bairro"].ToString();
                        Rua = leitor["Rua"].ToString();
                        Numero = leitor["Numero"].ToString();
                        Complemento = leitor["Complemento"].ToString();
                        Status = leitor["Status"].ToString();
                        Credito = Convert.ToDouble(leitor["Credito"]);

                        return true;
                    }
                }
            }
        }

        public bool Incluir()
        {
            string sql = "INSERT INTO Cliente (Nome, Cpf, Telefone, Uf, Email, Cep, Estado, Cidade, Bairro, Rua, Numero, Complemento, Status, Credito) " +
                         "VALUES (@Nome, @Cpf, @Telefone, @Uf, @Email, @Cep, @Estado, @Cidade, @Bairro, @Rua, @Numero, @Complemento, @Status, @Credito); " +
                         "SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@Nome", SqlDbType.VarChar, 100).Value = Nome;
                    comando.Parameters.Add("@Cpf", SqlDbType.VarChar, 14).Value = Cpf;
                    comando.Parameters.Add("@Uf", SqlDbType.VarChar, 2).Value = Uf;
                    comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = Email;
                    comando.Parameters.Add("@Cep", SqlDbType.VarChar, 9).Value = Cep;
                    comando.Parameters.Add("@Estado", SqlDbType.VarChar, 2).Value = Estado;
                    comando.Parameters.Add("@Cidade", SqlDbType.VarChar, 60).Value = Cidade;
                    comando.Parameters.Add("@Bairro", SqlDbType.VarChar, 60).Value = Bairro;
                    comando.Parameters.Add("@Rua", SqlDbType.VarChar, 100).Value = Rua;
                    comando.Parameters.Add("@Numero", SqlDbType.VarChar, 10).Value = Numero;
                    comando.Parameters.Add("@Complemento", SqlDbType.VarChar, 100).Value = Complemento;
                    comando.Parameters.Add("@Status", SqlDbType.VarChar, 10).Value = Status;
                    comando.Parameters.Add("@Credito", SqlDbType.Decimal).Value = Credito;

                    SqlParameter parametroTelefone =
                        comando.Parameters.Add("@Telefone", SqlDbType.VarChar, 15);

                    if (string.IsNullOrWhiteSpace(Telefone))
                    {
                        parametroTelefone.Value = DBNull.Value;
                    }
                    else
                    {
                        parametroTelefone.Value = Telefone.Trim();
                    }

                    conn.Open();

                    object resultado = comando.ExecuteScalar();

                    if (resultado == null || resultado == DBNull.Value)
                    {
                        return false;
                    }

                    IdCliente = Convert.ToInt32(resultado);
                    return true;
                }
            }
        }

        public bool Alterar()
        {
            string sql = "UPDATE Cliente " +
                         "SET Nome = @Nome, Cpf = @Cpf, Telefone = @Telefone, Uf = @Uf, Email = @Email, Cep = @Cep, Estado = @Estado, Cidade = @Cidade, Bairro = @Bairro, Rua = @Rua, Numero = @Numero, Complemento = @Complemento, Status = @Status, Credito = @Credito " +
                         "WHERE IdCliente = @IdCliente;";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@Nome", SqlDbType.VarChar, 100).Value = Nome;
                    comando.Parameters.Add("@Cpf", SqlDbType.VarChar, 14).Value = Cpf;
                    comando.Parameters.Add("@Uf", SqlDbType.VarChar, 2).Value = Uf;
                    comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = Email;
                    comando.Parameters.Add("@Cep", SqlDbType.VarChar, 9).Value = Cep;
                    comando.Parameters.Add("@Estado", SqlDbType.VarChar, 2).Value = Estado;
                    comando.Parameters.Add("@Cidade", SqlDbType.VarChar, 60).Value = Cidade;
                    comando.Parameters.Add("@Bairro", SqlDbType.VarChar, 60).Value = Bairro;
                    comando.Parameters.Add("@Rua", SqlDbType.VarChar, 100).Value = Rua;
                    comando.Parameters.Add("@Numero", SqlDbType.VarChar, 10).Value = Numero;
                    comando.Parameters.Add("@Complemento", SqlDbType.VarChar, 100).Value = Complemento;
                    comando.Parameters.Add("@Status", SqlDbType.VarChar, 10).Value = Status;
                    comando.Parameters.Add("@Credito", SqlDbType.Decimal).Value = Credito;


                    SqlParameter parametroTelefone =
                        comando.Parameters.Add("@Telefone", SqlDbType.VarChar, 15);

                    if (string.IsNullOrWhiteSpace(Telefone))
                    {
                        parametroTelefone.Value = DBNull.Value;
                    }
                    else
                    {
                        parametroTelefone.Value = Telefone.Trim();
                    }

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
            string sql = "DELETE FROM Cliente WHERE IdCliente = @IdCliente;";

            using (SqlConnection conn = conexao.CriarConexao())
            {
                using (SqlCommand comando = new SqlCommand(sql, conn))
                {
                    comando.Parameters.Add("@IdCliente", SqlDbType.Int).Value = IdCliente;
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
