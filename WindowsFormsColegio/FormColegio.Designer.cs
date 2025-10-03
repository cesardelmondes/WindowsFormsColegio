namespace WindowsFormsColegio
{
    partial class FormColegio
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnList = new System.Windows.Forms.Button();
            this.lblQtd1 = new System.Windows.Forms.Label();
            this.tbxQtd = new System.Windows.Forms.TextBox();
            this.lbxSalas = new System.Windows.Forms.ListBox();
            this.lblSalas = new System.Windows.Forms.Label();
            this.lblQtd2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnList
            // 
            this.btnList.Location = new System.Drawing.Point(48, 84);
            this.btnList.Name = "btnList";
            this.btnList.Size = new System.Drawing.Size(75, 23);
            this.btnList.TabIndex = 0;
            this.btnList.Text = "Listar";
            this.btnList.UseVisualStyleBackColor = true;
            this.btnList.Click += new System.EventHandler(this.btnList_Click);
            // 
            // lblQtd1
            // 
            this.lblQtd1.AutoSize = true;
            this.lblQtd1.Location = new System.Drawing.Point(45, 28);
            this.lblQtd1.Name = "lblQtd1";
            this.lblQtd1.Size = new System.Drawing.Size(158, 13);
            this.lblQtd1.TabIndex = 1;
            this.lblQtd1.Text = "Digite as quantidades de alunos\r\n";
            this.lblQtd1.Click += new System.EventHandler(this.lblQtd_Click);
            // 
            // tbxQtd
            // 
            this.tbxQtd.Location = new System.Drawing.Point(48, 58);
            this.tbxQtd.Name = "tbxQtd";
            this.tbxQtd.Size = new System.Drawing.Size(158, 20);
            this.tbxQtd.TabIndex = 2;
            this.tbxQtd.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbxQtd_KeyDown);
            // 
            // lbxSalas
            // 
            this.lbxSalas.FormattingEnabled = true;
            this.lbxSalas.Location = new System.Drawing.Point(240, 44);
            this.lbxSalas.Name = "lbxSalas";
            this.lbxSalas.Size = new System.Drawing.Size(120, 134);
            this.lbxSalas.TabIndex = 3;
            // 
            // lblSalas
            // 
            this.lblSalas.AutoSize = true;
            this.lblSalas.Location = new System.Drawing.Point(237, 28);
            this.lblSalas.Name = "lblSalas";
            this.lblSalas.Size = new System.Drawing.Size(79, 13);
            this.lblSalas.TabIndex = 4;
            this.lblSalas.Text = "Salas e alunos:";
            // 
            // lblQtd2
            // 
            this.lblQtd2.AutoSize = true;
            this.lblQtd2.Location = new System.Drawing.Point(45, 42);
            this.lblQtd2.Name = "lblQtd2";
            this.lblQtd2.Size = new System.Drawing.Size(118, 13);
            this.lblQtd2.TabIndex = 5;
            this.lblQtd2.Text = "separadas por vírgulas:";
            this.lblQtd2.Click += new System.EventHandler(this.label1_Click);
            // 
            // FormColegio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(433, 229);
            this.Controls.Add(this.lblQtd2);
            this.Controls.Add(this.lblSalas);
            this.Controls.Add(this.lbxSalas);
            this.Controls.Add(this.tbxQtd);
            this.Controls.Add(this.lblQtd1);
            this.Controls.Add(this.btnList);
            this.Name = "FormColegio";
            this.Text = "Alunos por Sala";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnList;
        private System.Windows.Forms.Label lblQtd1;
        private System.Windows.Forms.TextBox tbxQtd;
        private System.Windows.Forms.ListBox lbxSalas;
        private System.Windows.Forms.Label lblSalas;
        private System.Windows.Forms.Label lblQtd2;
    }
}

