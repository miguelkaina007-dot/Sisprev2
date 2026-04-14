namespace Sisprev2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            btnHistorico = new Button();
            btnRegistrar_Evento = new Button();
            btnCadastrar_Responsavel = new Button();
            btnCadastrar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(278, 9);
            label2.Name = "label2";
            label2.Size = new Size(254, 86);
            label2.TabIndex = 1;
            label2.Text = "Sisprev";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(252, 95);
            label1.Name = "label1";
            label1.Size = new Size(305, 21);
            label1.TabIndex = 2;
            label1.Text = "Sistema de Prevenção a Evasão Escolar";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Designer_removebg_preview;
            pictureBox1.Location = new Point(537, 278);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(266, 171);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // btnHistorico
            // 
            btnHistorico.Location = new Point(334, 335);
            btnHistorico.Name = "btnHistorico";
            btnHistorico.Size = new Size(137, 41);
            btnHistorico.TabIndex = 11;
            btnHistorico.Text = "Histórico de Eventos";
            btnHistorico.UseVisualStyleBackColor = true;
            btnHistorico.Click += btnHistorico_Click;
            // 
            // btnRegistrar_Evento
            // 
            btnRegistrar_Evento.Location = new Point(334, 270);
            btnRegistrar_Evento.Name = "btnRegistrar_Evento";
            btnRegistrar_Evento.Size = new Size(137, 41);
            btnRegistrar_Evento.TabIndex = 10;
            btnRegistrar_Evento.Text = "Registrar Evento";
            btnRegistrar_Evento.UseVisualStyleBackColor = true;
            btnRegistrar_Evento.Click += btnRegistrar_Evento_Click;
            // 
            // btnCadastrar_Responsavel
            // 
            btnCadastrar_Responsavel.Location = new Point(334, 210);
            btnCadastrar_Responsavel.Name = "btnCadastrar_Responsavel";
            btnCadastrar_Responsavel.Size = new Size(137, 43);
            btnCadastrar_Responsavel.TabIndex = 9;
            btnCadastrar_Responsavel.Text = "Cadastrar Responsavel";
            btnCadastrar_Responsavel.UseVisualStyleBackColor = true;
            btnCadastrar_Responsavel.Click += btnCadastrar_Responsavel_Click;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(334, 148);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(137, 41);
            btnCadastrar.TabIndex = 8;
            btnCadastrar.Text = "Cadastrar Alunos";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.HotTrack;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHistorico);
            Controls.Add(btnRegistrar_Evento);
            Controls.Add(btnCadastrar_Responsavel);
            Controls.Add(btnCadastrar);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(label2);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private PictureBox pictureBox1;
        private Button btnHistorico;
        private Button btnRegistrar_Evento;
        private Button btnCadastrar_Responsavel;
        private Button btnCadastrar;
    }
}
