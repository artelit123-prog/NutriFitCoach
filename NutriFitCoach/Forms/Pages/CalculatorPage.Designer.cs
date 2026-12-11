namespace NutriFitCoach.Forms.Pages
{
    partial class CalculatorPage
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
            panelInput = new Panel();
            lblInputTitle = new Label();
            lblClient = new Label();
            cmbClient = new ComboBox();
            lblGender = new Label();
            cmbGender = new ComboBox();
            lblAge = new Label();
            nudAge = new NumericUpDown();
            lblHeight = new Label();
            nudHeight = new NumericUpDown();
            lblWeight = new Label();
            nudWeight = new NumericUpDown();
            lblFormula = new Label();
            cmbFormula = new ComboBox();
            lblActivity = new Label();
            cmbActivity = new ComboBox();
            lblGoal = new Label();
            cmbGoal = new ComboBox();
            lblMacroTitle = new Label();
            lblProteinPct = new Label();
            nudProteinPct = new NumericUpDown();
            lblFatPct = new Label();
            nudFatPct = new NumericUpDown();
            lblCarbsPct = new Label();
            nudCarbsPct = new NumericUpDown();
            lblMacroSum = new Label();
            btnCalculate = new Button();
            btnSaveNorm = new Button();
            panelBmr = new Panel();
            lblBmrTitle = new Label();
            lblBmrValue = new Label();
            lblBmrUnit = new Label();
            panelTdee = new Panel();
            lblTdeeTitle = new Label();
            lblTdeeValue = new Label();
            lblTdeeUnit = new Label();
            panelTarget = new Panel();
            lblTargetTitle = new Label();
            lblTargetValue = new Label();
            lblTargetUnit = new Label();
            panelProtein = new Panel();
            lblProteinTitle = new Label();
            lblProteinValue = new Label();
            lblProteinUnit = new Label();
            panelFat = new Panel();
            lblFatTitle = new Label();
            lblFatValue = new Label();
            lblFatUnit = new Label();
            panelCarbs = new Panel();
            lblCarbsTitle = new Label();
            lblCarbsValue = new Label();
            lblCarbsUnit = new Label();
            lblDisclaimer = new Label();
            errorProvider1 = new ErrorProvider(components);
            toolTip1 = new ToolTip(components);
            panelInput.SuspendLayout();
            panelBmr.SuspendLayout();
            panelTdee.SuspendLayout();
            panelTarget.SuspendLayout();
            panelProtein.SuspendLayout();
            panelFat.SuspendLayout();
            panelCarbs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudProteinPct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFatPct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCarbsPct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            //
            // panelInput
            //
            panelInput.Controls.Add(lblInputTitle);
            panelInput.Controls.Add(lblClient);
            panelInput.Controls.Add(cmbClient);
            panelInput.Controls.Add(lblGender);
            panelInput.Controls.Add(cmbGender);
            panelInput.Controls.Add(lblAge);
            panelInput.Controls.Add(nudAge);
            panelInput.Controls.Add(lblHeight);
            panelInput.Controls.Add(nudHeight);
            panelInput.Controls.Add(lblWeight);
            panelInput.Controls.Add(nudWeight);
            panelInput.Controls.Add(lblFormula);
            panelInput.Controls.Add(cmbFormula);
            panelInput.Controls.Add(lblActivity);
            panelInput.Controls.Add(cmbActivity);
            panelInput.Controls.Add(lblGoal);
            panelInput.Controls.Add(cmbGoal);
            panelInput.Controls.Add(lblMacroTitle);
            panelInput.Controls.Add(lblProteinPct);
            panelInput.Controls.Add(nudProteinPct);
            panelInput.Controls.Add(lblFatPct);
            panelInput.Controls.Add(nudFatPct);
            panelInput.Controls.Add(lblCarbsPct);
            panelInput.Controls.Add(nudCarbsPct);
            panelInput.Controls.Add(lblMacroSum);
            panelInput.Controls.Add(btnCalculate);
            panelInput.Controls.Add(btnSaveNorm);
            panelInput.BackColor = Color.FromArgb(42, 45, 50);
            panelInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panelInput.Location = new Point(0, 0);
            panelInput.Name = "panelInput";
            panelInput.Size = new Size(440, 648);
            //
            // lblInputTitle
            //
            lblInputTitle.AutoSize = true;
            lblInputTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInputTitle.ForeColor = Color.White;
            lblInputTitle.Location = new Point(16, 12);
            lblInputTitle.Name = "lblInputTitle";
            lblInputTitle.Text = "Дані для розрахунку";
            //
            // lblClient
            //
            lblClient.AutoSize = true;
            lblClient.Font = new Font("Segoe UI", 10F);
            lblClient.ForeColor = Color.FromArgb(180, 185, 190);
            lblClient.Location = new Point(16, 54);
            lblClient.Name = "lblClient";
            lblClient.Text = "Клієнт";
            //
            // cmbClient
            //
            cmbClient.BackColor = Color.FromArgb(55, 59, 66);
            cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClient.FlatStyle = FlatStyle.Flat;
            cmbClient.Font = new Font("Segoe UI", 10F);
            cmbClient.ForeColor = Color.White;
            cmbClient.FormattingEnabled = true;
            cmbClient.Location = new Point(150, 50);
            cmbClient.Name = "cmbClient";
            cmbClient.Size = new Size(270, 31);
            cmbClient.SelectedIndexChanged += cmbClient_SelectedIndexChanged;
            //
            // lblGender
            //
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 10F);
            lblGender.ForeColor = Color.FromArgb(180, 185, 190);
            lblGender.Location = new Point(16, 92);
            lblGender.Name = "lblGender";
            lblGender.Text = "Стать";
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
            cmbGender.Location = new Point(150, 88);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(270, 31);
            //
            // lblAge
            //
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 10F);
            lblAge.ForeColor = Color.FromArgb(180, 185, 190);
            lblAge.Location = new Point(16, 130);
            lblAge.Name = "lblAge";
            lblAge.Text = "Вік, років";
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
            nudAge.Size = new Size(270, 30);
            nudAge.TextAlign = HorizontalAlignment.Right;
            nudAge.Value = new decimal(new int[] { 30, 0, 0, 0 });
            //
            // lblHeight
            //
            lblHeight.AutoSize = true;
            lblHeight.Font = new Font("Segoe UI", 10F);
            lblHeight.ForeColor = Color.FromArgb(180, 185, 190);
            lblHeight.Location = new Point(16, 168);
            lblHeight.Name = "lblHeight";
            lblHeight.Text = "Зріст, см";
            //
            // nudHeight
            //
            nudHeight.BackColor = Color.FromArgb(55, 59, 66);
            nudHeight.BorderStyle = BorderStyle.FixedSingle;
            nudHeight.DecimalPlaces = 1;
            nudHeight.Font = new Font("Segoe UI", 10F);
            nudHeight.ForeColor = Color.White;
            nudHeight.Location = new Point(150, 164);
            nudHeight.Maximum = new decimal(new int[] { 250, 0, 0, 0 });
            nudHeight.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudHeight.Name = "nudHeight";
            nudHeight.Size = new Size(270, 30);
            nudHeight.TextAlign = HorizontalAlignment.Right;
            nudHeight.Value = new decimal(new int[] { 170, 0, 0, 0 });
            //
            // lblWeight
            //
            lblWeight.AutoSize = true;
            lblWeight.Font = new Font("Segoe UI", 10F);
            lblWeight.ForeColor = Color.FromArgb(180, 185, 190);
            lblWeight.Location = new Point(16, 206);
            lblWeight.Name = "lblWeight";
            lblWeight.Text = "Вага, кг";
            //
            // nudWeight
            //
            nudWeight.BackColor = Color.FromArgb(55, 59, 66);
            nudWeight.BorderStyle = BorderStyle.FixedSingle;
            nudWeight.DecimalPlaces = 1;
            nudWeight.Font = new Font("Segoe UI", 10F);
            nudWeight.ForeColor = Color.White;
            nudWeight.Location = new Point(150, 202);
            nudWeight.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudWeight.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            nudWeight.Name = "nudWeight";
            nudWeight.Size = new Size(270, 30);
            nudWeight.TextAlign = HorizontalAlignment.Right;
            nudWeight.Value = new decimal(new int[] { 70, 0, 0, 0 });
            //
            // lblFormula
            //
            lblFormula.AutoSize = true;
            lblFormula.Font = new Font("Segoe UI", 10F);
            lblFormula.ForeColor = Color.FromArgb(180, 185, 190);
            lblFormula.Location = new Point(16, 244);
            lblFormula.Name = "lblFormula";
            lblFormula.Text = "Формула";
            //
            // cmbFormula
            //
            cmbFormula.Items.AddRange(new object[] { "Міффліна — Сан Жеора", "Харріса — Бенедикта" });
            cmbFormula.BackColor = Color.FromArgb(55, 59, 66);
            cmbFormula.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormula.FlatStyle = FlatStyle.Flat;
            cmbFormula.Font = new Font("Segoe UI", 10F);
            cmbFormula.ForeColor = Color.White;
            cmbFormula.FormattingEnabled = true;
            cmbFormula.Location = new Point(150, 240);
            cmbFormula.Name = "cmbFormula";
            cmbFormula.Size = new Size(270, 31);
            //
            // lblActivity
            //
            lblActivity.AutoSize = true;
            lblActivity.Font = new Font("Segoe UI", 10F);
            lblActivity.ForeColor = Color.FromArgb(180, 185, 190);
            lblActivity.Location = new Point(16, 282);
            lblActivity.Name = "lblActivity";
            lblActivity.Text = "Активність";
            //
            // cmbActivity
            //
            cmbActivity.BackColor = Color.FromArgb(55, 59, 66);
            cmbActivity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActivity.FlatStyle = FlatStyle.Flat;
            cmbActivity.Font = new Font("Segoe UI", 10F);
            cmbActivity.ForeColor = Color.White;
            cmbActivity.FormattingEnabled = true;
            cmbActivity.Location = new Point(150, 278);
            cmbActivity.Name = "cmbActivity";
            cmbActivity.Size = new Size(270, 31);
            //
            // lblGoal
            //
            lblGoal.AutoSize = true;
            lblGoal.Font = new Font("Segoe UI", 10F);
            lblGoal.ForeColor = Color.FromArgb(180, 185, 190);
            lblGoal.Location = new Point(16, 320);
            lblGoal.Name = "lblGoal";
            lblGoal.Text = "Ціль";
            //
            // cmbGoal
            //
            cmbGoal.Items.AddRange(new object[] { "Підтримання ваги", "Набір маси", "Зміна харчування без цілі щодо ваги" });
            cmbGoal.BackColor = Color.FromArgb(55, 59, 66);
            cmbGoal.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGoal.FlatStyle = FlatStyle.Flat;
            cmbGoal.Font = new Font("Segoe UI", 10F);
            cmbGoal.ForeColor = Color.White;
            cmbGoal.FormattingEnabled = true;
            cmbGoal.Location = new Point(150, 316);
            cmbGoal.Name = "cmbGoal";
            cmbGoal.Size = new Size(270, 31);
            //
            // lblMacroTitle
            //
            lblMacroTitle.AutoSize = true;
            lblMacroTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblMacroTitle.ForeColor = Color.White;
            lblMacroTitle.Location = new Point(16, 364);
            lblMacroTitle.Name = "lblMacroTitle";
            lblMacroTitle.Text = "Розподіл БЖВ, %";
            //
            // lblProteinPct
            //
            lblProteinPct.AutoSize = true;
            lblProteinPct.Font = new Font("Segoe UI", 10F);
            lblProteinPct.ForeColor = Color.FromArgb(180, 185, 190);
            lblProteinPct.Location = new Point(16, 398);
            lblProteinPct.Name = "lblProteinPct";
            lblProteinPct.Text = "Білки";
            //
            // nudProteinPct
            //
            nudProteinPct.BackColor = Color.FromArgb(55, 59, 66);
            nudProteinPct.BorderStyle = BorderStyle.FixedSingle;
            nudProteinPct.Font = new Font("Segoe UI", 10F);
            nudProteinPct.ForeColor = Color.White;
            nudProteinPct.Location = new Point(150, 394);
            nudProteinPct.Maximum = new decimal(new int[] { 70, 0, 0, 0 });
            nudProteinPct.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudProteinPct.Name = "nudProteinPct";
            nudProteinPct.Size = new Size(90, 30);
            nudProteinPct.TextAlign = HorizontalAlignment.Right;
            nudProteinPct.Value = new decimal(new int[] { 30, 0, 0, 0 });
            nudProteinPct.ValueChanged += nudMacro_ValueChanged;
            //
            // lblFatPct
            //
            lblFatPct.AutoSize = true;
            lblFatPct.Font = new Font("Segoe UI", 10F);
            lblFatPct.ForeColor = Color.FromArgb(180, 185, 190);
            lblFatPct.Location = new Point(16, 436);
            lblFatPct.Name = "lblFatPct";
            lblFatPct.Text = "Жири";
            //
            // nudFatPct
            //
            nudFatPct.BackColor = Color.FromArgb(55, 59, 66);
            nudFatPct.BorderStyle = BorderStyle.FixedSingle;
            nudFatPct.Font = new Font("Segoe UI", 10F);
            nudFatPct.ForeColor = Color.White;
            nudFatPct.Location = new Point(150, 432);
            nudFatPct.Maximum = new decimal(new int[] { 70, 0, 0, 0 });
            nudFatPct.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nudFatPct.Name = "nudFatPct";
            nudFatPct.Size = new Size(90, 30);
            nudFatPct.TextAlign = HorizontalAlignment.Right;
            nudFatPct.Value = new decimal(new int[] { 30, 0, 0, 0 });
            nudFatPct.ValueChanged += nudMacro_ValueChanged;
            //
            // lblCarbsPct
            //
            lblCarbsPct.AutoSize = true;
            lblCarbsPct.Font = new Font("Segoe UI", 10F);
            lblCarbsPct.ForeColor = Color.FromArgb(180, 185, 190);
            lblCarbsPct.Location = new Point(16, 474);
            lblCarbsPct.Name = "lblCarbsPct";
            lblCarbsPct.Text = "Вуглеводи";
            //
            // nudCarbsPct
            //
            nudCarbsPct.BackColor = Color.FromArgb(55, 59, 66);
            nudCarbsPct.BorderStyle = BorderStyle.FixedSingle;
            nudCarbsPct.Font = new Font("Segoe UI", 10F);
            nudCarbsPct.ForeColor = Color.White;
            nudCarbsPct.Location = new Point(150, 470);
            nudCarbsPct.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            nudCarbsPct.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudCarbsPct.Name = "nudCarbsPct";
            nudCarbsPct.Size = new Size(90, 30);
            nudCarbsPct.TextAlign = HorizontalAlignment.Right;
            nudCarbsPct.Value = new decimal(new int[] { 40, 0, 0, 0 });
            nudCarbsPct.ValueChanged += nudMacro_ValueChanged;
            //
            // lblMacroSum
            //
            lblMacroSum.AutoSize = true;
            lblMacroSum.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblMacroSum.ForeColor = Color.FromArgb(46, 204, 113);
            lblMacroSum.Location = new Point(256, 434);
            lblMacroSum.Name = "lblMacroSum";
            lblMacroSum.Text = "Сума: 100%";
            //
            // btnCalculate
            //
            btnCalculate.BackColor = Color.FromArgb(46, 204, 113);
            btnCalculate.Cursor = Cursors.Hand;
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(16, 524);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(404, 42);
            btnCalculate.Text = "Розрахувати";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            //
            // btnSaveNorm
            //
            btnSaveNorm.BackColor = Color.FromArgb(55, 59, 66);
            btnSaveNorm.Cursor = Cursors.Hand;
            btnSaveNorm.FlatAppearance.BorderSize = 0;
            btnSaveNorm.FlatStyle = FlatStyle.Flat;
            btnSaveNorm.Font = new Font("Segoe UI", 10F);
            btnSaveNorm.ForeColor = Color.White;
            btnSaveNorm.Location = new Point(16, 576);
            btnSaveNorm.Name = "btnSaveNorm";
            btnSaveNorm.Size = new Size(404, 42);
            btnSaveNorm.Text = "Зберегти норму клієнту";
            btnSaveNorm.UseVisualStyleBackColor = false;
            toolTip1.SetToolTip(btnSaveNorm, "Норму буде використано в конструкторі раціону");
            btnSaveNorm.Click += btnSaveNorm_Click;
            //
            // panelBmr
            //
            panelBmr.Controls.Add(lblBmrTitle);
            panelBmr.Controls.Add(lblBmrValue);
            panelBmr.Controls.Add(lblBmrUnit);
            panelBmr.BackColor = Color.FromArgb(42, 45, 50);
            panelBmr.Location = new Point(460, 0);
            panelBmr.Name = "panelBmr";
            panelBmr.Size = new Size(258, 114);
            //
            // lblBmrTitle
            //
            lblBmrTitle.AutoSize = true;
            lblBmrTitle.Font = new Font("Segoe UI", 9.5F);
            lblBmrTitle.ForeColor = Color.FromArgb(180, 185, 190);
            lblBmrTitle.Location = new Point(16, 14);
            lblBmrTitle.Name = "lblBmrTitle";
            lblBmrTitle.Text = "БАЗОВИЙ ОБМІН (БОО)";
            //
            // lblBmrValue
            //
            lblBmrValue.AutoSize = true;
            lblBmrValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBmrValue.ForeColor = Color.White;
            lblBmrValue.Location = new Point(14, 38);
            lblBmrValue.Name = "lblBmrValue";
            lblBmrValue.Text = "—";
            //
            // lblBmrUnit
            //
            lblBmrUnit.AutoSize = true;
            lblBmrUnit.Font = new Font("Segoe UI", 9F);
            lblBmrUnit.ForeColor = Color.FromArgb(180, 185, 190);
            lblBmrUnit.Location = new Point(16, 86);
            lblBmrUnit.Name = "lblBmrUnit";
            lblBmrUnit.Text = "ккал / добу";
            //
            // panelTdee
            //
            panelTdee.Controls.Add(lblTdeeTitle);
            panelTdee.Controls.Add(lblTdeeValue);
            panelTdee.Controls.Add(lblTdeeUnit);
            panelTdee.BackColor = Color.FromArgb(42, 45, 50);
            panelTdee.Location = new Point(734, 0);
            panelTdee.Name = "panelTdee";
            panelTdee.Size = new Size(258, 114);
            //
            // lblTdeeTitle
            //
            lblTdeeTitle.AutoSize = true;
            lblTdeeTitle.Font = new Font("Segoe UI", 9.5F);
            lblTdeeTitle.ForeColor = Color.FromArgb(180, 185, 190);
            lblTdeeTitle.Location = new Point(16, 14);
            lblTdeeTitle.Name = "lblTdeeTitle";
            lblTdeeTitle.Text = "ДОБОВА ЕНЕРГОВИТРАТА";
            //
            // lblTdeeValue
            //
            lblTdeeValue.AutoSize = true;
            lblTdeeValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTdeeValue.ForeColor = Color.White;
            lblTdeeValue.Location = new Point(14, 38);
            lblTdeeValue.Name = "lblTdeeValue";
            lblTdeeValue.Text = "—";
            //
            // lblTdeeUnit
            //
            lblTdeeUnit.AutoSize = true;
            lblTdeeUnit.Font = new Font("Segoe UI", 9F);
            lblTdeeUnit.ForeColor = Color.FromArgb(180, 185, 190);
            lblTdeeUnit.Location = new Point(16, 86);
            lblTdeeUnit.Name = "lblTdeeUnit";
            lblTdeeUnit.Text = "ккал / добу";
            //
            // panelTarget
            //
            panelTarget.Controls.Add(lblTargetTitle);
            panelTarget.Controls.Add(lblTargetValue);
            panelTarget.Controls.Add(lblTargetUnit);
            panelTarget.BackColor = Color.FromArgb(42, 45, 50);
            panelTarget.Location = new Point(460, 130);
            panelTarget.Name = "panelTarget";
            panelTarget.Size = new Size(258, 114);
            //
            // lblTargetTitle
            //
            lblTargetTitle.AutoSize = true;
            lblTargetTitle.Font = new Font("Segoe UI", 9.5F);
            lblTargetTitle.ForeColor = Color.FromArgb(180, 185, 190);
            lblTargetTitle.Location = new Point(16, 14);
            lblTargetTitle.Name = "lblTargetTitle";
            lblTargetTitle.Text = "ОРІЄНТОВНА НОРМА";
            //
            // lblTargetValue
            //
            lblTargetValue.AutoSize = true;
            lblTargetValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTargetValue.ForeColor = Color.FromArgb(46, 204, 113);
            lblTargetValue.Location = new Point(14, 38);
            lblTargetValue.Name = "lblTargetValue";
            lblTargetValue.Text = "—";
            //
            // lblTargetUnit
            //
            lblTargetUnit.AutoSize = true;
            lblTargetUnit.Font = new Font("Segoe UI", 9F);
            lblTargetUnit.ForeColor = Color.FromArgb(180, 185, 190);
            lblTargetUnit.Location = new Point(16, 86);
            lblTargetUnit.Name = "lblTargetUnit";
            lblTargetUnit.Text = "ккал / добу";
            //
            // panelProtein
            //
            panelProtein.Controls.Add(lblProteinTitle);
            panelProtein.Controls.Add(lblProteinValue);
            panelProtein.Controls.Add(lblProteinUnit);
            panelProtein.BackColor = Color.FromArgb(42, 45, 50);
            panelProtein.Location = new Point(734, 130);
            panelProtein.Name = "panelProtein";
            panelProtein.Size = new Size(258, 114);
            //
            // lblProteinTitle
            //
            lblProteinTitle.AutoSize = true;
            lblProteinTitle.Font = new Font("Segoe UI", 9.5F);
            lblProteinTitle.ForeColor = Color.FromArgb(180, 185, 190);
            lblProteinTitle.Location = new Point(16, 14);
            lblProteinTitle.Name = "lblProteinTitle";
            lblProteinTitle.Text = "БІЛКИ";
            //
            // lblProteinValue
            //
            lblProteinValue.AutoSize = true;
            lblProteinValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblProteinValue.ForeColor = Color.White;
            lblProteinValue.Location = new Point(14, 38);
            lblProteinValue.Name = "lblProteinValue";
            lblProteinValue.Text = "—";
            //
            // lblProteinUnit
            //
            lblProteinUnit.AutoSize = true;
            lblProteinUnit.Font = new Font("Segoe UI", 9F);
            lblProteinUnit.ForeColor = Color.FromArgb(180, 185, 190);
            lblProteinUnit.Location = new Point(16, 86);
            lblProteinUnit.Name = "lblProteinUnit";
            lblProteinUnit.Text = "г / добу";
            //
            // panelFat
            //
            panelFat.Controls.Add(lblFatTitle);
            panelFat.Controls.Add(lblFatValue);
            panelFat.Controls.Add(lblFatUnit);
            panelFat.BackColor = Color.FromArgb(42, 45, 50);
            panelFat.Location = new Point(460, 260);
            panelFat.Name = "panelFat";
            panelFat.Size = new Size(258, 114);
            //
            // lblFatTitle
            //
            lblFatTitle.AutoSize = true;
            lblFatTitle.Font = new Font("Segoe UI", 9.5F);
            lblFatTitle.ForeColor = Color.FromArgb(180, 185, 190);
            lblFatTitle.Location = new Point(16, 14);
            lblFatTitle.Name = "lblFatTitle";
            lblFatTitle.Text = "ЖИРИ";
            //
            // lblFatValue
            //
            lblFatValue.AutoSize = true;
            lblFatValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblFatValue.ForeColor = Color.White;
            lblFatValue.Location = new Point(14, 38);
            lblFatValue.Name = "lblFatValue";
            lblFatValue.Text = "—";
            //
            // lblFatUnit
            //
            lblFatUnit.AutoSize = true;
            lblFatUnit.Font = new Font("Segoe UI", 9F);
            lblFatUnit.ForeColor = Color.FromArgb(180, 185, 190);
            lblFatUnit.Location = new Point(16, 86);
            lblFatUnit.Name = "lblFatUnit";
            lblFatUnit.Text = "г / добу";
            //
            // panelCarbs
            //
            panelCarbs.Controls.Add(lblCarbsTitle);
            panelCarbs.Controls.Add(lblCarbsValue);
            panelCarbs.Controls.Add(lblCarbsUnit);
            panelCarbs.BackColor = Color.FromArgb(42, 45, 50);
            panelCarbs.Location = new Point(734, 260);
            panelCarbs.Name = "panelCarbs";
            panelCarbs.Size = new Size(258, 114);
            //
            // lblCarbsTitle
            //
            lblCarbsTitle.AutoSize = true;
            lblCarbsTitle.Font = new Font("Segoe UI", 9.5F);
            lblCarbsTitle.ForeColor = Color.FromArgb(180, 185, 190);
            lblCarbsTitle.Location = new Point(16, 14);
            lblCarbsTitle.Name = "lblCarbsTitle";
            lblCarbsTitle.Text = "ВУГЛЕВОДИ";
            //
            // lblCarbsValue
            //
            lblCarbsValue.AutoSize = true;
            lblCarbsValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblCarbsValue.ForeColor = Color.White;
            lblCarbsValue.Location = new Point(14, 38);
            lblCarbsValue.Name = "lblCarbsValue";
            lblCarbsValue.Text = "—";
            //
            // lblCarbsUnit
            //
            lblCarbsUnit.AutoSize = true;
            lblCarbsUnit.Font = new Font("Segoe UI", 9F);
            lblCarbsUnit.ForeColor = Color.FromArgb(180, 185, 190);
            lblCarbsUnit.Location = new Point(16, 86);
            lblCarbsUnit.Name = "lblCarbsUnit";
            lblCarbsUnit.Text = "г / добу";
            //
            // lblDisclaimer
            //
            lblDisclaimer.Font = new Font("Segoe UI", 9.5F);
            lblDisclaimer.ForeColor = Color.FromArgb(180, 185, 190);
            lblDisclaimer.Location = new Point(460, 400);
            lblDisclaimer.Name = "lblDisclaimer";
            lblDisclaimer.Size = new Size(532, 70);
            lblDisclaimer.Text = "Результати є орієнтовними навчально-інформаційними оцінками, а не медичними призначеннями. Програма не пропонує обмеження калорій — для цього потрібна консультація лікаря або дієтолога.";
            //
            // errorProvider1
            //
            errorProvider1.ContainerControl = this;
            //
            // toolTip1
            //
            //
            // CalculatorPage
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 32, 36);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.White;
            Name = "CalculatorPage";
            Size = new Size(992, 648);
            Controls.Add(panelInput);
            Controls.Add(panelBmr);
            Controls.Add(panelTdee);
            Controls.Add(panelTarget);
            Controls.Add(panelProtein);
            Controls.Add(panelFat);
            Controls.Add(panelCarbs);
            Controls.Add(lblDisclaimer);
            Load += Page_Load;
            ((System.ComponentModel.ISupportInitialize)nudAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudProteinPct).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFatPct).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCarbsPct).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            panelInput.ResumeLayout(false);
            panelInput.PerformLayout();
            panelBmr.ResumeLayout(false);
            panelBmr.PerformLayout();
            panelTdee.ResumeLayout(false);
            panelTdee.PerformLayout();
            panelTarget.ResumeLayout(false);
            panelTarget.PerformLayout();
            panelProtein.ResumeLayout(false);
            panelProtein.PerformLayout();
            panelFat.ResumeLayout(false);
            panelFat.PerformLayout();
            panelCarbs.ResumeLayout(false);
            panelCarbs.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelInput;
        private Label lblInputTitle;
        private Label lblClient;
        private ComboBox cmbClient;
        private Label lblGender;
        private ComboBox cmbGender;
        private Label lblAge;
        private NumericUpDown nudAge;
        private Label lblHeight;
        private NumericUpDown nudHeight;
        private Label lblWeight;
        private NumericUpDown nudWeight;
        private Label lblFormula;
        private ComboBox cmbFormula;
        private Label lblActivity;
        private ComboBox cmbActivity;
        private Label lblGoal;
        private ComboBox cmbGoal;
        private Label lblMacroTitle;
        private Label lblProteinPct;
        private NumericUpDown nudProteinPct;
        private Label lblFatPct;
        private NumericUpDown nudFatPct;
        private Label lblCarbsPct;
        private NumericUpDown nudCarbsPct;
        private Label lblMacroSum;
        private Button btnCalculate;
        private Button btnSaveNorm;
        private Panel panelBmr;
        private Label lblBmrTitle;
        private Label lblBmrValue;
        private Label lblBmrUnit;
        private Panel panelTdee;
        private Label lblTdeeTitle;
        private Label lblTdeeValue;
        private Label lblTdeeUnit;
        private Panel panelTarget;
        private Label lblTargetTitle;
        private Label lblTargetValue;
        private Label lblTargetUnit;
        private Panel panelProtein;
        private Label lblProteinTitle;
        private Label lblProteinValue;
        private Label lblProteinUnit;
        private Panel panelFat;
        private Label lblFatTitle;
        private Label lblFatValue;
        private Label lblFatUnit;
        private Panel panelCarbs;
        private Label lblCarbsTitle;
        private Label lblCarbsValue;
        private Label lblCarbsUnit;
        private Label lblDisclaimer;
        private ErrorProvider errorProvider1;
        private ToolTip toolTip1;
    }
}
