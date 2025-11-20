using System;
using System.Linq;
using System.Windows.Forms;

namespace POO_final
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) // BOTÃO EXCLUIR
        {
            string pesquisa = textBox1.Text.Trim();

            if (pesquisa == "")
            {
                MessageBox.Show("Digite o nome ou código do produto!");
                return;
            }

            // Busca na lista centralizada
            var produto = ProdutoDB.Produtos
                .FirstOrDefault(p =>
                    p.Nome.Equals(pesquisa, StringComparison.OrdinalIgnoreCase) ||
                    p.Codigo.Equals(pesquisa, StringComparison.OrdinalIgnoreCase));

            if (produto == null)
            {
                MessageBox.Show("Produto não encontrado!");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Deseja realmente excluir o produto:\n\nNome: {produto.Nome}\nCódigo: {produto.Codigo}?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            ProdutoDB.Produtos.Remove(produto);

            MessageBox.Show("Produto excluído com sucesso!");

            textBox1.Clear();
        }
    }
}
