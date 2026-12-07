using CRUD;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaVendas
{
    public class Usuario
    {
        private readonly Conexao conexao = new Conexao();
        public int IdUsuario { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Prontuario { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string StatusUsuario { get; set; } = "Ativo";
        public string Cargo { get; set; } = string.Empty;

        public bool Incluir()
        {
            string sql = @"INSERT INTO Usuario (nome, prontuario, cpf, senha, statusUsuario, cargo)
                   VALUES (@Nome, @Prontuario, @Cpf, @Senha, @StatusUsuario, @Cargo);
                   SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection conn = conexao.CriarConexao())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Nome", SqlDbType.VarChar, 100).Value = Nome.Trim();
                cmd.Parameters.Add("@Prontuario", SqlDbType.VarChar, 30).Value = Prontuario.Trim().ToUpper();
                cmd.Parameters.Add("@Cpf", SqlDbType.Char, 14).Value = Cpf;
                cmd.Parameters.Add("@Senha", SqlDbType.VarChar, 30).Value = Senha;
                cmd.Parameters.Add("@StatusUsuario", SqlDbType.VarChar, 20).Value = StatusUsuario;
                cmd.Parameters.Add("@Cargo", SqlDbType.VarChar, 30).Value = Cargo;

                conn.Open();
                object resultado = cmd.ExecuteScalar();
                if (resultado == null || resultado == DBNull.Value) return false;

                IdUsuario = Convert.ToInt32(resultado);
                return true;
            }
        }

        public bool Alterar()
        {
            string sql = @"UPDATE Usuario 
                   SET nome = @Nome, prontuario = @Prontuario, cpf = @Cpf, 
                       senha = @Senha, statusUsuario = @StatusUsuario, cargo = @Cargo
                   WHERE idUsuario = @IdUsuario;";

            using (SqlConnection conn = conexao.CriarConexao())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Nome", SqlDbType.VarChar, 100).Value = Nome.Trim();
                cmd.Parameters.Add("@Prontuario", SqlDbType.VarChar, 30).Value = Prontuario.Trim().ToUpper();
                cmd.Parameters.Add("@Cpf", SqlDbType.Char, 14).Value = Cpf;
                cmd.Parameters.Add("@Senha", SqlDbType.VarChar, 30).Value = Senha;
                cmd.Parameters.Add("@StatusUsuario", SqlDbType.VarChar, 20).Value = StatusUsuario;
                cmd.Parameters.Add("@Cargo", SqlDbType.VarChar, 30).Value = Cargo;
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = IdUsuario;

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Excluir()
        {
            string sql = "DELETE FROM Usuario WHERE idUsuario = @IdUsuario;";

            using (SqlConnection conn = conexao.CriarConexao())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = IdUsuario;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Consultar(int idUsuario)
        {
            string sql = "SELECT idUsuario, nome, prontuario, cpf, senha, statusUsuario, cargo FROM Usuario WHERE idUsuario = @IdUsuario;";

            using (SqlConnection conn = conexao.CriarConexao())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                conn.Open();

                using (SqlDataReader leitor = cmd.ExecuteReader())
                {
                    if (!leitor.Read()) return false;

                    IdUsuario = Convert.ToInt32(leitor["idUsuario"]);
                    Nome = leitor["nome"].ToString();
                    Prontuario = leitor["prontuario"].ToString();
                    Cpf = leitor["cpf"].ToString().Trim();
                    Senha = leitor["senha"].ToString();
                    StatusUsuario = leitor["statusUsuario"].ToString();
                    Cargo = leitor["cargo"].ToString();
                    return true;
                }
            }
        }

        public DataTable ListarTodos()
        {
            string sql = @"SELECT idUsuario, nome, prontuario, cpf, statusUsuario, cargo 
                   FROM Usuario 
                   ORDER BY idUsuario ASC;";

            DataTable dt = new DataTable();
            using (SqlConnection conn = conexao.CriarConexao())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }
        public bool Autenticar(string prontuario, string senha)
        {
            string sql = @"SELECT idUsuario, nome, prontuario, cargo, statusUsuario 
                   FROM Usuario 
                   WHERE prontuario = @Prontuario AND senha = @Senha;";

            using (SqlConnection conn = conexao.CriarConexao())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Prontuario", SqlDbType.VarChar, 30).Value = prontuario.Trim();
                cmd.Parameters.Add("@Senha", SqlDbType.VarChar, 30).Value = senha;

                conn.Open();
                using (SqlDataReader leitor = cmd.ExecuteReader())
                {
                    if (leitor.Read())
                    {
                        string status = leitor["statusUsuario"].ToString();

                        if (!status.Equals("Ativo", StringComparison.OrdinalIgnoreCase))
                        {
                            throw new Exception($"Acesso negado. Seu usuário está com status: {status}.");
                        }

                        SessaoUsuario.IdUsuario = Convert.ToInt32(leitor["idUsuario"]);
                        SessaoUsuario.Nome = leitor["nome"].ToString();
                        SessaoUsuario.Prontuario = leitor["prontuario"].ToString();
                        SessaoUsuario.Cargo = leitor["cargo"].ToString();

                        return true;
                    }
                    return false;
                }
            }
        }
    }
}
