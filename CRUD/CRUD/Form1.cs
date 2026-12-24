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

namespace CRUD
{
    public partial class Form1 : Form
    {
       

      
        public Form1()
        {
            InitializeComponent();
        }
       
           
       SqlConnection cnn =new SqlConnection("Data Source=MII\\SQLEXPRESS;Initial Catalog=CRUD;Integrated Security=true");

        private void buttonRead_Click(object sender, EventArgs e)
        {
            try
            {
                //sql connection
                //SqlConnection cnn = new SqlConnection(conString);


                //string query
                string query = "select * from UserInfo";

                //load data into sqldataadapter

                SqlDataAdapter da = new SqlDataAdapter(query, cnn);
                //data set or data datble to strore

                DataSet ds = new DataSet();
                //fill data set
                da.Fill(ds);
                //display data using data gride
                dataGridViewContact.DataSource = ds.Tables[0];

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }

        private void buttonInsert_Click(object sender, EventArgs e)
        {
            try
            {
                //create query insert
                string query = "insert into UserInfo values( @id,@fullname,@age,@mobile)";

                //conection open
                cnn.Open();
                //sql commend

                SqlCommand cmd = new SqlCommand(query, cnn);

                //reading data into storec
                cmd.Parameters.AddWithValue("@id", textBoxId.Text);
                cmd.Parameters.AddWithValue("@fullname", textBoxName.Text);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);
                cmd.Parameters.AddWithValue("@mobile", textBoxMobile.Text);
                // exute prameter

                cmd.ExecuteNonQuery();
                MessageBox.Show("inserted sucsessful");
                cnn.Close();

            }


            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "UPDATE UserInfo SET FullName=@fullname, Age=@age, Mobile=@mobile WHERE ID=@id";

                cnn.Open();

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@id", textBoxId.Text);
                cmd.Parameters.AddWithValue("@fullname", textBoxName.Text);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);
                cmd.Parameters.AddWithValue("@mobile", textBoxMobile.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Updated successfully");

                cnn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cnn.Close();
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "DELETE FROM UserInfo WHERE ID=@id";

                cnn.Open();

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@id", textBoxId.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Deleted successfully");

                cnn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cnn.Close();
            }
        }
    }
}