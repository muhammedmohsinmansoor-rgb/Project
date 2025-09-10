
namespace CMPG223_Assignment
{
    partial class ManageStock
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
            this.btn_SignIn = new System.Windows.Forms.Button();
            this.btn_LogOff = new System.Windows.Forms.Button();
            this.btn_Return = new System.Windows.Forms.Button();
            this.btn_Delete_Item = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmb_SearchCategory = new System.Windows.Forms.ComboBox();
            this.cmb_SearchSex = new System.Windows.Forms.ComboBox();
            this.cmb_SearchSize = new System.Windows.Forms.ComboBox();
            this.cmb_SearchType = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_SignIn
            // 
            this.btn_SignIn.Location = new System.Drawing.Point(1494, 1241);
            this.btn_SignIn.Name = "btn_SignIn";
            this.btn_SignIn.Size = new System.Drawing.Size(483, 115);
            this.btn_SignIn.TabIndex = 45;
            this.btn_SignIn.Text = "Reurn To Sign In Menu";
            this.btn_SignIn.UseVisualStyleBackColor = true;
            // 
            // btn_LogOff
            // 
            this.btn_LogOff.Location = new System.Drawing.Point(2033, 1241);
            this.btn_LogOff.Name = "btn_LogOff";
            this.btn_LogOff.Size = new System.Drawing.Size(483, 115);
            this.btn_LogOff.TabIndex = 44;
            this.btn_LogOff.Text = "Exit Application";
            this.btn_LogOff.UseVisualStyleBackColor = true;
            // 
            // btn_Return
            // 
            this.btn_Return.Location = new System.Drawing.Point(931, 1241);
            this.btn_Return.Name = "btn_Return";
            this.btn_Return.Size = new System.Drawing.Size(483, 115);
            this.btn_Return.TabIndex = 43;
            this.btn_Return.Text = "Reurn To Function Menu";
            this.btn_Return.UseVisualStyleBackColor = true;
            // 
            // btn_Delete_Item
            // 
            this.btn_Delete_Item.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Delete_Item.Location = new System.Drawing.Point(18, 1004);
            this.btn_Delete_Item.Name = "btn_Delete_Item";
            this.btn_Delete_Item.Size = new System.Drawing.Size(1676, 84);
            this.btn_Delete_Item.TabIndex = 41;
            this.btn_Delete_Item.Text = "Delete Selected Item";
            this.btn_Delete_Item.UseVisualStyleBackColor = true;
            this.btn_Delete_Item.Click += new System.EventHandler(this.btn_IssueClothingItem_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(856, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(142, 31);
            this.label4.TabIndex = 39;
            this.label4.Text = "Category:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(575, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 31);
            this.label3.TabIndex = 38;
            this.label3.Text = "Sex:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(294, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 31);
            this.label2.TabIndex = 37;
            this.label2.Text = "Size:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 31);
            this.label1.TabIndex = 36;
            this.label1.Text = "Type:";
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
            this.cmb_SearchCategory.Location = new System.Drawing.Point(861, 67);
            this.cmb_SearchCategory.Name = "cmb_SearchCategory";
            this.cmb_SearchCategory.Size = new System.Drawing.Size(196, 33);
            this.cmb_SearchCategory.TabIndex = 35;
            // 
            // cmb_SearchSex
            // 
            this.cmb_SearchSex.AutoCompleteCustomSource.AddRange(new string[] {
            "Boys",
            "Girls",
            "Unisex"});
            this.cmb_SearchSex.FormattingEnabled = true;
            this.cmb_SearchSex.Location = new System.Drawing.Point(580, 67);
            this.cmb_SearchSex.Name = "cmb_SearchSex";
            this.cmb_SearchSex.Size = new System.Drawing.Size(196, 33);
            this.cmb_SearchSex.TabIndex = 34;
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
            this.cmb_SearchSize.Location = new System.Drawing.Point(299, 67);
            this.cmb_SearchSize.Name = "cmb_SearchSize";
            this.cmb_SearchSize.Size = new System.Drawing.Size(196, 33);
            this.cmb_SearchSize.TabIndex = 33;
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
            this.cmb_SearchType.Location = new System.Drawing.Point(18, 67);
            this.cmb_SearchType.Name = "cmb_SearchType";
            this.cmb_SearchType.Size = new System.Drawing.Size(196, 33);
            this.cmb_SearchType.TabIndex = 32;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(18, 156);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 33;
            this.dataGridView1.Size = new System.Drawing.Size(1676, 800);
            this.dataGridView1.TabIndex = 31;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // ManageStock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2534, 1369);
            this.Controls.Add(this.btn_SignIn);
            this.Controls.Add(this.btn_LogOff);
            this.Controls.Add(this.btn_Return);
            this.Controls.Add(this.btn_Delete_Item);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmb_SearchCategory);
            this.Controls.Add(this.cmb_SearchSex);
            this.Controls.Add(this.cmb_SearchSize);
            this.Controls.Add(this.cmb_SearchType);
            this.Controls.Add(this.dataGridView1);
            this.Name = "ManageStock";
            this.Text = "ManageStock";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_SignIn;
        private System.Windows.Forms.Button btn_LogOff;
        private System.Windows.Forms.Button btn_Return;
        private System.Windows.Forms.Button btn_Delete_Item;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmb_SearchCategory;
        private System.Windows.Forms.ComboBox cmb_SearchSex;
        private System.Windows.Forms.ComboBox cmb_SearchSize;
        private System.Windows.Forms.ComboBox cmb_SearchType;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}