namespace NutriFitCoach.Forms.Pages
{
    partial class ClientsPage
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

        #region Component Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtSearch = new TextBox();
            cmbGenderFilter = new ComboBox();
            lblCount = new Label();
            dgvClients = new DataGridView();
            panelEdit = new Panel();
            lblEditTitle = new Label();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblAge = new Label();
            nudAge = new NumericUpDown();
            lblGender = new Label();
            cmbGender = new ComboBox();
            lblHeight = new Label();
            nudHeight = new NumericUpDown();
            lblWeight = new Label();
            nudWeight = new NumericUpDown();
            lblTargetWeight = new Label();
            nudTargetWeight = new NumericUpDown();
            lblStartDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblNotes = new Label();
            rtbNotes = new RichTextBox();
            lblNorm = new Label();
            btnAdd = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            errorProvider1 = new ErrorProvider(components);
            toolTip1 = new ToolTip(components);
            panelEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClients).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTargetWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            //
            // txtSearch
            //
            txtSearch.BackColor = Color.FromArgb(55, 59, 66);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.White;
            txtSearch.Location = new Point(0, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Пошук за ім'ям або прізвищем...";
            txtSearch.Size = new Size(300, 30);
            txtSearch.TextChanged += Filter_Changed;
            //
            // cmbGenderFilter
            //
            cmbGenderFilter.Items.AddRange(new object[] { "Уся стать", "Чоловіча", "Жіноча" });
            cmbGenderFilter.BackColor = Color.FromArgb(55, 59, 66);
            cmbGenderFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenderFilter.FlatStyle = FlatStyle.Flat;
            cmbGenderFilter.Font = new Font("Segoe UI", 10F);
            cmbGenderFilter.ForeColor = Color.White;
            cmbGenderFilter.FormattingEnabled = true;
            cmbGenderFilter.Location = new Point(316, 0);
            cmbGenderFilter.Name = "cmbGenderFilter";
            cmbGenderFilter.Size = new Size(170, 31);
            cmbGenderFilter.SelectedIndexChanged += Filter_Changed;
            //
            // lblCount
            //
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 10F);
            lblCount.ForeColor = Color.FromArgb(180, 185, 190);
            lblCount.Location = new Point(502, 5);
            lblCount.Name = "lblCount";
            lblCount.Text = "Клієнтів: 0";
            //
            // dgvClients
            //
            dgvClients.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvClients.Location = new Point(0, 44);
            dgvClients.Name = "dgvClients";
            dgvClients.Size = new Size(560, 604);
            dgvClients.SelectionChanged += dgvClients_SelectionChanged;
            //
            // panelEdit
            //
            panelEdit.Controls.Add(lblEditTitle);
            panelEdit.Controls.Add(lblFirstName);
            panelEdit.Controls.Add(txtFirstName);
            panelEdit.Controls.Add(lblLastName);
            panelEdit.Controls.Add(txtLastName);
            panelEdit.Controls.Add(lblAge);
            panelEdit.Controls.Add(nudAge);
            panelEdit.Controls.Add(lblGender);
            panelEdit.Controls.Add(cmbGender);
            panelEdit.Controls.Add(lblHeight);
            panelEdit.Controls.Add(nudHeight);
            panelEdit.Controls.Add(lblWeight);
            panelEdit.Controls.Add(nudWeight);
            panelEdit.Controls.Add(lblTargetWeight);
            panelEdit.Controls.Add(nudTargetWeight);
            panelEdit.Controls.Add(lblStartDate);
            panelEdit.Controls.Add(dtpStartDate);
            panelEdit.Controls.Add(lblPhone);
            panelEdit.Controls.Add(txtPhone);
            panelEdit.Controls.Add(lblEmail);
            panelEdit.Controls.Add(txtEmail);
            panelEdit.Controls.Add(lblNotes);
            panelEdit.Controls.Add(rtbNotes);
            panelEdit.Controls.Add(lblNorm);
            panelEdit.Controls.Add(btnAdd);
            panelEdit.Controls.Add(btnSave);
            panelEdit.Controls.Add(btnDelete);
            panelEdit.Controls.Add(btnClear);
            panelEdit.BackColor = Color.FromArgb(42, 45, 50);
            panelEdit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelEdit.Location = new Point(576, 0);
            panelEdit.Name = "panelEdit";
            panelEdit.Size = new Size(416, 648);
            //
            // lblEditTitle
            //
            lblEditTitle.AutoSize = true;
            lblEditTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEditTitle.ForeColor = Color.White;
            lblEditTitle.Location = new Point(16, 12);
            lblEditTitle.Name = "lblEditTitle";
            lblEditTitle.Text = "Картка клієнта";
            //
            // lblFirstName
            //
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 10F);
            lblFirstName.ForeColor = Color.FromArgb(180, 185, 190);
            lblFirstName.Location = new Point(16, 54);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Text = "Ім'я *";
            //
            // txtFirstName
            //
            txtFirstName.BackColor = Color.FromArgb(55, 59, 66);
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Font = new Font("Segoe UI", 10F);
            txtFirstName.ForeColor = Color.White;
            txtFirstName.Location = new Point(150, 50);
            txtFirstName.MaxLength = 50;
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(250, 30);
            //
            // lblLastName
            //
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 10F);
            lblLastName.ForeColor = Color.FromArgb(180, 185, 190);
            lblLastName.Location = new Point(16, 92);
            lblLastName.Name = "lblLastName";
            lblLastName.Text = "Прізвище *";
            //
            // txtLastName
            //
            txtLastName.BackColor = Color.FromArgb(55, 59, 66);
            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Font = new Font("Segoe UI", 10F);
            txtLastName.ForeColor = Color.White;
            txtLastName.Location = new Point(150, 88);
            txtLastName.MaxLength = 50;
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(250, 30);
            //
            // lblAge
            //
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 10F);
            lblAge.ForeColor = Color.FromArgb(180, 185, 190);
            lblAge.Location = new Point(16, 130);
            lblAge.Name = "lblAge";
            lblAge.Text = "Вік *";
            //
            // nudAge
            //
            nudAge.BackColor = Color.FromArgb(55, 59, 66);
            nudAge.BorderStyle = BorderStyle.FixedSingle;
            nudAge.Font = new Font("Segoe UI", 10F);
            nudAge.ForeColor = Color.White;
            nudAge.Location = new Point(150, 126);
            nudAge.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudAge.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            nudAge.Name = "nudAge";
            nudAge.Size = new Size(250, 30);
            nudAge.TextAlign = HorizontalAlignment.Right;
            nudAge.Value = new decimal(new int[] { 30, 0, 0, 0 });
            //
            // lblGender
            //
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 10F);
            lblGender.ForeColor = Color.FromArgb(180, 185, 190);
            lblGender.Location = new Point(16, 168);
            lblGender.Name = "lblGender";
            lblGender.Text = "Стать *";
            //
            // cmbGender
            //
            cmbGender.Items.AddRange(new object[] { "Чоловіча", "Жіноча" });
            cmbGender.BackColor = Color.FromArgb(55, 59, 66);
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FlatStyle = FlatStyle.Flat;
            cmbGender.Font = new Font("Segoe UI", 10F);
            cmbGender.ForeColor = Color.White;
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(150, 164);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(250, 31);
            //
            // lblHeight
            //
            lblHeight.AutoSize = true;
            lblHeight.Font = new Font("Segoe UI", 10F);
            lblHeight.ForeColor = Color.FromArgb(180, 185, 190);
            lblHeight.Location = new Point(16, 206);
            lblHeight.Name = "lblHeight";
            lblHeight.Text = "Зріст, см *";
            //
            // nudHeight
            //
            nudHeight.BackColor = Color.FromArgb(55, 59, 66);
            nudHeight.BorderStyle = BorderStyle.FixedSingle;
            nudHeight.DecimalPlaces = 1;
            nudHeight.Font = new Font("Segoe UI", 10F);
            nudHeight.ForeColor = Color.White;
            nudHeight.Location = new Point(150, 202);
            nudHeight.Maximum = new decimal(new int[] { 250, 0, 0, 0 });
            nudHeight.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudHeight.Name = "nudHeight";
            nudHeight.Size = new Size(250, 30);
            nudHeight.TextAlign = HorizontalAlignment.Right;
            nudHeight.Value = new decimal(new int[] { 170, 0, 0, 0 });
            //
            // lblWeight
            //
            lblWeight.AutoSize = true;
            lblWeight.Font = new Font("Segoe UI", 10F);
            lblWeight.ForeColor = Color.FromArgb(180, 185, 190);
            lblWeight.Location = new Point(16, 244);
            lblWeight.Name = "lblWeight";
            lblWeight.Text = "Вага, кг *";
            //
            // nudWeight
            //
            nudWeight.BackColor = Color.FromArgb(55, 59, 66);
            nudWeight.BorderStyle = BorderStyle.FixedSingle;
            nudWeight.DecimalPlaces = 1;
            nudWeight.Font = new Font("Segoe UI", 10F);
            nudWeight.ForeColor = Color.White;
            nudWeight.Location = new Point(150, 240);
            nudWeight.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudWeight.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            nudWeight.Name = "nudWeight";
            nudWeight.Size = new Size(250, 30);
            nudWeight.TextAlign = HorizontalAlignment.Right;
            nudWeight.Value = new decimal(new int[] { 70, 0, 0, 0 });
            //
            // lblTargetWeight
            //
            lblTargetWeight.AutoSize = true;
            lblTargetWeight.Font = new Font("Segoe UI", 10F);
            lblTargetWeight.ForeColor = Color.FromArgb(180, 185, 190);
            lblTargetWeight.Location = new Point(16, 282);
            lblTargetWeight.Name = "lblTargetWeight";
            lblTargetWeight.Text = "Цільова вага *";
            //
            // nudTargetWeight
            //
            nudTargetWeight.BackColor = Color.FromArgb(55, 59, 66);
            nudTargetWeight.BorderStyle = BorderStyle.FixedSingle;
            nudTargetWeight.DecimalPlaces = 1;
            nudTargetWeight.Font = new Font("Segoe UI", 10F);
            nudTargetWeight.ForeColor = Color.White;
            nudTargetWeight.Location = new Point(150, 278);
            nudTargetWeight.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudTargetWeight.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            nudTargetWeight.Name = "nudTargetWeight";
            nudTargetWeight.Size = new Size(250, 30);
            nudTargetWeight.TextAlign = HorizontalAlignment.Right;
            nudTargetWeight.Value = new decimal(new int[] { 70, 0, 0, 0 });
            //
            // lblStartDate
            //
            lblStartDate.AutoSize = true;
            lblStartDate.Font = new Font("Segoe UI", 10F);
            lblStartDate.ForeColor = Color.FromArgb(180, 185, 190);
            lblStartDate.Location = new Point(16, 320);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Text = "Початок роботи";
            //
            // dtpStartDate
            //
            dtpStartDate.CustomFormat = "dd.MM.yyyy";
            dtpStartDate.Font = new Font("Segoe UI", 10F);
            dtpStartDate.Format = DateTimePickerFormat.Custom;
            dtpStartDate.Location = new Point(150, 316);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(250, 30);
            //
            // lblPhone
            //
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10F);
            lblPhone.ForeColor = Color.FromArgb(180, 185, 190);
            lblPhone.Location = new Point(16, 358);
            lblPhone.Name = "lblPhone";
            lblPhone.Text = "Телефон";
            //
            // txtPhone
            //
            txtPhone.BackColor = Color.FromArgb(55, 59, 66);
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.ForeColor = Color.White;
            txtPhone.Location = new Point(150, 354);
            txtPhone.MaxLength = 20;
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "необов'язково";
            txtPhone.Size = new Size(250, 30);
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F);
            lblEmail.ForeColor = Color.FromArgb(180, 185, 190);
            lblEmail.Location = new Point(16, 396);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Ел. пошта";
            //
            // txtEmail
            //
            txtEmail.BackColor = Color.FromArgb(55, 59, 66);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.ForeColor = Color.White;
            txtEmail.Location = new Point(150, 392);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "необов'язково";
            txtEmail.Size = new Size(250, 30);
            //
            // lblNotes
            //
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Segoe UI", 10F);
            lblNotes.ForeColor = Color.FromArgb(180, 185, 190);
            lblNotes.Location = new Point(16, 434);
            lblNotes.Name = "lblNotes";
            lblNotes.Text = "Коментар";
            //
            // rtbNotes
            //
            rtbNotes.BackColor = Color.FromArgb(55, 59, 66);
            rtbNotes.BorderStyle = BorderStyle.None;
            rtbNotes.Font = new Font("Segoe UI", 10F);
            rtbNotes.ForeColor = Color.White;
            rtbNotes.Location = new Point(150, 430);
            rtbNotes.Name = "rtbNotes";
            rtbNotes.Size = new Size(250, 60);
            rtbNotes.Text = "";
            //
            // lblNorm
            //
            lblNorm.Font = new Font("Segoe UI", 9.5F);
            lblNorm.ForeColor = Color.FromArgb(180, 185, 190);
            lblNorm.Location = new Point(16, 500);
            lblNorm.Name = "lblNorm";
            lblNorm.Size = new Size(384, 40);
            lblNorm.Text = "Норма: не розрахована";
            //
            // btnAdd
            //
            btnAdd.BackColor = Color.FromArgb(46, 204, 113);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(16, 548);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(184, 38);
            btnAdd.Text = "Додати нового";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            //
            // btnSave
            //
            btnSave.BackColor = Color.FromArgb(55, 59, 66);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(216, 548);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(184, 38);
            btnSave.Text = "Зберегти зміни";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            //
            // btnDelete
            //
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(16, 594);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(184, 38);
            btnDelete.Text = "Видалити";
            btnDelete.UseVisualStyleBackColor = false;
            toolTip1.SetToolTip(btnDelete, "Видаляє клієнта разом з його раціонами, тренуваннями та прогресом");
            btnDelete.Click += btnDelete_Click;
            //
            // btnClear
            //
            btnClear.BackColor = Color.FromArgb(55, 59, 66);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(216, 594);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(184, 38);
            btnClear.Text = "Очистити форму";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            //
            // errorProvider1
            //
            errorProvider1.ContainerControl = this;
            //
            // toolTip1
            //
            //
            // ClientsPage
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 32, 36);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.White;
            Name = "ClientsPage";
            Size = new Size(992, 648);
            Controls.Add(txtSearch);
            Controls.Add(cmbGenderFilter);
            Controls.Add(lblCount);
            Controls.Add(dgvClients);
            Controls.Add(panelEdit);
            Load += Page_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClients).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTargetWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            panelEdit.ResumeLayout(false);
            panelEdit.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private ComboBox cmbGenderFilter;
        private Label lblCount;
        private DataGridView dgvClients;
        private Panel panelEdit;
        private Label lblEditTitle;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblAge;
        private NumericUpDown nudAge;
        private Label lblGender;
        private ComboBox cmbGender;
        private Label lblHeight;
        private NumericUpDown nudHeight;
        private Label lblWeight;
        private NumericUpDown nudWeight;
        private Label lblTargetWeight;
        private NumericUpDown nudTargetWeight;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblNotes;
        private RichTextBox rtbNotes;
        private Label lblNorm;
        private Button btnAdd;
        private Button btnSave;
        private Button btnDelete;
        private Button btnClear;
        private ErrorProvider errorProvider1;
        private ToolTip toolTip1;
    }
}
