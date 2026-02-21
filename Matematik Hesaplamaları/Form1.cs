namespace Matematik_Hesaplamaları
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //int birkenar;
            //int alan, cevre;
            //int dikalan, dikcevre;
            //int uzun;
            //birkenar = Convert.ToInt32(textBox1.Text);
            //uzun = Convert.ToInt32(textBox2.Text);
            //alan = birkenar * birkenar;
            //cevre = 4 * birkenar;
            //dikalan=birkenar*uzun;
            //dikcevre=(2*birkenar)+(2*uzun);
            //label4.Text =dikalan.ToString();
            //label5.Text =dikcevre.ToString();
            //label4.Text = alan.ToString();
            //label5.Text = cevre.ToString();
            int birkenar, alan, cevre;
            birkenar = Convert.ToInt32(textBox1.Text);
            alan = birkenar * birkenar;
            cevre = 4 * birkenar;
            label4.Text = alan.ToString();
            label5.Text = cevre.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
            label7.Visible = false;
            textBox2.Visible = false;
            label1.Text = "KARE";
            button2.Visible = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button4.Visible = false;  
            label1.Text = "DİKDÖRTGEN";
            label2.Text = "Kısa Kenar";
            panel1.Visible = true;
            button2.Visible = true;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int kisa, uzun, alan, cevre;
            kisa = Convert.ToInt32(textBox1.Text);
            uzun = Convert.ToInt32(textBox2.Text);
            alan = kisa * uzun;
            cevre = (2 * kisa) + (2 * uzun);
            label4.Text = alan.ToString();
            label5.Text = cevre.ToString();

        }
    }
}
