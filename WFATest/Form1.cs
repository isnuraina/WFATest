namespace WFATest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = "C# dersi basladi";
            label1.Text = "deneme merhaba dunya";
            //comboBox1.Items.Add("Istanbul");
            //comboBox1.Items.Add("Ankara");
            //comboBox1.Items.Add("Istanbul");
            listBox1.Items.Add("Bursa");
            listBox1.Items.Add("Istanbul");
        }
    }
}
