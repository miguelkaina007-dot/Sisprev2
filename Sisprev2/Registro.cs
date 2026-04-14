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
    public partial class Registro : Form
    {
        private string connectionString = "Server=localhost;Database=sisprev;Uid=root;Pwd=;";

        public Registro()
        {
            InitializeComponent();
            CarregarAlunos();
            cmbRisco.Items.AddRange(new string[] { "Baixo", "Médio", "Alto" });
        }

        private void Registro_Load(object sender, EventArgs e)
        {

        }
        private void CarregarAlunos()
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                string sql = "SELECT IdAluno, Nome FROM Aluno WHERE Ativo = 1";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbAlunoReg.DisplayMember = "Nome";
                cmbAlunoReg.ValueMember = "IdAluno";
                cmbAlunoReg.DataSource = dt;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (cmbAlunoReg.SelectedIndex == -1 || string.IsNullOrEmpty(txtDescricao.Text) || cmbRisco.SelectedIndex == -1)
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                string sql = "INSERT INTO Evento (Data, Descricao, Risco, Ativo, IdAluno) VALUES (@Data, @Descricao, @Risco, 1, @IdAluno)";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Data", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@Descricao", txtDescricao.Text);
                    cmd.Parameters.AddWithValue("@Risco", cmbRisco.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@IdAluno", cmbAlunoReg.SelectedValue);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Evento registrado com sucesso!");
            txtDescricao.Clear();
            cmbRisco.SelectedIndex = -1;
        }

        private void btnVoltarReg_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
