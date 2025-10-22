using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// Para ligar o C# a uma BD SQLServerCE:
// 1º - Download do Microsoft SQL Server Compact 4.0
// 2º - Botão direito References -> Add Reference -> Browse ->
//         C:\Program Files\Microsoft SQL Server Compact Edition\v4.0\Desktop\System.Data.SqlServerCe.dll
// 3º - No código do form, inserir a instância: using System.Data.SqlServerCe;
using System.Data.SqlServerCe;

namespace BSStyle
{
    public partial class frmClientes : Form
    {
        public frmClientes()
        {
            InitializeComponent();
        }

        string filtro = "Select * from Clientes order by idCliente desc";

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
            grdClientes.Columns[2].HeaderText = "Data nascimento";
            grdClientes.Columns[7].HeaderText = "Data registo";
            grdClientes.Columns[8].HeaderText = "Observações";

            //Alterar largura das colunas
            grdClientes.Columns[0].Width = 50;
            grdClientes.Columns[1].Width = 200;
            grdClientes.Columns[4].Width = 200;
            grdClientes.Columns[5].Width = 200;
            grdClientes.Columns[8].Width = 200;

            //Centrar colunas
            grdClientes.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdClientes.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdClientes.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdClientes.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdClientes.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        }

        private void frmClientes_Load(object sender, EventArgs e)
        {
            CarregaDataGrid();
            FormataDataGrid();
            lblTotalRegistos.Text = "Total de Registos: " + grdClientes.Rows.Count.ToString();
            grdClientes.ClearSelection();

        }

        private void txtFiltrar_Click(object sender, EventArgs e)
        {
            txtFiltrar.Clear();


        }

        private void txtFiltrar_Leave(object sender, EventArgs e)
        {
            txtFiltrar.Text = "Filtrar...";
        }

        private void btnCriar_Click(object sender, EventArgs e)
        {
            frmCriarCliente frm= new frmCriarCliente();
            frm.ShowDialog();
            CarregaDataGrid();
            lblTotalRegistos.Text = grdClientes.RowCount.ToString() + " registos";
            grdClientes.ClearSelection();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            //Verifiicar se foi selecionado um cliente
            if (clsPassaDados.Valor == "")
            {
                MessageBox.Show("Deve selecionar um cliente para editar.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            frmEditarCliente frm = new frmEditarCliente();
            frm.ShowDialog();
            CarregaDataGrid();
            grdClientes.ClearSelection();
        }

        private void grdClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                grdClientes.Rows[e.RowIndex].Selected = true;
                clsPassaDados.Valor = grdClientes.CurrentRow.Cells[0].Value.ToString();

            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            if (clsPassaDados.Valor == "")
            {
                MessageBox.Show("Deve selecionar um cliente para remover.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Tem a certeza que pretende remover o registo do cliente " +
               grdClientes.CurrentRow.Cells[1].Value.ToString() + " ?",
               "Atenção!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            else
            {
                SqlCeConnection con =
                    new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf");
                con.Open();
                string query = "DELETE Clientes where IDCliente=" + clsPassaDados.Valor;
                SqlCeCommand cmd = new SqlCeCommand(query, con);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cliente removido com sucesso.", 
                    "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                catch
                {
                    MessageBox.Show("Não foi possível remover o cliente.\r" +
                        "É possível que o cliente tenha registos de vendas associadas.", "Erro", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                con.Close();
            }
            CarregaDataGrid();
            clsPassaDados.Valor = "";
            lblTotalRegistos.Text = grdClientes.RowCount.ToString() + " registos";
            grdClientes.ClearSelection();
        }

        private void txtFiltrar_TextChanged(object sender, EventArgs e)
        {
            if (txtFiltrar.Text == "Filtrar...")
            {
                CarregaDataGrid();
                return;
            }

            filtro = "SELECT * " +
            "FROM Clientes where IDCliente like '%" + txtFiltrar.Text + "%' " +
            "or Nome like '%" + txtFiltrar.Text + "%' " +
            "or Telefone like '%" + txtFiltrar.Text + "%' " +
            "or Email like '%" + txtFiltrar.Text + "%' " +
            "or Morada like '%" + txtFiltrar.Text + "%' " +
            "or Contribuinte like '%" + txtFiltrar.Text + "%' " +
            "or Obs like '%" + txtFiltrar.Text + "%' " +
            "or DataNascimento like '%" + txtFiltrar.Text + "%' " +
            "or DataRegisto like '%" + txtFiltrar.Text + "%' order by IDCliente DESC";
            CarregaDataGrid();
            lblTotalRegistos.Text = grdClientes.RowCount.ToString() + " registos";
        }
    }
}