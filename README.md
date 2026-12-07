# Sistema de Vendas 
Sistema desktop desenvolvido em **C# (Windows Forms)** integrado ao **SQL Server** para controle completo de cadastros, frente de caixa (PDV) com gestão de limite de crédito e relatórios de faturamento.

## Funcionalidades
### Autenticação e Controle de Acesso
* Tela de login integrada à arquitetura **MDI (Multiple Document Interface)**.
* Controle de sessão global do usuário logado (`Prontuário`, `Nome` e `Cargo`).
* Restrição de menus e permissões por perfil de acesso (`Administrador`, `Financeiro` e `Vendedor`).

### Cadastros Completos (CRUD)
* **Categorias:** Gerenciamento de categorias de produtos com filtro dinâmico em tempo real.
* **Produtos:** Cadastro vinculado às categorias, formatação monetária automática e busca multi-campos.
* **Usuários:** Controle de prontuários, validação matemática de CPF, status de acesso (`Ativo`, `Inativo`, `Bloqueado`) e proteção contra autoexclusão.
* **Clientes:** Cadastro completo com validação de CPF, controle de limite de crédito e **preenchimento automático de endereço via integração com a API ViaCEP**.

###  Ponto de Venda 
* Vínculo automático com o vendedor logado na sessão.
* Carrinho de compras interativo com cálculo automático de subtotais e total geral.
* Validação de saldo de Limite de Crédito do cliente em tempo real.
* Persistência segura no banco de dados utilizando **Transações SQL (`SqlTransaction`)** para gravação simultânea da venda, itens e atualização do saldo de crédito do cliente.

### Faturamento e Relatórios
* Consulta de vendas realizadas com **filtro por período de datas**.
* Visualização detalhada dos itens de cada venda selecionada.
* Indicadores de quantidade de vendas e faturamento total no período.
* **Exportação de relatórios em formato `.csv`.**

## 🛠️ Tecnologias Utilizadas
* **Linguagem:** C# (.NET / Windows Forms)
* **Banco de Dados:** SQL Server Express (`Microsoft.Data.SqlClient`)
* **Integração Externa:** API REST ViaCEP (`System.Net.Http` / `System.Text.Json`)

## ⚙️ Como Executar o Projeto
1. **Clone o repositório:**
   ```bash
   git clone https://github.com
   ```
2. **Configure o Banco de Dados:**
   * Crie o banco de dados no **SQL Server Management Studio (SSMS)**.
   * Execute os scripts de criação das tabelas (`Categoria`, `Produto`, `Usuario`, `Cliente`, `Venda` e `ItemVenda`).
   * Insira um usuário administrador inicial na tabela `Usuario` para o primeiro acesso.
3. **Ajuste a String de Conexão:**
   * No arquivo de configuração/classe de conexão do projeto, aponte o servidor para a sua instância local do SQL Server (ex: `Server=.\SQLEXPRESS;Database=SeuBanco;Trusted_Connection=True;Encrypt=False;`).
4. **Compile e Execute:**
   * Abra a solução (`.sln`) no **Visual Studio** e pressione `F5`
