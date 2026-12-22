namespace ch02_hw
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void feetToMeterBtn_Click(object sender, EventArgs e)
        {
            var feet = Convert.ToDouble(feetTextBox.Text);
            if (feet > 0)
            {
                meterTextBox.Text = (feet * 0.3048).ToString();
            }
            else { meterTextBox.Text = 0.ToString(); }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void radiusToAreaBtn_Click(object sender, EventArgs e)
        {
            var radius = Convert.ToDouble(radiusTextBox.Text);
            if (radius >= 1 && radius <= 100)
            {
                areaTextBox.Text = (Math.PI * Math.Pow(radius, 2)).ToString();
            }
            else
            {
                areaTextBox.Text = 0.ToString();
                MessageBox.Show("The radius value must between 1 and 100.");
            }
        }

        private void textToCountTextBox_TextChanged(object sender, EventArgs e)
        {
            counterTextBox.Text = textToCountTextBox.Text.Length.ToString();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void counterTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
