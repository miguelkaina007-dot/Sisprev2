using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sisprev2
{
    public partial class Historico : Form
    {
        private string connectionString = "Server=localhost;Database=sisprev;Uid=root;Pwd=;";

        public Historico()
        {
            InitializeComponent();
            CarregarHistorico();

        }

        private void Historico_Load(object sender, EventArgs e)
        {

        }
        private void CarregarHistorico()
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();

                string sql = @"SELECT e.IdEvento, a.Nome AS Aluno, e.Data, e.Descricao, e.Risco
                               FROM Evento e
                               INNER JOIN Aluno a ON e.IdAluno = a.IdAluno
                               WHERE e.Ativo = 1";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dtgHistorico.DataSource = dt;

                // Opcional: ajustar cabeçalhos do DataGridView
                dtgHistorico.Columns["IdEvento"].HeaderText = "ID";
                dtgHistorico.Columns["Aluno"].HeaderText = "Aluno";
                dtgHistorico.Columns["Data"].HeaderText = "Data";
                dtgHistorico.Columns["Descricao"].HeaderText = "Descrição";
                dtgHistorico.Columns["Risco"].HeaderText = "Risco";
            }
        }

        private void btnVoltarRegistros_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
