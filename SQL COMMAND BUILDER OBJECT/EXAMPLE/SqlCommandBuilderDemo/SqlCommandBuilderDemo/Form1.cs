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

namespace SqlCommandBuilderDemo
{
    public partial class Form1 : Form
    {

        private readonly string conString =
            "Data Source=MII\\SQLEXPRESS;Initial Catalog=ContactDB;Integrated Security=SSPI";

        private SqlConnection sqlCon;
        private SqlCommand sqlCmd;
        private SqlDataAdapter sqlDa;

        // Qaybta SqlCommandBuilder (Disconnected Mode)
        private SqlDataAdapter builderAdapter;
        private SqlCommandBuilder cmdBuilder;
        private DataTable contactTable = new DataTable();
        public Form1()
        {
            InitializeComponent();
        }

        private void ContactForm_Load(object sender, EventArgs e)
        {
            Display();
            LoadWithBuilder();
        }
        //  INSERT (Connected / SqlCommand)
        private void buttonInsert_Click(object sender, EventArgs e)
        {
            using (sqlCon = new SqlConnection(conString))
            {
                string query = "INSERT INTO contact VALUES(@id,@name,@mobile)";
                using (sqlCmd = new SqlCommand(query, sqlCon))
                {
                    sqlCmd.Parameters.AddWithValue("@id", textBoxId.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@name", textBoxName.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@mobile", textBoxMobile.Text.Trim());

                    sqlCon.Open();
                    int result = sqlCmd.ExecuteNonQuery();
                    MessageBox.Show(
                        result <= 0 ? "Error..." : "Saved...",
                        "Contact App...",
                        MessageBoxButtons.OK,
                        result <= 0 ? MessageBoxIcon.Error : MessageBoxIcon.Information
                    );
                }
            }

            Display();
            LoadWithBuilder();
        }
        //  UPDATE (Connected / SqlCommand)
        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            using (sqlCon = new SqlConnection(conString))
            {
                string query = "UPDATE contact SET NAME=@name,MOBILE=@mobile WHERE ID=@id";
                using (sqlCmd = new SqlCommand(query, sqlCon))
                {
                    sqlCmd.Parameters.AddWithValue("@id", textBoxId.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@name", textBoxName.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@mobile", textBoxMobile.Text.Trim());

                    sqlCon.Open();
                    int result = sqlCmd.ExecuteNonQuery();
                    MessageBox.Show(
                        result <= 0 ? "Error..." : "Updated...",
                        "Contact App...",
                        MessageBoxButtons.OK,
                        result <= 0 ? MessageBoxIcon.Error : MessageBoxIcon.Information
                    );
                }
            }

            Display();
            LoadWithBuilder();
        }

       // DELETE(Connected / SqlCommand)
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            using (sqlCon = new SqlConnection(conString))
            {
                string query = "DELETE FROM contact WHERE ID=@id";
                using (sqlCmd = new SqlCommand(query, sqlCon))
                {
                    sqlCmd.Parameters.AddWithValue("@id", textBoxId.Text.Trim());

                    sqlCon.Open();
                    int result = sqlCmd.ExecuteNonQuery();
                    MessageBox.Show(
                        result <= 0 ? "Error..." : "Deleted...",
                        "Contact App...",
                        MessageBoxButtons.OK,
                        result <= 0 ? MessageBoxIcon.Error : MessageBoxIcon.Information
                    );
                }
            }

            Display();
            LoadWithBuilder();
        
        }
    //  DISPLAY (DataSet + SqlDataAdapter)
        private void Display()
        {
            using (sqlCon = new SqlConnection(conString))
            {
                DataSet ds = new DataSet();
                sqlDa = new SqlDataAdapter("SELECT * FROM contact", sqlCon);
                sqlDa.Fill(ds, "contact");
                dataGridViewContact.DataSource = ds.Tables["contact"];
            }
        }

        // SqlCommandBuilder: Soo rar xogta oo u diyaari INSERT/UPDATE/DELETE otomaatig ah
        private void LoadWithBuilder()
        {
            sqlCon = new SqlConnection(conString);
            builderAdapter = new SqlDataAdapter("SELECT ID, NAME, MOBILE FROM contact", sqlCon);
            cmdBuilder = new SqlCommandBuilder(builderAdapter);

            contactTable.Clear();
            builderAdapter.Fill(contactTable);
            contactTable.PrimaryKey = new DataColumn[] { contactTable.Columns["ID"] };

            dataGridViewContact.DataSource = contactTable;
        }

        private void buttonSaveBuilder_Click(object sender, EventArgs e)
        {
            if (builderAdapter == null || contactTable == null) return;

            try
            {
                builderAdapter.Update(contactTable);
                MessageBox.Show(
                    "Saved via SqlCommandBuilder!",
                    "Contact App...",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                LoadWithBuilder();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewContact_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBoxId.Text = dataGridViewContact.Rows[e.RowIndex].Cells["ID"].Value?.ToString();
                textBoxName.Text = dataGridViewContact.Rows[e.RowIndex].Cells["NAME"].Value?.ToString();
                textBoxMobile.Text = dataGridViewContact.Rows[e.RowIndex].Cells["MOBILE"].Value?.ToString();
            }
        }
    }
}