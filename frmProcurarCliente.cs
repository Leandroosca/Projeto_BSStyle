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
    public partial class frmProcurarCliente : Form
    {
        public frmProcurarCliente()
        {
            InitializeComponent();
        }

        private void frmProcurarCliente_Load(object sender, EventArgs e)
        {
            CarregaDataGrid();
            FormataDataGrid();
            lblClientes.Text = "Total de Registos: " + grdClientes.Rows.Count.ToString();
            grdClientes.Rows.Count.ToString();
            grdClientes.ClearSelection();
        }

        string filtro = "Select IDCliente, Nome from Clientes order by IDCliente desc";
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
                grdClientes.DataSource = bs;
                con.Close();
            }
        }

        private void FormataDataGrid()
        {
            //Proteger a grid contra escrita
            grdClientes.ReadOnly = true;

            //Retirar linha de adicionar
            grdClientes.AllowUserToAddRows = false;

            //Retirar cabeçalho das linhas
            grdClientes.RowHeadersVisible = false;

            //Centrar titulos
            grdClientes.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            //Titulos a negrito
            grdClientes.ColumnHeadersDefaultCellStyle.Font = new Font(grdClientes.Font, FontStyle.Bold);

            //Alterar texto dos titulos
            grdClientes.Columns[0].HeaderText = "ID";
            grdClientes.Columns[1].HeaderText = "Nome";

            //Alterar largura das colunas
            grdClientes.Columns[0].Width = 60;
            grdClientes.Columns[1].Width = 200;

            //Centrar colunas
            grdClientes.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdClientes.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
         }

        private void txtFiltrarServico_Click(object sender, EventArgs e)
        {
            txtFiltrar.Clear();
        }

        private void txtFiltrarServico_Leave(object sender, EventArgs e)
        {
            txtFiltrar.Text = "Nome...";
        }

        private void txtFiltrar_TextChanged(object sender, EventArgs e)
        {
            if (txtFiltrar.Text == "Nome...")
            {
                CarregaDataGrid();
                return;
            }

            filtro = "SELECT IDCliente, Nome FROM Clientes where Nome like '%" + txtFiltrar.Text + "%' order by Nome";
            CarregaDataGrid();
            lblClientes.Text = "Total de Registos: " + grdClientes.RowCount.ToString();
        }

        private void grdClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                grdClientes.Rows[e.RowIndex].Selected = true;
                clsPassaDados.Valor = grdClientes.CurrentRow.Cells[0].Value.ToString();
                Close();
            }
        }
    }
}
