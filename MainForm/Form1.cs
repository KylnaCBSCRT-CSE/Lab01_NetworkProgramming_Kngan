using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Lab01Bai03 f = new Lab01Bai03();
            f.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Lab01Bai01 f = new Lab01Bai01();
            f.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Lab01Bai02 f = new Lab01Bai02();
            f.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Lab01Bai04 f = new Lab01Bai04();
            f.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Lab01Bai05 f = new Lab01Bai05();
            f.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Lab01Bai06 f = new Lab01Bai06();
            f.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Lab01Bai07 f = new Lab01Bai07();
            f.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Lab01Bai08 f = new Lab01Bai08();
            f.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Lab01Bai09 f = new Lab01Bai09();    
            f.ShowDialog();
        }
    }
}
