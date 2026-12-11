namespace NutriFitCoach.Forms.Pages
{
    partial class WeeklyPlanPage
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
            lblWeek = new Label();
            dtpWeekStart = new DateTimePicker();
            btnExport = new Button();
            chkOpenAfterExport = new CheckBox();
            lblWeekTotals = new Label();
            dgvWeek = new DataGridView();
            lblDayDetails = new Label();
            rtbDayDetails = new RichTextBox();
            saveFileDialog1 = new SaveFileDialog();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dgvWeek).BeginInit();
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
            cmbClient.SelectedIndexChanged += Selection_Changed;
            //
            // lblWeek
            //
            lblWeek.AutoSize = true;
            lblWeek.Font = new Font("Segoe UI", 10F);
            lblWeek.ForeColor = Color.FromArgb(180, 185, 190);
            lblWeek.Location = new Point(340, 6);
            lblWeek.Name = "lblWeek";
            lblWeek.Text = "Тиждень з:";
            //
            // dtpWeekStart
            //
            dtpWeekStart.CustomFormat = "dd.MM.yyyy";
            dtpWeekStart.Font = new Font("Segoe UI", 10F);
            dtpWeekStart.Format = DateTimePickerFormat.Custom;
            dtpWeekStart.Location = new Point(428, 0);
            dtpWeekStart.Name = "dtpWeekStart";
            dtpWeekStart.Size = new Size(150, 30);
            dtpWeekStart.ValueChanged += Selection_Changed;
            //
            // btnExport
            //
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.BackColor = Color.FromArgb(46, 204, 113);
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(762, 0);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(230, 34);
            btnExport.Text = "Експортувати в Excel";
            btnExport.UseVisualStyleBackColor = false;
            toolTip1.SetToolTip(btnExport, "Створити .xlsx з 4 аркушами: клієнт, раціон, тренування, підсумки");
            btnExport.Click += btnExport_Click;
            //
            // chkOpenAfterExport
            //
            chkOpenAfterExport.AutoSize = true;
            chkOpenAfterExport.Checked = true;
            chkOpenAfterExport.CheckState = CheckState.Checked;
            chkOpenAfterExport.Font = new Font("Segoe UI", 9.5F);
            chkOpenAfterExport.ForeColor = Color.FromArgb(180, 185, 190);
            chkOpenAfterExport.Location = new Point(0, 44);
            chkOpenAfterExport.Name = "chkOpenAfterExport";
            chkOpenAfterExport.Text = "Відкрити файл після експорту";
            chkOpenAfterExport.UseVisualStyleBackColor = true;
            //
            // lblWeekTotals
            //
            lblWeekTotals.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblWeekTotals.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblWeekTotals.ForeColor = Color.White;
            lblWeekTotals.Location = new Point(260, 44);
            lblWeekTotals.Name = "lblWeekTotals";
            lblWeekTotals.Size = new Size(732, 24);
            lblWeekTotals.Text = "";
            //
            // dgvWeek
            //
            dgvWeek.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvWeek.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvWeek.Location = new Point(0, 80);
            dgvWeek.Name = "dgvWeek";
            dgvWeek.Size = new Size(992, 440);
            dgvWeek.SelectionChanged += dgvWeek_SelectionChanged;
            //
            // lblDayDetails
            //
            lblDayDetails.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDayDetails.AutoSize = true;
            lblDayDetails.Font = new Font("Segoe UI", 10F);
            lblDayDetails.ForeColor = Color.FromArgb(180, 185, 190);
            lblDayDetails.Location = new Point(0, 530);
            lblDayDetails.Name = "lblDayDetails";
            lblDayDetails.Text = "Деталі дня (виділіть рядок):";
            //
            // rtbDayDetails
            //
            rtbDayDetails.BackColor = Color.FromArgb(55, 59, 66);
            rtbDayDetails.BorderStyle = BorderStyle.None;
            rtbDayDetails.Font = new Font("Segoe UI", 10F);
            rtbDayDetails.ForeColor = Color.White;
            rtbDayDetails.Location = new Point(0, 556);
            rtbDayDetails.Name = "rtbDayDetails";
            rtbDayDetails.Size = new Size(992, 92);
            rtbDayDetails.Text = "";
            //
            // saveFileDialog1
            //
            saveFileDialog1.Filter = "Книга Excel|*.xlsx";
            saveFileDialog1.Title = "Збереження тижневого плану";
            //
            // toolTip1
            //
            //
            // WeeklyPlanPage
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 32, 36);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.White;
            Name = "WeeklyPlanPage";
            Size = new Size(992, 648);
            Controls.Add(lblClient);
            Controls.Add(cmbClient);
            Controls.Add(lblWeek);
            Controls.Add(dtpWeekStart);
            Controls.Add(btnExport);
            Controls.Add(chkOpenAfterExport);
            Controls.Add(lblWeekTotals);
            Controls.Add(dgvWeek);
            Controls.Add(lblDayDetails);
            Controls.Add(rtbDayDetails);
            Load += Page_Load;
            ((System.ComponentModel.ISupportInitialize)dgvWeek).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblClient;
        private ComboBox cmbClient;
        private Label lblWeek;
        private DateTimePicker dtpWeekStart;
        private Button btnExport;
        private CheckBox chkOpenAfterExport;
        private Label lblWeekTotals;
        private DataGridView dgvWeek;
        private Label lblDayDetails;
        private RichTextBox rtbDayDetails;
        private SaveFileDialog saveFileDialog1;
        private ToolTip toolTip1;
    }
}
