using System;
using System.Windows.Forms;

namespace POO_final
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
        }

        // Método genérico para abrir qualquer Form
        private void AbrirFormNoPanel<Forms>() where Forms : Form, new()
        {
            Form formulario = new Forms();
            formulario.Show(); // Abre a janela normal
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AbrirFormNoPanel<Form3>(); // Adicionar produto
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AbrirFormNoPanel<Form4>(); // Outra tela
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AbrirFormNoPanel<Form5>(); // Pesquisar / Editar produto
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AbrirFormNoPanel<Form6>(); // Outra tela
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
