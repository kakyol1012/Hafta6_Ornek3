namespace Hafta6_Ornek3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            /*
            int sayi;
            if (textBox1.Text.Length > 0)
            {

                label1.Visible = true;

                sayi = Convert.ToInt16(textBox1.Text);
                if (sayi >= 0)
                    label1.Text = "Doğal sayıdır...";
                else
                    label1.Text = "Doğal sayı değildir";

            }
            else
                label1.Visible = false;
            */


        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            MessageBox.Show((e.KeyChar == '-').ToString());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sayi = Convert.ToInt16(textBox1.Text);
            if (sayi < 0)
                label1.Text = "Doğal sayı değildir";
            else
                label1.Text = "Doğal sayıdır";

            label1.Visible = true;
        }
    }
}
