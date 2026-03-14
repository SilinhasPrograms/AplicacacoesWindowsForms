namespace Q4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            double numero;

            numero = Convert.ToDouble(txtnumero.Text);

            for (int i = 0; i < numero; i++)
            {
                lstTabuada.Items.Add($" {numero} x {i} = {numero * i}");
            }
            
            txtnumero.Clear();
            txtnumero.Focus();
        }
    }
}
