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
    public partial class frmCriarSevico : Form
    {
        public frmCriarSevico()
        {
            InitializeComponent();
        }

        private void frmCriarSevico_Load(object sender, EventArgs e)
        {
            string query = "Select max(idServico) from Servicos";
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
            txtDesconto.Text = "0";
            txtPrecoFinal.Text = "0";
            txtPrecoFinal.Text = Convert.ToDecimal(txtPrecoFinal.Text).ToString("F2");
            mskHora.Text = DateTime.Now.ToString("HH:mm"); //Inserir hora atual
            ActiveControl = txtIDCliente; //Colocar cursor no txtIDCliente
        }

        private void txtIDCliente_Leave(object sender, EventArgs e)
        {
            // verifica se o iDCliente é int
            if (int.TryParse(txtIDCliente.Text, out int valida))
            {
                // String de conexão à base de dados .sdf
                string connectionString = @"Data Source=|DataDirectory|\BD_BSSTYLE.sdf;";

                using (SqlCeConnection connection = new SqlCeConnection(connectionString))
                {
                    connection.Open();
                    // Query SQL para buscar o nome do cliente com base no IDCliente
                    string query = "SELECT Nome FROM Clientes WHERE IDCliente = @IDCliente";

                    using (SqlCeCommand command = new SqlCeCommand(query, connection))
                    {
                        // Substitui o parâmetro @IDCliente pelo valor do campo txtIDCliente
                        command.Parameters.AddWithValue("@IDCliente", txtIDCliente.Text);

                        // Executa a query e obtém o resultado
                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            txtNome.Text = result.ToString(); // Preenche o txtNome com o valor obtido
                        }
                        else
                        {
                            txtNome.Text = ""; // Se não houver resultado, limpa o campo txtNome
                            MessageBox.Show("Cliente não encontrado.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            txtIDCliente.Clear();
                            txtIDCliente.Focus();
                        }
                    }
                }
            }
            else
            {
                txtIDCliente.Clear();
                txtNome.Clear();
            }
        }

        private void txtTipoServico_Leave(object sender, EventArgs e)
        {
            if (int.TryParse(txtTipoServico.Text, out int valida))
            {
                // String de conexão à base de dados .sdf
                string connectionString = @"Data Source=|DataDirectory|\BD_BSSTYLE.sdf;";
                using (SqlCeConnection connection = new SqlCeConnection(connectionString))
                {
                    connection.Open();
                    // Query SQL para buscar campos com base no IDReq
                    string query = "SELECT Nome, Preco FROM TipoServicos WHERE IDTipoServico = @IDTipoServico";
                    using (SqlCeCommand command = new SqlCeCommand(query, connection))
                    {
                        // Substitui o parâmetro @IDReq pelo valor do campo txtIDReq
                        command.Parameters.AddWithValue("@IDTipoServico", txtTipoServico.Text);

                        // Executa a query e obtém os resultados
                        using (SqlCeDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Preenche os campos com os valores obtidos
                                txtDesignacao.Text = reader["Nome"].ToString();
                                txtTipoPrecoServico.Text = reader["Preco"].ToString();
                                txtTipoPrecoServico.Text = Convert.ToDecimal(txtTipoPrecoServico.Text).ToString("F2");
                                txtPrecoFinal.Text = (Convert.ToDecimal(txtTipoPrecoServico.Text) *
                                (1 - Convert.ToDecimal(txtDesconto.Text) / 100)).ToString("F2");

                            }
                            else
                            {
                                // Se não houver resultado, limpa os campos
                                txtDesignacao.Text = "";
                                txtTipoPrecoServico.Text = "";
                                MessageBox.Show("Serviço não encontrado.", "Atenção",
                                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                txtTipoServico.Clear();
                                txtTipoServico.Focus();
                            }
                        }
                    }
                }
            }
            else
            {
                txtTipoServico.Clear();
                txtDesignacao.Clear();
                txtTipoPrecoServico.Clear();
                txtPrecoFinal.Text = "0";
                txtPrecoFinal.Text = Convert.ToDecimal(txtPrecoFinal.Text).ToString("F2");
            }
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            SqlCeConnection con = new
            SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf");
            con.Open();
            string query = "INSERT INTO Servicos(" +
            "IDServico,IDCliente,IDTipoServico,DataMarcacao,DataServico,Hora,Desconto,Preco,Obs) " +
            "VALUES (@IDServico,@IDCLiente,@IDTipoServico,@DataMarcacao,@DataServico,@Hora,@Desconto,@Preco,@Obs)";
            SqlCeCommand cmd = new SqlCeCommand(query, con);
            cmd.Parameters.AddWithValue("@IDServico", txtIDServico.Text);
            cmd.Parameters.AddWithValue("@IDCliente", txtIDCliente.Text);
            cmd.Parameters.AddWithValue("@IDTipoServico", txtTipoServico.Text);
            cmd.Parameters.AddWithValue("@DataMarcacao", dtpMarcacao.Value.ToString("dd/MM/yyyy"));
            cmd.Parameters.AddWithValue("@DataServico", dtpServico.Value.ToString("dd/MM/yyyy"));
            cmd.Parameters.AddWithValue("@Hora", mskHora.Text);
            cmd.Parameters.AddWithValue("@Desconto", txtDesconto.Text);
            cmd.Parameters.AddWithValue("@Preco", txtPrecoFinal.Text);
            cmd.Parameters.AddWithValue("@Obs", txtObs.Text);
            try
            {
                cmd.ExecuteScalar();
                MessageBox.Show("Serviço inserido.", "Informação",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch
            {
                MessageBox.Show("Falha na criação de serviço. Verifique se os campos estão bem inseridos.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            con.Close();
        }

        private void txtDesconto_Leave(object sender, EventArgs e)
        {
            if (txtDesconto.Text == "")
            {
                txtDesconto.Text = "0";
            }

            if (int.TryParse(txtDesconto.Text, out int desconto))
            {
                if (desconto > 100)
                {
                    MessageBox.Show("O desconto não pode ser maior que 100%.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtDesconto.Text = "100";
                    txtDesconto.SelectAll();
                    txtDesconto.Focus();
                }
            }
            else
            {
                MessageBox.Show("Digite apenas números no campo Desconto.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtDesconto.Text = "0";
                txtDesconto.SelectAll();
                txtDesconto.Focus();
            }
            try
            {
                txtPrecoFinal.Text = (Convert.ToDecimal(txtTipoPrecoServico.Text) *
                (1 - Convert.ToDecimal(txtDesconto.Text) / 100)).ToString("F2");
            }
            catch
            {
                MessageBox.Show("Verifique se os campos estão bem inseridos.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtDesconto_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only digits and control keys (e.g., backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnProcurar_Click(object sender, EventArgs e)
        {
            frmProcurarCliente frm = new frmProcurarCliente();
            frm.ShowDialog();
            txtIDCliente.Text = clsPassaDados.Valor;
            txtIDCliente_Leave(txtIDCliente, EventArgs.Empty);
            
        }

        private void btnProcurarServico_Click(object sender, EventArgs e)
        {
            frmProcurarServicos frm = new frmProcurarServicos();
            frm.ShowDialog();
            txtTipoServico.Text = clsPassaDados.Valor;
            txtTipoServico_Leave(txtTipoServico, EventArgs.Empty);
        }
    }
}