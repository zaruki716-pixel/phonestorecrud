using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace phoneselling
{
    public partial class customer_registration : Form
    {
        public customer_registration()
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
            adtr = new SqlDataAdapter("select * from customerregistration", conn);
            DataTable table = new DataTable();
            adtr.Fill(table);
            dataGridView1.DataSource = table;
            conn.Close();
        }
        public void clear()
        {
            txtid.Text = "";
            txtcustnm.Text = "";
            cmbgen.Text = "";
            txtphn.Text = "";
            txtadd.Text = "";
            txteml.Text = "";
            txtbon.Text = "";
            cmbdis.Text = "";
            cmbcusttyp.Text = "";
            cmbwarr.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to add this data?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                conn.Open();
                cmd = new SqlCommand("insert into customerregistration(custnmsurnm,gen,phunnum,adrs,eml,bonus,disc,custtyp,warr)values('" + txtcustnm.Text + "','" + cmbgen.Text + "','" + txtphn.Text + "','" + txtadd.Text + "','" + txteml.Text + "','" + txtbon.Text + "','" + cmbdis.Text + "','" + cmbcusttyp.Text + "','" + cmbwarr.Text + "')", conn);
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

        private void customer_registration_Load(object sender, EventArgs e)
        {

        }

        private void customer_registration_Load_1(object sender, EventArgs e)
        {
            list();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                txtid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtcustnm.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                cmbgen.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtphn.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                txtadd.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                txteml.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                txtbon.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
                cmbdis.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
                cmbcusttyp.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
                cmbwarr.Text = dataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();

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
                cmd = new SqlCommand("delete from customerregistration where id = '" + txtid.Text + "' ", conn);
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
                cmd = new SqlCommand("update customerregistration set custnmsurnm = '" + txtcustnm.Text + "', gen = '" + cmbgen.Text + "',phunum = '" + txtphn.Text + "',adrs = '" + txtadd.Text + "', eml = '" + txteml + "', bonus = '" + txtbon.Text + "', disc = '" + cmbdis.Text + "',  custtyp = '" + cmbcusttyp + "', warr = '" + cmbwarr.Text + "' where id = '" + txtid.Text + "' ", conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("update");
                list();
                clear();
            }
        }
    }
}
