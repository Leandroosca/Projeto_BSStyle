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
    public partial class frmEditarServicos : Form
    {
        public frmEditarServicos()
        {
            InitializeComponent();
            this.txtDesconto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDesconto_KeyPress);
            this.txtPrecoFinal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDesconto_KeyPress);
        }

        private void frmEditarServicos_Load(object sender, EventArgs e)
        {
            txtIDServico.Text = clsPassaDados.Valor;
            string query = "SELECT * FROM Servicos WHERE IDServico=" + clsPassaDados.Valor;
            SqlCeConnection con =
            new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf");
            con.Open();
            SqlCeCommand cmd = new SqlCeCommand(query, con);
            SqlCeDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                txtIDCliente.Text = dr["IDCliente"].ToString();
                txtTipoServico.Text = dr["IDTipoServico"].ToString();
                dtpMarcacao.Value = Convert.ToDateTime(dr["DataMarcacao"]);
                dtpServico.Value = Convert.ToDateTime(dr["DataServico"]);
                if (dr["Preco"] != DBNull.Value)
                {
                    txtPrecoFinal.Text = Convert.ToDecimal(dr["Preco"]).ToString("F2");
                }
                else
                {
                    txtPrecoFinal.Text = "0";
                }
                mskHora.Text = dr["Hora"].ToString();
                if (dr["Desconto"] != DBNull.Value)
                {
                    txtDesconto.Text = Convert.ToDecimal(dr["Desconto"]).ToString();
                }
                else
                {
                    txtDesconto.Text = "0";
                }
                txtObs.Text = dr["Obs"].ToString();
            }
            txtPrecoFinal.Text = Convert.ToDecimal(txtPrecoFinal.Text).ToString("F2");
            ActiveControl = txtIDCliente; //Colcar o cursor na txtCliente
            txtIDCliente_Leave(txtIDCliente, EventArgs.Empty);
            txtTipoServico_Leave(txtTipoServico, EventArgs.Empty);
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNome.Text))
            {
                MessageBox.Show("O cliente tem de ter o nome inserido.",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; //sai sem gravar
            }

            SqlCeConnection con = new SqlCeConnection(@"Data Source=|DataDirectory|\BD_BSSTYLE.sdf");
            con.Open();
            string query = "UPDATE Servicos SET " +
            "IDCliente=@IDCliente, " +
            "IDTipoServico=@IDTipoServico, " +
            "DataMarcacao=@DataMarcacao, " +
            "DataServico=@DataServico, " +
            "Hora=@Hora, " +
            "Desconto=@Desconto, " +
            "Obs=@Obs, " +
            "Preco=@Preco " +
            "where IDServico=@IDServico";
            SqlCeCommand cmd = new SqlCeCommand(query, con);
            cmd.Parameters.AddWithValue("@IDServico", txtIDServico.Text);
            cmd.Parameters.AddWithValue("@IDCliente", txtIDCliente.Text);
            cmd.Parameters.AddWithValue("@IDTipoServico", txtTipoServico.Text);
            cmd.Parameters.AddWithValue("@DataMarcacao", dtpMarcacao.Value.ToString("dd/MM/yyyy"));
            cmd.Parameters.AddWithValue("@DataServico", dtpServico.Value.ToString("dd/MM/yyyy"));
            cmd.Parameters.AddWithValue("@Hora", mskHora.Text);
            cmd.Parameters.AddWithValue("@Desconto", txtDesconto.Text);
            cmd.Parameters.AddWithValue("@Obs", txtObs.Text);
            cmd.Parameters.AddWithValue("@Preco", txtPrecoFinal.Text);
            cmd.ExecuteScalar();
            MessageBox.Show("Servico editado.", "Informação",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            con.Close();
            Close();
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
            // Verifica se o ID é int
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
                        // Substitui o parâmetro @txtIDTipoServico pelo valor do campo txtIDTipoServico
                        command.Parameters.AddWithValue("@IDTipoServico", txtTipoServico.Text);

                        // Executa a query e obtém os resultados
                        using (SqlCeDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Preenche os campos com os valores obtidos
                                txtDesignacao.Text = reader["Nome"].ToString();
                                txtTipoPrecoServico.Text = reader["Preco"].ToString();

                                //Formata com 2 casa decimais
                                txtTipoPrecoServico.Text = Convert.ToDecimal(txtTipoPrecoServico.Text).ToString("F2");

                                //Calcula automaticamente a txtPrecoFinal
                                txtPrecoFinal.Text = (Convert.ToDecimal(txtTipoPrecoServico.Text) *
                                (1 - Convert.ToDecimal(txtDesconto.Text) / 100)).ToString("F2");


                            }
                            else
                            {
                                // Se não houver resultado, limpa os campos
                                txtNome.Text = "";
                                txtTipoPrecoServico.Text = "";
                                MessageBox.Show("Tipo Serviço não encontrado.", "Atenção",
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

        private void txtDesconto_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite números, vírgula e teclas de controle
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Se digitar ponto, vira vírgula
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }
        }

        private void txtPrecoFinal_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite números, vírgula, ponto e teclas de controle (Backspace etc.)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Se digitar ponto, vira vírgula
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }

            // Impede mais de uma vírgula
            if (e.KeyChar == ',' && (sender as TextBox).Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void btnProcurar_Click(object sender, EventArgs e)
        {
            frmProcurarCliente frm = new frmProcurarCliente();
            frm.ShowDialog();

            //Preenche o txtCliente com o IDCliente vindo do frmProcurarCliente
            txtIDCliente.Text = clsPassaDados.Valor;

            //Força o evento txtIDCliene_Leave
            txtIDCliente_Leave(txtIDCliente, EventArgs.Empty);
        }

        private void btnProcurarTipoServico_Click(object sender, EventArgs e)
        {
            frmProcurarServicos frm = new frmProcurarServicos();
            frm.ShowDialog();

            //Preenche o txtTipoServico com o IDTipoServico vindo do frmProcurarTipoServicos
            txtTipoServico.Text = clsPassaDados.Valor;

            //Força o evento txtIDCliene_Leave
            txtTipoServico_Leave(txtTipoServico, EventArgs.Empty);
        }

        private void btnProcurarServico_Click(object sender, EventArgs e)
        {
            frmProcurarServicos frm = new frmProcurarServicos();
            frm.ShowDialog();

            //Preenche o txtTipoServico com o IDTipoServico vindo do frmProcurarTipoServicos
            txtTipoServico.Text = clsPassaDados.Valor;

            //Força o evento txtIDCliene_Leave
            txtTipoServico_Leave(txtTipoServico, EventArgs.Empty);
        }

        private void txtDesconto_Leave(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtDesconto.Text.Replace(',', '.'), out decimal valor))
            {
                if (txtDesconto.Text == "")
                {
                    txtDesconto.Text = "0";
                }
                if (valor > 100)
                {
                    MessageBox.Show("O desconto não pode ser maior que 100%.", "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDesconto.Text = "100";
                    txtDesconto.SelectionStart = txtDesconto.Text.Length; // mantém o cursor no fim
                }
                else if (valor < 0)
                {
                    txtDesconto.Text = "0";
                }
                //Calcula automaticamente a txtPrecoFinal
                try
                {
                    txtPrecoFinal.Text = (Convert.ToDecimal(txtTipoPrecoServico.Text) *
                        (1 - Convert.ToDecimal(txtDesconto.Text) / 100)).ToString("F2");
                }
                catch
                {
                    MessageBox.Show("Verifique que os campos estão preenchidos corretamente.",
                        "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
