using BSStyle;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlServerCe;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BSstyle
{
    public partial class frmTiposdeServicos : Form
    {
        public frmTiposdeServicos()
        {
            InitializeComponent();
            this.Deactivate += FrmTiposdeServicos_Deactivate;
            grdServicos.Leave += GrdServicos_Leave;
            grdServicos.EditingControlShowing += grdServicos_EditingControlShowing;
        }

        string filtro = "select * from TipoServicos order by IdTipoServico desc";


        private void CarregaDataGrid()
        {
            using (SqlCeConnection con =  // liga à BD que está na pasta Debug
             new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf"))
            {
                DataTable dt = new DataTable();
                BindingSource bs = new BindingSource();
                string query = filtro;
                SqlCeDataAdapter da = new SqlCeDataAdapter(query, con);
                da.Fill(dt);
                bs.DataSource = dt;
                grdServicos.DataSource = bs;
                con.Close();
            }

        }

        private void FormataDataGrid()
        {
            // Proteger a Grid contra escrita
            grdServicos.ReadOnly = true;

            // Retirar linha do AddNew
            grdServicos.AllowUserToAddRows = false;

            // Retirar cabeçalho das linhas
            grdServicos.RowHeadersVisible = false;

            // Centrar títulos
            grdServicos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Colocar título a negrito
            grdServicos.ColumnHeadersDefaultCellStyle.Font = new Font(grdServicos.Font, FontStyle.Bold);

            // Alterar texto dos títulos
            grdServicos.Columns[0].HeaderText = "ID";
            grdServicos.Columns[1].HeaderText = "Nome do Serviço";
            grdServicos.Columns[2].HeaderText = "Preço";

            // Alterar largura das colunas
            grdServicos.Columns[0].Width = 100;
            grdServicos.Columns[1].Width = 500;
            grdServicos.Columns[2].Width = 100;

            // Centrar colunas
            grdServicos.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdServicos.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdServicos.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Formatar a coluna de Preço para 2 casas decimais
            grdServicos.Columns[2].DefaultCellStyle.Format = "N2";

        }
        private void frmTiposdeServico_Load(object sender, EventArgs e)
        {
            CarregaDataGrid();
            FormataDataGrid();
            lblTotalServicos.Text = "Total de Registos: " + grdServicos.Rows.Count.ToString();

            grdServicos.ClearSelection();
        }

        private void frmTiposdeServico_Leave(object sender, EventArgs e)
        {
            txtFiltrarServico.Text = "Filtrar...";
        }

        private void btnCriarServico_Click(object sender, EventArgs e)
        {
            frmCriarTipoServicos frm = new frmCriarTipoServicos();
            frm.ShowDialog();
            CarregaDataGrid();
            grdServicos.ClearSelection();
            lblTotalServicos.Text = "Total de Registos: " + grdServicos.Rows.Count.ToString();

        }

        private void frmTiposdeServicos_Load(object sender, EventArgs e)
        {
            CarregaDataGrid();
            FormataDataGrid();
            lblTotalServicos.Text = "Total de Registos: " + grdServicos.Rows.Count.ToString();
            grdServicos.ClearSelection();
        }

        private void grdServicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                grdServicos.Rows[e.RowIndex].Selected = true;
                clsPassaDados.Valor = grdServicos.CurrentRow.Cells[0].Value.ToString();

            }
        }

        private void btnEditarServico_Click(object sender, EventArgs e)
        {
            if (clsPassaDados.Valor == "")
            {
                MessageBox.Show("Tem que selecionar o Tipo de Serviço a editar.",
                      "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            frmEditarTipoServicos frm = new frmEditarTipoServicos();
            frm.ShowDialog();
            CarregaDataGrid();
            grdServicos.ClearSelection();
            lblTotalServicos.Text = "Total de Registos: " + grdServicos.Rows.Count.ToString();
        }

        private void txtFiltrarServico_TextChanged(object sender, EventArgs e)
        {
            if (txtFiltrarServico.Text == "Filtrar...")
            {
                CarregaDataGrid();
                return;
            }
            filtro = "SELECT * " +
            "FROM TipoServicos where IdTipoServico like '%" + txtFiltrarServico.Text + "%'" +
            " or Nome like '%" + txtFiltrarServico.Text + "%'" +
            " or Preco like '%" + txtFiltrarServico.Text + "%' order by IdTipoServico DESC";
            CarregaDataGrid();
            lblTotalServicos.Text = "Total de Registos: " + grdServicos.RowCount.ToString();
            grdServicos.ClearSelection();
        }

        private void txtFiltrarServico_Click(object sender, EventArgs e)
        {
            txtFiltrarServico.Clear();
        }

        private void txtFiltrarServico_Leave(object sender, EventArgs e)
        {
            txtFiltrarServico.Text = "Filtrar...";
        }

        private void btnRemoverServico_Click_1(object sender, EventArgs e)
        {
            if (clsPassaDados.Valor == "")
            {
                MessageBox.Show("Tem de selecionar o tipo de serviço a remover", "Atenção!!!",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (MessageBox.Show("Tem a certeza que deseja remover este tipo de serviço? ",
                    "Atenção!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) ==
                    DialogResult.No)
            {
                return;
            }
            else
            {
                using (SqlCeConnection con =
                   new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf"))
                {
                    con.Open();

                    string query = "DELETE FROM TipoServicos WHERE IDTipoServico = " + clsPassaDados.Valor;
                    SqlCeCommand cmd = new SqlCeCommand(query, con);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Tipo de Serviço Removido.",
                        "Atenção!!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            CarregaDataGrid();
            clsPassaDados.Valor = "";
            lblTotalServicos.Text = "Total de Registos: " + grdServicos.RowCount.ToString();
            grdServicos.ClearSelection();
        }

        private void GrdServicos_Leave(object sender, EventArgs e)
        {
            grdServicos.ClearSelection();
        }

        private void FrmTiposdeServicos_Deactivate(object sender, EventArgs e)
        {
            grdServicos.ClearSelection();
        }

        private void grdServicos_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (grdServicos.CurrentCell.ColumnIndex == 2) // Preço column
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress -= TbPreco_KeyPress; // Avoid multiple subscriptions
                    tb.KeyPress += TbPreco_KeyPress;
                }
            }
        }

        private void TbPreco_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.')
            {
                e.KeyChar = ','; // Replace dot with comma
            }
        }
    }
}