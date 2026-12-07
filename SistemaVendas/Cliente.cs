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
        public string Nome { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Rg { get; set; } = string.Empty;
        public string UfRg { get; set; } = string.Empty;
        public string Rua { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Complemento { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Uf { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string StatusCliente { get; set; } = "Ativo";
        public decimal Credito { get; set; }

        public bool Incluir()
        {
            string sql = @"INSERT INTO Cliente 
                           (nome, cpf, rg, uf_rg, rua, numero, complemento, bairro, cidade, cep, uf, telefone, statusCliente, credito)
                           VALUES 
                           (@Nome, @Cpf, @Rg, @UfRg, @Rua, @Numero, @Complemento, @Bairro, @Cidade, @Cep, @Uf, @Telefone, @StatusCliente, @Credito);
                           SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection conn = conexao.CriarConexao())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                PreencherParametros(cmd);
                conn.Open();

                object resultado = cmd.ExecuteScalar();
                if (resultado == null || resultado == DBNull.Value) return false;

                IdCliente = Convert.ToInt32(resultado);
                return true;
            }
        }

        public bool Alterar()
        {
            string sql = @"UPDATE Cliente SET 
                           nome = @Nome, cpf = @Cpf, rg = @Rg, uf_rg = @UfRg, 
                           rua = @Rua, numero = @Numero, complemento = @Complemento, 
                           bairro = @Bairro, cidade = @Cidade, cep = @Cep, uf = @Uf, 
                           telefone = @Telefone, statusCliente = @StatusCliente, credito = @Credito
                           WHERE idCliente = @IdCliente;";

            using (SqlConnection conn = conexao.CriarConexao())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                PreencherParametros(cmd);
                cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = IdCliente;

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Excluir()
        {
            string sql = "DELETE FROM Cliente WHERE idCliente = @IdCliente;";

            using (SqlConnection conn = conexao.CriarConexao())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = IdCliente;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable ListarTodos()
        {
            string sql = @"SELECT idCliente, nome, cpf, rg, uf_rg, rua, numero, complemento, 
                                  bairro, cidade, cep, uf, telefone, statusCliente, credito
                           FROM Cliente 
                           ORDER BY idCliente ASC;";

            DataTable dt = new DataTable();
            using (SqlConnection conn = conexao.CriarConexao())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        private void PreencherParametros(SqlCommand cmd)
        {
            cmd.Parameters.Add("@Nome", SqlDbType.VarChar, 100).Value = Nome.Trim();
            cmd.Parameters.Add("@Cpf", SqlDbType.Char, 11).Value = Cpf;
            cmd.Parameters.Add("@Rg", SqlDbType.VarChar, 20).Value = string.IsNullOrWhiteSpace(Rg) ? (object)DBNull.Value : Rg.Trim();
            cmd.Parameters.Add("@UfRg", SqlDbType.Char, 2).Value = string.IsNullOrWhiteSpace(UfRg) ? (object)DBNull.Value : UfRg;
            cmd.Parameters.Add("@Rua", SqlDbType.VarChar, 100).Value = string.IsNullOrWhiteSpace(Rua) ? (object)DBNull.Value : Rua.Trim();
            cmd.Parameters.Add("@Numero", SqlDbType.VarChar, 10).Value = string.IsNullOrWhiteSpace(Numero) ? (object)DBNull.Value : Numero.Trim();
            cmd.Parameters.Add("@Complemento", SqlDbType.VarChar, 100).Value = string.IsNullOrWhiteSpace(Complemento) ? (object)DBNull.Value : Complemento.Trim();
            cmd.Parameters.Add("@Bairro", SqlDbType.VarChar, 60).Value = string.IsNullOrWhiteSpace(Bairro) ? (object)DBNull.Value : Bairro.Trim();
            cmd.Parameters.Add("@Cidade", SqlDbType.VarChar, 60).Value = string.IsNullOrWhiteSpace(Cidade) ? (object)DBNull.Value : Cidade.Trim();
            cmd.Parameters.Add("@Cep", SqlDbType.Char, 9).Value = string.IsNullOrWhiteSpace(Cep) ? (object)DBNull.Value : Cep.Trim();
            cmd.Parameters.Add("@Uf", SqlDbType.Char, 2).Value = string.IsNullOrWhiteSpace(Uf) ? (object)DBNull.Value : Uf;
            cmd.Parameters.Add("@Telefone", SqlDbType.VarChar, 15).Value = string.IsNullOrWhiteSpace(Telefone) ? (object)DBNull.Value : Telefone.Trim();
            cmd.Parameters.Add("@StatusCliente", SqlDbType.VarChar, 10).Value = StatusCliente;

            var paramCredito = cmd.Parameters.Add("@Credito", SqlDbType.Decimal);
            paramCredito.Precision = 10;
            paramCredito.Scale = 2;
            paramCredito.Value = Credito;
        }
    }
}
