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

namespace BSStyle
{
    public partial class frmProcurarServicos : Form
    {
        public frmProcurarServicos()
        {
            InitializeComponent();
        }

        private void frmProcurarServicos_Load(object sender, EventArgs e)
        {
            CarregaDataGrid();
            FormataDataGrid();
            lblProcServicos.Text = "Total de Registos: " + grdProcServicos.Rows.Count.ToString();
            grdProcServicos.Rows.Count.ToString();
            grdProcServicos.ClearSelection();
        }

        string filtro = "Select IDTipoServico, Nome from TipoServicos order by IDTipoServico desc";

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
                grdProcServicos.DataSource = bs;
                con.Close();
            }
        }

        private void FormataDataGrid()
        {
            //Proteger a grid contra escrita
            grdProcServicos.ReadOnly = true;

            //Retirar linha de adicionar
            grdProcServicos.AllowUserToAddRows = false;

            //Retirar cabeçalho das linhas
            grdProcServicos.RowHeadersVisible = false;

            //Centrar titulos
            grdProcServicos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            //Titulos a negrito
            grdProcServicos.ColumnHeadersDefaultCellStyle.Font = new Font(grdProcServicos.Font, FontStyle.Bold);

            //Alterar texto dos titulos
            grdProcServicos.Columns[0].HeaderText = "ID";
            grdProcServicos.Columns[1].HeaderText = "Nome";

            //Alterar largura das colunas
            grdProcServicos.Columns[0].Width = 60;
            grdProcServicos.Columns[1].Width = 200;

            //Centrar colunas
            grdProcServicos.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdProcServicos.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }

        private void txtProcServico_Click(object sender, EventArgs e)
        {
            txtProcServico.Clear();
        }

        private void txtProcServico_Leave(object sender, EventArgs e)
        {
            txtProcServico.Text = "Serviço...";
        }

        private void txtProcServico_TextChanged(object sender, EventArgs e)
        {
            if (txtProcServico.Text == "Nome...")
            {
                CarregaDataGrid();
                return;
            }

            filtro = "SELECT IDTipoServico, Nome FROM TipoServicos where Nome like '%" + txtProcServico.Text + "%' order by Nome";
            CarregaDataGrid();
            lblProcServicos.Text = "Total de Registos: " + grdProcServicos.RowCount.ToString();
        }

        private void grdProcServicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                grdProcServicos.Rows[e.RowIndex].Selected = true;
                clsPassaDados.Valor = grdProcServicos.CurrentRow.Cells[0].Value.ToString();
                Close();
            }
        }
    }
}
