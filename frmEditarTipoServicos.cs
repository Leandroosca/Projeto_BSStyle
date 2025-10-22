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
    public partial class frmEditarTipoServicos : Form
    {
        public frmEditarTipoServicos()
        {
            InitializeComponent();
            txtPrecoServico.KeyPress += TxtPrecoServico_KeyPress;
        }

        private void TxtPrecoServico_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.')
            {
                e.KeyChar = ','; // Substitui ponto por vírgula
            }
        }

        private void frmEditarServicos_Load(object sender, EventArgs e)
        {
            txtIDServico.Text = clsPassaDados.Valor;

            string query = "Select * from TipoServicos where idTipoServico = " + clsPassaDados.Valor;
            SqlCeConnection con =
                new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf");
            con.Open();
            SqlCeCommand cmd = new SqlCeCommand(query, con);
            SqlCeDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                txtNomeServico.Text = dr["Nome"].ToString();
                txtPrecoServico.Text = dr["Preco"].ToString();
                ActiveControl = txtNomeServico;
            }
        }

        private void btnGravar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNomeServico.Text))
            {
                MessageBox.Show("O servico deve ter o nome inserido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SqlCeConnection con = new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf");
            con.Open();
            string query = "UPDATE TipoServicos SET Nome = @Nome, Preco = @Preco WHERE IDTipoServico = @IDTipoServico";
            SqlCeCommand cmd = new SqlCeCommand(query, con);
            cmd.Parameters.AddWithValue("@IDTipoServico", txtIDServico.Text);
            cmd.Parameters.AddWithValue("@Nome", txtNomeServico.Text);
            decimal preco;
            if (!decimal.TryParse(txtPrecoServico.Text, out preco))
            {
                MessageBox.Show("O preço deve ser um número válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            cmd.Parameters.AddWithValue("@Preco", preco);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Tipo de Servico alterado com sucesso.", "Editar cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
            con.Close();
            Close();
        }
    }
}