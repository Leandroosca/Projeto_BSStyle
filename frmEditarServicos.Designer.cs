namespace BSStyle
{
    partial class frmEditarServicos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEditarServicos));
            this.btnProcurarServico = new System.Windows.Forms.Button();
            this.btnProcurar = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.txtDesignacao = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtTipoPrecoServico = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDesconto = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPrecoFinal = new System.Windows.Forms.TextBox();
            this.mskHora = new System.Windows.Forms.MaskedTextBox();
            this.btnGravar = new System.Windows.Forms.Button();
            this.txtObs = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.dtpServico = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpMarcacao = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTipoServico = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtIDCliente = new System.Windows.Forms.TextBox();
            this.txtIDServico = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnProcurarServico
            // 
            this.btnProcurarServico.Image = ((System.Drawing.Image)(resources.GetObject("btnProcurarServico.Image")));
            this.btnProcurarServico.Location = new System.Drawing.Point(362, 136);
            this.btnProcurarServico.Name = "btnProcurarServico";
            this.btnProcurarServico.Size = new System.Drawing.Size(48, 23);
            this.btnProcurarServico.TabIndex = 97;
            this.btnProcurarServico.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProcurarServico.UseVisualStyleBackColor = true;
            this.btnProcurarServico.Click += new System.EventHandler(this.btnProcurarServico_Click);
            // 
            // btnProcurar
            // 
            this.btnProcurar.Image = ((System.Drawing.Image)(resources.GetObject("btnProcurar.Image")));
            this.btnProcurar.Location = new System.Drawing.Point(364, 84);
            this.btnProcurar.Name = "btnProcurar";
            this.btnProcurar.Size = new System.Drawing.Size(48, 23);
            this.btnProcurar.TabIndex = 96;
            this.btnProcurar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProcurar.UseVisualStyleBackColor = true;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(155, 120);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(64, 13);
            this.label13.TabIndex = 95;
            this.label13.Text = "Designação";
            // 
            // txtDesignacao
            // 
            this.txtDesignacao.Location = new System.Drawing.Point(154, 136);
            this.txtDesignacao.Name = "txtDesignacao";
            this.txtDesignacao.ReadOnly = true;
            this.txtDesignacao.Size = new System.Drawing.Size(201, 20);
            this.txtDesignacao.TabIndex = 74;
            this.txtDesignacao.TabStop = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(8, 236);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(89, 13);
            this.label12.TabIndex = 94;
            this.label12.Text = "Preço de Serviço";
            // 
            // txtTipoPrecoServico
            // 
            this.txtTipoPrecoServico.Location = new System.Drawing.Point(11, 252);
            this.txtTipoPrecoServico.Name = "txtTipoPrecoServico";
            this.txtTipoPrecoServico.ReadOnly = true;
            this.txtTipoPrecoServico.Size = new System.Drawing.Size(100, 20);
            this.txtTipoPrecoServico.TabIndex = 78;
            this.txtTipoPrecoServico.TabStop = false;
            this.txtTipoPrecoServico.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(155, 68);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(35, 13);
            this.label11.TabIndex = 93;
            this.label11.Text = "Nome";
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(154, 84);
            this.txtNome.Name = "txtNome";
            this.txtNome.ReadOnly = true;
            this.txtNome.Size = new System.Drawing.Size(201, 20);
            this.txtNome.TabIndex = 72;
            this.txtNome.TabStop = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(15, 496);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(178, 13);
            this.label10.TabIndex = 92;
            this.label10.Text = "*Campo de prenchimento obrigatório";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(155, 236);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 13);
            this.label3.TabIndex = 91;
            this.label3.Text = "Desconto";
            // 
            // txtDesconto
            // 
            this.txtDesconto.Location = new System.Drawing.Point(158, 252);
            this.txtDesconto.Name = "txtDesconto";
            this.txtDesconto.Size = new System.Drawing.Size(104, 20);
            this.txtDesconto.TabIndex = 79;
            this.txtDesconto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDesconto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDesconto_KeyPress);
            this.txtDesconto.Leave += new System.EventHandler(this.txtDesconto_Leave);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(307, 236);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 90;
            this.label4.Text = "Preço";
            // 
            // txtPrecoFinal
            // 
            this.txtPrecoFinal.Location = new System.Drawing.Point(310, 252);
            this.txtPrecoFinal.Name = "txtPrecoFinal";
            this.txtPrecoFinal.Size = new System.Drawing.Size(100, 20);
            this.txtPrecoFinal.TabIndex = 80;
            this.txtPrecoFinal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtPrecoFinal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPrecoFinal_KeyPress);
            // 
            // mskHora
            // 
            this.mskHora.Location = new System.Drawing.Point(310, 187);
            this.mskHora.Mask = "00:00";
            this.mskHora.Name = "mskHora";
            this.mskHora.Size = new System.Drawing.Size(100, 20);
            this.mskHora.TabIndex = 77;
            this.mskHora.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.mskHora.ValidatingType = typeof(System.DateTime);
            // 
            // btnGravar
            // 
            this.btnGravar.Image = ((System.Drawing.Image)(resources.GetObject("btnGravar.Image")));
            this.btnGravar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGravar.Location = new System.Drawing.Point(178, 523);
            this.btnGravar.Name = "btnGravar";
            this.btnGravar.Size = new System.Drawing.Size(66, 23);
            this.btnGravar.TabIndex = 82;
            this.btnGravar.Text = "Gravar";
            this.btnGravar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGravar.UseVisualStyleBackColor = true;
            this.btnGravar.Click += new System.EventHandler(this.btnGravar_Click);
            // 
            // txtObs
            // 
            this.txtObs.Location = new System.Drawing.Point(15, 317);
            this.txtObs.Multiline = true;
            this.txtObs.Name = "txtObs";
            this.txtObs.Size = new System.Drawing.Size(395, 176);
            this.txtObs.TabIndex = 81;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 301);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(73, 13);
            this.label9.TabIndex = 89;
            this.label9.Text = "Observações:";
            // 
            // dtpServico
            // 
            this.dtpServico.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpServico.Location = new System.Drawing.Point(158, 184);
            this.dtpServico.Name = "dtpServico";
            this.dtpServico.Size = new System.Drawing.Size(86, 20);
            this.dtpServico.TabIndex = 76;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(155, 168);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(81, 13);
            this.label8.TabIndex = 88;
            this.label8.Text = "Data deServiço";
            // 
            // dtpMarcacao
            // 
            this.dtpMarcacao.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpMarcacao.Location = new System.Drawing.Point(11, 184);
            this.dtpMarcacao.Name = "dtpMarcacao";
            this.dtpMarcacao.Size = new System.Drawing.Size(86, 20);
            this.dtpMarcacao.TabIndex = 75;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(307, 172);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(30, 13);
            this.label7.TabIndex = 87;
            this.label7.Text = "Hora";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(8, 168);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 13);
            this.label6.TabIndex = 86;
            this.label6.Text = "Data de Marcação";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 13);
            this.label5.TabIndex = 85;
            this.label5.Text = "ID Tipo Serviço";
            // 
            // txtTipoServico
            // 
            this.txtTipoServico.Location = new System.Drawing.Point(11, 136);
            this.txtTipoServico.Name = "txtTipoServico";
            this.txtTipoServico.Size = new System.Drawing.Size(104, 20);
            this.txtTipoServico.TabIndex = 73;
            this.txtTipoServico.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTipoServico.Leave += new System.EventHandler(this.txtTipoServico_Leave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 84;
            this.label2.Text = "ID Cliente";
            // 
            // txtIDCliente
            // 
            this.txtIDCliente.Location = new System.Drawing.Point(11, 84);
            this.txtIDCliente.Name = "txtIDCliente";
            this.txtIDCliente.Size = new System.Drawing.Size(100, 20);
            this.txtIDCliente.TabIndex = 71;
            this.txtIDCliente.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtIDCliente.Leave += new System.EventHandler(this.txtIDCliente_Leave);
            // 
            // txtIDServico
            // 
            this.txtIDServico.Location = new System.Drawing.Point(11, 28);
            this.txtIDServico.Name = "txtIDServico";
            this.txtIDServico.Size = new System.Drawing.Size(100, 20);
            this.txtIDServico.TabIndex = 70;
            this.txtIDServico.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(22, 13);
            this.label1.TabIndex = 83;
            this.label1.Text = "ID*";
            // 
            // frmEditarServicos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(421, 556);
            this.Controls.Add(this.btnProcurarServico);
            this.Controls.Add(this.btnProcurar);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txtDesignacao);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtTipoPrecoServico);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtDesconto);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtPrecoFinal);
            this.Controls.Add(this.mskHora);
            this.Controls.Add(this.btnGravar);
            this.Controls.Add(this.txtObs);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dtpServico);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dtpMarcacao);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtTipoServico);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtIDCliente);
            this.Controls.Add(this.txtIDServico);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.Name = "frmEditarServicos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BSStyle - Editar Serviços";
            this.Load += new System.EventHandler(this.frmEditarServicos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnProcurarServico;
        private System.Windows.Forms.Button btnProcurar;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtDesignacao;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtTipoPrecoServico;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDesconto;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPrecoFinal;
        private System.Windows.Forms.MaskedTextBox mskHora;
        private System.Windows.Forms.Button btnGravar;
        private System.Windows.Forms.TextBox txtObs;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker dtpServico;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dtpMarcacao;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTipoServico;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtIDCliente;
        private System.Windows.Forms.TextBox txtIDServico;
        private System.Windows.Forms.Label label1;
    }
}