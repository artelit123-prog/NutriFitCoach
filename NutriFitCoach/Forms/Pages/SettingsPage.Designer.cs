namespace NutriFitCoach.Forms.Pages
{
    partial class SettingsPage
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
            panelAccount = new Panel();
            lblAccountTitle = new Label();
            lblUserName = new Label();
            lblUserLogin = new Label();
            lblLogoutHint = new Label();
            panelDb = new Panel();
            lblDbTitle = new Label();
            lblConnection = new Label();
            lblDbStatus = new Label();
            btnTestConnection = new Button();
            btnPhpMyAdmin = new Button();
            panelFolders = new Panel();
            lblFoldersTitle = new Label();
            lblExport = new Label();
            txtExportFolder = new TextBox();
            btnBrowseExport = new Button();
            lblPhotos = new Label();
            txtPhotosFolder = new TextBox();
            btnOpenPhotos = new Button();
            lblAbout = new Label();
            folderBrowserDialog1 = new FolderBrowserDialog();
            toolTip1 = new ToolTip(components);
            panelAccount.SuspendLayout();
            panelDb.SuspendLayout();
            panelFolders.SuspendLayout();
            SuspendLayout();
            //
            // panelAccount
            //
            panelAccount.Controls.Add(lblAccountTitle);
            panelAccount.Controls.Add(lblUserName);
            panelAccount.Controls.Add(lblUserLogin);
            panelAccount.Controls.Add(lblLogoutHint);
            panelAccount.BackColor = Color.FromArgb(42, 45, 50);
            panelAccount.Location = new Point(0, 0);
            panelAccount.Name = "panelAccount";
            panelAccount.Size = new Size(480, 180);
            //
            // lblAccountTitle
            //
            lblAccountTitle.AutoSize = true;
            lblAccountTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAccountTitle.ForeColor = Color.White;
            lblAccountTitle.Location = new Point(16, 12);
            lblAccountTitle.Name = "lblAccountTitle";
            lblAccountTitle.Text = "Обліковий запис";
            //
            // lblUserName
            //
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 10.5F);
            lblUserName.ForeColor = Color.White;
            lblUserName.Location = new Point(16, 52);
            lblUserName.Name = "lblUserName";
            lblUserName.Text = "Тренер: —";
            //
            // lblUserLogin
            //
            lblUserLogin.AutoSize = true;
            lblUserLogin.Font = new Font("Segoe UI", 10F);
            lblUserLogin.ForeColor = Color.FromArgb(180, 185, 190);
            lblUserLogin.Location = new Point(16, 82);
            lblUserLogin.Name = "lblUserLogin";
            lblUserLogin.Text = "Логін: —";
            //
            // lblLogoutHint
            //
            lblLogoutHint.Font = new Font("Segoe UI", 9F);
            lblLogoutHint.ForeColor = Color.FromArgb(180, 185, 190);
            lblLogoutHint.Location = new Point(16, 120);
            lblLogoutHint.Name = "lblLogoutHint";
            lblLogoutHint.Size = new Size(448, 40);
            lblLogoutHint.Text = "Щоб змінити обліковий запис, натисніть «Вийти» в меню ліворуч.";
            //
            // panelDb
            //
            panelDb.Controls.Add(lblDbTitle);
            panelDb.Controls.Add(lblConnection);
            panelDb.Controls.Add(lblDbStatus);
            panelDb.Controls.Add(btnTestConnection);
            panelDb.Controls.Add(btnPhpMyAdmin);
            panelDb.BackColor = Color.FromArgb(42, 45, 50);
            panelDb.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelDb.Location = new Point(500, 0);
            panelDb.Name = "panelDb";
            panelDb.Size = new Size(492, 180);
            //
            // lblDbTitle
            //
            lblDbTitle.AutoSize = true;
            lblDbTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDbTitle.ForeColor = Color.White;
            lblDbTitle.Location = new Point(16, 12);
            lblDbTitle.Name = "lblDbTitle";
            lblDbTitle.Text = "База даних MySQL (XAMPP)";
            //
            // lblConnection
            //
            lblConnection.Font = new Font("Segoe UI", 9F);
            lblConnection.ForeColor = Color.FromArgb(180, 185, 190);
            lblConnection.Location = new Point(16, 44);
            lblConnection.Name = "lblConnection";
            lblConnection.Size = new Size(460, 40);
            lblConnection.Text = "";
            //
            // lblDbStatus
            //
            lblDbStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDbStatus.ForeColor = Color.FromArgb(180, 185, 190);
            lblDbStatus.Location = new Point(16, 88);
            lblDbStatus.Name = "lblDbStatus";
            lblDbStatus.Size = new Size(460, 24);
            lblDbStatus.Text = "Стан: не перевірено";
            //
            // btnTestConnection
            //
            btnTestConnection.BackColor = Color.FromArgb(46, 204, 113);
            btnTestConnection.Cursor = Cursors.Hand;
            btnTestConnection.FlatAppearance.BorderSize = 0;
            btnTestConnection.FlatStyle = FlatStyle.Flat;
            btnTestConnection.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTestConnection.ForeColor = Color.White;
            btnTestConnection.Location = new Point(16, 126);
            btnTestConnection.Name = "btnTestConnection";
            btnTestConnection.Size = new Size(220, 38);
            btnTestConnection.Text = "Перевірити підключення";
            btnTestConnection.UseVisualStyleBackColor = false;
            btnTestConnection.Click += btnTestConnection_Click;
            //
            // btnPhpMyAdmin
            //
            btnPhpMyAdmin.BackColor = Color.FromArgb(55, 59, 66);
            btnPhpMyAdmin.Cursor = Cursors.Hand;
            btnPhpMyAdmin.FlatAppearance.BorderSize = 0;
            btnPhpMyAdmin.FlatStyle = FlatStyle.Flat;
            btnPhpMyAdmin.Font = new Font("Segoe UI", 10F);
            btnPhpMyAdmin.ForeColor = Color.White;
            btnPhpMyAdmin.Location = new Point(252, 126);
            btnPhpMyAdmin.Name = "btnPhpMyAdmin";
            btnPhpMyAdmin.Size = new Size(220, 38);
            btnPhpMyAdmin.Text = "Відкрити phpMyAdmin";
            btnPhpMyAdmin.UseVisualStyleBackColor = false;
            btnPhpMyAdmin.Click += btnPhpMyAdmin_Click;
            //
            // panelFolders
            //
            panelFolders.Controls.Add(lblFoldersTitle);
            panelFolders.Controls.Add(lblExport);
            panelFolders.Controls.Add(txtExportFolder);
            panelFolders.Controls.Add(btnBrowseExport);
            panelFolders.Controls.Add(lblPhotos);
            panelFolders.Controls.Add(txtPhotosFolder);
            panelFolders.Controls.Add(btnOpenPhotos);
            panelFolders.BackColor = Color.FromArgb(42, 45, 50);
            panelFolders.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelFolders.Location = new Point(0, 200);
            panelFolders.Name = "panelFolders";
            panelFolders.Size = new Size(992, 200);
            //
            // lblFoldersTitle
            //
            lblFoldersTitle.AutoSize = true;
            lblFoldersTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFoldersTitle.ForeColor = Color.White;
            lblFoldersTitle.Location = new Point(16, 12);
            lblFoldersTitle.Name = "lblFoldersTitle";
            lblFoldersTitle.Text = "Папки";
            //
            // lblExport
            //
            lblExport.AutoSize = true;
            lblExport.Font = new Font("Segoe UI", 10F);
            lblExport.ForeColor = Color.FromArgb(180, 185, 190);
            lblExport.Location = new Point(16, 48);
            lblExport.Name = "lblExport";
            lblExport.Text = "Папка для експорту Excel за замовчуванням:";
            //
            // txtExportFolder
            //
            txtExportFolder.BackColor = Color.FromArgb(55, 59, 66);
            txtExportFolder.BorderStyle = BorderStyle.FixedSingle;
            txtExportFolder.Font = new Font("Segoe UI", 10F);
            txtExportFolder.ForeColor = Color.White;
            txtExportFolder.Location = new Point(16, 74);
            txtExportFolder.Name = "txtExportFolder";
            txtExportFolder.ReadOnly = true;
            txtExportFolder.Size = new Size(700, 30);
            //
            // btnBrowseExport
            //
            btnBrowseExport.BackColor = Color.FromArgb(46, 204, 113);
            btnBrowseExport.Cursor = Cursors.Hand;
            btnBrowseExport.FlatAppearance.BorderSize = 0;
            btnBrowseExport.FlatStyle = FlatStyle.Flat;
            btnBrowseExport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBrowseExport.ForeColor = Color.White;
            btnBrowseExport.Location = new Point(732, 70);
            btnBrowseExport.Name = "btnBrowseExport";
            btnBrowseExport.Size = new Size(160, 38);
            btnBrowseExport.Text = "Змінити...";
            btnBrowseExport.UseVisualStyleBackColor = false;
            btnBrowseExport.Click += btnBrowseExport_Click;
            //
            // lblPhotos
            //
            lblPhotos.AutoSize = true;
            lblPhotos.Font = new Font("Segoe UI", 10F);
            lblPhotos.ForeColor = Color.FromArgb(180, 185, 190);
            lblPhotos.Location = new Point(16, 118);
            lblPhotos.Name = "lblPhotos";
            lblPhotos.Text = "Папка з фотографіями клієнтів:";
            //
            // txtPhotosFolder
            //
            txtPhotosFolder.BackColor = Color.FromArgb(55, 59, 66);
            txtPhotosFolder.BorderStyle = BorderStyle.FixedSingle;
            txtPhotosFolder.Font = new Font("Segoe UI", 10F);
            txtPhotosFolder.ForeColor = Color.White;
            txtPhotosFolder.Location = new Point(16, 144);
            txtPhotosFolder.Name = "txtPhotosFolder";
            txtPhotosFolder.ReadOnly = true;
            txtPhotosFolder.Size = new Size(700, 30);
            //
            // btnOpenPhotos
            //
            btnOpenPhotos.BackColor = Color.FromArgb(55, 59, 66);
            btnOpenPhotos.Cursor = Cursors.Hand;
            btnOpenPhotos.FlatAppearance.BorderSize = 0;
            btnOpenPhotos.FlatStyle = FlatStyle.Flat;
            btnOpenPhotos.Font = new Font("Segoe UI", 10F);
            btnOpenPhotos.ForeColor = Color.White;
            btnOpenPhotos.Location = new Point(732, 140);
            btnOpenPhotos.Name = "btnOpenPhotos";
            btnOpenPhotos.Size = new Size(160, 38);
            btnOpenPhotos.Text = "Відкрити";
            btnOpenPhotos.UseVisualStyleBackColor = false;
            btnOpenPhotos.Click += btnOpenPhotos_Click;
            //
            // lblAbout
            //
            lblAbout.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAbout.Font = new Font("Segoe UI", 9.5F);
            lblAbout.ForeColor = Color.FromArgb(180, 185, 190);
            lblAbout.Location = new Point(0, 420);
            lblAbout.Name = "lblAbout";
            lblAbout.Size = new Size(992, 60);
            lblAbout.Text = "NutriFit Coach — курсовий проєкт. C# Windows Forms (.NET 8), MySQL у XAMPP, MySqlConnector, ClosedXML. Розрахунки мають навчально-інформаційний характер.";
            //
            // folderBrowserDialog1
            //
            folderBrowserDialog1.Description = "Оберіть папку для збереження Excel-файлів";
            folderBrowserDialog1.UseDescriptionForTitle = true;
            //
            // toolTip1
            //
            //
            // SettingsPage
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 32, 36);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.White;
            Name = "SettingsPage";
            Size = new Size(992, 648);
            Controls.Add(panelAccount);
            Controls.Add(panelDb);
            Controls.Add(panelFolders);
            Controls.Add(lblAbout);
            Load += Page_Load;
            panelAccount.ResumeLayout(false);
            panelAccount.PerformLayout();
            panelDb.ResumeLayout(false);
            panelDb.PerformLayout();
            panelFolders.ResumeLayout(false);
            panelFolders.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelAccount;
        private Label lblAccountTitle;
        private Label lblUserName;
        private Label lblUserLogin;
        private Label lblLogoutHint;
        private Panel panelDb;
        private Label lblDbTitle;
        private Label lblConnection;
        private Label lblDbStatus;
        private Button btnTestConnection;
        private Button btnPhpMyAdmin;
        private Panel panelFolders;
        private Label lblFoldersTitle;
        private Label lblExport;
        private TextBox txtExportFolder;
        private Button btnBrowseExport;
        private Label lblPhotos;
        private TextBox txtPhotosFolder;
        private Button btnOpenPhotos;
        private Label lblAbout;
        private FolderBrowserDialog folderBrowserDialog1;
        private ToolTip toolTip1;
    }
}
