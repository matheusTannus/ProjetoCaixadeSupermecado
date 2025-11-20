using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace POO_final
{
    public partial class Form5 : Form
    {
        private List<Produto> listaProdutos;

        // Construtor padrão (necessário para Form2)
        public Form5()
        {
            InitializeComponent();
            listaProdutos = ProdutoDB.Produtos;
        }

        // Construtor opcional caso você queira passar a lista manualmente
        public Form5(List<Produto> produtos)
        {
            InitializeComponent();
            listaProdutos = produtos;
        }

        private void button1_Click(object sender, EventArgs e) // Pesquisar
        {
            string termo = textBox1.Text.ToLower();

            listBox1.Items.Clear();

            var resultados = listaProdutos
                .Where(p => p.Nome.ToLower().Contains(termo) ||
                            p.Codigo.ToLower().Contains(termo))
                .ToList();

            if (resultados.Count > 0)
            {
                foreach (var p in resultados)
                {
                    listBox1.Items.Add(
                        $"Código: {p.Codigo} | Nome: {p.Nome} | Preço: {p.Preco:C} | Qtd: {p.Quantidade}"
                    );
                }
            }
            else
            {
                listBox1.Items.Add("Nenhum produto encontrado.");
            }
        }

        private void button2_Click(object sender, EventArgs e) // LISTAR TODOS
        {
            listBox1.Items.Clear();

            if (listaProdutos.Count == 0)
            {
                listBox1.Items.Add("Nenhum produto cadastrado.");
                return;
            }

            foreach (var p in listaProdutos)
            {
                listBox1.Items.Add(
                    $"Código: {p.Codigo} | Nome: {p.Nome} | Preço: {p.Preco:C} | Qtd: {p.Quantidade}"
                );
            }
        }
    }
}
