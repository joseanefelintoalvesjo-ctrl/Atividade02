namespace Atividade02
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
            label1 = new Label();
            label2 = new Label();
            txtemail = new TextBox();
            txtnomedoaluno = new TextBox();
            dgvalunos = new DataGridView();
            Salvar = new Button();
            button2 = new Button();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvalunos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 84);
            label1.Name = "label1";
            label1.Size = new Size(92, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome do Aluno";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 140);
            label2.Name = "label2";
            label2.Size = new Size(88, 15);
            label2.TabIndex = 1;
            label2.Text = "Email do Aluno";
            // 
            // txtemail
            // 
            txtemail.Location = new Point(148, 132);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(302, 23);
            txtemail.TabIndex = 2;
            // 
            // txtnomedoaluno
            // 
            txtnomedoaluno.Location = new Point(148, 84);
            txtnomedoaluno.Name = "txtnomedoaluno";
            txtnomedoaluno.Size = new Size(289, 23);
            txtnomedoaluno.TabIndex = 3;
            // 
            // dgvalunos
            // 
            dgvalunos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvalunos.Location = new Point(12, 233);
            dgvalunos.Name = "dgvalunos";
            dgvalunos.Size = new Size(411, 150);
            dgvalunos.TabIndex = 4;
            // 
            // Salvar
            // 
            Salvar.BackColor = SystemColors.ActiveCaption;
            Salvar.Location = new Point(26, 204);
            Salvar.Name = "Salvar";
            Salvar.Size = new Size(75, 23);
            Salvar.TabIndex = 5;
            Salvar.Text = "Salvar";
            Salvar.UseVisualStyleBackColor = false;
            Salvar.Click += Salvar_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveCaption;
            button2.Location = new Point(322, 204);
            button2.Name = "button2";
            button2.Size = new Size(101, 23);
            button2.TabIndex = 6;
            button2.Text = "Gerar Relatorio";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(177, 27);
            label3.Name = "label3";
            label3.Size = new Size(155, 20);
            label3.TabIndex = 7;
            label3.Text = "Sistema de  Cadastro";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(543, 395);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(Salvar);
            Controls.Add(dgvalunos);
            Controls.Add(txtnomedoaluno);
            Controls.Add(txtemail);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Sistema de Cadastro";
            ((System.ComponentModel.ISupportInitialize)dgvalunos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtemail;
        private TextBox txtnomedoaluno;
        private DataGridView dgvalunos;
        private Button Salvar;
        private Button button2;
        private Label label3;
    }
}
