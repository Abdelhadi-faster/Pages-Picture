using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComboBox.Properties;

namespace ComboBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedItem.ToString().ToLower())
            {
                case "boy":
                    pictureBox1.Image = Resources.Boy;
                    label1.Text = "Boy";
                    break;
                case "girl":
                    pictureBox1.Image = Resources.Girl;
                    label1.Text = "Girl";
                    break;
                case "book":
                    pictureBox1.Image = Resources.Book;
                    label1.Text = "Book";
                    break;
                case "pen":
                    pictureBox1.Image = Resources.Pen;
                    label1.Text = "Pen";
                    break;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
             
        }
    }
}
