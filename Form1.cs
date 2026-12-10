namespace LaseryKraszery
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

        private void button1_Click(object sender, EventArgs e)
        {
            PoleGry polegry=new PoleGry();
            polegry.Show();
            this.Hide();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            oknodialogu1 dialog1= new oknodialogu1();
            dialog1.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

       
    }
}
