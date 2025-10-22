namespace BSstyle
{
    partial class frmTiposdeServicos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTiposdeServicos));
            this.lblTotalServicos = new System.Windows.Forms.Label();
            this.txtFiltrarServico = new System.Windows.Forms.TextBox();
            this.btnRemoverServico = new System.Windows.Forms.Button();
            this.btnEditarServico = new System.Windows.Forms.Button();
            this.btnCriarServico = new System.Windows.Forms.Button();
            this.grdServicos = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.grdServicos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTotalServicos
            // 
            this.lblTotalServicos.AutoSize = true;
            this.lblTotalServicos.Location = new System.Drawing.Point(33, 414);
            this.lblTotalServicos.Name = "lblTotalServicos";
            this.lblTotalServicos.Size = new System.Drawing.Size(35, 13);
            this.lblTotalServicos.TabIndex = 11;
            this.lblTotalServicos.Text = "label1";
            // 
            // txtFiltrarServico
            // 
            this.txtFiltrarServico.Location = new System.Drawing.Point(312, 27);
            this.txtFiltrarServico.Name = "txtFiltrarServico";
            this.txtFiltrarServico.Size = new System.Drawing.Size(273, 20);
            this.txtFiltrarServico.TabIndex = 10;
            this.txtFiltrarServico.Text = "Filtrar...";
            this.txtFiltrarServico.Click += new System.EventHandler(this.txtFiltrarServico_Click);
            this.txtFiltrarServico.TextChanged += new System.EventHandler(this.txtFiltrarServico_TextChanged);
            this.txtFiltrarServico.Leave += new System.EventHandler(this.txtFiltrarServico_Leave);
            // 
            // btnRemoverServico
            // 
            this.btnRemoverServico.Image = ((System.Drawing.Image)(resources.GetObject("btnRemoverServico.Image")));
            this.btnRemoverServico.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRemoverServico.Location = new System.Drawing.Point(204, 25);
            this.btnRemoverServico.Name = "btnRemoverServico";
            this.btnRemoverServico.Size = new System.Drawing.Size(76, 23);
            this.btnRemoverServico.TabIndex = 9;
            this.btnRemoverServico.Text = "Remover";
            this.btnRemoverServico.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRemoverServico.UseVisualStyleBackColor = true;
            this.btnRemoverServico.Click += new System.EventHandler(this.btnRemoverServico_Click_1);
            // 
            // btnEditarServico
            // 
            this.btnEditarServico.Image = ((System.Drawing.Image)(resources.GetObject("btnEditarServico.Image")));
            this.btnEditarServico.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEditarServico.Location = new System.Drawing.Point(116, 24);
            this.btnEditarServico.Name = "btnEditarServico";
            this.btnEditarServico.Size = new System.Drawing.Size(63, 23);
            this.btnEditarServico.TabIndex = 8;
            this.btnEditarServico.Text = "Editar";
            this.btnEditarServico.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEditarServico.UseVisualStyleBackColor = true;
            this.btnEditarServico.Click += new System.EventHandler(this.btnEditarServico_Click);
            // 
            // btnCriarServico
            // 
            this.btnCriarServico.Image = ((System.Drawing.Image)(resources.GetObject("btnCriarServico.Image")));
            this.btnCriarServico.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCriarServico.Location = new System.Drawing.Point(36, 25);
            this.btnCriarServico.Name = "btnCriarServico";
            this.btnCriarServico.Size = new System.Drawing.Size(55, 23);
            this.btnCriarServico.TabIndex = 7;
            this.btnCriarServico.Text = "Criar";
            this.btnCriarServico.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCriarServico.UseVisualStyleBackColor = true;
            this.btnCriarServico.Click += new System.EventHandler(this.btnCriarServico_Click);
            // 
            // grdServicos
            // 
            this.grdServicos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdServicos.Location = new System.Drawing.Point(36, 70);
            this.grdServicos.Name = "grdServicos";
            this.grdServicos.RowTemplate.Height = 30;
            this.grdServicos.Size = new System.Drawing.Size(720, 341);
            this.grdServicos.TabIndex = 6;
            this.grdServicos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdServicos_CellClick);
            // 
            // frmTiposdeServicos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(793, 448);
            this.Controls.Add(this.lblTotalServicos);
            this.Controls.Add(this.txtFiltrarServico);
            this.Controls.Add(this.btnRemoverServico);
            this.Controls.Add(this.btnEditarServico);
            this.Controls.Add(this.btnCriarServico);
            this.Controls.Add(this.grdServicos);
            this.MaximizeBox = false;
            this.Name = "frmTiposdeServicos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BSStyle - Tipos de Serviços";
            this.Load += new System.EventHandler(this.frmTiposdeServicos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdServicos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTotalServicos;
        private System.Windows.Forms.TextBox txtFiltrarServico;
        private System.Windows.Forms.Button btnRemoverServico;
        private System.Windows.Forms.Button btnEditarServico;
        private System.Windows.Forms.Button btnCriarServico;
        private System.Windows.Forms.DataGridView grdServicos;
    }
}