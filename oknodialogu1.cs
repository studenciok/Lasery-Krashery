using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LaseryKraszery
{
    public partial class oknodialogu1 : Form
    {
        public oknodialogu1()
        {
            InitializeComponent();
        }

        private void oknodialogu1_Load(object sender, EventArgs e)
        {

        }
        //progres dialogu
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        //cofnięcie do poprzedniego bloku tekstowego
        private void button2_Click(object sender, EventArgs e)
        {

        }

        //menu
        private void button3_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Hide();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
