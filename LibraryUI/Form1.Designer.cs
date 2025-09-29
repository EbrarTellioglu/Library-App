namespace LibraryUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            dgrwBooks = new DataGridView();
            tbxPublisher = new TextBox();
            tbxTitle = new TextBox();
            tbxPublishYear = new TextBox();
            tbxISBN = new TextBox();
            tbxQuantity = new TextBox();
            lblBookTitle = new Label();
            lblPublisher = new Label();
            lblPublishYear = new Label();
            lblIsbn = new Label();
            lblQuantity = new Label();
            gbxAdd = new GroupBox();
            btnUpdate = new Button();
            btnAdd = new Button();
            tbxAuthorName = new TextBox();
            tbxCategoryName = new TextBox();
            lblCategoryName = new Label();
            lblAuthorName = new Label();
            btnRemove = new Button();
            lblRemove = new Label();
            gbxRemove = new GroupBox();
            lblUpdate = new Label();
            ((System.ComponentModel.ISupportInitialize)dgrwBooks).BeginInit();
            gbxAdd.SuspendLayout();
            gbxRemove.SuspendLayout();
            SuspendLayout();
            // 
            // dgrwBooks
            // 
            dgrwBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgrwBooks.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgrwBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgrwBooks.Location = new Point(-1, -2);
            dgrwBooks.Name = "dgrwBooks";
            dgrwBooks.RowHeadersWidth = 51;
            dgrwBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgrwBooks.Size = new Size(906, 172);
            dgrwBooks.TabIndex = 0;
            // 
            // tbxPublisher
            // 
            tbxPublisher.Location = new Point(157, 125);
            tbxPublisher.Name = "tbxPublisher";
            tbxPublisher.Size = new Size(160, 27);
            tbxPublisher.TabIndex = 3;
            // 
            // tbxTitle
            // 
            tbxTitle.Location = new Point(157, 26);
            tbxTitle.Name = "tbxTitle";
            tbxTitle.Size = new Size(160, 27);
            tbxTitle.TabIndex = 4;
            // 
            // tbxPublishYear
            // 
            tbxPublishYear.Location = new Point(157, 158);
            tbxPublishYear.Name = "tbxPublishYear";
            tbxPublishYear.Size = new Size(160, 27);
            tbxPublishYear.TabIndex = 5;
            // 
            // tbxISBN
            // 
            tbxISBN.Location = new Point(157, 191);
            tbxISBN.Name = "tbxISBN";
            tbxISBN.Size = new Size(160, 27);
            tbxISBN.TabIndex = 6;
            // 
            // tbxQuantity
            // 
            tbxQuantity.Location = new Point(157, 224);
            tbxQuantity.Name = "tbxQuantity";
            tbxQuantity.Size = new Size(160, 27);
            tbxQuantity.TabIndex = 7;
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.Location = new Point(44, 33);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(38, 20);
            lblBookTitle.TabIndex = 8;
            lblBookTitle.Text = "Title";
            // 
            // lblPublisher
            // 
            lblPublisher.AutoSize = true;
            lblPublisher.Location = new Point(44, 132);
            lblPublisher.Name = "lblPublisher";
            lblPublisher.Size = new Size(69, 20);
            lblPublisher.TabIndex = 11;
            lblPublisher.Text = "Publisher";
            // 
            // lblPublishYear
            // 
            lblPublishYear.AutoSize = true;
            lblPublishYear.Location = new Point(44, 165);
            lblPublishYear.Name = "lblPublishYear";
            lblPublishYear.Size = new Size(88, 20);
            lblPublishYear.TabIndex = 12;
            lblPublishYear.Text = "Publish Year";
            // 
            // lblIsbn
            // 
            lblIsbn.AutoSize = true;
            lblIsbn.Location = new Point(44, 198);
            lblIsbn.Name = "lblIsbn";
            lblIsbn.Size = new Size(41, 20);
            lblIsbn.TabIndex = 13;
            lblIsbn.Text = "ISBN";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(44, 231);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(65, 20);
            lblQuantity.TabIndex = 14;
            lblQuantity.Text = "Quantity";
            // 
            // gbxAdd
            // 
            gbxAdd.BackColor = Color.Transparent;
            gbxAdd.Controls.Add(btnUpdate);
            gbxAdd.Controls.Add(btnAdd);
            gbxAdd.Controls.Add(tbxTitle);
            gbxAdd.Controls.Add(lblQuantity);
            gbxAdd.Controls.Add(tbxAuthorName);
            gbxAdd.Controls.Add(lblIsbn);
            gbxAdd.Controls.Add(tbxCategoryName);
            gbxAdd.Controls.Add(lblPublishYear);
            gbxAdd.Controls.Add(tbxPublisher);
            gbxAdd.Controls.Add(lblPublisher);
            gbxAdd.Controls.Add(tbxPublishYear);
            gbxAdd.Controls.Add(lblCategoryName);
            gbxAdd.Controls.Add(tbxISBN);
            gbxAdd.Controls.Add(lblAuthorName);
            gbxAdd.Controls.Add(tbxQuantity);
            gbxAdd.Controls.Add(lblBookTitle);
            gbxAdd.ForeColor = SystemColors.ButtonHighlight;
            gbxAdd.Location = new Point(12, 176);
            gbxAdd.Name = "gbxAdd";
            gbxAdd.Size = new Size(364, 317);
            gbxAdd.TabIndex = 15;
            gbxAdd.TabStop = false;
            gbxAdd.Text = "Add or Update";
            // 
            // btnUpdate
            // 
            btnUpdate.ForeColor = SystemColors.ActiveCaptionText;
            btnUpdate.Location = new Point(123, 268);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.ForeColor = SystemColors.ActiveCaptionText;
            btnAdd.Location = new Point(223, 268);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 15;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // tbxAuthorName
            // 
            tbxAuthorName.Location = new Point(157, 59);
            tbxAuthorName.Name = "tbxAuthorName";
            tbxAuthorName.Size = new Size(160, 27);
            tbxAuthorName.TabIndex = 1;
            // 
            // tbxCategoryName
            // 
            tbxCategoryName.Location = new Point(157, 92);
            tbxCategoryName.Name = "tbxCategoryName";
            tbxCategoryName.Size = new Size(160, 27);
            tbxCategoryName.TabIndex = 2;
            // 
            // lblCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(44, 99);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(113, 20);
            lblCategoryName.TabIndex = 10;
            lblCategoryName.Text = "Category Name";
            // 
            // lblAuthorName
            // 
            lblAuthorName.AutoSize = true;
            lblAuthorName.Location = new Point(44, 66);
            lblAuthorName.Name = "lblAuthorName";
            lblAuthorName.Size = new Size(98, 20);
            lblAuthorName.TabIndex = 9;
            lblAuthorName.Text = "Author Name";
            // 
            // btnRemove
            // 
            btnRemove.BackgroundImage = (Image)resources.GetObject("btnRemove.BackgroundImage");
            btnRemove.Location = new Point(268, 46);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(34, 29);
            btnRemove.TabIndex = 16;
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblRemove
            // 
            lblRemove.AutoSize = true;
            lblRemove.Location = new Point(6, 23);
            lblRemove.Name = "lblRemove";
            lblRemove.Size = new Size(285, 20);
            lblRemove.TabIndex = 17;
            lblRemove.Text = "Please select a book then click the button.";
            // 
            // gbxRemove
            // 
            gbxRemove.BackColor = Color.Transparent;
            gbxRemove.Controls.Add(lblRemove);
            gbxRemove.Controls.Add(btnRemove);
            gbxRemove.ForeColor = SystemColors.ButtonHighlight;
            gbxRemove.Location = new Point(410, 176);
            gbxRemove.Name = "gbxRemove";
            gbxRemove.Size = new Size(327, 93);
            gbxRemove.TabIndex = 18;
            gbxRemove.TabStop = false;
            gbxRemove.Text = "Delete";
            // 
            // lblUpdate
            // 
            lblUpdate.AutoSize = true;
            lblUpdate.BackColor = Color.Transparent;
            lblUpdate.ForeColor = SystemColors.ButtonHighlight;
            lblUpdate.Location = new Point(12, 496);
            lblUpdate.Name = "lblUpdate";
            lblUpdate.Size = new Size(351, 20);
            lblUpdate.TabIndex = 19;
            lblUpdate.Text = "Please select a book before click the update button.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(906, 567);
            Controls.Add(lblUpdate);
            Controls.Add(gbxRemove);
            Controls.Add(gbxAdd);
            Controls.Add(dgrwBooks);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgrwBooks).EndInit();
            gbxAdd.ResumeLayout(false);
            gbxAdd.PerformLayout();
            gbxRemove.ResumeLayout(false);
            gbxRemove.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgrwBooks;
        private TextBox tbxPublisher;
        private TextBox tbxTitle;
        private TextBox tbxPublishYear;
        private TextBox tbxISBN;
        private TextBox tbxQuantity;
        private Label lblBookTitle;
        private Label lblPublisher;
        private Label lblPublishYear;
        private Label lblIsbn;
        private Label lblQuantity;
        private GroupBox gbxAdd;
        private Button btnAdd;
        private TextBox tbxAuthorName;
        private TextBox tbxCategoryName;
        private Label lblCategoryName;
        private Label lblAuthorName;
        private Button btnRemove;
        private Button btnUpdate;
        private Label lblRemove;
        private GroupBox gbxRemove;
        private Label lblUpdate;
    }
}
