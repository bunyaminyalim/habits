namespace Habits.Forms
{
    partial class MainForms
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
            cmbCategory = new ComboBox();
            cmbHabit = new ComboBox();
            btnSelect = new Button();
            lblSelectedHabit = new Label();
            btnAddPoint = new Button();
            lstHabits = new ListBox();
            groupBox1 = new GroupBox();
            btnRemoveHabit = new Button();
            groupBox2 = new GroupBox();
            btnSubtractPoint = new Button();
            groupBox3 = new GroupBox();
            menuStrip1 = new MenuStrip();
            menuLeaderboard = new ToolStripMenuItem();
            menuLogout = new ToolStripMenuItem();
            menuHabits = new ToolStripMenuItem();
            menuTasks = new ToolStripMenuItem();
            pnlHabits = new Panel();
            pnlLeaderboard = new Panel();
            dgvLeaderboard = new DataGridView();
            pnlTasks = new Panel();
            groupBox5 = new GroupBox();
            lblTaskInfo = new Label();
            btnDeleteTask = new Button();
            btnCompleteTask = new Button();
            lstTasks = new ListBox();
            groupBox4 = new GroupBox();
            btnAddTasks = new Button();
            nudReward = new NumericUpDown();
            dtpDue = new DateTimePicker();
            txtTaskTitle = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            menuStrip1.SuspendLayout();
            pnlHabits.SuspendLayout();
            pnlLeaderboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).BeginInit();
            pnlTasks.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudReward).BeginInit();
            SuspendLayout();
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(15, 34);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(151, 32);
            cmbCategory.TabIndex = 0;
            cmbCategory.Text = "category seç";
            cmbCategory.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // cmbHabit
            // 
            cmbHabit.FormattingEnabled = true;
            cmbHabit.Location = new Point(15, 84);
            cmbHabit.Name = "cmbHabit";
            cmbHabit.Size = new Size(151, 32);
            cmbHabit.TabIndex = 1;
            cmbHabit.Text = "habits seç";
            cmbHabit.SelectedIndexChanged += comboBox1_SelectedIndexChanged_1;
            // 
            // btnSelect
            // 
            btnSelect.BackColor = Color.CornflowerBlue;
            btnSelect.FlatAppearance.BorderSize = 0;
            btnSelect.FlatStyle = FlatStyle.Flat;
            btnSelect.ForeColor = Color.White;
            btnSelect.Location = new Point(189, 84);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(94, 34);
            btnSelect.TabIndex = 2;
            btnSelect.Text = "Seç";
            btnSelect.UseVisualStyleBackColor = false;
            btnSelect.Click += btnSelect_Click_1;
            // 
            // lblSelectedHabit
            // 
            lblSelectedHabit.AutoSize = true;
            lblSelectedHabit.Location = new Point(31, 53);
            lblSelectedHabit.Name = "lblSelectedHabit";
            lblSelectedHabit.Size = new Size(156, 24);
            lblSelectedHabit.TabIndex = 3;
            lblSelectedHabit.Text = "Henüz Habit Seçilmedi";
            // 
            // btnAddPoint
            // 
            btnAddPoint.BackColor = Color.CornflowerBlue;
            btnAddPoint.FlatAppearance.BorderSize = 0;
            btnAddPoint.FlatStyle = FlatStyle.Flat;
            btnAddPoint.ForeColor = Color.White;
            btnAddPoint.Location = new Point(215, 19);
            btnAddPoint.Name = "btnAddPoint";
            btnAddPoint.Size = new Size(94, 34);
            btnAddPoint.TabIndex = 4;
            btnAddPoint.Text = "+Puan";
            btnAddPoint.UseVisualStyleBackColor = false;
            btnAddPoint.Click += btnAddPoint_Click_1;
            // 
            // lstHabits
            // 
            lstHabits.DrawMode = DrawMode.OwnerDrawFixed;
            lstHabits.FormattingEnabled = true;
            lstHabits.Location = new Point(19, 22);
            lstHabits.Name = "lstHabits";
            lstHabits.Size = new Size(340, 124);
            lstHabits.TabIndex = 5;
            lstHabits.DrawItem += lstHabits_DrawItem;
            lstHabits.SelectedIndexChanged += lstHabits_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRemoveHabit);
            groupBox1.Controls.Add(cmbCategory);
            groupBox1.Controls.Add(cmbHabit);
            groupBox1.Controls.Add(btnSelect);
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(300, 140);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kategori ve Habit Seçimi";
            // 
            // btnRemoveHabit
            // 
            btnRemoveHabit.BackColor = Color.CornflowerBlue;
            btnRemoveHabit.FlatAppearance.BorderSize = 0;
            btnRemoveHabit.FlatStyle = FlatStyle.Flat;
            btnRemoveHabit.ForeColor = Color.White;
            btnRemoveHabit.Location = new Point(189, 34);
            btnRemoveHabit.Name = "btnRemoveHabit";
            btnRemoveHabit.Size = new Size(94, 34);
            btnRemoveHabit.TabIndex = 3;
            btnRemoveHabit.Text = "Sil";
            btnRemoveHabit.UseVisualStyleBackColor = false;
            btnRemoveHabit.Click += btnRemoveHabit_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnSubtractPoint);
            groupBox2.Controls.Add(lblSelectedHabit);
            groupBox2.Controls.Add(btnAddPoint);
            groupBox2.Location = new Point(309, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(347, 140);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Puanlama";
            // 
            // btnSubtractPoint
            // 
            btnSubtractPoint.BackColor = Color.CornflowerBlue;
            btnSubtractPoint.FlatAppearance.BorderSize = 0;
            btnSubtractPoint.FlatStyle = FlatStyle.Flat;
            btnSubtractPoint.ForeColor = Color.White;
            btnSubtractPoint.Location = new Point(215, 81);
            btnSubtractPoint.Name = "btnSubtractPoint";
            btnSubtractPoint.Size = new Size(94, 34);
            btnSubtractPoint.TabIndex = 5;
            btnSubtractPoint.Text = "-Puan";
            btnSubtractPoint.UseVisualStyleBackColor = false;
            btnSubtractPoint.Click += btnSubtractPoint_Click_1;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lstHabits);
            groupBox3.Location = new Point(3, 149);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(377, 153);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "Tüm Alışkanlıklar";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuHabits, menuTasks, menuLeaderboard, menuLogout });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(659, 28);
            menuStrip1.TabIndex = 9;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuLeaderboard
            // 
            menuLeaderboard.Name = "menuLeaderboard";
            menuLeaderboard.Size = new Size(125, 24);
            menuLeaderboard.Text = "Liderlik Tablosu";
            menuLeaderboard.Click += menuLeaderboard_Click;
            // 
            // menuLogout
            // 
            menuLogout.Name = "menuLogout";
            menuLogout.Size = new Size(81, 24);
            menuLogout.Text = "Çıkış Yap";
            menuLogout.Click += menuLogout_Click;
            // 
            // menuHabits
            // 
            menuHabits.Name = "menuHabits";
            menuHabits.Size = new Size(119, 24);
            menuHabits.Text = "Alışkanlıklarım";
            menuHabits.Click += menuHabits_Click;
            // 
            // menuTasks
            // 
            menuTasks.Name = "menuTasks";
            menuTasks.Size = new Size(96, 24);
            menuTasks.Text = "Görevlerim";
            menuTasks.Click += menuTasks_Click_1;
            // 
            // pnlHabits
            // 
            pnlHabits.Controls.Add(groupBox1);
            pnlHabits.Controls.Add(groupBox3);
            pnlHabits.Controls.Add(groupBox2);
            pnlHabits.Dock = DockStyle.Fill;
            pnlHabits.Location = new Point(0, 28);
            pnlHabits.Name = "pnlHabits";
            pnlHabits.Size = new Size(659, 319);
            pnlHabits.TabIndex = 10;
            // 
            // pnlLeaderboard
            // 
            pnlLeaderboard.Controls.Add(dgvLeaderboard);
            pnlLeaderboard.Dock = DockStyle.Fill;
            pnlLeaderboard.Location = new Point(0, 28);
            pnlLeaderboard.Name = "pnlLeaderboard";
            pnlLeaderboard.Size = new Size(659, 319);
            pnlLeaderboard.TabIndex = 9;
            // 
            // dgvLeaderboard
            // 
            dgvLeaderboard.AllowUserToAddRows = false;
            dgvLeaderboard.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLeaderboard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLeaderboard.Dock = DockStyle.Fill;
            dgvLeaderboard.Location = new Point(0, 0);
            dgvLeaderboard.Name = "dgvLeaderboard";
            dgvLeaderboard.ReadOnly = true;
            dgvLeaderboard.RowHeadersWidth = 51;
            dgvLeaderboard.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLeaderboard.Size = new Size(659, 319);
            dgvLeaderboard.TabIndex = 0;
            // 
            // pnlTasks
            // 
            pnlTasks.Controls.Add(groupBox5);
            pnlTasks.Controls.Add(groupBox4);
            pnlTasks.Dock = DockStyle.Fill;
            pnlTasks.Location = new Point(0, 28);
            pnlTasks.Name = "pnlTasks";
            pnlTasks.Size = new Size(659, 319);
            pnlTasks.TabIndex = 9;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(lblTaskInfo);
            groupBox5.Controls.Add(btnDeleteTask);
            groupBox5.Controls.Add(btnCompleteTask);
            groupBox5.Controls.Add(lstTasks);
            groupBox5.Location = new Point(340, 37);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(277, 258);
            groupBox5.TabIndex = 1;
            groupBox5.TabStop = false;
            groupBox5.Text = "Görevlerim";
            // 
            // lblTaskInfo
            // 
            lblTaskInfo.AutoSize = true;
            lblTaskInfo.Location = new Point(28, 200);
            lblTaskInfo.Name = "lblTaskInfo";
            lblTaskInfo.Size = new Size(22, 24);
            lblTaskInfo.TabIndex = 3;
            lblTaskInfo.Text = "...";
            // 
            // btnDeleteTask
            // 
            btnDeleteTask.Location = new Point(162, 145);
            btnDeleteTask.Name = "btnDeleteTask";
            btnDeleteTask.Size = new Size(94, 29);
            btnDeleteTask.TabIndex = 2;
            btnDeleteTask.Text = "Sil";
            btnDeleteTask.UseVisualStyleBackColor = true;
            btnDeleteTask.Click += btnDeleteTask_Click_1;
            // 
            // btnCompleteTask
            // 
            btnCompleteTask.Location = new Point(17, 145);
            btnCompleteTask.Name = "btnCompleteTask";
            btnCompleteTask.Size = new Size(94, 29);
            btnCompleteTask.TabIndex = 1;
            btnCompleteTask.Text = "Tamamla";
            btnCompleteTask.UseVisualStyleBackColor = true;
            btnCompleteTask.Click += btnCompleteTask_Click_1;
            // 
            // lstTasks
            // 
            lstTasks.FormattingEnabled = true;
            lstTasks.Location = new Point(17, 28);
            lstTasks.Name = "lstTasks";
            lstTasks.Size = new Size(239, 100);
            lstTasks.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnAddTasks);
            groupBox4.Controls.Add(nudReward);
            groupBox4.Controls.Add(dtpDue);
            groupBox4.Controls.Add(txtTaskTitle);
            groupBox4.Location = new Point(24, 21);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(291, 274);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            groupBox4.Text = "Yeni görev";
            // 
            // btnAddTasks
            // 
            btnAddTasks.Location = new Point(51, 156);
            btnAddTasks.Name = "btnAddTasks";
            btnAddTasks.Size = new Size(94, 29);
            btnAddTasks.TabIndex = 3;
            btnAddTasks.Text = "Ekle";
            btnAddTasks.UseVisualStyleBackColor = true;
            btnAddTasks.Click += btnAddTask_Click_1;
            // 
            // nudReward
            // 
            nudReward.Location = new Point(20, 106);
            nudReward.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudReward.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudReward.Name = "nudReward";
            nudReward.Size = new Size(150, 29);
            nudReward.TabIndex = 2;
            nudReward.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // dtpDue
            // 
            dtpDue.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpDue.Format = DateTimePickerFormat.Custom;
            dtpDue.Location = new Point(20, 71);
            dtpDue.Name = "dtpDue";
            dtpDue.Size = new Size(250, 29);
            dtpDue.TabIndex = 1;
            // 
            // txtTaskTitle
            // 
            txtTaskTitle.Location = new Point(20, 35);
            txtTaskTitle.Name = "txtTaskTitle";
            txtTaskTitle.Size = new Size(125, 29);
            txtTaskTitle.TabIndex = 0;
            // 
            // MainForms
            // 
            AutoScaleDimensions = new SizeF(8F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(659, 347);
            Controls.Add(pnlHabits);
            Controls.Add(pnlLeaderboard);
            Controls.Add(pnlTasks);
            Controls.Add(menuStrip1);
            Font = new Font("Sitka Banner", 10.1999989F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "MainForms";
            Text = "Form1";
            Load += MainForms_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlHabits.ResumeLayout(false);
            pnlLeaderboard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).EndInit();
            pnlTasks.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudReward).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCategory;
        private ComboBox cmbHabit;
        private Button btnSelect;
        private Label lblSelectedHabit;
        private Button btnAddPoint;
        private ListBox lstHabits;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Button btnSubtractPoint;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuLeaderboard;
        private ToolStripMenuItem menuLogout;
        private Panel pnlHabits;
        private Panel pnlLeaderboard;
        private DataGridView dgvLeaderboard;
        private ToolStripMenuItem menuHabits;
        private Button btnRemoveHabit;
        private ToolStripMenuItem menuTasks;
        private Panel pnlTasks;
        private GroupBox groupBox4;
        private Button btnAddTasks;
        private NumericUpDown nudReward;
        private DateTimePicker dtpDue;
        private TextBox txtTaskTitle;
        private GroupBox groupBox5;
        private Label lblTaskInfo;
        private Button btnDeleteTask;
        private Button btnCompleteTask;
        private ListBox lstTasks;
    }
}
