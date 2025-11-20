using System;
using System.Linq;
using System.Windows.Forms;

namespace POO_final
{
    public partial class Form4 : Form
    {
        // Armazena temporariamente o produto encontrado
        private Produto produtoEncontrado;

        public Form4()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string termo = textBox1.Text.ToLower();

            // Procura por nome ou código EXATO
            produtoEncontrado = ProdutoDB.Produtos.FirstOrDefault(p =>p.Codigo.ToLower() == termo ||p.Nome.ToLower() == termo);

            if (produtoEncontrado != null)
            {
                // Preenche os campos para edição
                textBox2.Text = produtoEncontrado.Nome;
                textBox3.Text = produtoEncontrado.Codigo;
                textBox4.Text = produtoEncontrado.Preco.ToString();
            }
            else
            {
                // Se não encontrar, limpa os campos
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (produtoEncontrado == null)
            {
                MessageBox.Show("Nenhum produto encontrado para atualizar.");
                return;
            }

            // Validações básicas
            if (!decimal.TryParse(textBox4.Text, out decimal novoPreco))
            {
                MessageBox.Show("Preço inválido.");
                return;
            }

            // Atualiza o produto
            produtoEncontrado.Nome = textBox2.Text;
            produtoEncontrado.Codigo = textBox3.Text;
            produtoEncontrado.Preco = novoPreco;

            MessageBox.Show("Produto atualizado com sucesso!");
        }
    }
}

