using Microsoft.Win32.SafeHandles;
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
    public partial class phone : Form
    {
        public phone()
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
            adtr = new SqlDataAdapter("select * from phone",conn);
            DataTable table = new DataTable();
            adtr.Fill(table);
            dataGridView1.DataSource = table;
            conn.Close();
        }
        public void clear()
        {
            txtid.Text = "";
            cmbcat.Text = "";
            cmbbrnd.Text = "";
            cmbmod.Text = "";
            txtcol.Text = "";
            cmbstor.Text = "";
            cmbram.Text = "";
            txtimei.Text = "";
            cmbbatt.Text = "";
            cmbscr.Text = "";
            cmbcam.Text = "";
            cmbcon.Text = "";
            cmbwar.Text = "";
            cmbopersys.Text = "";
            txtcst.Text = "";
            txtprc.Text = "";
            txtincm.Text = "";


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
                cmd = new SqlCommand("insert into phone(catnm,brandnm,modelnm,color,stor,ram,imeiser,batt,scrsize,cam,cond,warr,opersys,prc.cst,incm)values('" + cmbcat.Text + "','" + cmbbrnd.Text + "','" + cmbmod.Text + "','" + txtcol.Text + "','" + cmbstor.Text + "','" + cmbram.Text + "','" + txtimei.Text + "','" + cmbbatt.Text + "','" + cmbscr.Text + "','" + cmbcam.Text + "','" + cmbcon.Text + "','" + cmbwar.Text + "','" + cmbopersys.Text + "','" + txtprc.Text + "', '" + txtcst.Text + "', '" + txtincm.Text + "')", conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("save data");
                list();
                clear();
            }

            
            

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void phone_Load(object sender, EventArgs e)
        {
            list();
        }

        private void txtcol_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbstor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtimei_TextChanged(object sender, EventArgs e)
        {

        }

        private void phone_Load_1(object sender, EventArgs e)
        {
            list();
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void txtcst_TextChanged(object sender, EventArgs e)
        {
            if (txtcst.Text != "" && txtprc.Text != "")
            {

                double costt;
                double pricee;
                double income;

                costt = Convert.ToDouble(txtcst.Text);
                pricee = Convert.ToDouble(txtprc.Text);

                income = pricee - costt;

                txtincm.Text = income.ToString();
            }
        }

        private void txtprc_TextChanged(object sender, EventArgs e)
        {
            if (txtcst.Text != "" && txtprc.Text != "")
            {

                double costt;
                double pricee;
                double income;

                costt = Convert.ToDouble(txtcst.Text);
                pricee = Convert.ToDouble(txtprc.Text);

                income = pricee - costt;

                txtincm.Text = income.ToString();
            }
        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtcst_TextChanged_1(object sender, EventArgs e)
        {
            if (txtcst.Text != "" && txtprc.Text != "")
            {



                double costt;

                double pricee;

                double income;



                costt = Convert.ToDouble(txtcst.Text);

                pricee = Convert.ToDouble(txtprc.Text);



                income = pricee - costt;



                txtincm.Text = income.ToString();
            }
        }

        private void txtprc_TextChanged_1(object sender, EventArgs e)
        {
            if (txtcst.Text != "" && txtprc.Text != "")
            {



                double costt;

                double pricee;

                double income;



                costt = Convert.ToDouble(txtcst.Text);

                pricee = Convert.ToDouble(txtprc.Text);



                income = pricee - costt;



                txtincm.Text = income.ToString();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                txtid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                cmbcat.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                cmbbrnd.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                cmbmod.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                txtcol.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                cmbstor.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                cmbram.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
                txtimei.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
                cmbbatt.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
                cmbscr.Text = dataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
                cmbcam.Text = dataGridView1.Rows[e.RowIndex].Cells[10].Value.ToString();
                cmbcon.Text = dataGridView1.Rows[e.RowIndex].Cells[11].Value.ToString();
                cmbwar.Text = dataGridView1.Rows[e.RowIndex].Cells[12].Value.ToString();
                cmbopersys.Text = dataGridView1.Rows[e.RowIndex].Cells[13].Value.ToString();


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
                cmd = new SqlCommand("delete from phone where id = '" + txtid.Text + "'  ", conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Delete completed");
                list();
                clear();
            }
        }

        private void txtid_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to update this data?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                conn.Open();
                cmd = new SqlCommand("update phone set catnm = '" + cmbcat.Text + "' , brandnm = '" + cmbbrnd.Text + "' , modelnm = '" + cmbmod.Text + "' , color = '" + txtcol.Text + "' , stor = '" + cmbstor.Text + "' , ram = '" + cmbram.Text + "' , imeiser = '" + txtimei.Text + "' , batt = '" + cmbbatt.Text + "' , scrsize = '" + cmbscr.Text + "' , cam  = '" + cmbcam.Text + "',  cond = '" + cmbcon.Text + "', warr = '" + cmbwar.Text + "', opersys = '" + cmbopersys.Text + "', prc = '" + txtprc.Text + "', cst = '" + txtcst.Text + "', incm = '" + txtincm.Text + "' where id = '" + txtid.Text + "' ", conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("update");
                list();
                clear();
            }
        }
    }
}
