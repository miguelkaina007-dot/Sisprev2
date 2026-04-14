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
using System.Net.Http;
using System.Threading.Tasks;

namespace Sisprev2
{
    public partial class Responsavel : Form
    {
        private string connectionString = "Server=localhost;Database=sisprev;Uid=root;Pwd=;";

        public Responsavel()
        {
            InitializeComponent();
            CarregarAlunos();
        }

        private void Responsavel_Load(object sender, EventArgs e)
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

                cmbAluno.DisplayMember = "Nome";
                cmbAluno.ValueMember = "IdAluno";
                cmbAluno.DataSource = dt;
            }
        }

        // Valida apenas o formato do CPF (11 dígitos)
        private bool ValidarFormatoCPF(string cpf)
        {
            cpf = new string(cpf.Where(char.IsDigit).ToArray());
            return cpf.Length == 11;
        }

        // Método opcional para validar CPF via BrasilAPI (use apenas com CPFs reais)
        private async Task<bool> ValidarCPFviaAPI(string cpf)
        {
            cpf = new string(cpf.Where(char.IsDigit).ToArray());

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string url = $"https://brasilapi.com.br/api/cpf/v1/{cpf}";
                    HttpResponseMessage response = await client.GetAsync(url);

                    return response.IsSuccessStatusCode;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao validar CPF via API: " + ex.Message);
                    return false;
                }
            }
        }

        private async void btnSalvarRespo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeRespo.Text) || string.IsNullOrWhiteSpace(mktCPFrespo.Text) || string.IsNullOrWhiteSpace(mktTElefoneRespo.Text))
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            // Validação de formato local
            if (!ValidarFormatoCPF(mktCPFrespo.Text))
            {
                MessageBox.Show("CPF inválido! Digite 11 números.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Opcional: validação via API (descomente se quiser testar CPFs reais)
            // bool cpfValidoAPI = await ValidarCPFviaAPI(mktCPFrespo.Text);
            // if (!cpfValidoAPI)
            // {
            //     MessageBox.Show("CPF inválido via API!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //     return;
            // }

            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();

                // Inserir responsável
                string sql = "INSERT INTO Responsavel (Nome, CPF, Telefone) VALUES (@Nome, @CPF, @Telefone); SELECT LAST_INSERT_ID();";
                int idResponsavel;
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Nome", txtNomeRespo.Text);
                    cmd.Parameters.AddWithValue("@CPF", new string(mktCPFrespo.Text.Where(char.IsDigit).ToArray()));
                    cmd.Parameters.AddWithValue("@Telefone", mktTElefoneRespo.Text);
                    idResponsavel = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Vincular ao aluno selecionado
                string sqlVinculo = "INSERT INTO AlunoResponsavel (IdAluno, IdResponsavel) VALUES (@IdAluno, @IdResponsavel)";
                using (MySqlCommand cmd = new MySqlCommand(sqlVinculo, con))
                {
                    cmd.Parameters.AddWithValue("@IdAluno", cmbAluno.SelectedValue);
                    cmd.Parameters.AddWithValue("@IdResponsavel", idResponsavel);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Responsável cadastrado e vinculado ao aluno!");
            txtNomeRespo.Clear();
            mktCPFrespo.Clear();
            mktTElefoneRespo.Clear();
        }

        private void btnSairRespo_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
