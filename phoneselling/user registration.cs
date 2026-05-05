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
    public partial class user_registration : Form
    {
        public user_registration()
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
            adtr = new SqlDataAdapter("select * from userregistration", conn);
            DataTable table = new DataTable();
            adtr.Fill(table);
            dataGridView1.DataSource = table;
            conn.Close();
        }
        public void clear()
        {
            txtid.Text = "";
            cmbgender.Text = "";
            txtnmlstnm.Text = "";
            txtaddrss.Text = "";
            txtphnnum.Text = "";
            txteml.Text = "";
            txteduc.Text = "";
            txtwrkex.Text = "";
            cmbrl.Text = "";
            txtslry.Text = "";
            dthiredt.Text = "";
            txtdsoff.Text = "";
            dtwrkschdl.Text = "";
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to add this data?", "Confirmation",MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            

                {
                    conn.Open();
                    cmd = new SqlCommand("insert into userregistration(gen,namelstnm,adrs,phnnum,eml,edu,wrkexp,role,sal,hiredt,dysof,worksche)values('" + cmbgender.Text + "','" + txtnmlstnm.Text + "','" + txtaddrss.Text + "','" + txtphnnum.Text + "','" + txteml.Text + "','" + txteduc.Text + "','" + txtwrkex.Text + "','" + cmbrl.Text + "','" + txtslry.Text + "','" + dthiredt.Text + "','" + txtdsoff.Text + "','" + dtwrkschdl.Text + "')", conn);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("save data");
                    list();
                    clear();
                }
        

            
        }

        private void user_registration_Load(object sender, EventArgs e)
        {
            list();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                txtid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                cmbgender.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtnmlstnm.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtaddrss.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                txtphnnum.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                txteml.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                txteduc.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
                txtwrkex.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
                cmbrl.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
                txtslry.Text = dataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
                dthiredt.Text = dataGridView1.Rows[e.RowIndex].Cells[10].Value.ToString();
                txtdsoff.Text = dataGridView1.Rows[e.RowIndex].Cells[11].Value.ToString();
                dtwrkschdl.Text = dataGridView1.Rows[e.RowIndex].Cells[12].Value.ToString();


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
                cmd = new SqlCommand("delete from userregistration where id = '" + txtid.Text + "' ", conn);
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
                cmd = new SqlCommand("update userregistration set gen = '" + cmbgender.Text + "' , namelstnm = '" + txtnmlstnm.Text + "' , adrs = '" + txtaddrss.Text + "' , phnnum = '" + txtphnnum.Text + "' , eml = '" + txteml.Text + "' , edu = '" + txteduc.Text + "' , wrkexp = '" + txtwrkex.Text + "' , role = '" + cmbrl.Text + "' , sal = '" + txtslry.Text + "' , hiredt  = '" + dthiredt.Text + "',  dysof = '" + txtdsoff.Text + "', worksche = '" + dtwrkschdl.Text + "' ", conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("update");
                list();
                clear();
            }
        }
    }
}
