using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data.SqlClient;

namespace Sisprev2
{
    public partial class Aluno : Form
    {
        private string connectionString = "Server=localhost;Database=sisprev;Uid=root;Pwd=;";

        public Aluno()
        {
            InitializeComponent();
        }

        private void Aluno_Load(object sender, EventArgs e)
        {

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

        // Botão salvar
        private async void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || !mktCPF.MaskCompleted)
            {
                MessageBox.Show("Preencha todos os campos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validação de formato local
            if (!ValidarFormatoCPF(mktCPF.Text))
            {
                MessageBox.Show("CPF inválido! Digite 11 números.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Opcional: validação via API (apenas se quiser testar CPFs reais)
            // bool cpfValidoAPI = await ValidarCPFviaAPI(mktCPF.Text);
            // if (!cpfValidoAPI)
            // {
            //     MessageBox.Show("CPF inválido via API!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //     return;
            // }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    string sql = "INSERT INTO Aluno (Nome, CPF, DataNascimento, Ativo) VALUES (@Nome, @CPF, @DataNascimento, 1)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Nome", txtNome.Text.Trim());
                        // Salva apenas os números do CPF
                        cmd.Parameters.AddWithValue("@CPF", new string(mktCPF.Text.Where(char.IsDigit).ToArray()));
                        cmd.Parameters.AddWithValue("@DataNascimento", dtpDataNascimento.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Aluno cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNome.Clear();
                mktCPF.Clear();
                dtpDataNascimento.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar aluno: " + ex.Message);
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();

        }

    }
}
