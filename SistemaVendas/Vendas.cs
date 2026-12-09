using CRUD;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SistemaVendas
{
    public class Vendas
    {
        private readonly Conexao conexao = new Conexao();
        public int IdVenda { get; set; }
        public DateTime DataVenda { get; set; } = DateTime.Now;
        public decimal ValorTotal { get; set; }
        public string StatusVenda { get; set; } = "Concluida";
        public int IdCliente { get; set; }
        public int IdUsuario { get; set; }
        public List<ItemVenda> Itens { get; set; } = new List<ItemVenda>();

        public bool FinalizarVenda()
        {
            using (SqlConnection conn = conexao.CriarConexao())
            {
                conn.Open();
                SqlTransaction transacao = conn.BeginTransaction();

                try
                {
                    string sqlVenda = @"INSERT INTO Venda (dataVenda, valorTotal, statusVenda, idCliente, idUsuario)
                                        VALUES (GETDATE(), @ValorTotal, 'Concluida', @IdCliente, @IdUsuario);
                                        SELECT CAST(SCOPE_IDENTITY() AS int);";

                    using (SqlCommand cmdVenda = new SqlCommand(sqlVenda, conn, transacao))
                    {
                        var paramTotal = cmdVenda.Parameters.Add("@ValorTotal", SqlDbType.Decimal);
                        paramTotal.Precision = 10;
                        paramTotal.Scale = 2;
                        paramTotal.Value = ValorTotal;

                        cmdVenda.Parameters.Add("@IdCliente", SqlDbType.Int).Value = IdCliente;
                        cmdVenda.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = IdUsuario;

                        object resultado = cmdVenda.ExecuteScalar();
                        if (resultado == null || resultado == DBNull.Value)
                            throw new Exception("Não foi possível gerar o número da venda.");

                        IdVenda = Convert.ToInt32(resultado);
                    }

                    string sqlItem = @"INSERT INTO ItemVenda (idVenda, idProduto, quantidade, precoUnitario)
                                       VALUES (@IdVenda, @IdProduto, @Quantidade, @PrecoUnitario);";

                    foreach (ItemVenda item in Itens)
                    {
                        using (SqlCommand cmdItem = new SqlCommand(sqlItem, conn, transacao))
                        {
                            cmdItem.Parameters.Add("@IdVenda", SqlDbType.Int).Value = IdVenda;
                            cmdItem.Parameters.Add("@IdProduto", SqlDbType.Int).Value = item.IdProduto;
                            cmdItem.Parameters.Add("@Quantidade", SqlDbType.Int).Value = item.Quantidade;

                            var paramPreco = cmdItem.Parameters.Add("@PrecoUnitario", SqlDbType.Decimal);
                            paramPreco.Precision = 10;
                            paramPreco.Scale = 2;
                            paramPreco.Value = item.PrecoUnitario;

                            cmdItem.ExecuteNonQuery();
                        }
                    }
                    string sqlCredito = @"UPDATE Cliente 
                                          SET credito = credito - @ValorTotal 
                                          WHERE idCliente = @IdCliente AND credito >= @ValorTotal;";

                    using (SqlCommand cmdCredito = new SqlCommand(sqlCredito, conn, transacao))
                    {
                        var paramTotal = cmdCredito.Parameters.Add("@ValorTotal", SqlDbType.Decimal);
                        paramTotal.Precision = 10;
                        paramTotal.Scale = 2;
                        paramTotal.Value = ValorTotal;

                        cmdCredito.Parameters.Add("@IdCliente", SqlDbType.Int).Value = IdCliente;

                        int linhasAfetadas = cmdCredito.ExecuteNonQuery();
                        if (linhasAfetadas == 0)
                        {
                            throw new InvalidOperationException("O cliente não possui limite de crédito suficiente para concluir esta venda.");
                        }
                    }

                    transacao.Commit();
                    return true;
                }
                catch
                {
                    transacao.Rollback();
                    throw;
                }
            }
        }

        public DataTable ListarVendasPorPeriodo(DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            string sql = @"SELECT v.idVenda AS CodigoVenda,
                          v.dataVenda AS DataVenda,
                          ISNULL(c.nome, 'Cliente Excluído') AS Cliente,
                          ISNULL(u.nome, 'Vendedor Excluído') AS Vendedor,
                          v.valorTotal AS ValorTotal,
                          v.statusVenda AS Status
                   FROM Venda v
                   LEFT JOIN Cliente c ON v.idCliente = c.idCliente
                   LEFT JOIN Usuario u ON v.idUsuario = u.idUsuario
                   WHERE 1 = 1 ";

            if (dataInicio.HasValue)
                sql += " AND CAST(v.dataVenda AS DATE) >= @DataInicio ";

            if (dataFim.HasValue)
                sql += " AND CAST(v.dataVenda AS DATE) <= @DataFim ";

            sql += " ORDER BY v.dataVenda DESC;";

            DataTable dt = new DataTable();

            using (SqlConnection conn = conexao.CriarConexao())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (dataInicio.HasValue)
                    cmd.Parameters.Add("@DataInicio", SqlDbType.Date).Value = dataInicio.Value.Date;

                if (dataFim.HasValue)
                    cmd.Parameters.Add("@DataFim", SqlDbType.Date).Value = dataFim.Value.Date;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                    da.Fill(dt);
                }
            }

            return dt;
        }

        public DataTable ListarItensDaVenda(int idVenda)
        {
            string sql = @"SELECT i.idProduto AS CodigoProduto,
                          p.nome AS Produto,
                          i.quantidade AS Quantidade,
                          i.precoUnitario AS PrecoUnitario,
                          i.subtotal AS Subtotal
                   FROM ItemVenda i
                   INNER JOIN Produto p ON i.idProduto = p.idProduto
                   WHERE i.idVenda = @IdVenda;";

            DataTable dt = new DataTable();

            using (SqlConnection conn = conexao.CriarConexao())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@IdVenda", SqlDbType.Int).Value = idVenda;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                    da.Fill(dt);
                }
            }

            return dt;
        }
    }
}
