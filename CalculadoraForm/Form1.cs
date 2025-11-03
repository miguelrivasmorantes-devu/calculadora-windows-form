namespace CalculadoraForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;

            int selStart = txt.SelectionStart;

            string permitido = "0123456789.,-";
            string nuevoTexto = "";

            bool yaTienePunto = false;
            bool yaTieneComa = false;
            bool yaTieneGuion = false;

            foreach (char c in txt.Text)
            {
                if (char.IsDigit(c))
                {
                    nuevoTexto += c;
                }
                else if (c == '.' && !yaTienePunto)
                {
                    nuevoTexto += c;
                    yaTienePunto = true;
                }
                else if (c == ',' && !yaTieneComa)
                {
                    nuevoTexto += c;
                    yaTieneComa = true;
                }
                else if (c == '-' && nuevoTexto.Length == 0 && !yaTieneGuion)
                {
                    nuevoTexto += c;
                    yaTieneGuion = true;
                }
            }

            if (txt.Text != nuevoTexto)
            {
                txt.Text = nuevoTexto;
                txt.SelectionStart = Math.Min(selStart, nuevoTexto.Length);
            }
        }

    }
}
