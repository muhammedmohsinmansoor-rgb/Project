
namespace CMPG223_Assignment
{
    partial class IssueClothingItem
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cmb_SearchType = new System.Windows.Forms.ComboBox();
            this.cmb_SearchSize = new System.Windows.Forms.ComboBox();
            this.cmb_SearchSex = new System.Windows.Forms.ComboBox();
            this.cmb_SearchCategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_EnterChildID = new System.Windows.Forms.TextBox();
            this.btn_IssueClothingItem = new System.Windows.Forms.Button();
            this.lbl_ChildName = new System.Windows.Forms.Label();
            this.btn_SignIn = new System.Windows.Forms.Button();
            this.btn_LogOff = new System.Windows.Forms.Button();
            this.btn_Return = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.btn_verify = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(16, 100);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 33;
            this.dataGridView1.Size = new System.Drawing.Size(1117, 512);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // cmb_SearchType
            // 
            this.cmb_SearchType.AutoCompleteCustomSource.AddRange(new string[] {
            "Baby",
            "Bottoms",
            "Dresses",
            "Outerwear",
            "Shoes",
            "Underwear",
            "Sleepwear",
            "Shoes",
            "Schoolwear",
            "Sportswear",
            "Accesories"});
            this.cmb_SearchType.FormattingEnabled = true;
            this.cmb_SearchType.Items.AddRange(new object[] {
            "Baby",
            "Bottoms",
            "Dresses",
            "Outerwear",
            "Shoes",
            "Underwear",
            "Sleepweaer",
            "Shoes",
            "Schoolwear",
            "Sportsware",
            "Accesories"});
            this.cmb_SearchType.Location = new System.Drawing.Point(16, 44);
            this.cmb_SearchType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmb_SearchType.Name = "cmb_SearchType";
            this.cmb_SearchType.Size = new System.Drawing.Size(132, 24);
            this.cmb_SearchType.TabIndex = 1;
            this.cmb_SearchType.SelectedIndexChanged += new System.EventHandler(this.cmb_SearchType_SelectedIndexChanged);
            // 
            // cmb_SearchSize
            // 
            this.cmb_SearchSize.AutoCompleteCustomSource.AddRange(new string[] {
            "Extra Small",
            "Small",
            "Medium",
            "Large",
            "Extra Large",
            "Extra Large+"});
            this.cmb_SearchSize.FormattingEnabled = true;
            this.cmb_SearchSize.Items.AddRange(new object[] {
            "Extra Small",
            "Small",
            "Medium",
            "Large",
            "Extra Large",
            "Extra Large+"});
            this.cmb_SearchSize.Location = new System.Drawing.Point(203, 44);
            this.cmb_SearchSize.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmb_SearchSize.Name = "cmb_SearchSize";
            this.cmb_SearchSize.Size = new System.Drawing.Size(132, 24);
            this.cmb_SearchSize.TabIndex = 4;
            this.cmb_SearchSize.SelectedIndexChanged += new System.EventHandler(this.cmb_SearchSize_SelectedIndexChanged);
            // 
            // cmb_SearchSex
            // 
            this.cmb_SearchSex.AutoCompleteCustomSource.AddRange(new string[] {
            "Boys",
            "Girls",
            "Unisex"});
            this.cmb_SearchSex.FormattingEnabled = true;
            this.cmb_SearchSex.Items.AddRange(new object[] {
            "Male",
            "Female",
            "Unisex"});
            this.cmb_SearchSex.Location = new System.Drawing.Point(391, 44);
            this.cmb_SearchSex.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmb_SearchSex.Name = "cmb_SearchSex";
            this.cmb_SearchSex.Size = new System.Drawing.Size(132, 24);
            this.cmb_SearchSex.TabIndex = 5;
            this.cmb_SearchSex.SelectedIndexChanged += new System.EventHandler(this.cmb_SearchSex_SelectedIndexChanged);
            // 
            // cmb_SearchCategory
            // 
            this.cmb_SearchCategory.AutoCompleteCustomSource.AddRange(new string[] {
            "Summer",
            "Winter",
            "All Seasons",
            "Formal",
            "Special"});
            this.cmb_SearchCategory.FormattingEnabled = true;
            this.cmb_SearchCategory.Items.AddRange(new object[] {
            "Summer",
            "Winter",
            "All Seasons",
            "Formal",
            "Special"});
            this.cmb_SearchCategory.Location = new System.Drawing.Point(578, 44);
            this.cmb_SearchCategory.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmb_SearchCategory.Name = "cmb_SearchCategory";
            this.cmb_SearchCategory.Size = new System.Drawing.Size(132, 24);
            this.cmb_SearchCategory.TabIndex = 6;
            this.cmb_SearchCategory.SelectedIndexChanged += new System.EventHandler(this.cmb_SearchCategory_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 8);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 20);
            this.label1.TabIndex = 7;
            this.label1.Text = "Type:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(200, 8);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 20);
            this.label2.TabIndex = 8;
            this.label2.Text = "Size:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(387, 8);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 20);
            this.label3.TabIndex = 9;
            this.label3.Text = "Sex:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(575, 8);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 20);
            this.label4.TabIndex = 10;
            this.label4.Text = "Category:";
            // 
            // txt_EnterChildID
            // 
            this.txt_EnterChildID.Location = new System.Drawing.Point(16, 667);
            this.txt_EnterChildID.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txt_EnterChildID.Name = "txt_EnterChildID";
            this.txt_EnterChildID.Size = new System.Drawing.Size(259, 22);
            this.txt_EnterChildID.TabIndex = 11;
            this.txt_EnterChildID.TextChanged += new System.EventHandler(this.txt_EnterChildID_TextChanged);
            // 
            // btn_IssueClothingItem
            // 
            this.btn_IssueClothingItem.Location = new System.Drawing.Point(16, 765);
            this.btn_IssueClothingItem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_IssueClothingItem.Name = "btn_IssueClothingItem";
            this.btn_IssueClothingItem.Size = new System.Drawing.Size(258, 54);
            this.btn_IssueClothingItem.TabIndex = 12;
            this.btn_IssueClothingItem.Text = "Issue Clothing Item To Child";
            this.btn_IssueClothingItem.UseVisualStyleBackColor = true;
            this.btn_IssueClothingItem.Click += new System.EventHandler(this.btn_IssueClothingItem_Click);
            // 
            // lbl_ChildName
            // 
            this.lbl_ChildName.AutoSize = true;
            this.lbl_ChildName.Location = new System.Drawing.Point(297, 669);
            this.lbl_ChildName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_ChildName.Name = "lbl_ChildName";
            this.lbl_ChildName.Size = new System.Drawing.Size(130, 16);
            this.lbl_ChildName.TabIndex = 13;
            this.lbl_ChildName.Text = "Display Childs name";
            this.lbl_ChildName.Visible = false;
            // 
            // btn_SignIn
            // 
            this.btn_SignIn.Location = new System.Drawing.Point(1000, 795);
            this.btn_SignIn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_SignIn.Name = "btn_SignIn";
            this.btn_SignIn.Size = new System.Drawing.Size(322, 74);
            this.btn_SignIn.TabIndex = 30;
            this.btn_SignIn.Text = "Reurn To Sign In Menu";
            this.btn_SignIn.UseVisualStyleBackColor = true;
            this.btn_SignIn.Click += new System.EventHandler(this.btn_SignIn_Click);
            // 
            // btn_LogOff
            // 
            this.btn_LogOff.Location = new System.Drawing.Point(1359, 795);
            this.btn_LogOff.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_LogOff.Name = "btn_LogOff";
            this.btn_LogOff.Size = new System.Drawing.Size(322, 74);
            this.btn_LogOff.TabIndex = 29;
            this.btn_LogOff.Text = "Exit Application";
            this.btn_LogOff.UseVisualStyleBackColor = true;
            this.btn_LogOff.Click += new System.EventHandler(this.btn_LogOff_Click);
            // 
            // btn_Return
            // 
            this.btn_Return.Location = new System.Drawing.Point(640, 795);
            this.btn_Return.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_Return.Name = "btn_Return";
            this.btn_Return.Size = new System.Drawing.Size(322, 74);
            this.btn_Return.TabIndex = 28;
            this.btn_Return.Text = "Reurn To Function Menu";
            this.btn_Return.UseVisualStyleBackColor = true;
            this.btn_Return.Click += new System.EventHandler(this.btn_Return_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(16, 647);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(145, 16);
            this.label6.TabIndex = 31;
            this.label6.Text = "Enter Childs ID number:";
            // 
            // btn_verify
            // 
            this.btn_verify.Location = new System.Drawing.Point(16, 701);
            this.btn_verify.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_verify.Name = "btn_verify";
            this.btn_verify.Size = new System.Drawing.Size(258, 28);
            this.btn_verify.TabIndex = 32;
            this.btn_verify.Text = "Verify Child";
            this.btn_verify.UseVisualStyleBackColor = true;
            this.btn_verify.Click += new System.EventHandler(this.btn_verify_Click);
            // 
            // IssueClothingItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1689, 884);
            this.Controls.Add(this.btn_verify);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btn_SignIn);
            this.Controls.Add(this.btn_LogOff);
            this.Controls.Add(this.btn_Return);
            this.Controls.Add(this.lbl_ChildName);
            this.Controls.Add(this.btn_IssueClothingItem);
            this.Controls.Add(this.txt_EnterChildID);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmb_SearchCategory);
            this.Controls.Add(this.cmb_SearchSex);
            this.Controls.Add(this.cmb_SearchSize);
            this.Controls.Add(this.cmb_SearchType);
            this.Controls.Add(this.dataGridView1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "IssueClothingItem";
            this.Text = "IssueClothingItem";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.IssueClothingItem_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox cmb_SearchType;
        private System.Windows.Forms.ComboBox cmb_SearchSize;
        private System.Windows.Forms.ComboBox cmb_SearchSex;
        private System.Windows.Forms.ComboBox cmb_SearchCategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_EnterChildID;
        private System.Windows.Forms.Button btn_IssueClothingItem;
        private System.Windows.Forms.Label lbl_ChildName;
        private System.Windows.Forms.Button btn_SignIn;
        private System.Windows.Forms.Button btn_LogOff;
        private System.Windows.Forms.Button btn_Return;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btn_verify;
    }
}