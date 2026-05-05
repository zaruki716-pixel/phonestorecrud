using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace phoneselling
{
    public partial class model : Form
    {
        public model()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-B3I2F7A\SQLEXPRESS;Initial Catalog=phoneshop;Integrated Security=True");
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter adtr = new SqlDataAdapter();
        SqlDataReader dr = null;
        DataTable dt = null;

        public void list()
        {
            conn.Open();
            adtr = new SqlDataAdapter("select * from model", conn);
            DataTable table = new DataTable();
            adtr.Fill(table);
            dataGridView1.DataSource = table;
            conn.Close();
        }
        public void clear()
        {
            txtmodid.Text = "";
            txtbrndnm.Text = "";
            txtmodnm.Text = "";
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to add this data?", "Confirmation",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
            conn.Open();
            cmd = new SqlCommand("insert into model(brndnm,modnm)values('" + txtbrndnm.Text + "','" + txtmodnm.Text + "')", conn);
            cmd.ExecuteNonQuery();
            conn.Close();
            MessageBox.Show("save data");
            list();
            clear();
            }

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void model_Load(object sender, EventArgs e)
        {
            list();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                txtmodid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtbrndnm.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtmodnm.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();

            }
            catch
            {

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                conn.Open();
                cmd = new SqlCommand("delete from model where id = '" + txtmodid.Text + "' ", conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Delete completed");
                list();
                clear();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to update this data?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                conn.Open();
                cmd = new SqlCommand("update model set brndnm = '" + txtbrndnm.Text + "' , modnm = '" + txtmodnm.Text + "' where id = '" + txtmodid.Text + "' ", conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("update");
                list();
                clear();
            }
        }
    }
}


