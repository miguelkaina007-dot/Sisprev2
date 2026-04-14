using Microsoft.Win32;

namespace Sisprev2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            Aluno alunoForm = new Aluno();
            alunoForm.ShowDialog(); // Abre como janela modal
        }

        private void btnCadastrar_Responsavel_Click(object sender, EventArgs e)
        {
            Responsavel responsavelForm = new Responsavel();
            responsavelForm.ShowDialog();
        }

        private void btnRegistrar_Evento_Click(object sender, EventArgs e)
        {
            Registro registroForm = new Registro();
            registroForm.ShowDialog();
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            Historico historicoForm = new Historico();
            historicoForm.ShowDialog();
        }
    }
}
