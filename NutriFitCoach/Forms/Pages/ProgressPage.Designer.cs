namespace NutriFitCoach.Forms.Pages
{
    partial class ProgressPage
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
            lblStats = new Label();
            tabMain = new TabControl();
            tabRecords = new TabPage();
            tabChart = new TabPage();
            tabPhotos = new TabPage();
            panelInput = new Panel();
            lblRecordDate = new Label();
            dtpRecordDate = new DateTimePicker();
            lblWeight = new Label();
            nudWeight = new NumericUpDown();
            lblWaist = new Label();
            nudWaist = new NumericUpDown();
            lblChest = new Label();
            nudChest = new NumericUpDown();
            lblHips = new Label();
            nudHips = new NumericUpDown();
            lblArm = new Label();
            nudArm = new NumericUpDown();
            lblZeroHint = new Label();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvRecords = new DataGridView();
            lblGoal = new Label();
            progressGoal = new ProgressBar();
            lblPeriod = new Label();
            cmbPeriod = new ComboBox();
            chartWeight = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblBeforeTitle = new Label();
            picBefore = new PictureBox();
            lblBeforeDate = new Label();
            dtpBefore = new DateTimePicker();
            btnLoadBefore = new Button();
            lblAfterTitle = new Label();
            picAfter = new PictureBox();
            lblAfterDate = new Label();
            dtpAfter = new DateTimePicker();
            btnLoadAfter = new Button();
            openFileDialog1 = new OpenFileDialog();
            errorProvider1 = new ErrorProvider(components);
            toolTip1 = new ToolTip(components);
            tabMain.SuspendLayout();
            tabRecords.SuspendLayout();
            tabChart.SuspendLayout();
            tabPhotos.SuspendLayout();
            panelInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWaist).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudChest).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHips).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudArm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecords).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBefore).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picAfter).BeginInit();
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
            // lblStats
            //
            lblStats.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStats.Font = new Font("Segoe UI", 10F);
            lblStats.ForeColor = Color.FromArgb(180, 185, 190);
            lblStats.Location = new Point(340, 6);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(652, 24);
            lblStats.Text = "";
            //
            // tabMain
            //
            tabMain.Controls.Add(tabRecords);
            tabMain.Controls.Add(tabChart);
            tabMain.Controls.Add(tabPhotos);
            tabMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabMain.Font = new Font("Segoe UI", 10F);
            tabMain.Location = new Point(0, 40);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(992, 608);
            //
            // tabRecords
            //
            tabRecords.Controls.Add(panelInput);
            tabRecords.Controls.Add(dgvRecords);
            tabRecords.Controls.Add(lblGoal);
            tabRecords.Controls.Add(progressGoal);
            tabRecords.BackColor = Color.FromArgb(30, 32, 36);
            tabRecords.Location = new Point(4, 32);
            tabRecords.Name = "tabRecords";
            tabRecords.Padding = new Padding(12);
            tabRecords.Size = new Size(984, 572);
            tabRecords.Text = "Заміри";
            //
            // tabChart
            //
            tabChart.Controls.Add(lblPeriod);
            tabChart.Controls.Add(cmbPeriod);
            tabChart.Controls.Add(chartWeight);
            tabChart.BackColor = Color.FromArgb(30, 32, 36);
            tabChart.Location = new Point(4, 32);
            tabChart.Name = "tabChart";
            tabChart.Padding = new Padding(12);
            tabChart.Size = new Size(984, 572);
            tabChart.Text = "Графік ваги";
            //
            // tabPhotos
            //
            tabPhotos.Controls.Add(lblBeforeTitle);
            tabPhotos.Controls.Add(picBefore);
            tabPhotos.Controls.Add(lblBeforeDate);
            tabPhotos.Controls.Add(dtpBefore);
            tabPhotos.Controls.Add(btnLoadBefore);
            tabPhotos.Controls.Add(lblAfterTitle);
            tabPhotos.Controls.Add(picAfter);
            tabPhotos.Controls.Add(lblAfterDate);
            tabPhotos.Controls.Add(dtpAfter);
            tabPhotos.Controls.Add(btnLoadAfter);
            tabPhotos.BackColor = Color.FromArgb(30, 32, 36);
            tabPhotos.Location = new Point(4, 32);
            tabPhotos.Name = "tabPhotos";
            tabPhotos.Padding = new Padding(12);
            tabPhotos.Size = new Size(984, 572);
            tabPhotos.Text = "Фото «До» і «Після»";
            //
            // panelInput
            //
            panelInput.Controls.Add(lblRecordDate);
            panelInput.Controls.Add(dtpRecordDate);
            panelInput.Controls.Add(lblWeight);
            panelInput.Controls.Add(nudWeight);
            panelInput.Controls.Add(lblWaist);
            panelInput.Controls.Add(nudWaist);
            panelInput.Controls.Add(lblChest);
            panelInput.Controls.Add(nudChest);
            panelInput.Controls.Add(lblHips);
            panelInput.Controls.Add(nudHips);
            panelInput.Controls.Add(lblArm);
            panelInput.Controls.Add(nudArm);
            panelInput.Controls.Add(lblZeroHint);
            panelInput.Controls.Add(lblNotes);
            panelInput.Controls.Add(txtNotes);
            panelInput.Controls.Add(btnAdd);
            panelInput.Controls.Add(btnUpdate);
            panelInput.Controls.Add(btnDelete);
            panelInput.BackColor = Color.FromArgb(42, 45, 50);
            panelInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panelInput.Location = new Point(12, 12);
            panelInput.Name = "panelInput";
            panelInput.Size = new Size(300, 500);
            //
            // lblRecordDate
            //
            lblRecordDate.AutoSize = true;
            lblRecordDate.Font = new Font("Segoe UI", 10F);
            lblRecordDate.ForeColor = Color.FromArgb(180, 185, 190);
            lblRecordDate.Location = new Point(16, 12);
            lblRecordDate.Name = "lblRecordDate";
            lblRecordDate.Text = "Дата";
            //
            // dtpRecordDate
            //
            dtpRecordDate.CustomFormat = "dd.MM.yyyy";
            dtpRecordDate.Font = new Font("Segoe UI", 10F);
            dtpRecordDate.Format = DateTimePickerFormat.Custom;
            dtpRecordDate.Location = new Point(16, 36);
            dtpRecordDate.Name = "dtpRecordDate";
            dtpRecordDate.Size = new Size(268, 30);
            //
            // lblWeight
            //
            lblWeight.AutoSize = true;
            lblWeight.Font = new Font("Segoe UI", 10F);
            lblWeight.ForeColor = Color.FromArgb(180, 185, 190);
            lblWeight.Location = new Point(16, 74);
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
            nudWeight.Location = new Point(16, 98);
            nudWeight.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudWeight.Minimum = new decimal(new int[] { 20, 0, 0, 0 });
            nudWeight.Name = "nudWeight";
            nudWeight.Size = new Size(268, 30);
            nudWeight.TextAlign = HorizontalAlignment.Right;
            nudWeight.Value = new decimal(new int[] { 70, 0, 0, 0 });
            //
            // lblWaist
            //
            lblWaist.AutoSize = true;
            lblWaist.Font = new Font("Segoe UI", 10F);
            lblWaist.ForeColor = Color.FromArgb(180, 185, 190);
            lblWaist.Location = new Point(16, 136);
            lblWaist.Name = "lblWaist";
            lblWaist.Text = "Талія, см";
            //
            // nudWaist
            //
            nudWaist.BackColor = Color.FromArgb(55, 59, 66);
            nudWaist.BorderStyle = BorderStyle.FixedSingle;
            nudWaist.DecimalPlaces = 1;
            nudWaist.Font = new Font("Segoe UI", 10F);
            nudWaist.ForeColor = Color.White;
            nudWaist.Location = new Point(16, 160);
            nudWaist.Maximum = new decimal(new int[] { 250, 0, 0, 0 });
            nudWaist.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudWaist.Name = "nudWaist";
            nudWaist.Size = new Size(128, 30);
            nudWaist.TextAlign = HorizontalAlignment.Right;
            nudWaist.Value = new decimal(new int[] { 0, 0, 0, 0 });
            //
            // lblChest
            //
            lblChest.AutoSize = true;
            lblChest.Font = new Font("Segoe UI", 10F);
            lblChest.ForeColor = Color.FromArgb(180, 185, 190);
            lblChest.Location = new Point(156, 136);
            lblChest.Name = "lblChest";
            lblChest.Text = "Груди, см";
            //
            // nudChest
            //
            nudChest.BackColor = Color.FromArgb(55, 59, 66);
            nudChest.BorderStyle = BorderStyle.FixedSingle;
            nudChest.DecimalPlaces = 1;
            nudChest.Font = new Font("Segoe UI", 10F);
            nudChest.ForeColor = Color.White;
            nudChest.Location = new Point(156, 160);
            nudChest.Maximum = new decimal(new int[] { 250, 0, 0, 0 });
            nudChest.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudChest.Name = "nudChest";
            nudChest.Size = new Size(128, 30);
            nudChest.TextAlign = HorizontalAlignment.Right;
            nudChest.Value = new decimal(new int[] { 0, 0, 0, 0 });
            //
            // lblHips
            //
            lblHips.AutoSize = true;
            lblHips.Font = new Font("Segoe UI", 10F);
            lblHips.ForeColor = Color.FromArgb(180, 185, 190);
            lblHips.Location = new Point(16, 198);
            lblHips.Name = "lblHips";
            lblHips.Text = "Стегна, см";
            //
            // nudHips
            //
            nudHips.BackColor = Color.FromArgb(55, 59, 66);
            nudHips.BorderStyle = BorderStyle.FixedSingle;
            nudHips.DecimalPlaces = 1;
            nudHips.Font = new Font("Segoe UI", 10F);
            nudHips.ForeColor = Color.White;
            nudHips.Location = new Point(16, 222);
            nudHips.Maximum = new decimal(new int[] { 250, 0, 0, 0 });
            nudHips.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudHips.Name = "nudHips";
            nudHips.Size = new Size(128, 30);
            nudHips.TextAlign = HorizontalAlignment.Right;
            nudHips.Value = new decimal(new int[] { 0, 0, 0, 0 });
            //
            // lblArm
            //
            lblArm.AutoSize = true;
            lblArm.Font = new Font("Segoe UI", 10F);
            lblArm.ForeColor = Color.FromArgb(180, 185, 190);
            lblArm.Location = new Point(156, 198);
            lblArm.Name = "lblArm";
            lblArm.Text = "Рука, см";
            //
            // nudArm
            //
            nudArm.BackColor = Color.FromArgb(55, 59, 66);
            nudArm.BorderStyle = BorderStyle.FixedSingle;
            nudArm.DecimalPlaces = 1;
            nudArm.Font = new Font("Segoe UI", 10F);
            nudArm.ForeColor = Color.White;
            nudArm.Location = new Point(156, 222);
            nudArm.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudArm.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudArm.Name = "nudArm";
            nudArm.Size = new Size(128, 30);
            nudArm.TextAlign = HorizontalAlignment.Right;
            nudArm.Value = new decimal(new int[] { 0, 0, 0, 0 });
            //
            // lblZeroHint
            //
            lblZeroHint.AutoSize = true;
            lblZeroHint.Font = new Font("Segoe UI", 8.5F);
            lblZeroHint.ForeColor = Color.FromArgb(180, 185, 190);
            lblZeroHint.Location = new Point(16, 258);
            lblZeroHint.Name = "lblZeroHint";
            lblZeroHint.Text = "0 — замір не проводився";
            //
            // lblNotes
            //
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Segoe UI", 10F);
            lblNotes.ForeColor = Color.FromArgb(180, 185, 190);
            lblNotes.Location = new Point(16, 284);
            lblNotes.Name = "lblNotes";
            lblNotes.Text = "Інші параметри / примітки";
            //
            // txtNotes
            //
            txtNotes.BackColor = Color.FromArgb(55, 59, 66);
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Font = new Font("Segoe UI", 10F);
            txtNotes.ForeColor = Color.White;
            txtNotes.Location = new Point(16, 308);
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
            btnAdd.Location = new Point(16, 354);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(268, 38);
            btnAdd.Text = "Додати запис";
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
            btnUpdate.Location = new Point(16, 400);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(268, 38);
            btnUpdate.Text = "Зберегти зміни";
            btnUpdate.UseVisualStyleBackColor = false;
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
            btnDelete.Location = new Point(16, 446);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(268, 38);
            btnDelete.Text = "Видалити запис";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            //
            // dgvRecords
            //
            dgvRecords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRecords.Location = new Point(328, 12);
            dgvRecords.Name = "dgvRecords";
            dgvRecords.Size = new Size(644, 470);
            dgvRecords.SelectionChanged += dgvRecords_SelectionChanged;
            //
            // lblGoal
            //
            lblGoal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblGoal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGoal.ForeColor = Color.White;
            lblGoal.Location = new Point(328, 494);
            lblGoal.Name = "lblGoal";
            lblGoal.Size = new Size(644, 24);
            lblGoal.Text = "Шлях до цільової ваги: —";
            //
            // progressGoal
            //
            progressGoal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressGoal.Location = new Point(328, 522);
            progressGoal.Maximum = 100;
            progressGoal.Name = "progressGoal";
            progressGoal.Size = new Size(644, 18);
            //
            // lblPeriod
            //
            lblPeriod.AutoSize = true;
            lblPeriod.Font = new Font("Segoe UI", 10F);
            lblPeriod.ForeColor = Color.FromArgb(180, 185, 190);
            lblPeriod.Location = new Point(12, 16);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Text = "Період:";
            //
            // cmbPeriod
            //
            cmbPeriod.Items.AddRange(new object[] { "7 днів", "30 днів", "90 днів", "Увесь період" });
            cmbPeriod.BackColor = Color.FromArgb(55, 59, 66);
            cmbPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriod.FlatStyle = FlatStyle.Flat;
            cmbPeriod.Font = new Font("Segoe UI", 10F);
            cmbPeriod.ForeColor = Color.White;
            cmbPeriod.FormattingEnabled = true;
            cmbPeriod.Location = new Point(80, 12);
            cmbPeriod.Name = "cmbPeriod";
            cmbPeriod.Size = new Size(180, 31);
            cmbPeriod.SelectedIndexChanged += cmbPeriod_SelectedIndexChanged;
            //
            // chartWeight
            //
            chartWeight.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartWeight.BackColor = Color.FromArgb(42, 45, 50);
            chartWeight.Location = new Point(12, 56);
            chartWeight.Name = "chartWeight";
            chartWeight.Size = new Size(960, 500);
            chartWeight.TabStop = false;
            //
            // lblBeforeTitle
            //
            lblBeforeTitle.AutoSize = true;
            lblBeforeTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBeforeTitle.ForeColor = Color.White;
            lblBeforeTitle.Location = new Point(12, 12);
            lblBeforeTitle.Name = "lblBeforeTitle";
            lblBeforeTitle.Text = "До";
            //
            // picBefore
            //
            picBefore.BackColor = Color.FromArgb(55, 59, 66);
            picBefore.BorderStyle = BorderStyle.FixedSingle;
            picBefore.Location = new Point(12, 44);
            picBefore.Name = "picBefore";
            picBefore.Size = new Size(470, 400);
            picBefore.SizeMode = PictureBoxSizeMode.Zoom;
            picBefore.TabStop = false;
            //
            // lblBeforeDate
            //
            lblBeforeDate.AutoSize = true;
            lblBeforeDate.Font = new Font("Segoe UI", 10F);
            lblBeforeDate.ForeColor = Color.FromArgb(180, 185, 190);
            lblBeforeDate.Location = new Point(12, 452);
            lblBeforeDate.Name = "lblBeforeDate";
            lblBeforeDate.Text = "Фото не завантажено";
            //
            // dtpBefore
            //
            dtpBefore.CustomFormat = "dd.MM.yyyy";
            dtpBefore.Font = new Font("Segoe UI", 10F);
            dtpBefore.Format = DateTimePickerFormat.Custom;
            dtpBefore.Location = new Point(12, 482);
            dtpBefore.Name = "dtpBefore";
            dtpBefore.Size = new Size(180, 30);
            //
            // btnLoadBefore
            //
            btnLoadBefore.BackColor = Color.FromArgb(46, 204, 113);
            btnLoadBefore.Cursor = Cursors.Hand;
            btnLoadBefore.FlatAppearance.BorderSize = 0;
            btnLoadBefore.FlatStyle = FlatStyle.Flat;
            btnLoadBefore.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLoadBefore.ForeColor = Color.White;
            btnLoadBefore.Location = new Point(204, 478);
            btnLoadBefore.Name = "btnLoadBefore";
            btnLoadBefore.Size = new Size(278, 38);
            btnLoadBefore.Text = "Завантажити фото «До»";
            btnLoadBefore.UseVisualStyleBackColor = false;
            toolTip1.SetToolTip(btnLoadBefore, "Дата з поля ліворуч буде підписом до фото");
            btnLoadBefore.Click += btnLoadBefore_Click;
            //
            // lblAfterTitle
            //
            lblAfterTitle.AutoSize = true;
            lblAfterTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAfterTitle.ForeColor = Color.White;
            lblAfterTitle.Location = new Point(502, 12);
            lblAfterTitle.Name = "lblAfterTitle";
            lblAfterTitle.Text = "Після";
            //
            // picAfter
            //
            picAfter.BackColor = Color.FromArgb(55, 59, 66);
            picAfter.BorderStyle = BorderStyle.FixedSingle;
            picAfter.Location = new Point(502, 44);
            picAfter.Name = "picAfter";
            picAfter.Size = new Size(470, 400);
            picAfter.SizeMode = PictureBoxSizeMode.Zoom;
            picAfter.TabStop = false;
            //
            // lblAfterDate
            //
            lblAfterDate.AutoSize = true;
            lblAfterDate.Font = new Font("Segoe UI", 10F);
            lblAfterDate.ForeColor = Color.FromArgb(180, 185, 190);
            lblAfterDate.Location = new Point(502, 452);
            lblAfterDate.Name = "lblAfterDate";
            lblAfterDate.Text = "Фото не завантажено";
            //
            // dtpAfter
            //
            dtpAfter.CustomFormat = "dd.MM.yyyy";
            dtpAfter.Font = new Font("Segoe UI", 10F);
            dtpAfter.Format = DateTimePickerFormat.Custom;
            dtpAfter.Location = new Point(502, 482);
            dtpAfter.Name = "dtpAfter";
            dtpAfter.Size = new Size(180, 30);
            //
            // btnLoadAfter
            //
            btnLoadAfter.BackColor = Color.FromArgb(46, 204, 113);
            btnLoadAfter.Cursor = Cursors.Hand;
            btnLoadAfter.FlatAppearance.BorderSize = 0;
            btnLoadAfter.FlatStyle = FlatStyle.Flat;
            btnLoadAfter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLoadAfter.ForeColor = Color.White;
            btnLoadAfter.Location = new Point(694, 478);
            btnLoadAfter.Name = "btnLoadAfter";
            btnLoadAfter.Size = new Size(278, 38);
            btnLoadAfter.Text = "Завантажити фото «Після»";
            btnLoadAfter.UseVisualStyleBackColor = false;
            toolTip1.SetToolTip(btnLoadAfter, "Дата з поля ліворуч буде підписом до фото");
            btnLoadAfter.Click += btnLoadAfter_Click;
            //
            // openFileDialog1
            //
            openFileDialog1.Filter = "Зображення|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog1.Title = "Оберіть фотографію клієнта";
            //
            // errorProvider1
            //
            errorProvider1.ContainerControl = this;
            //
            // toolTip1
            //
            //
            // ProgressPage
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 32, 36);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.White;
            Name = "ProgressPage";
            Size = new Size(992, 648);
            Controls.Add(lblClient);
            Controls.Add(cmbClient);
            Controls.Add(lblStats);
            Controls.Add(tabMain);
            Load += Page_Load;
            ((System.ComponentModel.ISupportInitialize)nudWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWaist).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudChest).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHips).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudArm).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecords).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBefore).EndInit();
            ((System.ComponentModel.ISupportInitialize)picAfter).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            tabMain.ResumeLayout(false);
            tabRecords.ResumeLayout(false);
            tabChart.ResumeLayout(false);
            tabChart.PerformLayout();
            tabPhotos.ResumeLayout(false);
            tabPhotos.PerformLayout();
            panelInput.ResumeLayout(false);
            panelInput.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblClient;
        private ComboBox cmbClient;
        private Label lblStats;
        private TabControl tabMain;
        private TabPage tabRecords;
        private TabPage tabChart;
        private TabPage tabPhotos;
        private Panel panelInput;
        private Label lblRecordDate;
        private DateTimePicker dtpRecordDate;
        private Label lblWeight;
        private NumericUpDown nudWeight;
        private Label lblWaist;
        private NumericUpDown nudWaist;
        private Label lblChest;
        private NumericUpDown nudChest;
        private Label lblHips;
        private NumericUpDown nudHips;
        private Label lblArm;
        private NumericUpDown nudArm;
        private Label lblZeroHint;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvRecords;
        private Label lblGoal;
        private ProgressBar progressGoal;
        private Label lblPeriod;
        private ComboBox cmbPeriod;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartWeight;
        private Label lblBeforeTitle;
        private PictureBox picBefore;
        private Label lblBeforeDate;
        private DateTimePicker dtpBefore;
        private Button btnLoadBefore;
        private Label lblAfterTitle;
        private PictureBox picAfter;
        private Label lblAfterDate;
        private DateTimePicker dtpAfter;
        private Button btnLoadAfter;
        private OpenFileDialog openFileDialog1;
        private ErrorProvider errorProvider1;
        private ToolTip toolTip1;
    }
}
