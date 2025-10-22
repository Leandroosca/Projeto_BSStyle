namespace BSStyle
{
    partial class frmBSStyle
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBSStyle));
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.btnClientes = new System.Windows.Forms.Button();
            this.toolTip2 = new System.Windows.Forms.ToolTip(this.components);
            this.btnTiposServicos = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalServicos = new System.Windows.Forms.Label();
            this.txtFiltrarServico = new System.Windows.Forms.TextBox();
            this.grdServicos = new System.Windows.Forms.DataGridView();
            this.btnRemoverServico = new System.Windows.Forms.Button();
            this.btnEditarServico = new System.Windows.Forms.Button();
            this.btnCriarServico = new System.Windows.Forms.Button();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.cmbCampo = new System.Windows.Forms.ComboBox();
            this.dtpAte = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpDe = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbDatas = new System.Windows.Forms.ComboBox();
            this.btnRecibo = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grdServicos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClientes
            // 
            this.btnClientes.Image = ((System.Drawing.Image)(resources.GetObject("btnClientes.Image")));
            this.btnClientes.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClientes.Location = new System.Drawing.Point(205, 65);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(117, 28);
            this.btnClientes.TabIndex = 1;
            this.btnClientes.Text = "     Clientes";
            this.toolTip1.SetToolTip(this.btnClientes, "Gestão de Clientes");
            this.btnClientes.UseVisualStyleBackColor = true;
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
            // 
            // btnTiposServicos
            // 
            this.btnTiposServicos.Image = ((System.Drawing.Image)(resources.GetObject("btnTiposServicos.Image")));
            this.btnTiposServicos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTiposServicos.Location = new System.Drawing.Point(350, 65);
            this.btnTiposServicos.Name = "btnTiposServicos";
            this.btnTiposServicos.Size = new System.Drawing.Size(117, 28);
            this.btnTiposServicos.TabIndex = 2;
            this.btnTiposServicos.Text = "Tipos de Serviços";
            this.btnTiposServicos.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip2.SetToolTip(this.btnTiposServicos, "Destão de Tipos de Serviço");
            this.btnTiposServicos.UseVisualStyleBackColor = true;
            this.btnTiposServicos.Click += new System.EventHandler(this.btnTiposServicos_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(199, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(244, 31);
            this.label1.TabIndex = 3;
            this.label1.Text = "Barbearia BS-Style";
            // 
            // lblTotalServicos
            // 
            this.lblTotalServicos.AutoSize = true;
            this.lblTotalServicos.Location = new System.Drawing.Point(9, 753);
            this.lblTotalServicos.Name = "lblTotalServicos";
            this.lblTotalServicos.Size = new System.Drawing.Size(35, 13);
            this.lblTotalServicos.TabIndex = 17;
            this.lblTotalServicos.Text = "label1";
            // 
            // txtFiltrarServico
            // 
            this.txtFiltrarServico.Location = new System.Drawing.Point(449, 182);
            this.txtFiltrarServico.Multiline = true;
            this.txtFiltrarServico.Name = "txtFiltrarServico";
            this.txtFiltrarServico.Size = new System.Drawing.Size(273, 21);
            this.txtFiltrarServico.TabIndex = 16;
            this.txtFiltrarServico.Text = "Filtrar...";
            this.txtFiltrarServico.Click += new System.EventHandler(this.txtFiltrarServico_Click);
            this.txtFiltrarServico.TextChanged += new System.EventHandler(this.txtFiltrarServico_TextChanged);
            this.txtFiltrarServico.Leave += new System.EventHandler(this.txtFiltrarServico_Leave);
            // 
            // grdServicos
            // 
            this.grdServicos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdServicos.Location = new System.Drawing.Point(12, 224);
            this.grdServicos.Name = "grdServicos";
            this.grdServicos.RowTemplate.Height = 30;
            this.grdServicos.Size = new System.Drawing.Size(1242, 526);
            this.grdServicos.TabIndex = 12;
            this.grdServicos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdServicos_CellClick);
            // 
            // btnRemoverServico
            // 
            this.btnRemoverServico.Image = ((System.Drawing.Image)(resources.GetObject("btnRemoverServico.Image")));
            this.btnRemoverServico.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRemoverServico.Location = new System.Drawing.Point(391, 99);
            this.btnRemoverServico.Name = "btnRemoverServico";
            this.btnRemoverServico.Size = new System.Drawing.Size(76, 23);
            this.btnRemoverServico.TabIndex = 15;
            this.btnRemoverServico.Text = "Remover";
            this.btnRemoverServico.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRemoverServico.UseVisualStyleBackColor = true;
            this.btnRemoverServico.Click += new System.EventHandler(this.btnRemoverServico_Click);
            // 
            // btnEditarServico
            // 
            this.btnEditarServico.Image = ((System.Drawing.Image)(resources.GetObject("btnEditarServico.Image")));
            this.btnEditarServico.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEditarServico.Location = new System.Drawing.Point(297, 99);
            this.btnEditarServico.Name = "btnEditarServico";
            this.btnEditarServico.Size = new System.Drawing.Size(76, 23);
            this.btnEditarServico.TabIndex = 14;
            this.btnEditarServico.Text = "    Editar";
            this.btnEditarServico.UseVisualStyleBackColor = true;
            this.btnEditarServico.Click += new System.EventHandler(this.btnEditarServico_Click);
            // 
            // btnCriarServico
            // 
            this.btnCriarServico.Image = ((System.Drawing.Image)(resources.GetObject("btnCriarServico.Image")));
            this.btnCriarServico.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCriarServico.Location = new System.Drawing.Point(203, 99);
            this.btnCriarServico.Name = "btnCriarServico";
            this.btnCriarServico.Size = new System.Drawing.Size(76, 23);
            this.btnCriarServico.TabIndex = 13;
            this.btnCriarServico.Text = "    Criar";
            this.btnCriarServico.UseVisualStyleBackColor = true;
            this.btnCriarServico.Click += new System.EventHandler(this.btnCriarServico_Click);
            // 
            // picLogo
            // 
            this.picLogo.Image = global::BSStyle.Properties.Resources.Logo_BS_Style_noBG;
            this.picLogo.Location = new System.Drawing.Point(12, 12);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(162, 144);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // cmbCampo
            // 
            this.cmbCampo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCampo.FormattingEnabled = true;
            this.cmbCampo.Location = new System.Drawing.Point(322, 182);
            this.cmbCampo.Name = "cmbCampo";
            this.cmbCampo.Size = new System.Drawing.Size(121, 21);
            this.cmbCampo.TabIndex = 18;
            // 
            // dtpAte
            // 
            this.dtpAte.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAte.Location = new System.Drawing.Point(230, 182);
            this.dtpAte.Name = "dtpAte";
            this.dtpAte.Size = new System.Drawing.Size(86, 20);
            this.dtpAte.TabIndex = 20;
            this.dtpAte.ValueChanged += new System.EventHandler(this.dtpAte_ValueChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(226, 166);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(26, 13);
            this.label8.TabIndex = 22;
            this.label8.Text = "Até:";
            // 
            // dtpDe
            // 
            this.dtpDe.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDe.Location = new System.Drawing.Point(138, 182);
            this.dtpDe.Name = "dtpDe";
            this.dtpDe.Size = new System.Drawing.Size(86, 20);
            this.dtpDe.TabIndex = 19;
            this.dtpDe.ValueChanged += new System.EventHandler(this.dtpDe_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(135, 166);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(24, 13);
            this.label6.TabIndex = 21;
            this.label6.Text = "De:";
            // 
            // cmbDatas
            // 
            this.cmbDatas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDatas.FormattingEnabled = true;
            this.cmbDatas.Location = new System.Drawing.Point(12, 182);
            this.cmbDatas.Name = "cmbDatas";
            this.cmbDatas.Size = new System.Drawing.Size(121, 21);
            this.cmbDatas.TabIndex = 23;
            // 
            // btnRecibo
            // 
            this.btnRecibo.Image = ((System.Drawing.Image)(resources.GetObject("btnRecibo.Image")));
            this.btnRecibo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRecibo.Location = new System.Drawing.Point(485, 99);
            this.btnRecibo.Name = "btnRecibo";
            this.btnRecibo.Size = new System.Drawing.Size(76, 23);
            this.btnRecibo.TabIndex = 24;
            this.btnRecibo.Text = "     Recibo";
            this.btnRecibo.UseVisualStyleBackColor = true;
            this.btnRecibo.Click += new System.EventHandler(this.btnRecibo_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 166);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 25;
            this.label2.Text = "Data de:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(319, 166);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 13);
            this.label3.TabIndex = 26;
            this.label3.Text = "Filtrar por:";
            // 
            // button1
            // 
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(581, 99);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(76, 23);
            this.button1.TabIndex = 27;
            this.button1.Text = "      Exportar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmBSStyle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1266, 775);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnRecibo);
            this.Controls.Add(this.cmbDatas);
            this.Controls.Add(this.dtpAte);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dtpDe);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmbCampo);
            this.Controls.Add(this.lblTotalServicos);
            this.Controls.Add(this.txtFiltrarServico);
            this.Controls.Add(this.btnRemoverServico);
            this.Controls.Add(this.btnEditarServico);
            this.Controls.Add(this.btnCriarServico);
            this.Controls.Add(this.grdServicos);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnTiposServicos);
            this.Controls.Add(this.btnClientes);
            this.Controls.Add(this.picLogo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmBSStyle";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BSStyle";
            this.Load += new System.EventHandler(this.frmBSStyle_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdServicos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Button btnTiposServicos;
        private System.Windows.Forms.ToolTip toolTip2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalServicos;
        private System.Windows.Forms.TextBox txtFiltrarServico;
        private System.Windows.Forms.Button btnRemoverServico;
        private System.Windows.Forms.Button btnEditarServico;
        private System.Windows.Forms.Button btnCriarServico;
        private System.Windows.Forms.DataGridView grdServicos;
        private System.Windows.Forms.ComboBox cmbCampo;
        private System.Windows.Forms.DateTimePicker dtpAte;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dtpDe;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbDatas;
        private System.Windows.Forms.Button btnRecibo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
    }
}

