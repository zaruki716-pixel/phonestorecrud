using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace phoneselling
{
    public partial class mainform : Form
    {
        public mainform()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            brand vv = new brand();
            vv.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            model vv = new model();
            vv.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            phone vv = new phone();
            vv.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            category vv = new category();
            vv.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            user_registration vv = new user_registration();
            vv.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            customer_registration vv = new customer_registration();
            vv.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            brand vv = new brand();
            vv.Show();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            phone vv = new phone();
            vv.Show();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
           model vv = new model();
            vv.Show();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            category vv = new category();
            vv.Show();
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            user_registration vv = new user_registration();
            vv.Show();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            customer_registration vv = new customer_registration();
            vv.Show();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
