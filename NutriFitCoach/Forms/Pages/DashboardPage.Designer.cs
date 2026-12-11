namespace NutriFitCoach.Forms.Pages
{
    partial class DashboardPage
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
            panelClients = new Panel();
            lblClientsTitle = new Label();
            lblClientsValue = new Label();
            lblClientsUnit = new Label();
            panelActive = new Panel();
            lblActiveTitle = new Label();
            lblActiveValue = new Label();
            lblActiveUnit = new Label();
            panelMeals = new Panel();
            lblMealsTitle = new Label();
            lblMealsValue = new Label();
            lblMealsUnit = new Label();
            panelWorkouts = new Panel();
            lblWorkoutsTitle = new Label();
            lblWorkoutsValue = new Label();
            lblWorkoutsUnit = new Label();
            lblProgressTitle = new Label();
            lblUpcomingTitle = new Label();
            btnRefresh = new Button();
            dgvLastProgress = new DataGridView();
            dgvUpcoming = new DataGridView();
            toolTip1 = new ToolTip(components);
            panelClients.SuspendLayout();
            panelActive.SuspendLayout();
            panelMeals.SuspendLayout();
            panelWorkouts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLastProgress).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUpcoming).BeginInit();
            SuspendLayout();
            //
            // panelClients
            //
            panelClients.Controls.Add(lblClientsTitle);
            panelClients.Controls.Add(lblClientsValue);
            panelClients.Controls.Add(lblClientsUnit);
            panelClients.BackColor = Color.FromArgb(42, 45, 50);
            panelClients.Location = new Point(0, 0);
            panelClients.Name = "panelClients";
            panelClients.Size = new Size(232, 110);
            //
            // lblClientsTitle
            //
            lblClientsTitle.AutoSize = true;
            lblClientsTitle.Font = new Font("Segoe UI", 9.5F);
            lblClientsTitle.ForeColor = Color.FromArgb(180, 185, 190);
            lblClientsTitle.Location = new Point(16, 14);
            lblClientsTitle.Name = "lblClientsTitle";
            lblClientsTitle.Text = "КЛІЄНТІВ УСЬОГО";
            //
            // lblClientsValue
            //
            lblClientsValue.AutoSize = true;
            lblClientsValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblClientsValue.ForeColor = Color.White;
            lblClientsValue.Location = new Point(14, 38);
            lblClientsValue.Name = "lblClientsValue";
            lblClientsValue.Text = "—";
            //
            // lblClientsUnit
            //
            lblClientsUnit.AutoSize = true;
            lblClientsUnit.Font = new Font("Segoe UI", 9F);
            lblClientsUnit.ForeColor = Color.FromArgb(180, 185, 190);
            lblClientsUnit.Location = new Point(16, 82);
            lblClientsUnit.Name = "lblClientsUnit";
            lblClientsUnit.Text = "у вашому обліковому записі";
            //
            // panelActive
            //
            panelActive.Controls.Add(lblActiveTitle);
            panelActive.Controls.Add(lblActiveValue);
            panelActive.Controls.Add(lblActiveUnit);
            panelActive.BackColor = Color.FromArgb(42, 45, 50);
            panelActive.Location = new Point(248, 0);
            panelActive.Name = "panelActive";
            panelActive.Size = new Size(232, 110);
            //
            // lblActiveTitle
            //
            lblActiveTitle.AutoSize = true;
            lblActiveTitle.Font = new Font("Segoe UI", 9.5F);
            lblActiveTitle.ForeColor = Color.FromArgb(180, 185, 190);
            lblActiveTitle.Location = new Point(16, 14);
            lblActiveTitle.Name = "lblActiveTitle";
            lblActiveTitle.Text = "АКТИВНИХ КЛІЄНТІВ";
            //
            // lblActiveValue
            //
            lblActiveValue.AutoSize = true;
            lblActiveValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblActiveValue.ForeColor = Color.FromArgb(46, 204, 113);
            lblActiveValue.Location = new Point(14, 38);
            lblActiveValue.Name = "lblActiveValue";
            lblActiveValue.Text = "—";
            //
            // lblActiveUnit
            //
            lblActiveUnit.AutoSize = true;
            lblActiveUnit.Font = new Font("Segoe UI", 9F);
            lblActiveUnit.ForeColor = Color.FromArgb(180, 185, 190);
            lblActiveUnit.Location = new Point(16, 82);
            lblActiveUnit.Name = "lblActiveUnit";
            lblActiveUnit.Text = "записи за останні 30 днів";
            //
            // panelMeals
            //
            panelMeals.Controls.Add(lblMealsTitle);
            panelMeals.Controls.Add(lblMealsValue);
            panelMeals.Controls.Add(lblMealsUnit);
            panelMeals.BackColor = Color.FromArgb(42, 45, 50);
            panelMeals.Location = new Point(496, 0);
            panelMeals.Name = "panelMeals";
            panelMeals.Size = new Size(232, 110);
            //
            // lblMealsTitle
            //
            lblMealsTitle.AutoSize = true;
            lblMealsTitle.Font = new Font("Segoe UI", 9.5F);
            lblMealsTitle.ForeColor = Color.FromArgb(180, 185, 190);
            lblMealsTitle.Location = new Point(16, 14);
            lblMealsTitle.Name = "lblMealsTitle";
            lblMealsTitle.Text = "СКЛАДЕНО РАЦІОНІВ";
            //
            // lblMealsValue
            //
            lblMealsValue.AutoSize = true;
            lblMealsValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblMealsValue.ForeColor = Color.White;
            lblMealsValue.Location = new Point(14, 38);
            lblMealsValue.Name = "lblMealsValue";
            lblMealsValue.Text = "—";
            //
            // lblMealsUnit
            //
            lblMealsUnit.AutoSize = true;
            lblMealsUnit.Font = new Font("Segoe UI", 9F);
            lblMealsUnit.ForeColor = Color.FromArgb(180, 185, 190);
            lblMealsUnit.Location = new Point(16, 82);
            lblMealsUnit.Name = "lblMealsUnit";
            lblMealsUnit.Text = "днів із меню";
            //
            // panelWorkouts
            //
            panelWorkouts.Controls.Add(lblWorkoutsTitle);
            panelWorkouts.Controls.Add(lblWorkoutsValue);
            panelWorkouts.Controls.Add(lblWorkoutsUnit);
            panelWorkouts.BackColor = Color.FromArgb(42, 45, 50);
            panelWorkouts.Location = new Point(744, 0);
            panelWorkouts.Name = "panelWorkouts";
            panelWorkouts.Size = new Size(232, 110);
            //
            // lblWorkoutsTitle
            //
            lblWorkoutsTitle.AutoSize = true;
            lblWorkoutsTitle.Font = new Font("Segoe UI", 9.5F);
            lblWorkoutsTitle.ForeColor = Color.FromArgb(180, 185, 190);
            lblWorkoutsTitle.Location = new Point(16, 14);
            lblWorkoutsTitle.Name = "lblWorkoutsTitle";
            lblWorkoutsTitle.Text = "ЗАПЛАНОВАНО ТРЕНУВАНЬ";
            //
            // lblWorkoutsValue
            //
            lblWorkoutsValue.AutoSize = true;
            lblWorkoutsValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblWorkoutsValue.ForeColor = Color.White;
            lblWorkoutsValue.Location = new Point(14, 38);
            lblWorkoutsValue.Name = "lblWorkoutsValue";
            lblWorkoutsValue.Text = "—";
            //
            // lblWorkoutsUnit
            //
            lblWorkoutsUnit.AutoSize = true;
            lblWorkoutsUnit.Font = new Font("Segoe UI", 9F);
            lblWorkoutsUnit.ForeColor = Color.FromArgb(180, 185, 190);
            lblWorkoutsUnit.Location = new Point(16, 82);
            lblWorkoutsUnit.Name = "lblWorkoutsUnit";
            lblWorkoutsUnit.Text = "днів із тренуваннями";
            //
            // lblProgressTitle
            //
            lblProgressTitle.AutoSize = true;
            lblProgressTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProgressTitle.ForeColor = Color.White;
            lblProgressTitle.Location = new Point(0, 134);
            lblProgressTitle.Name = "lblProgressTitle";
            lblProgressTitle.Text = "Останні записи прогресу";
            //
            // lblUpcomingTitle
            //
            lblUpcomingTitle.AutoSize = true;
            lblUpcomingTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUpcomingTitle.ForeColor = Color.White;
            lblUpcomingTitle.Location = new Point(508, 134);
            lblUpcomingTitle.Name = "lblUpcomingTitle";
            lblUpcomingTitle.Text = "Найближчі тренування";
            //
            // btnRefresh
            //
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.FromArgb(55, 59, 66);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(852, 128);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(140, 34);
            btnRefresh.Text = "⟳  Оновити";
            btnRefresh.UseVisualStyleBackColor = false;
            toolTip1.SetToolTip(btnRefresh, "Завантажити показники з бази ще раз");
            btnRefresh.Click += btnRefresh_Click;
            //
            // dgvLastProgress
            //
            dgvLastProgress.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvLastProgress.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLastProgress.Location = new Point(0, 170);
            dgvLastProgress.Name = "dgvLastProgress";
            dgvLastProgress.Size = new Size(484, 478);
            //
            // dgvUpcoming
            //
            dgvUpcoming.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUpcoming.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUpcoming.Location = new Point(508, 170);
            dgvUpcoming.Name = "dgvUpcoming";
            dgvUpcoming.Size = new Size(484, 478);
            //
            // toolTip1
            //
            //
            // DashboardPage
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 32, 36);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.White;
            Name = "DashboardPage";
            Size = new Size(992, 648);
            Controls.Add(panelClients);
            Controls.Add(panelActive);
            Controls.Add(panelMeals);
            Controls.Add(panelWorkouts);
            Controls.Add(lblProgressTitle);
            Controls.Add(lblUpcomingTitle);
            Controls.Add(btnRefresh);
            Controls.Add(dgvLastProgress);
            Controls.Add(dgvUpcoming);
            Load += Page_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLastProgress).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUpcoming).EndInit();
            panelClients.ResumeLayout(false);
            panelClients.PerformLayout();
            panelActive.ResumeLayout(false);
            panelActive.PerformLayout();
            panelMeals.ResumeLayout(false);
            panelMeals.PerformLayout();
            panelWorkouts.ResumeLayout(false);
            panelWorkouts.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelClients;
        private Label lblClientsTitle;
        private Label lblClientsValue;
        private Label lblClientsUnit;
        private Panel panelActive;
        private Label lblActiveTitle;
        private Label lblActiveValue;
        private Label lblActiveUnit;
        private Panel panelMeals;
        private Label lblMealsTitle;
        private Label lblMealsValue;
        private Label lblMealsUnit;
        private Panel panelWorkouts;
        private Label lblWorkoutsTitle;
        private Label lblWorkoutsValue;
        private Label lblWorkoutsUnit;
        private Label lblProgressTitle;
        private Label lblUpcomingTitle;
        private Button btnRefresh;
        private DataGridView dgvLastProgress;
        private DataGridView dgvUpcoming;
        private ToolTip toolTip1;
    }
}
