using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlServerCe;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BSStyle
{
    public partial class frmCriarTipoServicos : Form
    {
        public frmCriarTipoServicos()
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

        private void btnGravar_Click(object sender, EventArgs e)
        {
            //valida exstência do nome
            if (string.IsNullOrEmpty(txtNomeServico.Text))
            {
                MessageBox.Show("O tipo de serviço tem que ter um nome", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; //sai sem gravar
            }

            if (string.IsNullOrEmpty(txtPrecoServico.Text))
            {
                MessageBox.Show("O tipo de serviço tem que ter um preço", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; //sai sem gravar
            }

            txtPrecoServico.Text = txtPrecoServico.Text.Replace('.', ',');

            SqlCeConnection con = new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf");
            con.Open();
            string query = "INSERT INTO TipoServicos (IDTipoServico, Nome, Preco)" +
                           " VALUES (@IDTipoServico, @Nome, @Preco)";
            SqlCeCommand cmd = new SqlCeCommand(query, con);
            cmd.Parameters.AddWithValue("@IDTipoServico", txtIDServico.Text);
            cmd.Parameters.AddWithValue("@Nome", txtNomeServico.Text);
            cmd.Parameters.AddWithValue("@Preco", txtPrecoServico.Text);

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Tipo de Serviço criado com sucesso!", "Gravação com sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch
            {
                MessageBox.Show("Erro ao criar serviço!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.Close();
        }

        private void frmCriarServicos_Load_1(object sender, EventArgs e)
        {
            string query = "Select max(idtipoServico) from TipoServicos";
            int seguinte;
            using (SqlCeConnection con =
                new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf"))
            {
                using (SqlCeCommand cmd = new SqlCeCommand(query, con))
                {
                    con.Open();
                    seguinte = int.Parse(cmd.ExecuteScalar().ToString()) + 1;
                    txtIDServico.Text = seguinte.ToString();
                }
                con.Close();
            }
            ActiveControl = txtNomeServico;
        }
    }
}