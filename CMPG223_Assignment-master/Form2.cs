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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            lbl_Datagrid.Visible = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SignInForm signIn = new SignInForm();

            this.Hide();
            signIn.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lbl_Datagrid.Visible = true;
            lbl_Datagrid.Text = "Clothing Files";
        }

        private void btn_View_Children_records_Click(object sender, EventArgs e)
        {
            lbl_Datagrid.Visible = true;
            lbl_Datagrid.Text = "Children's Files";
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            lbl_Datagrid.Text = "Monthly Report:";
            lbl_Datagrid.Visible = true;

            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\De-Clercq\Documents\Code2025\CMPG223_Assignment\Database1.mdf;Integrated Security=True"))
                {
                    con.Open();

                    // Load all data first
                    string query = "SELECT * FROM Clothing Item";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Create a DataView to filter current month's records
                    DataView dv = new DataView(dt);

                    // Get first and last day of the current month
                    DateTime startOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                    DateTime today = DateTime.Today;

                    // Filter rows where DateReceived is within this month
                    dv.RowFilter = $"DateReceived >= #{startOfMonth:MM/dd/yyyy}# AND DateReceived <= #{today:MM/dd/yyyy}#";

                    if (dv.Count > 0)
                    {
                        dataGridView1.DataSource = dv;
                    }
                    else
                    {
                        dataGridView1.DataSource = null;
                        MessageBox.Show("No records found for this month.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Unexpected error:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Issue_Clothing_Click(object sender, EventArgs e)
        {
            IssueClothingItem FormIssueClothing = new IssueClothingItem();

            this.Hide();
            FormIssueClothing.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            lbl_Datagrid.Text = "Weekly Report";
            lbl_Datagrid.Visible = true;

            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\De-Clercq\Documents\Code2025\CMPG223_Assignment\Database1.mdf;Integrated Security=True"))
                {
                    con.Open();

                    // Load all data from the table
                    string query = "SELECT * FROM Clothing Item";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Create a DataView to filter records for this week
                    DataView dv = new DataView(dt);

                    // Get Monday of the current week
                    DateTime startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1);
                    // Get today's date as end of week so far
                    DateTime today = DateTime.Today;

                    // Filter for dates between startOfWeek and today
                    dv.RowFilter = $"DateReceived >= #{startOfWeek:MM/dd/yyyy}# AND DateReceived <= #{today:MM/dd/yyyy}#";

                    if (dv.Count > 0)
                    {
                        dataGridView1.DataSource = dv;
                    }
                    else
                    {
                        dataGridView1.DataSource = null;
                        MessageBox.Show("No records found for this week.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Unexpected error:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_recieve_Clothing_Click(object sender, EventArgs e)
        {
            RecieveClothingItem FormRecieve = new RecieveClothingItem();

            this.Hide();
            FormRecieve.Show();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btn_ManageStock_Click(object sender, EventArgs e)
        {

        }

        private void btn_DailyReports_Click(object sender, EventArgs e)
        {
            lbl_Datagrid.Text = "Daily Report:";
            lbl_Datagrid.Visible = true;

            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\De-Clercq\Documents\Code2025\CMPG223_Assignment\Database1.mdf;Integrated Security=True"))
                {
                    con.Open();

                    // Load all data first
                    string query = "SELECT * FROM Clothing Item";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Create a DataView to filter today's records
                    DataView dv = new DataView(dt);
                    dv.RowFilter = $"CONVERT(DateReceived, 'System.DateTime') = #{DateTime.Today.ToShortDateString()}#";

                    if (dv.Count > 0)
                    {
                        dataGridView1.DataSource = dv;
                    }
                    else
                    {
                        dataGridView1.DataSource = null;
                        MessageBox.Show("No records found for today.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Unexpected error:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}


