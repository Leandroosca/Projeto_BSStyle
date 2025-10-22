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
    public partial class frmEditarCliente : Form
    {
        public frmEditarCliente()
        {
            InitializeComponent();
        }

        private void frmEditarCliente_Load(object sender, EventArgs e)
        {
            txtIDCliente.Text = clsPassaDados.Valor;

            string query = "Select * from Clientes where idCliente = " + clsPassaDados.Valor;
            SqlCeConnection con =
                new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf");
            con.Open();
            SqlCeCommand cmd = new SqlCeCommand(query, con);
            SqlCeDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                txtNome.Text = dr["Nome"].ToString();
                txtTelefone.Text = dr["Telefone"].ToString();
                txtEmail.Text = dr["Email"].ToString();
                txtMorada.Text = dr["Morada"].ToString();
                txtContribuinte.Text = dr["Contribuinte"].ToString();
                dtpNascimento.Value = Convert.ToDateTime(dr["DataNascimento"]);
                dtpRegisto.Value = Convert.ToDateTime(dr["DataRegisto"]);
                txtObs.Text = dr["Obs"].ToString();
            }
            ActiveControl = txtNome;
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtNome.Text))
            {
                MessageBox.Show("O cliente deve ter o nome inserido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string contribuinte = txtContribuinte.Text.Trim();

            if (!string.IsNullOrEmpty(contribuinte))
            {
                if (contribuinte.Length != 9 || !contribuinte.All(char.IsDigit))
                {
                    MessageBox.Show("O número de contribuinte deve ter exatamente 9 dígitos numéricos, ou estar vazio.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            SqlCeConnection con = new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf");
            con.Open();
            string query = "UPDATE Clientes SET " +
            "Nome = @Nome, " +
            "Telefone = @Telefone, " +
            "Email = @Email, " +
            "Morada = @Morada, " +
            "Contribuinte = @Contribuinte, " +
            "DataNascimento = @DataNascimento, " +
            "DataRegisto = @DataRegisto, " +
            "Obs = @Obs " +
            "WHERE IDCliente = @IDCliente";
            SqlCeCommand cmd = new SqlCeCommand(query, con);
            cmd.Parameters.AddWithValue("@IDCliente", txtIDCliente.Text);
            cmd.Parameters.AddWithValue("@Nome", txtNome.Text);
            cmd.Parameters.AddWithValue("@Telefone", txtTelefone.Text);
            cmd.Parameters.AddWithValue("@Contribuinte", txtContribuinte.Text);
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@Morada", txtMorada.Text);
            cmd.Parameters.AddWithValue("@DataNascimento", dtpNascimento.Value.ToString("dd/MM/yyyy"));
            cmd.Parameters.AddWithValue("@DataRegisto", dtpRegisto.Value.ToString("dd/MM/yyyy"));
            cmd.Parameters.AddWithValue("@Obs", txtObs.Text);
            cmd.ExecuteScalar();
            MessageBox.Show("Cliente alterado com sucesso.", "Editar cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
            con.Close();
            Close();
        }
    }
}