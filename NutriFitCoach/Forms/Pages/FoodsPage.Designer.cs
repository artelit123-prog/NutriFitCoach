namespace NutriFitCoach.Forms.Pages
{
    partial class FoodsPage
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
            cmbCategoryFilter = new ComboBox();
            cmbSort = new ComboBox();
            dgvFoods = new DataGridView();
            panelEdit = new Panel();
            lblEditTitle = new Label();
            lblName = new Label();
            txtName = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblCalories = new Label();
            nudCalories = new NumericUpDown();
            lblProtein = new Label();
            nudProtein = new NumericUpDown();
            lblFat = new Label();
            nudFat = new NumericUpDown();
            lblCarbs = new Label();
            nudCarbs = new NumericUpDown();
            lblNutrition = new Label();
            btnAdd = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            errorProvider1 = new ErrorProvider(components);
            toolTip1 = new ToolTip(components);
            panelEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFoods).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCalories).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudProtein).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCarbs).BeginInit();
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
            txtSearch.PlaceholderText = "Пошук продукту...";
            txtSearch.Size = new Size(250, 30);
            txtSearch.TextChanged += Filter_Changed;
            //
            // cmbCategoryFilter
            //
            cmbCategoryFilter.Items.AddRange(new object[] { "Усі категорії", "М'ясо", "Риба", "Молочні продукти", "Овочі", "Фрукти", "Крупи", "Горіхи", "Напої", "Інше" });
            cmbCategoryFilter.BackColor = Color.FromArgb(55, 59, 66);
            cmbCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoryFilter.FlatStyle = FlatStyle.Flat;
            cmbCategoryFilter.Font = new Font("Segoe UI", 10F);
            cmbCategoryFilter.ForeColor = Color.White;
            cmbCategoryFilter.FormattingEnabled = true;
            cmbCategoryFilter.Location = new Point(266, 0);
            cmbCategoryFilter.Name = "cmbCategoryFilter";
            cmbCategoryFilter.Size = new Size(190, 31);
            cmbCategoryFilter.SelectedIndexChanged += Filter_Changed;
            //
            // cmbSort
            //
            cmbSort.Items.AddRange(new object[] { "За назвою", "Калорійність ↑", "Калорійність ↓", "Білки ↓" });
            cmbSort.BackColor = Color.FromArgb(55, 59, 66);
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.FlatStyle = FlatStyle.Flat;
            cmbSort.Font = new Font("Segoe UI", 10F);
            cmbSort.ForeColor = Color.White;
            cmbSort.FormattingEnabled = true;
            cmbSort.Location = new Point(472, 0);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(188, 31);
            cmbSort.SelectedIndexChanged += Filter_Changed;
            //
            // dgvFoods
            //
            dgvFoods.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvFoods.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvFoods.Location = new Point(0, 44);
            dgvFoods.Name = "dgvFoods";
            dgvFoods.Size = new Size(660, 604);
            dgvFoods.SelectionChanged += dgvFoods_SelectionChanged;
            //
            // panelEdit
            //
            panelEdit.Controls.Add(lblEditTitle);
            panelEdit.Controls.Add(lblName);
            panelEdit.Controls.Add(txtName);
            panelEdit.Controls.Add(lblCategory);
            panelEdit.Controls.Add(cmbCategory);
            panelEdit.Controls.Add(lblCalories);
            panelEdit.Controls.Add(nudCalories);
            panelEdit.Controls.Add(lblProtein);
            panelEdit.Controls.Add(nudProtein);
            panelEdit.Controls.Add(lblFat);
            panelEdit.Controls.Add(nudFat);
            panelEdit.Controls.Add(lblCarbs);
            panelEdit.Controls.Add(nudCarbs);
            panelEdit.Controls.Add(lblNutrition);
            panelEdit.Controls.Add(btnAdd);
            panelEdit.Controls.Add(btnSave);
            panelEdit.Controls.Add(btnDelete);
            panelEdit.Controls.Add(btnClear);
            panelEdit.BackColor = Color.FromArgb(42, 45, 50);
            panelEdit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelEdit.Location = new Point(676, 0);
            panelEdit.Name = "panelEdit";
            panelEdit.Size = new Size(316, 648);
            //
            // lblEditTitle
            //
            lblEditTitle.AutoSize = true;
            lblEditTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEditTitle.ForeColor = Color.White;
            lblEditTitle.Location = new Point(16, 12);
            lblEditTitle.Name = "lblEditTitle";
            lblEditTitle.Text = "Продукт (значення на 100 г)";
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F);
            lblName.ForeColor = Color.FromArgb(180, 185, 190);
            lblName.Location = new Point(16, 50);
            lblName.Name = "lblName";
            lblName.Text = "Назва *";
            //
            // txtName
            //
            txtName.BackColor = Color.FromArgb(55, 59, 66);
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.ForeColor = Color.White;
            txtName.Location = new Point(16, 74);
            txtName.MaxLength = 100;
            txtName.Name = "txtName";
            txtName.Size = new Size(284, 30);
            //
            // lblCategory
            //
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 10F);
            lblCategory.ForeColor = Color.FromArgb(180, 185, 190);
            lblCategory.Location = new Point(16, 112);
            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Категорія *";
            //
            // cmbCategory
            //
            cmbCategory.Items.AddRange(new object[] { "М'ясо", "Риба", "Молочні продукти", "Овочі", "Фрукти", "Крупи", "Горіхи", "Напої", "Інше" });
            cmbCategory.BackColor = Color.FromArgb(55, 59, 66);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.Font = new Font("Segoe UI", 10F);
            cmbCategory.ForeColor = Color.White;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(16, 136);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(284, 31);
            //
            // lblCalories
            //
            lblCalories.AutoSize = true;
            lblCalories.Font = new Font("Segoe UI", 10F);
            lblCalories.ForeColor = Color.FromArgb(180, 185, 190);
            lblCalories.Location = new Point(16, 174);
            lblCalories.Name = "lblCalories";
            lblCalories.Text = "Калорійність, ккал";
            //
            // nudCalories
            //
            nudCalories.BackColor = Color.FromArgb(55, 59, 66);
            nudCalories.BorderStyle = BorderStyle.FixedSingle;
            nudCalories.DecimalPlaces = 1;
            nudCalories.Font = new Font("Segoe UI", 10F);
            nudCalories.ForeColor = Color.White;
            nudCalories.Location = new Point(16, 198);
            nudCalories.Maximum = new decimal(new int[] { 900, 0, 0, 0 });
            nudCalories.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudCalories.Name = "nudCalories";
            nudCalories.Size = new Size(284, 30);
            nudCalories.TextAlign = HorizontalAlignment.Right;
            nudCalories.Value = new decimal(new int[] { 0, 0, 0, 0 });
            //
            // lblProtein
            //
            lblProtein.AutoSize = true;
            lblProtein.Font = new Font("Segoe UI", 10F);
            lblProtein.ForeColor = Color.FromArgb(180, 185, 190);
            lblProtein.Location = new Point(16, 236);
            lblProtein.Name = "lblProtein";
            lblProtein.Text = "Білки, г";
            //
            // nudProtein
            //
            nudProtein.BackColor = Color.FromArgb(55, 59, 66);
            nudProtein.BorderStyle = BorderStyle.FixedSingle;
            nudProtein.DecimalPlaces = 1;
            nudProtein.Font = new Font("Segoe UI", 10F);
            nudProtein.ForeColor = Color.White;
            nudProtein.Location = new Point(16, 260);
            nudProtein.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudProtein.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudProtein.Name = "nudProtein";
            nudProtein.Size = new Size(134, 30);
            nudProtein.TextAlign = HorizontalAlignment.Right;
            nudProtein.Value = new decimal(new int[] { 0, 0, 0, 0 });
            //
            // lblFat
            //
            lblFat.AutoSize = true;
            lblFat.Font = new Font("Segoe UI", 10F);
            lblFat.ForeColor = Color.FromArgb(180, 185, 190);
            lblFat.Location = new Point(166, 236);
            lblFat.Name = "lblFat";
            lblFat.Text = "Жири, г";
            //
            // nudFat
            //
            nudFat.BackColor = Color.FromArgb(55, 59, 66);
            nudFat.BorderStyle = BorderStyle.FixedSingle;
            nudFat.DecimalPlaces = 1;
            nudFat.Font = new Font("Segoe UI", 10F);
            nudFat.ForeColor = Color.White;
            nudFat.Location = new Point(166, 260);
            nudFat.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudFat.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudFat.Name = "nudFat";
            nudFat.Size = new Size(134, 30);
            nudFat.TextAlign = HorizontalAlignment.Right;
            nudFat.Value = new decimal(new int[] { 0, 0, 0, 0 });
            //
            // lblCarbs
            //
            lblCarbs.AutoSize = true;
            lblCarbs.Font = new Font("Segoe UI", 10F);
            lblCarbs.ForeColor = Color.FromArgb(180, 185, 190);
            lblCarbs.Location = new Point(16, 298);
            lblCarbs.Name = "lblCarbs";
            lblCarbs.Text = "Вуглеводи, г";
            //
            // nudCarbs
            //
            nudCarbs.BackColor = Color.FromArgb(55, 59, 66);
            nudCarbs.BorderStyle = BorderStyle.FixedSingle;
            nudCarbs.DecimalPlaces = 1;
            nudCarbs.Font = new Font("Segoe UI", 10F);
            nudCarbs.ForeColor = Color.White;
            nudCarbs.Location = new Point(16, 322);
            nudCarbs.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudCarbs.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudCarbs.Name = "nudCarbs";
            nudCarbs.Size = new Size(134, 30);
            nudCarbs.TextAlign = HorizontalAlignment.Right;
            nudCarbs.Value = new decimal(new int[] { 0, 0, 0, 0 });
            //
            // lblNutrition
            //
            lblNutrition.Font = new Font("Segoe UI", 9.5F);
            lblNutrition.ForeColor = Color.FromArgb(180, 185, 190);
            lblNutrition.Location = new Point(16, 370);
            lblNutrition.Name = "lblNutrition";
            lblNutrition.Size = new Size(284, 90);
            lblNutrition.Text = "Оберіть продукт у таблиці, щоб побачити його харчову цінність.";
            //
            // btnAdd
            //
            btnAdd.BackColor = Color.FromArgb(46, 204, 113);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(16, 470);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(134, 38);
            btnAdd.Text = "Додати";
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
            btnSave.Location = new Point(166, 470);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(134, 38);
            btnSave.Text = "Зберегти";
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
            btnDelete.Location = new Point(16, 518);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(134, 38);
            btnDelete.Text = "Видалити";
            btnDelete.UseVisualStyleBackColor = false;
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
            btnClear.Location = new Point(166, 518);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(134, 38);
            btnClear.Text = "Очистити";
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
            // FoodsPage
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 32, 36);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.White;
            Name = "FoodsPage";
            Size = new Size(992, 648);
            Controls.Add(txtSearch);
            Controls.Add(cmbCategoryFilter);
            Controls.Add(cmbSort);
            Controls.Add(dgvFoods);
            Controls.Add(panelEdit);
            Load += Page_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFoods).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCalories).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudProtein).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFat).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCarbs).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            panelEdit.ResumeLayout(false);
            panelEdit.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private ComboBox cmbCategoryFilter;
        private ComboBox cmbSort;
        private DataGridView dgvFoods;
        private Panel panelEdit;
        private Label lblEditTitle;
        private Label lblName;
        private TextBox txtName;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblCalories;
        private NumericUpDown nudCalories;
        private Label lblProtein;
        private NumericUpDown nudProtein;
        private Label lblFat;
        private NumericUpDown nudFat;
        private Label lblCarbs;
        private NumericUpDown nudCarbs;
        private Label lblNutrition;
        private Button btnAdd;
        private Button btnSave;
        private Button btnDelete;
        private Button btnClear;
        private ErrorProvider errorProvider1;
        private ToolTip toolTip1;
    }
}
