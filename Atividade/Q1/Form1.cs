namespace Q1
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

        private void btnConverter_Click(object sender, EventArgs e)
        {
            double fah, celcius;
            celcius = Convert.ToDouble(txtCelsius.Text);

            fah = (celcius * 9 / 5) + 32;

            lblResultado.Text = fah.ToString();
        }
    }
}
