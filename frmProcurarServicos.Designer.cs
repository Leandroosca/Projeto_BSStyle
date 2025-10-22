namespace BSStyle
{
    partial class frmProcurarServicos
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
            this.lblProcServicos = new System.Windows.Forms.Label();
            this.txtProcServico = new System.Windows.Forms.TextBox();
            this.grdProcServicos = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.grdProcServicos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblProcServicos
            // 
            this.lblProcServicos.AutoSize = true;
            this.lblProcServicos.Location = new System.Drawing.Point(21, 599);
            this.lblProcServicos.Name = "lblProcServicos";
            this.lblProcServicos.Size = new System.Drawing.Size(35, 13);
            this.lblProcServicos.TabIndex = 21;
            this.lblProcServicos.Text = "label1";
            // 
            // txtProcServico
            // 
            this.txtProcServico.Location = new System.Drawing.Point(35, 11);
            this.txtProcServico.Name = "txtProcServico";
            this.txtProcServico.Size = new System.Drawing.Size(234, 20);
            this.txtProcServico.TabIndex = 20;
            this.txtProcServico.Text = "Serviço...";
            this.txtProcServico.Click += new System.EventHandler(this.txtProcServico_Click);
            this.txtProcServico.TextChanged += new System.EventHandler(this.txtProcServico_TextChanged);
            this.txtProcServico.Leave += new System.EventHandler(this.txtProcServico_Leave);
            // 
            // grdProcServicos
            // 
            this.grdProcServicos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdProcServicos.Location = new System.Drawing.Point(24, 41);
            this.grdProcServicos.Name = "grdProcServicos";
            this.grdProcServicos.RowTemplate.Height = 30;
            this.grdProcServicos.Size = new System.Drawing.Size(264, 555);
            this.grdProcServicos.TabIndex = 19;
            this.grdProcServicos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdProcServicos_CellClick);
            // 
            // frmProcurarServicos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(308, 622);
            this.Controls.Add(this.lblProcServicos);
            this.Controls.Add(this.txtProcServico);
            this.Controls.Add(this.grdProcServicos);
            this.MaximizeBox = false;
            this.Name = "frmProcurarServicos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BSStyle - Procurar Serviços";
            this.Load += new System.EventHandler(this.frmProcurarServicos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdProcServicos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblProcServicos;
        private System.Windows.Forms.TextBox txtProcServico;
        private System.Windows.Forms.DataGridView grdProcServicos;
    }
}