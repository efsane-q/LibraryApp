namespace LibraryApp.UI
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabBooks = new System.Windows.Forms.TabPage();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.colBookId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBookTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBookAuthorName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBookPublishYear = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblBookTitle = new System.Windows.Forms.Label();
            this.txtBookTitle = new System.Windows.Forms.TextBox();
            this.lblBookAuthor = new System.Windows.Forms.Label();
            this.cmbBookAuthor = new System.Windows.Forms.ComboBox();
            this.lblBookYear = new System.Windows.Forms.Label();
            this.numBookYear = new System.Windows.Forms.NumericUpDown();
            this.btnBookAdd = new System.Windows.Forms.Button();
            this.btnBookUpdate = new System.Windows.Forms.Button();
            this.btnBookDelete = new System.Windows.Forms.Button();
            this.tabAuthors = new System.Windows.Forms.TabPage();
            this.dgvAuthors = new System.Windows.Forms.DataGridView();
            this.colAuthorId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAuthorFirstName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAuthorLastName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblAuthorFirstName = new System.Windows.Forms.Label();
            this.txtAuthorFirstName = new System.Windows.Forms.TextBox();
            this.lblAuthorLastName = new System.Windows.Forms.Label();
            this.txtAuthorLastName = new System.Windows.Forms.TextBox();
            this.btnAuthorAdd = new System.Windows.Forms.Button();
            this.btnAuthorUpdate = new System.Windows.Forms.Button();
            this.btnAuthorDelete = new System.Windows.Forms.Button();
            this.tabMembers = new System.Windows.Forms.TabPage();
            this.dgvMembers = new System.Windows.Forms.DataGridView();
            this.colMemberId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemberFirstName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemberLastName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemberEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemberPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblMemberFirstName = new System.Windows.Forms.Label();
            this.txtMemberFirstName = new System.Windows.Forms.TextBox();
            this.lblMemberLastName = new System.Windows.Forms.Label();
            this.txtMemberLastName = new System.Windows.Forms.TextBox();
            this.lblMemberEmail = new System.Windows.Forms.Label();
            this.txtMemberEmail = new System.Windows.Forms.TextBox();
            this.lblMemberPhone = new System.Windows.Forms.Label();
            this.txtMemberPhone = new System.Windows.Forms.TextBox();
            this.btnMemberAdd = new System.Windows.Forms.Button();
            this.btnMemberUpdate = new System.Windows.Forms.Button();
            this.btnMemberDelete = new System.Windows.Forms.Button();
            this.tabLoans = new System.Windows.Forms.TabPage();
            this.dgvLoans = new System.Windows.Forms.DataGridView();
            this.colLoanId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoanBookTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoanMemberName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoanLoanDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoanReturnDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblLoanBook = new System.Windows.Forms.Label();
            this.cmbLoanBook = new System.Windows.Forms.ComboBox();
            this.lblLoanMember = new System.Windows.Forms.Label();
            this.cmbLoanMember = new System.Windows.Forms.ComboBox();
            this.lblLoanLoanDate = new System.Windows.Forms.Label();
            this.dtpLoanLoanDate = new System.Windows.Forms.DateTimePicker();
            this.lblLoanReturnDate = new System.Windows.Forms.Label();
            this.dtpLoanReturnDate = new System.Windows.Forms.DateTimePicker();
            this.btnLoanAdd = new System.Windows.Forms.Button();
            this.btnLoanUpdate = new System.Windows.Forms.Button();
            this.btnLoanDelete = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabBooks.SuspendLayout();
            this.tabAuthors.SuspendLayout();
            this.tabMembers.SuspendLayout();
            this.tabLoans.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBookYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuthors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabBooks);
            this.tabControl.Controls.Add(this.tabAuthors);
            this.tabControl.Controls.Add(this.tabMembers);
            this.tabControl.Controls.Add(this.tabLoans);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(860, 480);
            this.tabControl.TabIndex = 0;
            // 
            // tabBooks
            // 
            this.tabBooks.Controls.Add(this.dgvBooks);
            this.tabBooks.Controls.Add(this.lblBookTitle);
            this.tabBooks.Controls.Add(this.txtBookTitle);
            this.tabBooks.Controls.Add(this.lblBookAuthor);
            this.tabBooks.Controls.Add(this.cmbBookAuthor);
            this.tabBooks.Controls.Add(this.lblBookYear);
            this.tabBooks.Controls.Add(this.numBookYear);
            this.tabBooks.Controls.Add(this.btnBookAdd);
            this.tabBooks.Controls.Add(this.btnBookUpdate);
            this.tabBooks.Controls.Add(this.btnBookDelete);
            this.tabBooks.Location = new System.Drawing.Point(4, 22);
            this.tabBooks.Name = "tabBooks";
            this.tabBooks.Padding = new System.Windows.Forms.Padding(3);
            this.tabBooks.Size = new System.Drawing.Size(852, 454);
            this.tabBooks.TabIndex = 0;
            this.tabBooks.Text = "Kitablar";
            this.tabBooks.UseVisualStyleBackColor = true;
            // 
            // dgvBooks
            // 
            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.AllowUserToDeleteRows = false;
            this.dgvBooks.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooks.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBookId,
            this.colBookTitle,
            this.colBookAuthorName,
            this.colBookPublishYear});
            this.dgvBooks.Location = new System.Drawing.Point(255, 15);
            this.dgvBooks.MultiSelect = false;
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.RowHeadersVisible = false;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.Size = new System.Drawing.Size(575, 415);
            this.dgvBooks.TabIndex = 20;
            this.dgvBooks.SelectionChanged += new System.EventHandler(this.dgvBooks_SelectionChanged);
            // 
            // colBookId
            // 
            this.colBookId.DataPropertyName = "Id";
            this.colBookId.FillWeight = 30F;
            this.colBookId.HeaderText = "Id";
            this.colBookId.Name = "colBookId";
            this.colBookId.ReadOnly = true;
            // 
            // colBookTitle
            // 
            this.colBookTitle.DataPropertyName = "Title";
            this.colBookTitle.HeaderText = "Ad";
            this.colBookTitle.Name = "colBookTitle";
            this.colBookTitle.ReadOnly = true;
            // 
            // colBookAuthorName
            // 
            this.colBookAuthorName.DataPropertyName = "AuthorName";
            this.colBookAuthorName.HeaderText = "Müəllif";
            this.colBookAuthorName.Name = "colBookAuthorName";
            this.colBookAuthorName.ReadOnly = true;
            // 
            // colBookPublishYear
            // 
            this.colBookPublishYear.DataPropertyName = "PublishYear";
            this.colBookPublishYear.HeaderText = "Nəşr ili";
            this.colBookPublishYear.Name = "colBookPublishYear";
            this.colBookPublishYear.ReadOnly = true;
            // 
            // lblBookTitle
            // 
            this.lblBookTitle.AutoSize = true;
            this.lblBookTitle.Location = new System.Drawing.Point(12, 15);
            this.lblBookTitle.Name = "lblBookTitle";
            this.lblBookTitle.Size = new System.Drawing.Size(60, 13);
            this.lblBookTitle.TabIndex = 30;
            this.lblBookTitle.Text = "Ad";
            // 
            // txtBookTitle
            // 
            this.txtBookTitle.Location = new System.Drawing.Point(15, 33);
            this.txtBookTitle.MaxLength = 200;
            this.txtBookTitle.Name = "txtBookTitle";
            this.txtBookTitle.Size = new System.Drawing.Size(220, 20);
            this.txtBookTitle.TabIndex = 0;
            // 
            // lblBookAuthor
            // 
            this.lblBookAuthor.AutoSize = true;
            this.lblBookAuthor.Location = new System.Drawing.Point(12, 65);
            this.lblBookAuthor.Name = "lblBookAuthor";
            this.lblBookAuthor.Size = new System.Drawing.Size(60, 13);
            this.lblBookAuthor.TabIndex = 31;
            this.lblBookAuthor.Text = "Müəllif";
            // 
            // cmbBookAuthor
            // 
            this.cmbBookAuthor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBookAuthor.Location = new System.Drawing.Point(15, 83);
            this.cmbBookAuthor.Name = "cmbBookAuthor";
            this.cmbBookAuthor.Size = new System.Drawing.Size(220, 20);
            this.cmbBookAuthor.TabIndex = 1;
            // 
            // lblBookYear
            // 
            this.lblBookYear.AutoSize = true;
            this.lblBookYear.Location = new System.Drawing.Point(12, 115);
            this.lblBookYear.Name = "lblBookYear";
            this.lblBookYear.Size = new System.Drawing.Size(60, 13);
            this.lblBookYear.TabIndex = 32;
            this.lblBookYear.Text = "Nəşr ili";
            // 
            // numBookYear
            // 
            this.numBookYear.Location = new System.Drawing.Point(15, 133);
            this.numBookYear.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.numBookYear.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numBookYear.Name = "numBookYear";
            this.numBookYear.Size = new System.Drawing.Size(220, 20);
            this.numBookYear.TabIndex = 2;
            this.numBookYear.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            // 
            // btnBookAdd
            // 
            this.btnBookAdd.Location = new System.Drawing.Point(15, 170);
            this.btnBookAdd.Name = "btnBookAdd";
            this.btnBookAdd.Size = new System.Drawing.Size(70, 28);
            this.btnBookAdd.TabIndex = 3;
            this.btnBookAdd.Text = "Əlavə et";
            this.btnBookAdd.UseVisualStyleBackColor = true;
            this.btnBookAdd.Click += new System.EventHandler(this.btnBookAdd_Click);
            // 
            // btnBookUpdate
            // 
            this.btnBookUpdate.Location = new System.Drawing.Point(90, 170);
            this.btnBookUpdate.Name = "btnBookUpdate";
            this.btnBookUpdate.Size = new System.Drawing.Size(70, 28);
            this.btnBookUpdate.TabIndex = 4;
            this.btnBookUpdate.Text = "Yenilə";
            this.btnBookUpdate.UseVisualStyleBackColor = true;
            this.btnBookUpdate.Click += new System.EventHandler(this.btnBookUpdate_Click);
            // 
            // btnBookDelete
            // 
            this.btnBookDelete.Location = new System.Drawing.Point(165, 170);
            this.btnBookDelete.Name = "btnBookDelete";
            this.btnBookDelete.Size = new System.Drawing.Size(70, 28);
            this.btnBookDelete.TabIndex = 5;
            this.btnBookDelete.Text = "Sil";
            this.btnBookDelete.UseVisualStyleBackColor = true;
            this.btnBookDelete.Click += new System.EventHandler(this.btnBookDelete_Click);
            // 
            // tabAuthors
            // 
            this.tabAuthors.Controls.Add(this.dgvAuthors);
            this.tabAuthors.Controls.Add(this.lblAuthorFirstName);
            this.tabAuthors.Controls.Add(this.txtAuthorFirstName);
            this.tabAuthors.Controls.Add(this.lblAuthorLastName);
            this.tabAuthors.Controls.Add(this.txtAuthorLastName);
            this.tabAuthors.Controls.Add(this.btnAuthorAdd);
            this.tabAuthors.Controls.Add(this.btnAuthorUpdate);
            this.tabAuthors.Controls.Add(this.btnAuthorDelete);
            this.tabAuthors.Location = new System.Drawing.Point(4, 22);
            this.tabAuthors.Name = "tabAuthors";
            this.tabAuthors.Padding = new System.Windows.Forms.Padding(3);
            this.tabAuthors.Size = new System.Drawing.Size(852, 454);
            this.tabAuthors.TabIndex = 1;
            this.tabAuthors.Text = "Müəlliflər";
            this.tabAuthors.UseVisualStyleBackColor = true;
            // 
            // dgvAuthors
            // 
            this.dgvAuthors.AllowUserToAddRows = false;
            this.dgvAuthors.AllowUserToDeleteRows = false;
            this.dgvAuthors.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAuthors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAuthors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuthors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAuthorId,
            this.colAuthorFirstName,
            this.colAuthorLastName});
            this.dgvAuthors.Location = new System.Drawing.Point(255, 15);
            this.dgvAuthors.MultiSelect = false;
            this.dgvAuthors.Name = "dgvAuthors";
            this.dgvAuthors.ReadOnly = true;
            this.dgvAuthors.RowHeadersVisible = false;
            this.dgvAuthors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAuthors.Size = new System.Drawing.Size(575, 415);
            this.dgvAuthors.TabIndex = 20;
            this.dgvAuthors.SelectionChanged += new System.EventHandler(this.dgvAuthors_SelectionChanged);
            // 
            // colAuthorId
            // 
            this.colAuthorId.DataPropertyName = "Id";
            this.colAuthorId.FillWeight = 30F;
            this.colAuthorId.HeaderText = "Id";
            this.colAuthorId.Name = "colAuthorId";
            this.colAuthorId.ReadOnly = true;
            // 
            // colAuthorFirstName
            // 
            this.colAuthorFirstName.DataPropertyName = "FirstName";
            this.colAuthorFirstName.HeaderText = "Ad";
            this.colAuthorFirstName.Name = "colAuthorFirstName";
            this.colAuthorFirstName.ReadOnly = true;
            // 
            // colAuthorLastName
            // 
            this.colAuthorLastName.DataPropertyName = "LastName";
            this.colAuthorLastName.HeaderText = "Soyad";
            this.colAuthorLastName.Name = "colAuthorLastName";
            this.colAuthorLastName.ReadOnly = true;
            // 
            // lblAuthorFirstName
            // 
            this.lblAuthorFirstName.AutoSize = true;
            this.lblAuthorFirstName.Location = new System.Drawing.Point(12, 15);
            this.lblAuthorFirstName.Name = "lblAuthorFirstName";
            this.lblAuthorFirstName.Size = new System.Drawing.Size(60, 13);
            this.lblAuthorFirstName.TabIndex = 30;
            this.lblAuthorFirstName.Text = "Ad";
            // 
            // txtAuthorFirstName
            // 
            this.txtAuthorFirstName.Location = new System.Drawing.Point(15, 33);
            this.txtAuthorFirstName.MaxLength = 50;
            this.txtAuthorFirstName.Name = "txtAuthorFirstName";
            this.txtAuthorFirstName.Size = new System.Drawing.Size(220, 20);
            this.txtAuthorFirstName.TabIndex = 0;
            // 
            // lblAuthorLastName
            // 
            this.lblAuthorLastName.AutoSize = true;
            this.lblAuthorLastName.Location = new System.Drawing.Point(12, 65);
            this.lblAuthorLastName.Name = "lblAuthorLastName";
            this.lblAuthorLastName.Size = new System.Drawing.Size(60, 13);
            this.lblAuthorLastName.TabIndex = 31;
            this.lblAuthorLastName.Text = "Soyad";
            // 
            // txtAuthorLastName
            // 
            this.txtAuthorLastName.Location = new System.Drawing.Point(15, 83);
            this.txtAuthorLastName.MaxLength = 50;
            this.txtAuthorLastName.Name = "txtAuthorLastName";
            this.txtAuthorLastName.Size = new System.Drawing.Size(220, 20);
            this.txtAuthorLastName.TabIndex = 1;
            // 
            // btnAuthorAdd
            // 
            this.btnAuthorAdd.Location = new System.Drawing.Point(15, 120);
            this.btnAuthorAdd.Name = "btnAuthorAdd";
            this.btnAuthorAdd.Size = new System.Drawing.Size(70, 28);
            this.btnAuthorAdd.TabIndex = 2;
            this.btnAuthorAdd.Text = "Əlavə et";
            this.btnAuthorAdd.UseVisualStyleBackColor = true;
            this.btnAuthorAdd.Click += new System.EventHandler(this.btnAuthorAdd_Click);
            // 
            // btnAuthorUpdate
            // 
            this.btnAuthorUpdate.Location = new System.Drawing.Point(90, 120);
            this.btnAuthorUpdate.Name = "btnAuthorUpdate";
            this.btnAuthorUpdate.Size = new System.Drawing.Size(70, 28);
            this.btnAuthorUpdate.TabIndex = 3;
            this.btnAuthorUpdate.Text = "Yenilə";
            this.btnAuthorUpdate.UseVisualStyleBackColor = true;
            this.btnAuthorUpdate.Click += new System.EventHandler(this.btnAuthorUpdate_Click);
            // 
            // btnAuthorDelete
            // 
            this.btnAuthorDelete.Location = new System.Drawing.Point(165, 120);
            this.btnAuthorDelete.Name = "btnAuthorDelete";
            this.btnAuthorDelete.Size = new System.Drawing.Size(70, 28);
            this.btnAuthorDelete.TabIndex = 4;
            this.btnAuthorDelete.Text = "Sil";
            this.btnAuthorDelete.UseVisualStyleBackColor = true;
            this.btnAuthorDelete.Click += new System.EventHandler(this.btnAuthorDelete_Click);
            // 
            // tabMembers
            // 
            this.tabMembers.Controls.Add(this.dgvMembers);
            this.tabMembers.Controls.Add(this.lblMemberFirstName);
            this.tabMembers.Controls.Add(this.txtMemberFirstName);
            this.tabMembers.Controls.Add(this.lblMemberLastName);
            this.tabMembers.Controls.Add(this.txtMemberLastName);
            this.tabMembers.Controls.Add(this.lblMemberEmail);
            this.tabMembers.Controls.Add(this.txtMemberEmail);
            this.tabMembers.Controls.Add(this.lblMemberPhone);
            this.tabMembers.Controls.Add(this.txtMemberPhone);
            this.tabMembers.Controls.Add(this.btnMemberAdd);
            this.tabMembers.Controls.Add(this.btnMemberUpdate);
            this.tabMembers.Controls.Add(this.btnMemberDelete);
            this.tabMembers.Location = new System.Drawing.Point(4, 22);
            this.tabMembers.Name = "tabMembers";
            this.tabMembers.Padding = new System.Windows.Forms.Padding(3);
            this.tabMembers.Size = new System.Drawing.Size(852, 454);
            this.tabMembers.TabIndex = 2;
            this.tabMembers.Text = "Üzvlər";
            this.tabMembers.UseVisualStyleBackColor = true;
            // 
            // dgvMembers
            // 
            this.dgvMembers.AllowUserToAddRows = false;
            this.dgvMembers.AllowUserToDeleteRows = false;
            this.dgvMembers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMembers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMembers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMembers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMemberId,
            this.colMemberFirstName,
            this.colMemberLastName,
            this.colMemberEmail,
            this.colMemberPhone});
            this.dgvMembers.Location = new System.Drawing.Point(255, 15);
            this.dgvMembers.MultiSelect = false;
            this.dgvMembers.Name = "dgvMembers";
            this.dgvMembers.ReadOnly = true;
            this.dgvMembers.RowHeadersVisible = false;
            this.dgvMembers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMembers.Size = new System.Drawing.Size(575, 415);
            this.dgvMembers.TabIndex = 20;
            this.dgvMembers.SelectionChanged += new System.EventHandler(this.dgvMembers_SelectionChanged);
            // 
            // colMemberId
            // 
            this.colMemberId.DataPropertyName = "Id";
            this.colMemberId.FillWeight = 30F;
            this.colMemberId.HeaderText = "Id";
            this.colMemberId.Name = "colMemberId";
            this.colMemberId.ReadOnly = true;
            // 
            // colMemberFirstName
            // 
            this.colMemberFirstName.DataPropertyName = "FirstName";
            this.colMemberFirstName.HeaderText = "Ad";
            this.colMemberFirstName.Name = "colMemberFirstName";
            this.colMemberFirstName.ReadOnly = true;
            // 
            // colMemberLastName
            // 
            this.colMemberLastName.DataPropertyName = "LastName";
            this.colMemberLastName.HeaderText = "Soyad";
            this.colMemberLastName.Name = "colMemberLastName";
            this.colMemberLastName.ReadOnly = true;
            // 
            // colMemberEmail
            // 
            this.colMemberEmail.DataPropertyName = "Email";
            this.colMemberEmail.HeaderText = "Email";
            this.colMemberEmail.Name = "colMemberEmail";
            this.colMemberEmail.ReadOnly = true;
            // 
            // colMemberPhone
            // 
            this.colMemberPhone.DataPropertyName = "Phone";
            this.colMemberPhone.HeaderText = "Telefon";
            this.colMemberPhone.Name = "colMemberPhone";
            this.colMemberPhone.ReadOnly = true;
            // 
            // lblMemberFirstName
            // 
            this.lblMemberFirstName.AutoSize = true;
            this.lblMemberFirstName.Location = new System.Drawing.Point(12, 15);
            this.lblMemberFirstName.Name = "lblMemberFirstName";
            this.lblMemberFirstName.Size = new System.Drawing.Size(60, 13);
            this.lblMemberFirstName.TabIndex = 30;
            this.lblMemberFirstName.Text = "Ad";
            // 
            // txtMemberFirstName
            // 
            this.txtMemberFirstName.Location = new System.Drawing.Point(15, 33);
            this.txtMemberFirstName.MaxLength = 50;
            this.txtMemberFirstName.Name = "txtMemberFirstName";
            this.txtMemberFirstName.Size = new System.Drawing.Size(220, 20);
            this.txtMemberFirstName.TabIndex = 0;
            // 
            // lblMemberLastName
            // 
            this.lblMemberLastName.AutoSize = true;
            this.lblMemberLastName.Location = new System.Drawing.Point(12, 65);
            this.lblMemberLastName.Name = "lblMemberLastName";
            this.lblMemberLastName.Size = new System.Drawing.Size(60, 13);
            this.lblMemberLastName.TabIndex = 31;
            this.lblMemberLastName.Text = "Soyad";
            // 
            // txtMemberLastName
            // 
            this.txtMemberLastName.Location = new System.Drawing.Point(15, 83);
            this.txtMemberLastName.MaxLength = 50;
            this.txtMemberLastName.Name = "txtMemberLastName";
            this.txtMemberLastName.Size = new System.Drawing.Size(220, 20);
            this.txtMemberLastName.TabIndex = 1;
            // 
            // lblMemberEmail
            // 
            this.lblMemberEmail.AutoSize = true;
            this.lblMemberEmail.Location = new System.Drawing.Point(12, 115);
            this.lblMemberEmail.Name = "lblMemberEmail";
            this.lblMemberEmail.Size = new System.Drawing.Size(60, 13);
            this.lblMemberEmail.TabIndex = 32;
            this.lblMemberEmail.Text = "Email";
            // 
            // txtMemberEmail
            // 
            this.txtMemberEmail.Location = new System.Drawing.Point(15, 133);
            this.txtMemberEmail.MaxLength = 100;
            this.txtMemberEmail.Name = "txtMemberEmail";
            this.txtMemberEmail.Size = new System.Drawing.Size(220, 20);
            this.txtMemberEmail.TabIndex = 2;
            // 
            // lblMemberPhone
            // 
            this.lblMemberPhone.AutoSize = true;
            this.lblMemberPhone.Location = new System.Drawing.Point(12, 165);
            this.lblMemberPhone.Name = "lblMemberPhone";
            this.lblMemberPhone.Size = new System.Drawing.Size(60, 13);
            this.lblMemberPhone.TabIndex = 33;
            this.lblMemberPhone.Text = "Telefon";
            // 
            // txtMemberPhone
            // 
            this.txtMemberPhone.Location = new System.Drawing.Point(15, 183);
            this.txtMemberPhone.MaxLength = 20;
            this.txtMemberPhone.Name = "txtMemberPhone";
            this.txtMemberPhone.Size = new System.Drawing.Size(220, 20);
            this.txtMemberPhone.TabIndex = 3;
            // 
            // btnMemberAdd
            // 
            this.btnMemberAdd.Location = new System.Drawing.Point(15, 220);
            this.btnMemberAdd.Name = "btnMemberAdd";
            this.btnMemberAdd.Size = new System.Drawing.Size(70, 28);
            this.btnMemberAdd.TabIndex = 4;
            this.btnMemberAdd.Text = "Əlavə et";
            this.btnMemberAdd.UseVisualStyleBackColor = true;
            this.btnMemberAdd.Click += new System.EventHandler(this.btnMemberAdd_Click);
            // 
            // btnMemberUpdate
            // 
            this.btnMemberUpdate.Location = new System.Drawing.Point(90, 220);
            this.btnMemberUpdate.Name = "btnMemberUpdate";
            this.btnMemberUpdate.Size = new System.Drawing.Size(70, 28);
            this.btnMemberUpdate.TabIndex = 5;
            this.btnMemberUpdate.Text = "Yenilə";
            this.btnMemberUpdate.UseVisualStyleBackColor = true;
            this.btnMemberUpdate.Click += new System.EventHandler(this.btnMemberUpdate_Click);
            // 
            // btnMemberDelete
            // 
            this.btnMemberDelete.Location = new System.Drawing.Point(165, 220);
            this.btnMemberDelete.Name = "btnMemberDelete";
            this.btnMemberDelete.Size = new System.Drawing.Size(70, 28);
            this.btnMemberDelete.TabIndex = 6;
            this.btnMemberDelete.Text = "Sil";
            this.btnMemberDelete.UseVisualStyleBackColor = true;
            this.btnMemberDelete.Click += new System.EventHandler(this.btnMemberDelete_Click);
            // 
            // tabLoans
            // 
            this.tabLoans.Controls.Add(this.dgvLoans);
            this.tabLoans.Controls.Add(this.lblLoanBook);
            this.tabLoans.Controls.Add(this.cmbLoanBook);
            this.tabLoans.Controls.Add(this.lblLoanMember);
            this.tabLoans.Controls.Add(this.cmbLoanMember);
            this.tabLoans.Controls.Add(this.lblLoanLoanDate);
            this.tabLoans.Controls.Add(this.dtpLoanLoanDate);
            this.tabLoans.Controls.Add(this.lblLoanReturnDate);
            this.tabLoans.Controls.Add(this.dtpLoanReturnDate);
            this.tabLoans.Controls.Add(this.btnLoanAdd);
            this.tabLoans.Controls.Add(this.btnLoanUpdate);
            this.tabLoans.Controls.Add(this.btnLoanDelete);
            this.tabLoans.Location = new System.Drawing.Point(4, 22);
            this.tabLoans.Name = "tabLoans";
            this.tabLoans.Padding = new System.Windows.Forms.Padding(3);
            this.tabLoans.Size = new System.Drawing.Size(852, 454);
            this.tabLoans.TabIndex = 3;
            this.tabLoans.Text = "İcarələr";
            this.tabLoans.UseVisualStyleBackColor = true;
            // 
            // dgvLoans
            // 
            this.dgvLoans.AllowUserToAddRows = false;
            this.dgvLoans.AllowUserToDeleteRows = false;
            this.dgvLoans.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoans.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLoanId,
            this.colLoanBookTitle,
            this.colLoanMemberName,
            this.colLoanLoanDate,
            this.colLoanReturnDate});
            this.dgvLoans.Location = new System.Drawing.Point(255, 15);
            this.dgvLoans.MultiSelect = false;
            this.dgvLoans.Name = "dgvLoans";
            this.dgvLoans.ReadOnly = true;
            this.dgvLoans.RowHeadersVisible = false;
            this.dgvLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoans.Size = new System.Drawing.Size(575, 415);
            this.dgvLoans.TabIndex = 20;
            this.dgvLoans.SelectionChanged += new System.EventHandler(this.dgvLoans_SelectionChanged);
            // 
            // colLoanId
            // 
            this.colLoanId.DataPropertyName = "Id";
            this.colLoanId.FillWeight = 30F;
            this.colLoanId.HeaderText = "Id";
            this.colLoanId.Name = "colLoanId";
            this.colLoanId.ReadOnly = true;
            // 
            // colLoanBookTitle
            // 
            this.colLoanBookTitle.DataPropertyName = "BookTitle";
            this.colLoanBookTitle.HeaderText = "Kitab";
            this.colLoanBookTitle.Name = "colLoanBookTitle";
            this.colLoanBookTitle.ReadOnly = true;
            // 
            // colLoanMemberName
            // 
            this.colLoanMemberName.DataPropertyName = "MemberName";
            this.colLoanMemberName.HeaderText = "Üzv";
            this.colLoanMemberName.Name = "colLoanMemberName";
            this.colLoanMemberName.ReadOnly = true;
            // 
            // colLoanLoanDate
            // 
            this.colLoanLoanDate.DataPropertyName = "LoanDate";
            this.colLoanLoanDate.HeaderText = "Götürmə tarixi";
            this.colLoanLoanDate.Name = "colLoanLoanDate";
            this.colLoanLoanDate.ReadOnly = true;
            // 
            // colLoanReturnDate
            // 
            this.colLoanReturnDate.DataPropertyName = "ReturnDate";
            this.colLoanReturnDate.HeaderText = "Qaytarma tarixi";
            this.colLoanReturnDate.Name = "colLoanReturnDate";
            this.colLoanReturnDate.ReadOnly = true;
            // 
            // lblLoanBook
            // 
            this.lblLoanBook.AutoSize = true;
            this.lblLoanBook.Location = new System.Drawing.Point(12, 15);
            this.lblLoanBook.Name = "lblLoanBook";
            this.lblLoanBook.Size = new System.Drawing.Size(60, 13);
            this.lblLoanBook.TabIndex = 30;
            this.lblLoanBook.Text = "Kitab";
            // 
            // cmbLoanBook
            // 
            this.cmbLoanBook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanBook.Location = new System.Drawing.Point(15, 33);
            this.cmbLoanBook.Name = "cmbLoanBook";
            this.cmbLoanBook.Size = new System.Drawing.Size(220, 20);
            this.cmbLoanBook.TabIndex = 0;
            // 
            // lblLoanMember
            // 
            this.lblLoanMember.AutoSize = true;
            this.lblLoanMember.Location = new System.Drawing.Point(12, 65);
            this.lblLoanMember.Name = "lblLoanMember";
            this.lblLoanMember.Size = new System.Drawing.Size(60, 13);
            this.lblLoanMember.TabIndex = 31;
            this.lblLoanMember.Text = "Üzv";
            // 
            // cmbLoanMember
            // 
            this.cmbLoanMember.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanMember.Location = new System.Drawing.Point(15, 83);
            this.cmbLoanMember.Name = "cmbLoanMember";
            this.cmbLoanMember.Size = new System.Drawing.Size(220, 20);
            this.cmbLoanMember.TabIndex = 1;
            // 
            // lblLoanLoanDate
            // 
            this.lblLoanLoanDate.AutoSize = true;
            this.lblLoanLoanDate.Location = new System.Drawing.Point(12, 115);
            this.lblLoanLoanDate.Name = "lblLoanLoanDate";
            this.lblLoanLoanDate.Size = new System.Drawing.Size(60, 13);
            this.lblLoanLoanDate.TabIndex = 32;
            this.lblLoanLoanDate.Text = "Götürmə tarixi";
            // 
            // dtpLoanLoanDate
            // 
            this.dtpLoanLoanDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLoanLoanDate.Location = new System.Drawing.Point(15, 133);
            this.dtpLoanLoanDate.Name = "dtpLoanLoanDate";
            this.dtpLoanLoanDate.Size = new System.Drawing.Size(220, 20);
            this.dtpLoanLoanDate.TabIndex = 2;
            // 
            // lblLoanReturnDate
            // 
            this.lblLoanReturnDate.AutoSize = true;
            this.lblLoanReturnDate.Location = new System.Drawing.Point(12, 165);
            this.lblLoanReturnDate.Name = "lblLoanReturnDate";
            this.lblLoanReturnDate.Size = new System.Drawing.Size(60, 13);
            this.lblLoanReturnDate.TabIndex = 33;
            this.lblLoanReturnDate.Text = "Qaytarma tarixi";
            // 
            // dtpLoanReturnDate
            // 
            this.dtpLoanReturnDate.Checked = false;
            this.dtpLoanReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLoanReturnDate.Location = new System.Drawing.Point(15, 183);
            this.dtpLoanReturnDate.Name = "dtpLoanReturnDate";
            this.dtpLoanReturnDate.ShowCheckBox = true;
            this.dtpLoanReturnDate.Size = new System.Drawing.Size(220, 20);
            this.dtpLoanReturnDate.TabIndex = 3;
            // 
            // btnLoanAdd
            // 
            this.btnLoanAdd.Location = new System.Drawing.Point(15, 220);
            this.btnLoanAdd.Name = "btnLoanAdd";
            this.btnLoanAdd.Size = new System.Drawing.Size(70, 28);
            this.btnLoanAdd.TabIndex = 4;
            this.btnLoanAdd.Text = "Əlavə et";
            this.btnLoanAdd.UseVisualStyleBackColor = true;
            this.btnLoanAdd.Click += new System.EventHandler(this.btnLoanAdd_Click);
            // 
            // btnLoanUpdate
            // 
            this.btnLoanUpdate.Location = new System.Drawing.Point(90, 220);
            this.btnLoanUpdate.Name = "btnLoanUpdate";
            this.btnLoanUpdate.Size = new System.Drawing.Size(70, 28);
            this.btnLoanUpdate.TabIndex = 5;
            this.btnLoanUpdate.Text = "Yenilə";
            this.btnLoanUpdate.UseVisualStyleBackColor = true;
            this.btnLoanUpdate.Click += new System.EventHandler(this.btnLoanUpdate_Click);
            // 
            // btnLoanDelete
            // 
            this.btnLoanDelete.Location = new System.Drawing.Point(165, 220);
            this.btnLoanDelete.Name = "btnLoanDelete";
            this.btnLoanDelete.Size = new System.Drawing.Size(70, 28);
            this.btnLoanDelete.TabIndex = 6;
            this.btnLoanDelete.Text = "Sil";
            this.btnLoanDelete.UseVisualStyleBackColor = true;
            this.btnLoanDelete.Click += new System.EventHandler(this.btnLoanDelete_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 480);
            this.Controls.Add(this.tabControl);
            this.MinimumSize = new System.Drawing.Size(700, 420);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kitabxana";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControl.ResumeLayout(false);
            this.tabBooks.ResumeLayout(false);
            this.tabBooks.PerformLayout();
            this.tabAuthors.ResumeLayout(false);
            this.tabAuthors.PerformLayout();
            this.tabMembers.ResumeLayout(false);
            this.tabMembers.PerformLayout();
            this.tabLoans.ResumeLayout(false);
            this.tabLoans.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBookYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuthors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabBooks;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBookId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBookTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBookAuthorName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBookPublishYear;
        private System.Windows.Forms.Label lblBookTitle;
        private System.Windows.Forms.TextBox txtBookTitle;
        private System.Windows.Forms.Label lblBookAuthor;
        private System.Windows.Forms.ComboBox cmbBookAuthor;
        private System.Windows.Forms.Label lblBookYear;
        private System.Windows.Forms.NumericUpDown numBookYear;
        private System.Windows.Forms.Button btnBookAdd;
        private System.Windows.Forms.Button btnBookUpdate;
        private System.Windows.Forms.Button btnBookDelete;
        private System.Windows.Forms.TabPage tabAuthors;
        private System.Windows.Forms.DataGridView dgvAuthors;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAuthorId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAuthorFirstName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAuthorLastName;
        private System.Windows.Forms.Label lblAuthorFirstName;
        private System.Windows.Forms.TextBox txtAuthorFirstName;
        private System.Windows.Forms.Label lblAuthorLastName;
        private System.Windows.Forms.TextBox txtAuthorLastName;
        private System.Windows.Forms.Button btnAuthorAdd;
        private System.Windows.Forms.Button btnAuthorUpdate;
        private System.Windows.Forms.Button btnAuthorDelete;
        private System.Windows.Forms.TabPage tabMembers;
        private System.Windows.Forms.DataGridView dgvMembers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemberId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemberFirstName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemberLastName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemberEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemberPhone;
        private System.Windows.Forms.Label lblMemberFirstName;
        private System.Windows.Forms.TextBox txtMemberFirstName;
        private System.Windows.Forms.Label lblMemberLastName;
        private System.Windows.Forms.TextBox txtMemberLastName;
        private System.Windows.Forms.Label lblMemberEmail;
        private System.Windows.Forms.TextBox txtMemberEmail;
        private System.Windows.Forms.Label lblMemberPhone;
        private System.Windows.Forms.TextBox txtMemberPhone;
        private System.Windows.Forms.Button btnMemberAdd;
        private System.Windows.Forms.Button btnMemberUpdate;
        private System.Windows.Forms.Button btnMemberDelete;
        private System.Windows.Forms.TabPage tabLoans;
        private System.Windows.Forms.DataGridView dgvLoans;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanBookTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanMemberName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanLoanDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanReturnDate;
        private System.Windows.Forms.Label lblLoanBook;
        private System.Windows.Forms.ComboBox cmbLoanBook;
        private System.Windows.Forms.Label lblLoanMember;
        private System.Windows.Forms.ComboBox cmbLoanMember;
        private System.Windows.Forms.Label lblLoanLoanDate;
        private System.Windows.Forms.DateTimePicker dtpLoanLoanDate;
        private System.Windows.Forms.Label lblLoanReturnDate;
        private System.Windows.Forms.DateTimePicker dtpLoanReturnDate;
        private System.Windows.Forms.Button btnLoanAdd;
        private System.Windows.Forms.Button btnLoanUpdate;
        private System.Windows.Forms.Button btnLoanDelete;
    }
}
