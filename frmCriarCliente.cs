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
    public partial class frmCriarCliente : Form
    {
        public frmCriarCliente()
        {
            InitializeComponent();
        }

        private void frmCriarCliente_Load(object sender, EventArgs e)
        {
            string query = "Select max(idCliente) from Clientes";
            int seguinte;
            using (SqlCeConnection con =
                new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf"))
            {
                using (SqlCeCommand cmd = new SqlCeCommand(query, con))
                {
                    con.Open();
                    seguinte = int.Parse(cmd.ExecuteScalar().ToString()) + 1;
                    txtIDCliente.Text = seguinte.ToString();
                }
                con.Close();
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
            string query = "INSERT INTO Clientes (IDCliente, Nome, Telefone, Email, Morada, Contribuinte, DataNascimento, DataRegisto, Obs)" +
                           " VALUES (@IDCliente, @Nome, @Telefone, @Email, @Morada,@Contribuinte, @DataNascimento, @DataRegisto, @Obs)";
            SqlCeCommand cmd = new SqlCeCommand(query, con);
            cmd.Parameters.AddWithValue("@IDCliente", int.Parse(txtIDCliente.Text));
            cmd.Parameters.AddWithValue("@Nome", txtNome.Text);
            cmd.Parameters.AddWithValue("@Telefone", txtTelefone.Text);
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@Morada", txtMorada.Text);
            cmd.Parameters.AddWithValue("@Contribuinte", txtContribuinte.Text);
            cmd.Parameters.AddWithValue("@DataNascimento", dtpNascimento.Value.ToString("dd/MM/yyyy"));
            cmd.Parameters.AddWithValue("@DataRegisto", dtpRegisto.Value.ToString("dd/MM/yyyy"));
            cmd.Parameters.AddWithValue("@Obs", txtObs.Text);
            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Cliente criado com sucesso!", "Gravação com sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch
            {
                MessageBox.Show("ID do cliente já existente!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.Close();
        }
    }
}