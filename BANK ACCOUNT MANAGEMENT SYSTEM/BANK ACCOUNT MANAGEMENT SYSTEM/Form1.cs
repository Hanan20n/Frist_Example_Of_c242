
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BANK_ACCOUNT_MANAGEMENT_SYSTEM
{
    public partial class Form1 : Form
    {
        SqlConnection cnn = new SqlConnection(
            "Data Source=MII\\SQLEXPRESS;Initial Catalog=BANG;Integrated Security=true"
        );

        public Form1()
        {
            InitializeComponent();

            LoadAccounts();
            UpdateTotalCount();
        }

        // LOAD ACCOUNTS
        private void LoadAccounts()
        {
            try
            {
                string query = "SELECT * FROM Accounts";

                SqlDataAdapter da = new SqlDataAdapter(query, cnn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // UPDATE TOTAL COUNT
        private void UpdateTotalCount()
        {
            try
            {
                cnn.Open();

                string query = "SELECT COUNT(*) FROM Accounts";

                SqlCommand cmd = new SqlCommand(query, cnn);

                int count = Convert.ToInt32(
                    cmd.ExecuteScalar()
                );

                txtTotalCount.Text = count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }
        }

        // SAVE ACCOUNT
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtAccountName.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter Full Name");
                    return;
                }

                decimal deposit;

                if (!decimal.TryParse(txtDeposit.Text, out deposit))
                {
                    MessageBox.Show("Please enter a valid Deposit");
                    return;
                }

                string query;

                if (txtDateCreated.Text.Trim() == "")
                {
                    query = @"INSERT INTO Accounts
                      (FullName, Deposit, DateOfCreateAccount)
                      VALUES (@FullName, @Deposit, GETDATE())";
                }
                else
                {
                    query = @"INSERT INTO Accounts
                      (FullName, Deposit, DateOfCreateAccount)
                      VALUES (@FullName, @Deposit, @DateCreated)";
                }

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@FullName", txtAccountName.Text);
                cmd.Parameters.AddWithValue("@Deposit", deposit);

                if (txtDateCreated.Text.Trim() != "")
                {
                    cmd.Parameters.AddWithValue(
                        "@DateCreated",
                        Convert.ToDateTime(txtDateCreated.Text)
                    );
                }

                cnn.Open();
                cmd.ExecuteNonQuery();
                cnn.Close();

                MessageBox.Show("Account Saved Successfully");

                LoadAccounts();
                UpdateTotalCount();
                ClearFields();
            }
            catch (Exception ex)
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();

                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // UPDATE ACCOUNT
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int accountID;

                if (!int.TryParse(txtAccountID.Text, out accountID))
                {
                    MessageBox.Show("Please select a valid Account ID");
                    return;
                }

                if (txtAccountName.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter Full Name");
                    return;
                }

                decimal deposit;

                if (!decimal.TryParse(txtDeposit.Text, out deposit))
                {
                    MessageBox.Show("Please enter a valid Deposit");
                    return;
                }

                string query;

                if (txtDateCreated.Text.Trim() == "")
                {
                    query = @"UPDATE Accounts
                      SET FullName = @FullName,
                          Deposit = @Deposit,
                          DateOfCreateAccount = GETDATE()
                      WHERE AccountID = @AccountID";
                }
                else
                {
                    query = @"UPDATE Accounts
                      SET FullName = @FullName,
                          Deposit = @Deposit,
                          DateOfCreateAccount = @DateCreated
                      WHERE AccountID = @AccountID";
                }

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@AccountID", accountID);
                cmd.Parameters.AddWithValue("@FullName", txtAccountName.Text);
                cmd.Parameters.AddWithValue("@Deposit", deposit);

                if (txtDateCreated.Text.Trim() != "")
                {
                    cmd.Parameters.AddWithValue(
                        "@DateCreated",
                        Convert.ToDateTime(txtDateCreated.Text)
                    );
                }

                cnn.Open();
                cmd.ExecuteNonQuery();
                cnn.Close();

                MessageBox.Show("Account Updated Successfully");

                LoadAccounts();
                UpdateTotalCount();
                ClearFields();
            }
            catch (Exception ex)
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();

                MessageBox.Show("Error: " + ex.Message);
            }
        }
        // DELETE ACCOUNT
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int accountID;

                if (!int.TryParse(txtAccountID.Text, out accountID))
                {
                    MessageBox.Show("Please select an account");
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    "Are you sure you want to delete this account?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (answer == DialogResult.No)
                    return;

                cnn.Open();

                string query =
                    "DELETE FROM Accounts WHERE AccountID = @ID";

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@ID", accountID);

                int results = cmd.ExecuteNonQuery();

                if (results > 0)
                {
                    MessageBox.Show("Account Deleted Successfully");
                }
                else
                {
                    MessageBox.Show("Account Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }

            LoadAccounts();
            UpdateTotalCount();
            ClearFields();
        }

        // CLEAR FIELDS
        private void ClearFields()
        {
            txtAccountID.Clear();
            txtAccountName.Clear();
            txtDeposit.Clear();
            txtDateCreated.Clear();
            txtTotalCount.Text = "";

            txtAccountName.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // TOTAL COUNT BUTTON
        private void btnTotalCount_Click(object sender, EventArgs e)
        {
            UpdateTotalCount();
        }

        // SELECT DATA FROM DATAGRIDVIEW
        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtAccountID.Text =
                    row.Cells["AccountID"].Value.ToString();

                txtAccountName.Text =
                    row.Cells["FullName"].Value.ToString();

                txtDeposit.Text =
                    row.Cells["Deposit"].Value.ToString();

                txtDateCreated.Text =
                    Convert.ToDateTime(
                        row.Cells["DateOfCreateAccount"].Value
                    ).ToString("yyyy-MM-dd");
            }
        }

        private void txtTotalCount_Click(object sender, EventArgs e)
        {

        }
    }
}
