namespace NutriFitCoach.Forms.Pages
{
    partial class WorkoutsPage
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
            panelAdd = new Panel();
            lblAddTitle = new Label();
            lblMuscleGroup = new Label();
            cmbMuscleGroup = new ComboBox();
            lblExercise = new Label();
            cmbExercise = new ComboBox();
            lblSets = new Label();
            nudSets = new NumericUpDown();
            lblReps = new Label();
            nudReps = new NumericUpDown();
            lblDuration = new Label();
            nudDuration = new NumericUpDown();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            lblNewExercise = new Label();
            txtNewExerciseName = new TextBox();
            txtNewExerciseDesc = new TextBox();
            btnAddExercise = new Button();
            lblDescription = new Label();
            dgvWorkout = new DataGridView();
            errorProvider1 = new ErrorProvider(components);
            toolTip1 = new ToolTip(components);
            panelAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSets).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudReps).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDuration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvWorkout).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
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
            // panelAdd
            //
            panelAdd.Controls.Add(lblAddTitle);
            panelAdd.Controls.Add(lblMuscleGroup);
            panelAdd.Controls.Add(cmbMuscleGroup);
            panelAdd.Controls.Add(lblExercise);
            panelAdd.Controls.Add(cmbExercise);
            panelAdd.Controls.Add(lblSets);
            panelAdd.Controls.Add(nudSets);
            panelAdd.Controls.Add(lblReps);
            panelAdd.Controls.Add(nudReps);
            panelAdd.Controls.Add(lblDuration);
            panelAdd.Controls.Add(nudDuration);
            panelAdd.Controls.Add(lblNotes);
            panelAdd.Controls.Add(txtNotes);
            panelAdd.Controls.Add(btnAdd);
            panelAdd.Controls.Add(btnUpdate);
            panelAdd.Controls.Add(btnDelete);
            panelAdd.Controls.Add(lblNewExercise);
            panelAdd.Controls.Add(txtNewExerciseName);
            panelAdd.Controls.Add(txtNewExerciseDesc);
            panelAdd.Controls.Add(btnAddExercise);
            panelAdd.BackColor = Color.FromArgb(42, 45, 50);
            panelAdd.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panelAdd.Location = new Point(0, 44);
            panelAdd.Name = "panelAdd";
            panelAdd.Size = new Size(300, 604);
            //
            // lblAddTitle
            //
            lblAddTitle.AutoSize = true;
            lblAddTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAddTitle.ForeColor = Color.White;
            lblAddTitle.Location = new Point(16, 12);
            lblAddTitle.Name = "lblAddTitle";
            lblAddTitle.Text = "Вправа в тренуванні";
            //
            // lblMuscleGroup
            //
            lblMuscleGroup.AutoSize = true;
            lblMuscleGroup.Font = new Font("Segoe UI", 10F);
            lblMuscleGroup.ForeColor = Color.FromArgb(180, 185, 190);
            lblMuscleGroup.Location = new Point(16, 50);
            lblMuscleGroup.Name = "lblMuscleGroup";
            lblMuscleGroup.Text = "Група м'язів";
            //
            // cmbMuscleGroup
            //
            cmbMuscleGroup.Items.AddRange(new object[] { "Усі групи", "Груди", "Спина", "Ноги", "Плечі", "Руки", "Прес", "Кардіо", "Інше" });
            cmbMuscleGroup.BackColor = Color.FromArgb(55, 59, 66);
            cmbMuscleGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMuscleGroup.FlatStyle = FlatStyle.Flat;
            cmbMuscleGroup.Font = new Font("Segoe UI", 10F);
            cmbMuscleGroup.ForeColor = Color.White;
            cmbMuscleGroup.FormattingEnabled = true;
            cmbMuscleGroup.Location = new Point(16, 74);
            cmbMuscleGroup.Name = "cmbMuscleGroup";
            cmbMuscleGroup.Size = new Size(268, 31);
            cmbMuscleGroup.SelectedIndexChanged += cmbMuscleGroup_SelectedIndexChanged;
            //
            // lblExercise
            //
            lblExercise.AutoSize = true;
            lblExercise.Font = new Font("Segoe UI", 10F);
            lblExercise.ForeColor = Color.FromArgb(180, 185, 190);
            lblExercise.Location = new Point(16, 112);
            lblExercise.Name = "lblExercise";
            lblExercise.Text = "Вправа";
            //
            // cmbExercise
            //
            cmbExercise.BackColor = Color.FromArgb(55, 59, 66);
            cmbExercise.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExercise.FlatStyle = FlatStyle.Flat;
            cmbExercise.Font = new Font("Segoe UI", 10F);
            cmbExercise.ForeColor = Color.White;
            cmbExercise.FormattingEnabled = true;
            cmbExercise.Location = new Point(16, 136);
            cmbExercise.Name = "cmbExercise";
            cmbExercise.Size = new Size(268, 31);
            cmbExercise.SelectedIndexChanged += cmbExercise_SelectedIndexChanged;
            //
            // lblSets
            //
            lblSets.AutoSize = true;
            lblSets.Font = new Font("Segoe UI", 10F);
            lblSets.ForeColor = Color.FromArgb(180, 185, 190);
            lblSets.Location = new Point(16, 174);
            lblSets.Name = "lblSets";
            lblSets.Text = "Підходи";
            //
            // nudSets
            //
            nudSets.BackColor = Color.FromArgb(55, 59, 66);
            nudSets.BorderStyle = BorderStyle.FixedSingle;
            nudSets.Font = new Font("Segoe UI", 10F);
            nudSets.ForeColor = Color.White;
            nudSets.Location = new Point(16, 198);
            nudSets.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudSets.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudSets.Name = "nudSets";
            nudSets.Size = new Size(80, 30);
            nudSets.TextAlign = HorizontalAlignment.Right;
            nudSets.Value = new decimal(new int[] { 3, 0, 0, 0 });
            //
            // lblReps
            //
            lblReps.AutoSize = true;
            lblReps.Font = new Font("Segoe UI", 10F);
            lblReps.ForeColor = Color.FromArgb(180, 185, 190);
            lblReps.Location = new Point(110, 174);
            lblReps.Name = "lblReps";
            lblReps.Text = "Повторення";
            //
            // nudReps
            //
            nudReps.BackColor = Color.FromArgb(55, 59, 66);
            nudReps.BorderStyle = BorderStyle.FixedSingle;
            nudReps.Font = new Font("Segoe UI", 10F);
            nudReps.ForeColor = Color.White;
            nudReps.Location = new Point(110, 198);
            nudReps.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudReps.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudReps.Name = "nudReps";
            nudReps.Size = new Size(80, 30);
            nudReps.TextAlign = HorizontalAlignment.Right;
            nudReps.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // lblDuration
            //
            lblDuration.AutoSize = true;
            lblDuration.Font = new Font("Segoe UI", 10F);
            lblDuration.ForeColor = Color.FromArgb(180, 185, 190);
            lblDuration.Location = new Point(204, 174);
            lblDuration.Name = "lblDuration";
            lblDuration.Text = "Хвилин";
            //
            // nudDuration
            //
            nudDuration.BackColor = Color.FromArgb(55, 59, 66);
            nudDuration.BorderStyle = BorderStyle.FixedSingle;
            nudDuration.Font = new Font("Segoe UI", 10F);
            nudDuration.ForeColor = Color.White;
            nudDuration.Location = new Point(204, 198);
            nudDuration.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudDuration.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudDuration.Name = "nudDuration";
            nudDuration.Size = new Size(80, 30);
            nudDuration.TextAlign = HorizontalAlignment.Right;
            nudDuration.Value = new decimal(new int[] { 0, 0, 0, 0 });
            //
            // lblNotes
            //
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Segoe UI", 10F);
            lblNotes.ForeColor = Color.FromArgb(180, 185, 190);
            lblNotes.Location = new Point(16, 236);
            lblNotes.Name = "lblNotes";
            lblNotes.Text = "Примітки тренера";
            //
            // txtNotes
            //
            txtNotes.BackColor = Color.FromArgb(55, 59, 66);
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Font = new Font("Segoe UI", 10F);
            txtNotes.ForeColor = Color.White;
            txtNotes.Location = new Point(16, 260);
            txtNotes.MaxLength = 255;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(268, 30);
            //
            // btnAdd
            //
            btnAdd.BackColor = Color.FromArgb(46, 204, 113);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(16, 304);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(268, 38);
            btnAdd.Text = "Додати вправу";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            //
            // btnUpdate
            //
            btnUpdate.BackColor = Color.FromArgb(55, 59, 66);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(16, 350);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(268, 38);
            btnUpdate.Text = "Зберегти зміни";
            btnUpdate.UseVisualStyleBackColor = false;
            toolTip1.SetToolTip(btnUpdate, "Змінює вправу, виділену в таблиці");
            btnUpdate.Click += btnUpdate_Click;
            //
            // btnDelete
            //
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(16, 396);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(268, 38);
            btnDelete.Text = "Видалити вправу";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            //
            // lblNewExercise
            //
            lblNewExercise.AutoSize = true;
            lblNewExercise.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblNewExercise.ForeColor = Color.White;
            lblNewExercise.Location = new Point(16, 450);
            lblNewExercise.Name = "lblNewExercise";
            lblNewExercise.Text = "Нова вправа в каталог";
            //
            // txtNewExerciseName
            //
            txtNewExerciseName.BackColor = Color.FromArgb(55, 59, 66);
            txtNewExerciseName.BorderStyle = BorderStyle.FixedSingle;
            txtNewExerciseName.Font = new Font("Segoe UI", 10F);
            txtNewExerciseName.ForeColor = Color.White;
            txtNewExerciseName.Location = new Point(16, 478);
            txtNewExerciseName.MaxLength = 100;
            txtNewExerciseName.Name = "txtNewExerciseName";
            txtNewExerciseName.PlaceholderText = "Назва вправи";
            txtNewExerciseName.Size = new Size(268, 30);
            //
            // txtNewExerciseDesc
            //
            txtNewExerciseDesc.BackColor = Color.FromArgb(55, 59, 66);
            txtNewExerciseDesc.BorderStyle = BorderStyle.FixedSingle;
            txtNewExerciseDesc.Font = new Font("Segoe UI", 10F);
            txtNewExerciseDesc.ForeColor = Color.White;
            txtNewExerciseDesc.Location = new Point(16, 514);
            txtNewExerciseDesc.MaxLength = 255;
            txtNewExerciseDesc.Name = "txtNewExerciseDesc";
            txtNewExerciseDesc.PlaceholderText = "Опис (необов'язково)";
            txtNewExerciseDesc.Size = new Size(268, 30);
            //
            // btnAddExercise
            //
            btnAddExercise.BackColor = Color.FromArgb(55, 59, 66);
            btnAddExercise.Cursor = Cursors.Hand;
            btnAddExercise.FlatAppearance.BorderSize = 0;
            btnAddExercise.FlatStyle = FlatStyle.Flat;
            btnAddExercise.Font = new Font("Segoe UI", 10F);
            btnAddExercise.ForeColor = Color.White;
            btnAddExercise.Location = new Point(16, 552);
            btnAddExercise.Name = "btnAddExercise";
            btnAddExercise.Size = new Size(268, 38);
            btnAddExercise.Text = "Додати в каталог";
            btnAddExercise.UseVisualStyleBackColor = false;
            toolTip1.SetToolTip(btnAddExercise, "Група м'язів береться з поля «Група м'язів» вище");
            btnAddExercise.Click += btnAddExercise_Click;
            //
            // lblDescription
            //
            lblDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDescription.Font = new Font("Segoe UI", 9.5F);
            lblDescription.ForeColor = Color.FromArgb(180, 185, 190);
            lblDescription.Location = new Point(316, 44);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(676, 40);
            lblDescription.Text = "Опис вправи: —";
            //
            // dgvWorkout
            //
            dgvWorkout.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvWorkout.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvWorkout.Location = new Point(316, 92);
            dgvWorkout.Name = "dgvWorkout";
            dgvWorkout.Size = new Size(676, 556);
            dgvWorkout.SelectionChanged += dgvWorkout_SelectionChanged;
            //
            // errorProvider1
            //
            errorProvider1.ContainerControl = this;
            //
            // toolTip1
            //
            //
            // WorkoutsPage
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 32, 36);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.White;
            Name = "WorkoutsPage";
            Size = new Size(992, 648);
            Controls.Add(lblClient);
            Controls.Add(cmbClient);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(lblDayName);
            Controls.Add(panelAdd);
            Controls.Add(lblDescription);
            Controls.Add(dgvWorkout);
            Load += Page_Load;
            ((System.ComponentModel.ISupportInitialize)nudSets).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudReps).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDuration).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvWorkout).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            panelAdd.ResumeLayout(false);
            panelAdd.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblClient;
        private ComboBox cmbClient;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblDayName;
        private Panel panelAdd;
        private Label lblAddTitle;
        private Label lblMuscleGroup;
        private ComboBox cmbMuscleGroup;
        private Label lblExercise;
        private ComboBox cmbExercise;
        private Label lblSets;
        private NumericUpDown nudSets;
        private Label lblReps;
        private NumericUpDown nudReps;
        private Label lblDuration;
        private NumericUpDown nudDuration;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Label lblNewExercise;
        private TextBox txtNewExerciseName;
        private TextBox txtNewExerciseDesc;
        private Button btnAddExercise;
        private Label lblDescription;
        private DataGridView dgvWorkout;
        private ErrorProvider errorProvider1;
        private ToolTip toolTip1;
    }
}
