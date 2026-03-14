namespace Q2
{
    public partial class cotacao : Form
    {
        public cotacao()
        {
            InitializeComponent();
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            double real, dolar, cotacao;
            dolar = Convert.ToDouble(txtDolares.Text);
            cotacao = Convert.ToDouble(txtCotacao.Text);

            real = dolar * cotacao;

            lblResultado.Text = real.ToString();
        }

        private void lblResultado_Click(object sender, EventArgs e)
        {

        }
    }
}
