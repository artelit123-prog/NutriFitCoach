namespace NutriFitCoach.Forms
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            panelContent = new Panel();
            panelHeader = new Panel();
            lblPageTitle = new Label();
            lblClock = new Label();
            lblUser = new Label();
            panelSidebar = new Panel();
            lblLogo = new Label();
            lblLogoSub = new Label();
            panelIndicator = new Panel();
            btnDashboard = new Button();
            btnClients = new Button();
            btnCalculator = new Button();
            btnFoods = new Button();
            btnMealPlan = new Button();
            btnWorkouts = new Button();
            btnProgress = new Button();
            btnWeeklyPlan = new Button();
            btnSettings = new Button();
            btnLogout = new Button();
            timerClock = new System.Windows.Forms.Timer(components);
            toolTip1 = new ToolTip(components);
            panelContent.SuspendLayout();
            panelHeader.SuspendLayout();
            panelSidebar.SuspendLayout();
            panelIndicator.SuspendLayout();
            SuspendLayout();
            //
            // panelContent
            //
            panelContent.BackColor = Color.FromArgb(30, 32, 36);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(240, 64);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(24);
            panelContent.Size = new Size(1040, 696);
            //
            // panelHeader
            //
            panelHeader.Controls.Add(lblPageTitle);
            panelHeader.Controls.Add(lblClock);
            panelHeader.Controls.Add(lblUser);
            panelHeader.BackColor = Color.FromArgb(36, 38, 43);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(240, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1040, 64);
            //
            // lblPageTitle
            //
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.White;
            lblPageTitle.Location = new Point(24, 14);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Text = "Головна панель";
            //
            // lblClock
            //
            lblClock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblClock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblClock.ForeColor = Color.White;
            lblClock.Location = new Point(696, 8);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(320, 24);
            lblClock.Text = "00:00";
            lblClock.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblUser
            //
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUser.Font = new Font("Segoe UI", 9F);
            lblUser.ForeColor = Color.FromArgb(180, 185, 190);
            lblUser.Location = new Point(696, 34);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(320, 20);
            lblUser.Text = "Фахівець";
            lblUser.TextAlign = ContentAlignment.MiddleRight;
            //
            // panelSidebar
            //
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(lblLogoSub);
            panelSidebar.Controls.Add(panelIndicator);
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Controls.Add(btnClients);
            panelSidebar.Controls.Add(btnCalculator);
            panelSidebar.Controls.Add(btnFoods);
            panelSidebar.Controls.Add(btnMealPlan);
            panelSidebar.Controls.Add(btnWorkouts);
            panelSidebar.Controls.Add(btnProgress);
            panelSidebar.Controls.Add(btnWeeklyPlan);
            panelSidebar.Controls.Add(btnSettings);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.BackColor = Color.FromArgb(42, 45, 50);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(240, 760);
            //
            // lblLogo
            //
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(46, 204, 113);
            lblLogo.Location = new Point(20, 12);
            lblLogo.Name = "lblLogo";
            lblLogo.Text = "NutriFit";
            //
            // lblLogoSub
            //
            lblLogoSub.AutoSize = true;
            lblLogoSub.Font = new Font("Segoe UI", 9F);
            lblLogoSub.ForeColor = Color.FromArgb(180, 185, 190);
            lblLogoSub.Location = new Point(24, 52);
            lblLogoSub.Name = "lblLogoSub";
            lblLogoSub.Text = "COACH · CRM тренера";
            //
            // panelIndicator
            //
            panelIndicator.BackColor = Color.FromArgb(46, 204, 113);
            panelIndicator.Location = new Point(0, 90);
            panelIndicator.Name = "panelIndicator";
            panelIndicator.Size = new Size(4, 44);
            //
            // btnDashboard
            //
            btnDashboard.BackColor = Color.FromArgb(42, 45, 50);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = Color.FromArgb(180, 185, 190);
            btnDashboard.Location = new Point(0, 90);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(240, 44);
            btnDashboard.Text = "⌂   Головна панель";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Font = new Font("Segoe UI", 10.5F);
            btnDashboard.Padding = new Padding(16, 0, 0, 0);
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 59, 66);
            btnDashboard.Click += NavButton_Click;
            //
            // btnClients
            //
            btnClients.BackColor = Color.FromArgb(42, 45, 50);
            btnClients.Cursor = Cursors.Hand;
            btnClients.FlatAppearance.BorderSize = 0;
            btnClients.FlatStyle = FlatStyle.Flat;
            btnClients.ForeColor = Color.FromArgb(180, 185, 190);
            btnClients.Location = new Point(0, 136);
            btnClients.Name = "btnClients";
            btnClients.Size = new Size(240, 44);
            btnClients.Text = "☺   Клієнти";
            btnClients.UseVisualStyleBackColor = false;
            btnClients.Font = new Font("Segoe UI", 10.5F);
            btnClients.Padding = new Padding(16, 0, 0, 0);
            btnClients.TextAlign = ContentAlignment.MiddleLeft;
            btnClients.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 59, 66);
            btnClients.Click += NavButton_Click;
            //
            // btnCalculator
            //
            btnCalculator.BackColor = Color.FromArgb(42, 45, 50);
            btnCalculator.Cursor = Cursors.Hand;
            btnCalculator.FlatAppearance.BorderSize = 0;
            btnCalculator.FlatStyle = FlatStyle.Flat;
            btnCalculator.ForeColor = Color.FromArgb(180, 185, 190);
            btnCalculator.Location = new Point(0, 182);
            btnCalculator.Name = "btnCalculator";
            btnCalculator.Size = new Size(240, 44);
            btnCalculator.Text = "∑   Калькулятор БОБ";
            btnCalculator.UseVisualStyleBackColor = false;
            btnCalculator.Font = new Font("Segoe UI", 10.5F);
            btnCalculator.Padding = new Padding(16, 0, 0, 0);
            btnCalculator.TextAlign = ContentAlignment.MiddleLeft;
            btnCalculator.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 59, 66);
            btnCalculator.Click += NavButton_Click;
            //
            // btnFoods
            //
            btnFoods.BackColor = Color.FromArgb(42, 45, 50);
            btnFoods.Cursor = Cursors.Hand;
            btnFoods.FlatAppearance.BorderSize = 0;
            btnFoods.FlatStyle = FlatStyle.Flat;
            btnFoods.ForeColor = Color.FromArgb(180, 185, 190);
            btnFoods.Location = new Point(0, 228);
            btnFoods.Name = "btnFoods";
            btnFoods.Size = new Size(240, 44);
            btnFoods.Text = "☘   Продукти";
            btnFoods.UseVisualStyleBackColor = false;
            btnFoods.Font = new Font("Segoe UI", 10.5F);
            btnFoods.Padding = new Padding(16, 0, 0, 0);
            btnFoods.TextAlign = ContentAlignment.MiddleLeft;
            btnFoods.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 59, 66);
            btnFoods.Click += NavButton_Click;
            //
            // btnMealPlan
            //
            btnMealPlan.BackColor = Color.FromArgb(42, 45, 50);
            btnMealPlan.Cursor = Cursors.Hand;
            btnMealPlan.FlatAppearance.BorderSize = 0;
            btnMealPlan.FlatStyle = FlatStyle.Flat;
            btnMealPlan.ForeColor = Color.FromArgb(180, 185, 190);
            btnMealPlan.Location = new Point(0, 274);
            btnMealPlan.Name = "btnMealPlan";
            btnMealPlan.Size = new Size(240, 44);
            btnMealPlan.Text = "☕   Конструктор раціону";
            btnMealPlan.UseVisualStyleBackColor = false;
            btnMealPlan.Font = new Font("Segoe UI", 10.5F);
            btnMealPlan.Padding = new Padding(16, 0, 0, 0);
            btnMealPlan.TextAlign = ContentAlignment.MiddleLeft;
            btnMealPlan.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 59, 66);
            btnMealPlan.Click += NavButton_Click;
            //
            // btnWorkouts
            //
            btnWorkouts.BackColor = Color.FromArgb(42, 45, 50);
            btnWorkouts.Cursor = Cursors.Hand;
            btnWorkouts.FlatAppearance.BorderSize = 0;
            btnWorkouts.FlatStyle = FlatStyle.Flat;
            btnWorkouts.ForeColor = Color.FromArgb(180, 185, 190);
            btnWorkouts.Location = new Point(0, 320);
            btnWorkouts.Name = "btnWorkouts";
            btnWorkouts.Size = new Size(240, 44);
            btnWorkouts.Text = "⚡   Тренування";
            btnWorkouts.UseVisualStyleBackColor = false;
            btnWorkouts.Font = new Font("Segoe UI", 10.5F);
            btnWorkouts.Padding = new Padding(16, 0, 0, 0);
            btnWorkouts.TextAlign = ContentAlignment.MiddleLeft;
            btnWorkouts.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 59, 66);
            btnWorkouts.Click += NavButton_Click;
            //
            // btnProgress
            //
            btnProgress.BackColor = Color.FromArgb(42, 45, 50);
            btnProgress.Cursor = Cursors.Hand;
            btnProgress.FlatAppearance.BorderSize = 0;
            btnProgress.FlatStyle = FlatStyle.Flat;
            btnProgress.ForeColor = Color.FromArgb(180, 185, 190);
            btnProgress.Location = new Point(0, 366);
            btnProgress.Name = "btnProgress";
            btnProgress.Size = new Size(240, 44);
            btnProgress.Text = "✎   Щоденник прогресу";
            btnProgress.UseVisualStyleBackColor = false;
            btnProgress.Font = new Font("Segoe UI", 10.5F);
            btnProgress.Padding = new Padding(16, 0, 0, 0);
            btnProgress.TextAlign = ContentAlignment.MiddleLeft;
            btnProgress.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 59, 66);
            btnProgress.Click += NavButton_Click;
            //
            // btnWeeklyPlan
            //
            btnWeeklyPlan.BackColor = Color.FromArgb(42, 45, 50);
            btnWeeklyPlan.Cursor = Cursors.Hand;
            btnWeeklyPlan.FlatAppearance.BorderSize = 0;
            btnWeeklyPlan.FlatStyle = FlatStyle.Flat;
            btnWeeklyPlan.ForeColor = Color.FromArgb(180, 185, 190);
            btnWeeklyPlan.Location = new Point(0, 412);
            btnWeeklyPlan.Name = "btnWeeklyPlan";
            btnWeeklyPlan.Size = new Size(240, 44);
            btnWeeklyPlan.Text = "☷   Тижневий план і Excel";
            btnWeeklyPlan.UseVisualStyleBackColor = false;
            btnWeeklyPlan.Font = new Font("Segoe UI", 10.5F);
            btnWeeklyPlan.Padding = new Padding(16, 0, 0, 0);
            btnWeeklyPlan.TextAlign = ContentAlignment.MiddleLeft;
            btnWeeklyPlan.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 59, 66);
            btnWeeklyPlan.Click += NavButton_Click;
            //
            // btnSettings
            //
            btnSettings.BackColor = Color.FromArgb(42, 45, 50);
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.ForeColor = Color.FromArgb(180, 185, 190);
            btnSettings.Location = new Point(0, 458);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(240, 44);
            btnSettings.Text = "⚙   Налаштування";
            btnSettings.UseVisualStyleBackColor = false;
            btnSettings.Font = new Font("Segoe UI", 10.5F);
            btnSettings.Padding = new Padding(16, 0, 0, 0);
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 59, 66);
            btnSettings.Click += NavButton_Click;
            //
            // btnLogout
            //
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.BackColor = Color.FromArgb(42, 45, 50);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.FromArgb(231, 76, 60);
            btnLogout.Location = new Point(0, 700);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(240, 44);
            btnLogout.Text = "⏻   Вийти з облікового запису";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Font = new Font("Segoe UI", 10.5F);
            btnLogout.Padding = new Padding(16, 0, 0, 0);
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            toolTip1.SetToolTip(btnLogout, "Повернутися до вікна входу");
            btnLogout.Click += btnLogout_Click;
            //
            // timerClock
            //
            timerClock.Interval = 1000;
            timerClock.Tick += timerClock_Tick;
            //
            // toolTip1
            //
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 32, 36);
            ClientSize = new Size(1280, 760);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.White;
            MinimumSize = new Size(1200, 760);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NutriFit Coach";
            Controls.Add(panelContent);
            Controls.Add(panelHeader);
            Controls.Add(panelSidebar);
            Load += MainForm_Load;
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            panelIndicator.ResumeLayout(false);
            panelIndicator.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelContent;
        private Panel panelHeader;
        private Label lblPageTitle;
        private Label lblClock;
        private Label lblUser;
        private Panel panelSidebar;
        private Label lblLogo;
        private Label lblLogoSub;
        private Panel panelIndicator;
        private Button btnDashboard;
        private Button btnClients;
        private Button btnCalculator;
        private Button btnFoods;
        private Button btnMealPlan;
        private Button btnWorkouts;
        private Button btnProgress;
        private Button btnWeeklyPlan;
        private Button btnSettings;
        private Button btnLogout;
        private System.Windows.Forms.Timer timerClock;
        private ToolTip toolTip1;
    }
}
