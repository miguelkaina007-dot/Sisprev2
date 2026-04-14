namespace Sisprev2
{
    partial class Responsavel
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnSairRespo = new Button();
            btnSalvarRespo = new Button();
            cmbAluno = new ComboBox();
            label5 = new Label();
            mktTElefoneRespo = new MaskedTextBox();
            txtNomeRespo = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            mktCPFrespo = new MaskedTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(149, 9);
            label1.Name = "label1";
            label1.Size = new Size(469, 50);
            label1.TabIndex = 1;
            label1.Text = "Cadastro de Responsaveis";
            // 
            // btnSairRespo
            // 
            btnSairRespo.Location = new Point(395, 315);
            btnSairRespo.Name = "btnSairRespo";
            btnSairRespo.Size = new Size(75, 36);
            btnSairRespo.TabIndex = 21;
            btnSairRespo.Text = "Sair";
            btnSairRespo.UseVisualStyleBackColor = true;
            btnSairRespo.Click += btnSairRespo_Click;
            // 
            // btnSalvarRespo
            // 
            btnSalvarRespo.Location = new Point(257, 315);
            btnSalvarRespo.Name = "btnSalvarRespo";
            btnSalvarRespo.Size = new Size(75, 36);
            btnSalvarRespo.TabIndex = 20;
            btnSalvarRespo.Text = "Salvar";
            btnSalvarRespo.UseVisualStyleBackColor = true;
            btnSalvarRespo.Click += btnSalvarRespo_Click;
            // 
            // cmbAluno
            // 
            cmbAluno.FormattingEnabled = true;
            cmbAluno.Location = new Point(307, 243);
            cmbAluno.Name = "cmbAluno";
            cmbAluno.Size = new Size(284, 23);
            cmbAluno.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(233, 241);
            label5.Name = "label5";
            label5.Size = new Size(60, 21);
            label5.TabIndex = 18;
            label5.Text = "Aluno:";
            // 
            // mktTElefoneRespo
            // 
            mktTElefoneRespo.Location = new Point(307, 194);
            mktTElefoneRespo.Mask = "(99) 00000-0000";
            mktTElefoneRespo.Name = "mktTElefoneRespo";
            mktTElefoneRespo.Size = new Size(109, 23);
            mktTElefoneRespo.TabIndex = 17;
            // 
            // txtNomeRespo
            // 
            txtNomeRespo.Location = new Point(306, 102);
            txtNomeRespo.Name = "txtNomeRespo";
            txtNomeRespo.Size = new Size(285, 23);
            txtNomeRespo.TabIndex = 15;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(209, 192);
            label4.Name = "label4";
            label4.Size = new Size(80, 21);
            label4.TabIndex = 14;
            label4.Text = "Telefone:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(247, 147);
            label3.Name = "label3";
            label3.Size = new Size(42, 21);
            label3.TabIndex = 13;
            label3.Text = "CPF:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(228, 100);
            label2.Name = "label2";
            label2.Size = new Size(61, 21);
            label2.TabIndex = 12;
            label2.Text = "Nome:";
            // 
            // mktCPFrespo
            // 
            mktCPFrespo.Location = new Point(307, 149);
            mktCPFrespo.Mask = "000,000,000,-00";
            mktCPFrespo.Name = "mktCPFrespo";
            mktCPFrespo.Size = new Size(109, 23);
            mktCPFrespo.TabIndex = 22;
            // 
            // Responsavel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(800, 450);
            Controls.Add(mktCPFrespo);
            Controls.Add(btnSairRespo);
            Controls.Add(btnSalvarRespo);
            Controls.Add(cmbAluno);
            Controls.Add(label5);
            Controls.Add(mktTElefoneRespo);
            Controls.Add(txtNomeRespo);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Responsavel";
            Text = "Responsavel";
            Load += Responsavel_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnSairRespo;
        private Button btnSalvarRespo;
        private ComboBox cmbAluno;
        private Label label5;
        private MaskedTextBox mktTElefoneRespo;
        private TextBox txtNomeRespo;
        private Label label4;
        private Label label3;
        private Label label2;
        private MaskedTextBox mktCPFrespo;
    }
}