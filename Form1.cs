using BSstyle;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlServerCe;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;


namespace BSStyle
{
    public partial class frmBSStyle : Form
    {
        public frmBSStyle()
        {
            InitializeComponent();
        }

        string filtro = "select idservico, Servicos.idcliente, Clientes.nome, Servicos.idTipoServico, TipoServicos.nome, TipoServicos.preco,DataMarcacao,DataServico,Hora,Desconto,Servicos.Preco,Servicos.Obs\r\nfrom Servicos,Clientes,TipoServicos\r\nwhere Servicos.idcliente=Clientes.idcliente and Servicos.IDTipoServico=TipoServicos.IDTipoServico\r\norder by Servicos.idservico desc";

        private void CarregaDataGrid()
        {
            using (SqlCeConnection con = new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf"))
            {
                DataTable dt = new DataTable();
                BindingSource bs = new BindingSource();
                string query = filtro;
                using (SqlCeDataAdapter da = new SqlCeDataAdapter(query, con))
                {
                    da.Fill(dt);
                }

                bs.DataSource = dt;

                // Force descending order by ID do serviço in all circumstances
                if (dt.Columns.Contains("idservico"))
                    bs.Sort = "idservico DESC";
                grdServicos.DataSource = bs;
                con.Close();
            }
        }

        private void FormataDataGrid()
        {
            //Proteger a grid contra escrita
            grdServicos.ReadOnly = true;

            //Retirar linha de adicionar
            grdServicos.AllowUserToAddRows = false;

            //Retirar cabeçalho das linhas
            grdServicos.RowHeadersVisible = false;

            //Centrar titulos
            grdServicos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            //Titulos a negrito
            grdServicos.ColumnHeadersDefaultCellStyle.Font = new Font(grdServicos.Font, FontStyle.Bold);

            //Alterar texto dos titulos
            grdServicos.Columns[0].HeaderText = "ID Serviço";
            grdServicos.Columns[1].HeaderText = "ID Cliente";
            grdServicos.Columns[2].HeaderText = "Nome Cliente";
            grdServicos.Columns[3].HeaderText = "Tipo Serviço";
            grdServicos.Columns[4].HeaderText = "Designação";
            grdServicos.Columns[5].HeaderText = "Preço Base";
            grdServicos.Columns[6].HeaderText = "Data Marcação";
            grdServicos.Columns[7].HeaderText = "Data Serviço";
            grdServicos.Columns[10].HeaderText = "Preço Final";
            grdServicos.Columns[11].HeaderText = "Observações";

            //Alterar largura das colunas
            grdServicos.Columns[0].Width = 60;
            grdServicos.Columns[1].Width = 60;
            grdServicos.Columns[2].Width = 200;
            grdServicos.Columns[3].Width = 60;
            grdServicos.Columns[4].Width = 200;
            grdServicos.Columns[5].Width = 60;
            grdServicos.Columns[6].Width = 100;
            grdServicos.Columns[7].Width = 100;
            grdServicos.Columns[9].Width = 60;
            grdServicos.Columns[10].Width = 60;
            grdServicos.Columns[11].Width = 200;


            //Centrar colunas
            grdServicos.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdServicos.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdServicos.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdServicos.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdServicos.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdServicos.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdServicos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grdServicos.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grdServicos.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            //Formatar a coluna de Preço para 2 casas decimais
            grdServicos.Columns[5].DefaultCellStyle.Format = "N2";
            grdServicos.Columns[10].DefaultCellStyle.Format = "N2";

            //Formatar hora para mostrar só a hora e minutos em 24h
            grdServicos.Columns[8].DefaultCellStyle.Format = "HH:mm";
        }

        private void frmBSStyle_Load(object sender, EventArgs e)
        {
            cmbCampo.Items.Add("Nome");
            cmbCampo.Items.Add("Designação");
            cmbCampo.SelectedIndex = 0;
            cmbDatas.Items.Add("Marcação");
            cmbDatas.Items.Add("Serviço");
            cmbDatas.SelectedIndex = 0;
            //picLogo.Left = (this.ClientSize.Width - picLogo.Width) / 2;

            DateTime hojeDe = DateTime.Today;
            DateTime hojeAte = DateTime.Today.AddDays(1).AddSeconds(-1);
            string deStr = hojeDe.ToString("yyyy-MM-dd HH:mm:ss");
            string ateStr = hojeAte.ToString("yyyy-MM-dd HH:mm:ss");

            // Filter to show only today's services (using DataMarcacao). 
            // If you want to filter by service date instead, replace `DataMarcacao` with `DataServico`.
            filtro = "SELECT Servicos.idservico, Servicos.idcliente, Clientes.nome, Servicos.idTipoServico, " +
                     "TipoServicos.nome, TipoServicos.preco, DataMarcacao, DataServico, Hora, Desconto, Servicos.Preco, Servicos.Obs " +
                     "FROM Servicos, Clientes, TipoServicos " +
                     "WHERE Servicos.idcliente = Clientes.idcliente " +
                     "AND Servicos.IDTipoServico = TipoServicos.IDTipoServico " +
                     "AND DataMarcacao >= '" + deStr + "' AND DataMarcacao <= '" + ateStr + "' " +
                     "ORDER BY Servicos.idservico DESC";
            CarregaDataGrid();
            FormataDataGrid();
            lblTotalServicos.Text = "Total de Registos: " + grdServicos.Rows.Count.ToString();
            grdServicos.ClearSelection();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            // Abrir o frm clientes
            frmClientes frm = new frmClientes();
            frm.ShowDialog();
        }

        private void btnTiposServicos_Click(object sender, EventArgs e)
        {
            frmTiposdeServicos tipoServicosForm = new frmTiposdeServicos();
            tipoServicosForm.ShowDialog();
        }

        private void btnCriarServico_Click(object sender, EventArgs e)
        {
            frmCriarSevico frm = new frmCriarSevico();
            frm.ShowDialog();

            CarregaDataGrid();
            lblTotalServicos.Text = "Total de Registos: " + grdServicos.Rows.Count.ToString();
            grdServicos.ClearSelection();
        }

        private void btnEditarServico_Click(object sender, EventArgs e)
        {
            if (clsPassaDados.Valor == "")
            {
                MessageBox.Show("Deve selecionar um cliente para editar.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            frmEditarServicos frm = new frmEditarServicos();
            frm.ShowDialog();
            CarregaDataGrid();
            grdServicos.ClearSelection();
        }

        private void btnRemoverServico_Click(object sender, EventArgs e)
        {
            if (clsPassaDados.Valor == "")
            {
                MessageBox.Show("Deve selecionar um Serviço para remover.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Tem a certeza que pretende remover o Serviço " +
               grdServicos.CurrentRow.Cells[1].Value.ToString() + " ?",
               "Atenção!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            else
            {
                SqlCeConnection con =
                    new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf");
                con.Open();
                string query = "DELETE Servicos where IDServico=" + clsPassaDados.Valor;
                SqlCeCommand cmd = new SqlCeCommand(query, con);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Serviço removido com sucesso.",
                    "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                catch
                {
                    MessageBox.Show("Não foi possível remover o Serviço.", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                con.Close();
            }
            CarregaDataGrid();
            clsPassaDados.Valor = "";
            lblTotalServicos.Text = "Total de Registos: " + grdServicos.RowCount.ToString();
            grdServicos.ClearSelection();
        }

        private void grdServicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                grdServicos.Rows[e.RowIndex].Selected = true;
                // Set clsPassaDados.Valor to the IDServico of the selected row
                clsPassaDados.Valor = grdServicos.CurrentRow.Cells[0].Value.ToString();
            }
        }

        private void txtFiltrarServico_TextChanged(object sender, EventArgs e)
        {
            if (txtFiltrarServico.Text == "Filtrar...")
            {
                CarregaDataGrid();
                return;
            }

            if (cmbCampo.SelectedIndex == 0) // Nome
            {
                filtro = "SELECT Servicos.idservico, Servicos.idcliente, Clientes.nome, Servicos.idTipoServico, " +
                     "TipoServicos.nome, TipoServicos.preco, DataMarcacao, DataServico, Hora, Desconto, Servicos.Preco, Servicos.Obs " +
                     "FROM Servicos, Clientes, TipoServicos " +
                     "WHERE Servicos.idcliente = Clientes.idcliente " +
                     "AND Servicos.IDTipoServico = TipoServicos.IDTipoServico " +
                     "AND Clientes.nome LIKE '%" + txtFiltrarServico.Text + "%' " +
                     "ORDER BY Clientes.nome DESC";
            }
            else if (cmbCampo.SelectedIndex == 1) // Designação
            {
                filtro = "SELECT Servicos.idservico, Servicos.idcliente, Clientes.nome, Servicos.idTipoServico, " +
                         "TipoServicos.nome, TipoServicos.preco, DataMarcacao, DataServico, Hora, Desconto, Servicos.Preco, Servicos.Obs " +
                         "FROM Servicos, Clientes, TipoServicos " +
                         "WHERE Servicos.idcliente = Clientes.idcliente " +
                         "AND Servicos.IDTipoServico = TipoServicos.IDTipoServico " +
                         "AND TipoServicos.nome LIKE '%" + txtFiltrarServico.Text + "%' " +
                         "ORDER BY TipoServicos.nome DESC";
            }
            CarregaDataGrid();
            lblTotalServicos.Text = "Total de registos: " + grdServicos.RowCount.ToString();
        }


        private void txtFiltrarServico_Click(object sender, EventArgs e)
        {
            txtFiltrarServico.Clear();
        }

        private void txtFiltrarServico_Leave(object sender, EventArgs e)
        {
            txtFiltrarServico.Text = "Filtrar...";
        }

        private void dtpDe_ValueChanged(object sender, EventArgs e)
        {
            RebuildFiltroComData();
        }

        private void dtpAte_ValueChanged(object sender, EventArgs e)
        {
            RebuildFiltroComData();
        }

        private void RebuildFiltroComData()
        {
            string colunaData = "DataMarcacao";
            if (cmbDatas.SelectedIndex == 1) // "Datas de Serviço"
                colunaData = "DataServico";

            var sb = new System.Text.StringBuilder();
            sb.Append("SELECT Servicos.idservico, Servicos.idcliente, Clientes.nome, Servicos.idTipoServico, ");
            sb.Append("TipoServicos.nome, TipoServicos.preco, DataMarcacao, DataServico, Hora, Desconto, Servicos.Preco, Servicos.Obs ");
            sb.Append("FROM Servicos, Clientes, TipoServicos ");
            sb.Append("WHERE Servicos.idcliente = Clientes.idcliente ");
            sb.Append("AND Servicos.IDTipoServico = TipoServicos.IDTipoServico ");

            // Filtro de texto (Nome ou Designação)
            string texto = txtFiltrarServico.Text;
            if (!string.IsNullOrWhiteSpace(texto) && texto != "Filtrar...")
            {
                string esc = texto.Replace("'", "''");
                if (cmbCampo.SelectedIndex == 0) // Nome
                    sb.AppendFormat("AND Clientes.nome LIKE '%{0}%' ", esc);
                else // Designação
                    sb.AppendFormat("AND TipoServicos.nome LIKE '%{0}%' ", esc);
            }

            // Intervalo de datas (inclusivo — inclui todo o dia final)
            DateTime de = dtpDe.Value.Date;
            DateTime ate = dtpAte.Value.Date.AddDays(1).AddSeconds(-1);

            string deStr = de.ToString("yyyy-MM-dd HH:mm:ss");
            string ateStr = ate.ToString("yyyy-MM-dd HH:mm:ss");

            sb.AppendFormat("AND {0} >= '{1}' AND {0} <= '{2}' ", colunaData, deStr, ateStr);

            // Ordena pela coluna de data escolhida
            sb.AppendFormat("ORDER BY {0} DESC", colunaData);

            filtro = sb.ToString();

            CarregaDataGrid();
            lblTotalServicos.Text = "Total de registos: " + grdServicos.RowCount.ToString();
            grdServicos.ClearSelection();
        }

        private void btnRecibo_Click(object sender, EventArgs e)
        {
            GerarReciboPDF();
        }

        private void GerarReciboPDF()
        {
            // Verificar se há um serviço selecionado
            if (clsPassaDados.Valor == "")
            {
                MessageBox.Show("Tem de selecionar um serviço para gerar o recibo",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                int idServico = Convert.ToInt32(clsPassaDados.Valor);

                using (SqlCeConnection con = new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf"))
                {
                    con.Open();

                    string query = @"SELECT s.idservico, c.nome as NomeCliente, c.telefone, c.email,
                           ts.nome as TipoServico, ts.preco as PrecoBase,
                           s.DataMarcacao, s.DataServico, s.Hora, s.Desconto,
                           s.Preco as PrecoFinal, s.Obs
                           FROM Servicos s
                           INNER JOIN Clientes c ON s.idcliente = c.idcliente
                           INNER JOIN TipoServicos ts ON s.IDTipoServico = ts.IDTipoServico
                           WHERE s.idservico = " + idServico;

                    SqlCeCommand cmd = new SqlCeCommand(query, con);
                    SqlCeDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Criar o documento PDF
                        PdfDocument document = new PdfDocument();
                        document.Info.Title = "Recibo - BS Style";

                        // Adicionar uma página
                        PdfPage page = document.AddPage();
                        page.Size = PdfSharp.PageSize.A4;
                        XGraphics gfx = XGraphics.FromPdfPage(page);

                        // Definir fontes
                        XFont fontTitulo = new XFont("Arial", 20, XFontStyle.Bold);
                        XFont fontSubtitulo = new XFont("Arial", 14, XFontStyle.Bold);
                        XFont fontNormal = new XFont("Arial", 11, XFontStyle.Regular);
                        XFont fontNormalBold = new XFont("Arial", 11, XFontStyle.Bold);
                        XFont fontPequena = new XFont("Arial", 9, XFontStyle.Regular);

                        // Definir cores
                        XBrush brushTitulo = XBrushes.DarkBlue;
                        XBrush brushTexto = XBrushes.Black;
                        XBrush brushCinza = XBrushes.Gray;

                        // Posição inicial
                        double yPos = 40;
                        double margem = 50;
                        double larguraPagina = page.Width - (margem * 2);

                        // CABEÇALHO
                        string[] possibleNames = new[] { "logo.png", "logo.jpg", "Logo bs sTYLE.png", "logo.bmp" };
                        string logoPath = null;
                        foreach (var n in possibleNames)
                        {
                            var p = Path.Combine(System.Windows.Forms.Application.StartupPath, n);
                            if (File.Exists(p)) { logoPath = p; break; }
                        }

                        if (logoPath != null)
                        {
                            try
                            {
                                using (XImage img = XImage.FromFile(logoPath))
                                {
                                    // Reduce this value to shrink the displayed logo in the PDF
                                    double maxWidth = page.Width - (margem * 2);
                                    double desiredWidth = Math.Min(130, maxWidth); 
                                    double aspect = (double)img.PixelHeight / img.PixelWidth;
                                    double imgHeight = desiredWidth * aspect;
                                    double x = (page.Width - desiredWidth) / 2;

                                    gfx.DrawImage(img, x, yPos, desiredWidth, imgHeight);
                                    yPos += imgHeight + 10; // spacing after logo
                                }
                            }
                            catch
                            {
                                // fallback to text if image load/draw fails
                                gfx.DrawString("BS STYLE", fontTitulo, brushTitulo,
                                    new XRect(margem, yPos, larguraPagina, 30), XStringFormats.Center);
                                yPos += 25;
                            }
                        }
                        else
                        {
                            // fallback to text if no logo file found
                            gfx.DrawString("BS STYLE", fontTitulo, brushTitulo,
                                new XRect(margem, yPos, larguraPagina, 30), XStringFormats.Center);
                            yPos += 25;
                        }

                        gfx.DrawString("Salão de Cabeleireiro", fontNormal, brushCinza,
                            new XRect(margem, yPos, larguraPagina, 20), XStringFormats.Center);
                        yPos += 40;

                        // Linha separadora
                        XPen pen = new XPen(XColors.LightGray, 1);
                        gfx.DrawLine(pen, margem, yPos, page.Width - margem, yPos);
                        yPos += 30;

                        // TÍTULO RECIBO
                        gfx.DrawString("RECIBO", fontSubtitulo, brushTexto,
                            new XRect(margem, yPos, larguraPagina, 20), XStringFormats.Center);
                        yPos += 10;

                        string numeroRecibo = "Nº " + reader["idservico"].ToString().PadLeft(6, '0');
                        gfx.DrawString(numeroRecibo, fontNormal, brushCinza,
                            new XRect(margem, yPos, larguraPagina, 20), XStringFormats.Center);
                        yPos += 40;

                        string dataRecibo = "Data: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                        gfx.DrawString(dataRecibo, fontPequena, brushCinza,
                            new XRect(margem, yPos, larguraPagina, 15), XStringFormats.TopRight);
                        yPos += 30;

                        // DADOS DO CLIENTE
                        gfx.DrawString("DADOS DO CLIENTE", fontNormalBold, brushTexto, margem, yPos);
                        yPos += 25;

                        gfx.DrawString("Nome: " + reader["NomeCliente"].ToString(),
                            fontNormal, brushTexto, margem + 10, yPos);
                        yPos += 20;

                        if (!reader.IsDBNull(reader.GetOrdinal("telefone")))
                        {
                            gfx.DrawString("Telefone: " + reader["telefone"].ToString(),
                                fontNormal, brushTexto, margem + 10, yPos);
                            yPos += 20;
                        }

                        if (!reader.IsDBNull(reader.GetOrdinal("email")))
                        {
                            gfx.DrawString("Email: " + reader["email"].ToString(),
                                fontNormal, brushTexto, margem + 10, yPos);
                            yPos += 20;
                        }

                        yPos += 20;

                        // DETALHES DO SERVIÇO
                        gfx.DrawString("DETALHES DO SERVIÇO", fontNormalBold, brushTexto, margem, yPos);
                        yPos += 25;

                        gfx.DrawString("Serviço: " + reader["TipoServico"].ToString(),
                            fontNormal, brushTexto, margem + 10, yPos);
                        yPos += 20;

                        if (!reader.IsDBNull(reader.GetOrdinal("DataServico")))
                        {
                            string dataServico = Convert.ToDateTime(reader["DataServico"]).ToString("dd/MM/yyyy");
                            gfx.DrawString("Data do Serviço: " + dataServico,
                                fontNormal, brushTexto, margem + 10, yPos);
                            yPos += 20;
                        }

                        if (!reader.IsDBNull(reader.GetOrdinal("Hora")))
                        {
                            string hora = Convert.ToDateTime(reader["Hora"]).ToString("HH:mm");
                            gfx.DrawString("Hora: " + hora,
                                fontNormal, brushTexto, margem + 10, yPos);
                            yPos += 20;
                        }

                        if (!reader.IsDBNull(reader.GetOrdinal("Obs")) &&
                            !string.IsNullOrWhiteSpace(reader["Obs"].ToString()))
                        {
                            gfx.DrawString("Observações: " + reader["Obs"].ToString(),
                                fontNormal, brushTexto, margem + 10, yPos);
                            yPos += 20;
                        }

                        yPos += 30;

                        // Linha separadora
                        gfx.DrawLine(pen, margem, yPos, page.Width - margem, yPos);
                        yPos += 30;

                        // VALORES
                        gfx.DrawString("VALORES", fontNormalBold, brushTexto, margem, yPos);
                        yPos += 25;

                        decimal precoBase = reader.IsDBNull(reader.GetOrdinal("PrecoBase")) ? 0m : Convert.ToDecimal(reader["PrecoBase"]);

                        double lineHeight = 20;
                        // helper rect factory to ensure every value uses the same right-aligned rectangle
                        Func<double, XRect> valueRect = (y) => new XRect(margem, y, larguraPagina, lineHeight);

                        // PREÇO BASE
                        gfx.DrawString("Preço Base:", fontNormal, brushTexto, margem + 10, yPos);
                        gfx.DrawString(precoBase.ToString("C2"), fontNormal, brushTexto,
                            valueRect(yPos), XStringFormats.TopRight);
                        yPos += lineHeight;

                        // DESCONTO / VALOR DESCONTADO
                        decimal descontoRaw = reader.IsDBNull(reader.GetOrdinal("Desconto")) ? 0m : Convert.ToDecimal(reader["Desconto"]);
                        decimal descontoPercent = 0m;
                        decimal descontoAmount = 0m;

                        if (descontoRaw > 0m)
                        {
                            if (descontoRaw <= 1m)
                            {
                                // fração (0.5 => 50%)
                                descontoPercent = descontoRaw * 100m;
                                descontoAmount = Math.Round(precoBase * descontoRaw, 2);
                            }
                            else if (descontoRaw <= 100m)
                            {
                                // percentagem inteira (50 => 50%)
                                descontoPercent = descontoRaw;
                                descontoAmount = Math.Round(precoBase * descontoPercent / 100m, 2);
                            }
                            else
                            {
                                // valor em euros
                                descontoAmount = descontoRaw;
                                if (precoBase > 0m)
                                    descontoPercent = Math.Round(descontoAmount / precoBase * 100m, 0);
                            }
                        }

                        // Decide display strings
                        string descontoDisplay = descontoPercent > 0m
                            ? descontoPercent.ToString("0") + "%"
                            : descontoAmount > 0m
                                ? descontoAmount.ToString("C2")
                                : "0%";

                        string valorDescontadoDisplay = descontoAmount != 0m
                            ? "" + descontoAmount.ToString("C2")
                            : descontoPercent > 0m
                                ? "0,00 €"
                                : "0,00 €";

                        // color: ALWAYS red for both fields (including zero values)
                        XBrush descontoValueBrush = XBrushes.Red;

                        // Desconto row (always shown)
                        gfx.DrawString("Desconto:", fontNormal, brushTexto, margem + 10, yPos);
                        gfx.DrawString((descontoAmount > 0m ? "" : "") + descontoDisplay, fontNormal, descontoValueBrush, valueRect(yPos), XStringFormats.TopRight);
                        yPos += lineHeight;

                        // Valor Descontado row (always shown)
                        gfx.DrawString("Valor Descontado:", fontNormal, brushTexto, margem + 10, yPos);
                        gfx.DrawString(valorDescontadoDisplay, fontNormal, descontoValueBrush, valueRect(yPos), XStringFormats.TopRight);
                        yPos += lineHeight;

                        // Linha antes do total
                        XPen penGrosso = new XPen(XColors.Black, 2);
                        gfx.DrawLine(penGrosso, margem, yPos, page.Width - margem, yPos);
                        yPos += lineHeight;

                        // TOTAL (usar PrecoFinal se existir; caso contrário calcular PrecoBase - descontoAmount)
                        decimal precoFinal;
                        int idxPrecoFinal = reader.GetOrdinal("PrecoFinal");
                        if (!reader.IsDBNull(idxPrecoFinal))
                        {
                            precoFinal = Convert.ToDecimal(reader["PrecoFinal"]);
                        }
                        else
                        {
                            precoFinal = precoBase - descontoAmount;
                        }

                        // draw both label and value using XRect with Top alignment so their tops match
                        double totalRectHeight = lineHeight;
                        XRect totalLabelRect = new XRect(margem + 10, yPos, larguraPagina / 2, totalRectHeight);
                        XRect totalValueRect = new XRect(margem, yPos, larguraPagina - 10, totalRectHeight);

                        gfx.DrawString("TOTAL:", fontSubtitulo, brushTexto, totalLabelRect, XStringFormats.TopLeft);
                        gfx.DrawString(precoFinal.ToString("C2"), fontSubtitulo, brushTitulo, totalValueRect, XStringFormats.TopRight);

                        // move down by the height of the row, draw the line closer to the total
                        yPos += totalRectHeight;
                        gfx.DrawLine(penGrosso, margem, yPos, page.Width - margem, yPos);
                        yPos += 12; // small gap after the line

                        // RODAPÉ
                        yPos = page.Height - 100;
                        gfx.DrawString("Obrigado pela sua preferência!", fontNormal, brushCinza,
                            new XRect(margem, yPos, larguraPagina, 20), XStringFormats.Center);
                        yPos += 20;

                        gfx.DrawString("BS Style - Salão de Cabeleireiro", fontPequena, brushCinza,
                            new XRect(margem, yPos, larguraPagina, 15), XStringFormats.Center);

                        string pastaDesktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                        string nomeArquivo = "Recibo_" + reader["idservico"].ToString() + "_" +
                            DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
                        string caminhoCompleto = Path.Combine(pastaDesktop, nomeArquivo);

                        document.Save(caminhoCompleto);

                        MessageBox.Show("Recibo gerado com sucesso!",
                            "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        try
                        {
                            Process.Start(caminhoCompleto);
                        }
                        catch
                        {
                            // Ignorar erro ao abrir automaticamente; ficheiro foi salvo no ambiente de trabalho
                        }
                    }
                    else
                    {
                        MessageBox.Show("Serviço não encontrado!", "Erro",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    reader.Close();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gerar recibo: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}