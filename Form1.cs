namespace TempConversion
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

        private void btn_fahrenheit_Click(object sender, EventArgs e)
        {
            convertFromFahrenheit();

        }
        private void onTextChangeF(object sender, EventArgs e)
        {
            convertFromFahrenheit();
        }

        private void btn_celsius_Click(object sender, EventArgs e)
        {
            convertFromCelsius();
        }
        private void onTextChangeC(object sender, EventArgs e)
        {
            convertFromCelsius();
        }
        private void btn_kelvin_Click(object sender, EventArgs e)
        {
            convertFromKelvin();
        }

        private void onTextChangeK(object sender, EventArgs e)
        {
            convertFromKelvin();
        }
        
        private void convertFromFahrenheit()
        {
            float f = 0;
            try
            {
                f = float.Parse(txt_fahrenheit.Text);
            }
            catch
            {
                MessageBox.Show("Try only numbers");
            }
            float c = (f - 32f) * 5f / 9f;
            float k = c + 273.15f;
            txt_celsius.Text = c.ToString();
            txt_kelvin.Text = k.ToString();
        }

        private void convertFromCelsius()
        {
            float c = 0;
            try
            {
                c = float.Parse(txt_celsius.Text);
            }
            catch
            {
                MessageBox.Show("Try only numbers");
            }
            float f = (c * 9f / 5f) + 32f;
            float k = c + 273.15f;
            txt_fahrenheit.Text = f.ToString();
            txt_kelvin.Text = k.ToString();
        }

        private void convertFromKelvin()
        {
            float k = 0;
            try
            {
                k = float.Parse(txt_kelvin.Text);
            }
            catch
            {
                MessageBox.Show("Try only numbers");
            }
            float c = k - 273.15f;
            float f = (c * 9f / 5f) + 32f;
            txt_celsius.Text = c.ToString();
            txt_fahrenheit.Text = f.ToString();
        }

    }
}
