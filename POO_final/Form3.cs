using System;
using System.Windows.Forms;

namespace POO_final
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) // Botão salvar
        {
            try
            {
                // Validações básicas
                if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                    string.IsNullOrWhiteSpace(textBox3.Text) ||
                    string.IsNullOrWhiteSpace(textBox2.Text) ||
                    string.IsNullOrWhiteSpace(textBox4.Text))
                {
                    MessageBox.Show("Preencha todos os campos!");
                    return;
                }

                // Converte valores
                if (!decimal.TryParse(textBox2.Text, out decimal preco))
                {
                    MessageBox.Show("Preço inválido!");
                    return;
                }

                if (!int.TryParse(textBox4.Text, out int quantidade))
                {
                    MessageBox.Show("Quantidade inválida!");
                    return;
                }

                // Cria o produto
                Produto novoProduto = new Produto()
                {
                    Codigo = textBox1.Text,
                    Nome = textBox3.Text,
                    Preco = preco,
                    Quantidade = quantidade
                };

                // Adiciona na lista global
                ProdutoDB.Produtos.Add(novoProduto);

                // Mensagem
                MessageBox.Show("Produto salvo com sucesso!");

                // Limpa os campos
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar produto: " + ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}


