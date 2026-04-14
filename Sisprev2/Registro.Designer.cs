namespace Sisprev2
{
    partial class Registro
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
            btnVoltarReg = new Button();
            btnRegistrar = new Button();
            cmbRisco = new ComboBox();
            txtDescricao = new TextBox();
            dtmReg = new DateTimePicker();
            cmbAlunoReg = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnVoltarReg
            // 
            btnVoltarReg.Location = new Point(399, 354);
            btnVoltarReg.Name = "btnVoltarReg";
            btnVoltarReg.Size = new Size(88, 28);
            btnVoltarReg.TabIndex = 21;
            btnVoltarReg.Text = " Voltar";
            btnVoltarReg.UseVisualStyleBackColor = true;
            btnVoltarReg.Click += btnVoltarReg_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(259, 351);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(91, 31);
            btnRegistrar.TabIndex = 20;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // cmbRisco
            // 
            cmbRisco.FormattingEnabled = true;
            cmbRisco.Location = new Point(311, 266);
            cmbRisco.Name = "cmbRisco";
            cmbRisco.Size = new Size(153, 23);
            cmbRisco.TabIndex = 19;
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(311, 228);
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(200, 23);
            txtDescricao.TabIndex = 18;
            // 
            // dtmReg
            // 
            dtmReg.Location = new Point(311, 194);
            dtmReg.Name = "dtmReg";
            dtmReg.Size = new Size(200, 23);
            dtmReg.TabIndex = 17;
            // 
            // cmbAlunoReg
            // 
            cmbAlunoReg.FormattingEnabled = true;
            cmbAlunoReg.Location = new Point(311, 153);
            cmbAlunoReg.Name = "cmbAlunoReg";
            cmbAlunoReg.Size = new Size(200, 23);
            cmbAlunoReg.TabIndex = 16;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(242, 264);
            label5.Name = "label5";
            label5.Size = new Size(54, 21);
            label5.TabIndex = 15;
            label5.Text = "Risco:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(208, 226);
            label4.Name = "label4";
            label4.Size = new Size(88, 21);
            label4.TabIndex = 14;
            label4.Text = "Descrição:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(242, 194);
            label3.Name = "label3";
            label3.Size = new Size(50, 21);
            label3.TabIndex = 13;
            label3.Text = "Data:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(236, 151);
            label2.Name = "label2";
            label2.Size = new Size(60, 21);
            label2.TabIndex = 12;
            label2.Text = "Aluno:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(227, 69);
            label1.Name = "label1";
            label1.Size = new Size(365, 50);
            label1.TabIndex = 11;
            label1.Text = "Registro de Eventos";
            // 
            // Registro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVoltarReg);
            Controls.Add(btnRegistrar);
            Controls.Add(cmbRisco);
            Controls.Add(txtDescricao);
            Controls.Add(dtmReg);
            Controls.Add(cmbAlunoReg);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Registro";
            Text = "Registro";
            Load += Registro_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVoltarReg;
        private Button btnRegistrar;
        private ComboBox cmbRisco;
        private TextBox txtDescricao;
        private DateTimePicker dtmReg;
        private ComboBox cmbAlunoReg;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}