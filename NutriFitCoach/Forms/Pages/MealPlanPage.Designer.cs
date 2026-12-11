namespace NutriFitCoach.Forms.Pages
{
    partial class MealPlanPage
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
            lblClient = new Label();
            cmbClient = new ComboBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblDayName = new Label();
            lblNorm = new Label();
            panelAdd = new Panel();
            lblAddTitle = new Label();
            lblMealType = new Label();
            cmbMealType = new ComboBox();
            lblFoodSearch = new Label();
            txtFoodSearch = new TextBox();
            lblFood = new Label();
            cmbFood = new ComboBox();
            lblGrams = new Label();
            nudGrams = new NumericUpDown();
            btnAdd = new Button();
            btnUpdateGrams = new Button();
            btnDelete = new Button();
            lblHint = new Label();
            dgvItems = new DataGridView();
            panelTotals = new Panel();
            lblCalories = new Label();
            progressCalories = new ProgressBar();
            lblProtein = new Label();
            progressProtein = new ProgressBar();
            lblFat = new Label();
            progressFat = new ProgressBar();
            lblCarbs = new Label();
            progressCarbs = new ProgressBar();
            toolTip1 = new ToolTip(components);
            panelAdd.SuspendLayout();
            panelTotals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudGrams).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            //
            // lblClient
            //
            lblClient.AutoSize = true;
            lblClient.Font = new Font("Segoe UI", 10F);
            lblClient.ForeColor = Color.FromArgb(180, 185, 190);
            lblClient.Location = new Point(0, 6);
            lblClient.Name = "lblClient";
            lblClient.Text = "Клієнт:";
            //
            // cmbClient
            //
            cmbClient.BackColor = Color.FromArgb(55, 59, 66);
            cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClient.FlatStyle = FlatStyle.Flat;
            cmbClient.Font = new Font("Segoe UI", 10F);
            cmbClient.ForeColor = Color.White;
            cmbClient.FormattingEnabled = true;
            cmbClient.Location = new Point(64, 0);
            cmbClient.Name = "cmbClient";
            cmbClient.Size = new Size(260, 31);
            cmbClient.SelectedIndexChanged += cmbClient_SelectedIndexChanged;
            //
            // lblDate
            //
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10F);
            lblDate.ForeColor = Color.FromArgb(180, 185, 190);
            lblDate.Location = new Point(340, 6);
            lblDate.Name = "lblDate";
            lblDate.Text = "Дата:";
            //
            // dtpDate
            //
            dtpDate.CustomFormat = "dd.MM.yyyy";
            dtpDate.Font = new Font("Segoe UI", 10F);
            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.Location = new Point(388, 0);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(150, 30);
            dtpDate.ValueChanged += dtpDate_ValueChanged;
            //
            // lblDayName
            //
            lblDayName.AutoSize = true;
            lblDayName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDayName.ForeColor = Color.FromArgb(46, 204, 113);
            lblDayName.Location = new Point(552, 6);
            lblDayName.Name = "lblDayName";
            lblDayName.Text = "";
            //
            // lblNorm
            //
            lblNorm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblNorm.Font = new Font("Segoe UI", 10F);
            lblNorm.ForeColor = Color.FromArgb(180, 185, 190);
            lblNorm.Location = new Point(0, 42);
            lblNorm.Name = "lblNorm";
            lblNorm.Size = new Size(992, 24);
            lblNorm.Text = "Норма клієнта: —";
            //
            // panelAdd
            //
            panelAdd.Controls.Add(lblAddTitle);
            panelAdd.Controls.Add(lblMealType);
            panelAdd.Controls.Add(cmbMealType);
            panelAdd.Controls.Add(lblFoodSearch);
            panelAdd.Controls.Add(txtFoodSearch);
            panelAdd.Controls.Add(lblFood);
            panelAdd.Controls.Add(cmbFood);
            panelAdd.Controls.Add(lblGrams);
            panelAdd.Controls.Add(nudGrams);
            panelAdd.Controls.Add(btnAdd);
            panelAdd.Controls.Add(btnUpdateGrams);
            panelAdd.Controls.Add(btnDelete);
            panelAdd.Controls.Add(lblHint);
            panelAdd.BackColor = Color.FromArgb(42, 45, 50);
            panelAdd.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panelAdd.Location = new Point(0, 76);
            panelAdd.Name = "panelAdd";
            panelAdd.Size = new Size(300, 572);
            //
            // lblAddTitle
            //
            lblAddTitle.AutoSize = true;
            lblAddTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAddTitle.ForeColor = Color.White;
            lblAddTitle.Location = new Point(16, 12);
            lblAddTitle.Name = "lblAddTitle";
            lblAddTitle.Text = "Додати продукт";
            //
            // lblMealType
            //
            lblMealType.AutoSize = true;
            lblMealType.Font = new Font("Segoe UI", 10F);
            lblMealType.ForeColor = Color.FromArgb(180, 185, 190);
            lblMealType.Location = new Point(16, 50);
            lblMealType.Name = "lblMealType";
            lblMealType.Text = "Прийом їжі";
            //
            // cmbMealType
            //
            cmbMealType.Items.AddRange(new object[] { "Сніданок", "Другий сніданок", "Обід", "Полуденок", "Вечеря" });
            cmbMealType.BackColor = Color.FromArgb(55, 59, 66);
            cmbMealType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMealType.FlatStyle = FlatStyle.Flat;
            cmbMealType.Font = new Font("Segoe UI", 10F);
            cmbMealType.ForeColor = Color.White;
            cmbMealType.FormattingEnabled = true;
            cmbMealType.Location = new Point(16, 74);
            cmbMealType.Name = "cmbMealType";
            cmbMealType.Size = new Size(268, 31);
            //
            // lblFoodSearch
            //
            lblFoodSearch.AutoSize = true;
            lblFoodSearch.Font = new Font("Segoe UI", 10F);
            lblFoodSearch.ForeColor = Color.FromArgb(180, 185, 190);
            lblFoodSearch.Location = new Point(16, 112);
            lblFoodSearch.Name = "lblFoodSearch";
            lblFoodSearch.Text = "Пошук продукту";
            //
            // txtFoodSearch
            //
            txtFoodSearch.BackColor = Color.FromArgb(55, 59, 66);
            txtFoodSearch.BorderStyle = BorderStyle.FixedSingle;
            txtFoodSearch.Font = new Font("Segoe UI", 10F);
            txtFoodSearch.ForeColor = Color.White;
            txtFoodSearch.Location = new Point(16, 136);
            txtFoodSearch.Name = "txtFoodSearch";
            txtFoodSearch.PlaceholderText = "почніть вводити назву...";
            txtFoodSearch.Size = new Size(268, 30);
            txtFoodSearch.TextChanged += txtFoodSearch_TextChanged;
            //
            // lblFood
            //
            lblFood.AutoSize = true;
            lblFood.Font = new Font("Segoe UI", 10F);
            lblFood.ForeColor = Color.FromArgb(180, 185, 190);
            lblFood.Location = new Point(16, 174);
            lblFood.Name = "lblFood";
            lblFood.Text = "Продукт";
            //
            // cmbFood
            //
            cmbFood.BackColor = Color.FromArgb(55, 59, 66);
            cmbFood.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFood.FlatStyle = FlatStyle.Flat;
            cmbFood.Font = new Font("Segoe UI", 10F);
            cmbFood.ForeColor = Color.White;
            cmbFood.FormattingEnabled = true;
            cmbFood.Location = new Point(16, 198);
            cmbFood.Name = "cmbFood";
            cmbFood.Size = new Size(268, 31);
            //
            // lblGrams
            //
            lblGrams.AutoSize = true;
            lblGrams.Font = new Font("Segoe UI", 10F);
            lblGrams.ForeColor = Color.FromArgb(180, 185, 190);
            lblGrams.Location = new Point(16, 236);
            lblGrams.Name = "lblGrams";
            lblGrams.Text = "Кількість, г";
            //
            // nudGrams
            //
            nudGrams.BackColor = Color.FromArgb(55, 59, 66);
            nudGrams.BorderStyle = BorderStyle.FixedSingle;
            nudGrams.Font = new Font("Segoe UI", 10F);
            nudGrams.ForeColor = Color.White;
            nudGrams.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            nudGrams.Location = new Point(16, 260);
            nudGrams.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            nudGrams.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudGrams.Name = "nudGrams";
            nudGrams.Size = new Size(268, 30);
            nudGrams.TextAlign = HorizontalAlignment.Right;
            nudGrams.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // btnAdd
            //
            btnAdd.BackColor = Color.FromArgb(46, 204, 113);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(16, 306);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(268, 38);
            btnAdd.Text = "Додати до раціону";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            //
            // btnUpdateGrams
            //
            btnUpdateGrams.BackColor = Color.FromArgb(55, 59, 66);
            btnUpdateGrams.Cursor = Cursors.Hand;
            btnUpdateGrams.FlatAppearance.BorderSize = 0;
            btnUpdateGrams.FlatStyle = FlatStyle.Flat;
            btnUpdateGrams.Font = new Font("Segoe UI", 10F);
            btnUpdateGrams.ForeColor = Color.White;
            btnUpdateGrams.Location = new Point(16, 352);
            btnUpdateGrams.Name = "btnUpdateGrams";
            btnUpdateGrams.Size = new Size(268, 38);
            btnUpdateGrams.Text = "Змінити кількість";
            btnUpdateGrams.UseVisualStyleBackColor = false;
            toolTip1.SetToolTip(btnUpdateGrams, "Змінює грами продукту, виділеного в таблиці");
            btnUpdateGrams.Click += btnUpdateGrams_Click;
            //
            // btnDelete
            //
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(16, 398);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(268, 38);
            btnDelete.Text = "Видалити продукт";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            //
            // lblHint
            //
            lblHint.Font = new Font("Segoe UI", 9F);
            lblHint.ForeColor = Color.FromArgb(180, 185, 190);
            lblHint.Location = new Point(16, 452);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(268, 110);
            lblHint.Text = "Виділіть рядок у таблиці, щоб змінити кількість або видалити продукт. Зелений — у межах ±10% від норми, червоний — відхилення від плану, сірий — норма не задана.";
            //
            // dgvItems
            //
            dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvItems.Location = new Point(316, 76);
            dgvItems.Name = "dgvItems";
            dgvItems.Size = new Size(676, 392);
            dgvItems.SelectionChanged += dgvItems_SelectionChanged;
            //
            // panelTotals
            //
            panelTotals.Controls.Add(lblCalories);
            panelTotals.Controls.Add(progressCalories);
            panelTotals.Controls.Add(lblProtein);
            panelTotals.Controls.Add(progressProtein);
            panelTotals.Controls.Add(lblFat);
            panelTotals.Controls.Add(progressFat);
            panelTotals.Controls.Add(lblCarbs);
            panelTotals.Controls.Add(progressCarbs);
            panelTotals.BackColor = Color.FromArgb(42, 45, 50);
            panelTotals.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelTotals.Location = new Point(316, 484);
            panelTotals.Name = "panelTotals";
            panelTotals.Size = new Size(676, 164);
            //
            // lblCalories
            //
            lblCalories.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCalories.ForeColor = Color.White;
            lblCalories.Location = new Point(16, 14);
            lblCalories.Name = "lblCalories";
            lblCalories.Size = new Size(300, 24);
            lblCalories.Text = "Калорії: 0";
            //
            // progressCalories
            //
            progressCalories.Location = new Point(330, 20);
            progressCalories.Maximum = 100;
            progressCalories.Name = "progressCalories";
            progressCalories.Size = new Size(330, 14);
            //
            // lblProtein
            //
            lblProtein.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblProtein.ForeColor = Color.White;
            lblProtein.Location = new Point(16, 50);
            lblProtein.Name = "lblProtein";
            lblProtein.Size = new Size(300, 24);
            lblProtein.Text = "Білки: 0 г";
            //
            // progressProtein
            //
            progressProtein.Location = new Point(330, 56);
            progressProtein.Maximum = 100;
            progressProtein.Name = "progressProtein";
            progressProtein.Size = new Size(330, 14);
            //
            // lblFat
            //
            lblFat.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblFat.ForeColor = Color.White;
            lblFat.Location = new Point(16, 86);
            lblFat.Name = "lblFat";
            lblFat.Size = new Size(300, 24);
            lblFat.Text = "Жири: 0 г";
            //
            // progressFat
            //
            progressFat.Location = new Point(330, 92);
            progressFat.Maximum = 100;
            progressFat.Name = "progressFat";
            progressFat.Size = new Size(330, 14);
            //
            // lblCarbs
            //
            lblCarbs.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCarbs.ForeColor = Color.White;
            lblCarbs.Location = new Point(16, 122);
            lblCarbs.Name = "lblCarbs";
            lblCarbs.Size = new Size(300, 24);
            lblCarbs.Text = "Вуглеводи: 0 г";
            //
            // progressCarbs
            //
            progressCarbs.Location = new Point(330, 128);
            progressCarbs.Maximum = 100;
            progressCarbs.Name = "progressCarbs";
            progressCarbs.Size = new Size(330, 14);
            //
            // toolTip1
            //
            //
            // MealPlanPage
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 32, 36);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.White;
            Name = "MealPlanPage";
            Size = new Size(992, 648);
            Controls.Add(lblClient);
            Controls.Add(cmbClient);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(lblDayName);
            Controls.Add(lblNorm);
            Controls.Add(panelAdd);
            Controls.Add(dgvItems);
            Controls.Add(panelTotals);
            Load += Page_Load;
            ((System.ComponentModel.ISupportInitialize)nudGrams).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            panelAdd.ResumeLayout(false);
            panelAdd.PerformLayout();
            panelTotals.ResumeLayout(false);
            panelTotals.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblClient;
        private ComboBox cmbClient;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblDayName;
        private Label lblNorm;
        private Panel panelAdd;
        private Label lblAddTitle;
        private Label lblMealType;
        private ComboBox cmbMealType;
        private Label lblFoodSearch;
        private TextBox txtFoodSearch;
        private Label lblFood;
        private ComboBox cmbFood;
        private Label lblGrams;
        private NumericUpDown nudGrams;
        private Button btnAdd;
        private Button btnUpdateGrams;
        private Button btnDelete;
        private Label lblHint;
        private DataGridView dgvItems;
        private Panel panelTotals;
        private Label lblCalories;
        private ProgressBar progressCalories;
        private Label lblProtein;
        private ProgressBar progressProtein;
        private Label lblFat;
        private ProgressBar progressFat;
        private Label lblCarbs;
        private ProgressBar progressCarbs;
        private ToolTip toolTip1;
    }
}
