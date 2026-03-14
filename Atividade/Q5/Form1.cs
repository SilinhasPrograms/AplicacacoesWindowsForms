using System.Diagnostics.Eventing.Reader;

namespace Q5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        


        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtnovaspessoas.Text) || string.IsNullOrWhiteSpace(txtNovasIdades.Text))
            {
                MessageBox.Show("Por Favor preencha os campos");
                return;

            }
            else
            {
                Pessoas pessoasnovas = new Pessoas();
                pessoasnovas.Pessoa = txtnovaspessoas.Text;
                pessoasnovas.Idade = txtNovasIdades.Text;

                Repositorio.PessoaNova.Add(pessoasnovas);

                Lstpessoas.Items.Add($"{pessoasnovas.Pessoa} {pessoasnovas.Idade}");
            }


           
        }

        

       
      
        
        
        


        
    }
}
