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
    public partial class RecieveClothingItem : Form
    {
        String itemType = " ";
        String itemCondition = "";
        String ItemSize = " ";
        String Sex = " ";
        int Quant = 0;
        String Category = " ";
        public RecieveClothingItem()
        {
            InitializeComponent();
            txt_Bulk.Visible = false;

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }





        //Group Size Start ===============================================================================

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_XSmall.Checked == true)
            {
                ItemSize = "Extra small";
            }

        }
        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Small.Checked == true)
            {
                ItemSize = "Small";
            }
        }
        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Medium.Checked == true)
            {
                ItemSize = "Medium";
            }
        }

        private void radioButton9_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Large.Checked == true)
            {
                ItemSize = "Large";
            }
        }
        private void radioButton10_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_XLarge.Checked == true)
            {
                ItemSize = "Extra Large";
            }
        }
        private void Rdo_XXLarge_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_XXLarge.Checked == true)
            {
                ItemSize = "Extra Large Plus";
            }
        }

        //Group Size End =================================================================================

        //Group Condition Start ==========================================================================

        private void rdo_New_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_New.Checked == true)
            {
                itemCondition = "New";
            }
        }
        private void Rdo_LikeNew_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_LikeNew.Checked == true)
            {
                itemCondition = "Like New";
            }
        }
        private void Rdo_GentlyUsed_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_GentlyUsed.Checked == true)
            {
                itemCondition = "Gently Used";
            }
        }
        private void Rdo_Fair_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Fair.Checked == true)
            {
                itemCondition = "Fair";
            }
        }
        private void Rdo_damaged_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_damaged.Checked == true)
            {
                itemCondition = "Damaged";
            }
        }
        //Group Condition End ============================================================================

        //Group Gender Start =============================================================================
        private void Rdo_Boys_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Boys.Checked == true)
            {
                Sex = "Boys";
            }
        }

        private void Rdo_Girls_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Girls.Checked == true)
            {
                Sex = "Girls";
            }
        }

        private void Rdo_Unisex_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Unisex.Checked == true)
            {
                Sex = "Unisex";
            }
        }
        //Group Gender End ===============================================================================

        //Group Quant Start ==============================================================================
        private void Rdo_Single_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Single.Checked == true)
            {
                Quant = 1;
            }
        }

        private void Rdp_Two_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdp_Two.Checked == true)
            {
                Quant = 2;
            }
        }

        private void Rdo_Three_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Three.Checked == true)
            {
                Quant = 3;
            }
        }

        private void Rdo_Four_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Four.Checked == true)
            {
                Quant = 4;
            }
        }

        private void Rdo_Bulk_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Bulk.Checked == true)
            {
                txt_Bulk.Visible = true;
            }

            else
            {
                txt_Bulk.Visible = false;
            }
        }
        //Group Quant End ================================================================================

        //Group Category Start ===========================================================================
        private void Rdo_Summer_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Summer.Checked == true)
            {
                Category = "Summer";
            }
        }

        private void Rdo_Winter_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Winter.Checked == true)
            {
                Category = "Winter";
            }
        }

        private void Rdo_AllSeasons_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_AllSeasons.Checked == true)
            {
                Category = "All Seasons";
            }
        }

        private void Rdo_Formal_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Formal.Checked == true)
            {
                Category = "Formal";
            }
        }

        private void Rdo_Special_CheckedChanged(object sender, EventArgs e)
        {
            if (Rdo_Special.Checked == true)
            {
                Category = "Special";
            }
        }
        //Group Category End =============================================================================
        private void cmb_ItemType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_ItemType.SelectedIndex == 0)
            {
                itemType = "Baby";
            }

            else if (cmb_ItemType.SelectedIndex == 1)
            {
                itemType = "Bottoms";
            }

            else if (cmb_ItemType.SelectedIndex == 2)
            {
                itemType = "Dresses";
            }

            else if (cmb_ItemType.SelectedIndex == 3)
            {
                itemType = "Outerwear";
            }

            else if (cmb_ItemType.SelectedIndex == 4)
            {
                itemType = "Shoes";
            }

            else if (cmb_ItemType.SelectedIndex == 5)
            {
                itemType = "Underwear";
            }

            else if (cmb_ItemType.SelectedIndex == 6)
            {
                itemType = "Sleepwear";
            }

            else if (cmb_ItemType.SelectedIndex == 7)
            {
                itemType = "Shoes";
            }

            else if (cmb_ItemType.SelectedIndex == 8)
            {
                itemType = "Schoolwear";
            }

            else if (cmb_ItemType.SelectedIndex == 9)
            {
                itemType = "Sportsware";
            }

            else if (cmb_ItemType.SelectedIndex == 10)
            {
                itemType = "Accesories";
            }
        }

        private void RecieveClothingItem_Load(object sender, EventArgs e)
        {

        }

        private void txt_Bulk_TextChanged(object sender, EventArgs e)
        {
            Quant = int.Parse(txt_Bulk.Text);
        }

        private void btn_Submit_Click(object sender, EventArgs e)
        {

            try
            {
                
                



                //Add Connection String
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\De-Clercq\Documents\Code2025\CMPG223_Assignment\Database1.mdf;Integrated Security=True"))
                {
                    con.Open();
                    string query = @"INSERT INTO Clothing Item (itemType, itemCondition, ItemSize, Sex, Quant, Category, Date Recieved)
                                     VALUES (@Type, @Size, @Condition, @Sex, @Quantity, @Category,@Date Recieved)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        
                        cmd.Parameters.AddWithValue("@Type", cmb_ItemType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Size", ItemSize);
                        cmd.Parameters.AddWithValue("@Condition", itemCondition);
                        cmd.Parameters.AddWithValue("@Sex", Sex);
                        cmd.Parameters.AddWithValue("@Quantity", Quant);
                        cmd.Parameters.AddWithValue("@Category", Category);
                        cmd.Parameters.AddWithValue("@Date Recieved", DateTime.Today.ToShortDateString());


                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Item added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Clear inputs after successful insert
                            itemType = " ";
                            itemCondition = "";
                            ItemSize = " ";
                            Sex = " ";
                            Quant = 0;
                            Category = " ";
                        }
                        else
                        {
                            MessageBox.Show("Failed to add item. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
    

            
                

            


        private void btn_LogOff_Click(object sender, EventArgs e)
        {
            Application.Exit();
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
    }
}
