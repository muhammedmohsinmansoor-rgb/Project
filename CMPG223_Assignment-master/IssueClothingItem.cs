using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CMPG223_Assignment
{
    public partial class IssueClothingItem : Form
    {
        public IssueClothingItem()
        {
            InitializeComponent();
        }

        private void btn_IssueClothingItem_Click(object sender, EventArgs e)
        {
            // Issue selected clothing item to child ID number


            //Delete from stock list
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\De-Clercq\Documents\Code2025\CMPG223_Assignment\Database1.mdf;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Clothing Item WHERE ID = @ItemId"; 
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                 
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                }
            }
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            Form2 UserForm = new Form2();

            this.Hide();
            UserForm.Show();
        }

        private void btn_SignIn_Click(object sender, EventArgs e)
        {
            Form SignIn = new Form();

            this.Hide();
            SignIn.Show();
        }

        private void btn_LogOff_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //*if (e.RowIndex >= 0) // Ensure a row is selected
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                int id = Convert.ToInt32(row.Cells["ItemId"].Value); 
              //  DeleteItemFromDatabase(id);
              //  LoadData(); // Refresh DataGridView after deletion
            }
        }

        private void cmb_SearchType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                

                string selectedItem = cmb_SearchType.SelectedItem.ToString();

                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\De-Clercq\Documents\Code2025\CMPG223_Assignment\Database1.mdf;Integrated Security=True"))
                {
                    con.Open();
                    string query = "SELECT * FROM Clothing Item WHERE Type = @Type";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Type", selectedItem);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            MessageBox.Show("No records found for the selected item.",
                                "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dataGridView1.DataSource = null;
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database error:\n" + sqlEx.Message,
                    "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void IssueClothingItem_Load(object sender, EventArgs e)
        {
            
        }

        private void cmb_SearchSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            try
            {
                

                string selectedItem = cmb_SearchSize.SelectedItem.ToString();

                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\De-Clercq\Documents\Code2025\CMPG223_Assignment\Database1.mdf;Integrated Security=True"))
                {
                    con.Open();
                    string query = "SELECT * FROM Clothing Item WHERE ItemSize = @Size";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Size", selectedItem);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            MessageBox.Show("No records found for the selected item.",
                                "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dataGridView1.DataSource = null;
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database error:\n" + sqlEx.Message,
                    "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmb_SearchSex_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            try
            {
                

                string selectedItem = cmb_SearchSex.SelectedItem.ToString();

                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\De-Clercq\Documents\Code2025\CMPG223_Assignment\Database1.mdf;Integrated Security=True"))
                {
                    con.Open();
                    string query = "SELECT * FROM ClothingItems WHERE ItemSex = @Sex";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Sex", selectedItem);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            MessageBox.Show("No records found for the selected item.",
                                "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dataGridView1.DataSource = null;
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database error:\n" + sqlEx.Message,
                    "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmb_SearchCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            try
            {
                

                string selectedItem = cmb_SearchCategory.SelectedItem.ToString();

                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\De-Clercq\Documents\Code2025\CMPG223_Assignment\Database1.mdf;Integrated Security=True"))
                {
                    con.Open();
                    string query = "SELECT * FROM ClothingItems WHERE ItemCategory = @Category";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Category", selectedItem);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            MessageBox.Show("No records found for the selected item.",
                                "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dataGridView1.DataSource = null;
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database error:\n" + sqlEx.Message,
                    "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txt_EnterChildID_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btn_verify_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate if the user entered an ID number
                if (string.IsNullOrWhiteSpace(txt_EnterChildID.Text))
                {
                    MessageBox.Show("Please enter an ID number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Ensure the ID is numeric
                if (!int.TryParse(txt_EnterChildID.Text, out int childID))
                {
                    MessageBox.Show("Please enter a valid numeric ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\De-Clercq\Documents\Code2025\CMPG223_Assignment\Database1.mdf;Integrated Security=True"))
                {
                    con.Open();

                    string query = "SELECT FullName FROM Children WHERE ChildID = @ChildID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ChildID", childID);

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            lbl_ChildName.Text = "Name: " + result.ToString();
                        }
                        else
                        {
                            lbl_ChildName.Text = "Name: Not found";
                            MessageBox.Show("No record found for the given ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database error:\n" + sqlEx.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
        }
    }
}
