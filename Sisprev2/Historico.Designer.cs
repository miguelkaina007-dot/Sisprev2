namespace Sisprev2
{
    partial class Historico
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
            btnVoltarRegistros = new Button();
            dtgHistorico = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dtgHistorico).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(185, 7);
            label1.Name = "label1";
            label1.Size = new Size(405, 50);
            label1.TabIndex = 5;
            label1.Text = "Histórico de Registros";
            // 
            // btnVoltarRegistros
            // 
            btnVoltarRegistros.Location = new Point(325, 406);
            btnVoltarRegistros.Name = "btnVoltarRegistros";
            btnVoltarRegistros.Size = new Size(90, 38);
            btnVoltarRegistros.TabIndex = 4;
            btnVoltarRegistros.Text = "Voltar";
            btnVoltarRegistros.UseVisualStyleBackColor = true;
            btnVoltarRegistros.Click += btnVoltarRegistros_Click;
            // 
            // dtgHistorico
            // 
            dtgHistorico.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgHistorico.Location = new Point(12, 60);
            dtgHistorico.Name = "dtgHistorico";
            dtgHistorico.Size = new Size(776, 340);
            dtgHistorico.TabIndex = 3;
            // 
            // Historico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(btnVoltarRegistros);
            Controls.Add(dtgHistorico);
            Name = "Historico";
            Text = "Historico";
            Load += Historico_Load;
            ((System.ComponentModel.ISupportInitialize)dtgHistorico).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnVoltarRegistros;
        private DataGridView dtgHistorico;
    }
}