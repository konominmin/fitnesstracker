namespace FitnessTracker
{
    partial class ActivityLog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ActivityLog));
            this.btnhome = new System.Windows.Forms.Button();
            this.btnactivity = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.btnaccount = new System.Windows.Forms.Button();
            this.btnuser = new System.Windows.Forms.Button();
            this.btnclsoe = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnstaffmanagement = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.goaldataview = new System.Windows.Forms.DataGridView();
            this.fitnesstracker = new FitnessTracker.Fitnesstracker();
            this.goaldummyBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.goaldummyTableAdapter = new FitnessTracker.FitnesstrackerTableAdapters.goaldummyTableAdapter();
            this.goalIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.userIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.accountNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ativityIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.activityNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalCalBumDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.goalDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.goalStatusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.goalDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtusername = new System.Windows.Forms.TextBox();
            this.lblactnaem = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.goaldataview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitnesstracker)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.goaldummyBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // btnhome
            // 
            this.btnhome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnhome.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnhome.Location = new System.Drawing.Point(3, 54);
            this.btnhome.Name = "btnhome";
            this.btnhome.Size = new System.Drawing.Size(146, 42);
            this.btnhome.TabIndex = 0;
            this.btnhome.Text = "Home";
            this.btnhome.UseVisualStyleBackColor = true;
            this.btnhome.Click += new System.EventHandler(this.Btnhome_Click);
            // 
            // btnactivity
            // 
            this.btnactivity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnactivity.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnactivity.Location = new System.Drawing.Point(459, 55);
            this.btnactivity.Name = "btnactivity";
            this.btnactivity.Size = new System.Drawing.Size(146, 42);
            this.btnactivity.TabIndex = 3;
            this.btnactivity.Text = "Activity";
            this.btnactivity.UseVisualStyleBackColor = true;
            this.btnactivity.Click += new System.EventHandler(this.Btnactivity_Click);
            // 
            // button2
            // 
            this.button2.Enabled = false;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.button2.Location = new System.Drawing.Point(611, 55);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(146, 42);
            this.button2.TabIndex = 2;
            this.button2.Text = "Activity Log";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.button4.Location = new System.Drawing.Point(920, 56);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(148, 42);
            this.button4.TabIndex = 6;
            this.button4.Text = "Logout";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.Button4_Click);
            // 
            // btnaccount
            // 
            this.btnaccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnaccount.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnaccount.Location = new System.Drawing.Point(763, 56);
            this.btnaccount.Name = "btnaccount";
            this.btnaccount.Size = new System.Drawing.Size(148, 42);
            this.btnaccount.TabIndex = 5;
            this.btnaccount.UseVisualStyleBackColor = true;
            this.btnaccount.Click += new System.EventHandler(this.Btnaccount_Click);
            // 
            // btnuser
            // 
            this.btnuser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnuser.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnuser.Location = new System.Drawing.Point(307, 54);
            this.btnuser.Name = "btnuser";
            this.btnuser.Size = new System.Drawing.Size(146, 42);
            this.btnuser.TabIndex = 27;
            this.btnuser.Text = "User";
            this.btnuser.UseVisualStyleBackColor = true;
            this.btnuser.Click += new System.EventHandler(this.Btnuser_Click);
            // 
            // btnclsoe
            // 
            this.btnclsoe.BackColor = System.Drawing.Color.Transparent;
            this.btnclsoe.BackgroundImage = global::FitnessTracker.Properties.Resources.icons8_close_50;
            this.btnclsoe.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnclsoe.FlatAppearance.BorderSize = 0;
            this.btnclsoe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclsoe.Location = new System.Drawing.Point(1033, 15);
            this.btnclsoe.Name = "btnclsoe";
            this.btnclsoe.Size = new System.Drawing.Size(32, 31);
            this.btnclsoe.TabIndex = 26;
            this.btnclsoe.UseVisualStyleBackColor = false;
            this.btnclsoe.Click += new System.EventHandler(this.Btnclsoe_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(222)))), ((int)(((byte)(203)))));
            this.panel2.Controls.Add(this.btnuser);
            this.panel2.Controls.Add(this.btnclsoe);
            this.panel2.Controls.Add(this.button4);
            this.panel2.Controls.Add(this.btnaccount);
            this.panel2.Controls.Add(this.btnactivity);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.btnstaffmanagement);
            this.panel2.Controls.Add(this.btnhome);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1068, 100);
            this.panel2.TabIndex = 0;
            this.panel2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel2_MouseDown);
            // 
            // btnstaffmanagement
            // 
            this.btnstaffmanagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnstaffmanagement.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnstaffmanagement.Location = new System.Drawing.Point(155, 54);
            this.btnstaffmanagement.Name = "btnstaffmanagement";
            this.btnstaffmanagement.Size = new System.Drawing.Size(146, 42);
            this.btnstaffmanagement.TabIndex = 1;
            this.btnstaffmanagement.Text = "Staff";
            this.btnstaffmanagement.UseVisualStyleBackColor = true;
            this.btnstaffmanagement.Click += new System.EventHandler(this.Btnstaffmanagement_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panel1.BackgroundImage = global::FitnessTracker.Properties.Resources.pngtree_geometric_pattern_white_gold_minimalist_creative_background_image_879782;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.txtusername);
            this.panel1.Controls.Add(this.lblactnaem);
            this.panel1.Controls.Add(this.goaldataview);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1068, 653);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel1_Paint);
            this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel1_MouseDown);
            // 
            // goaldataview
            // 
            this.goaldataview.AutoGenerateColumns = false;
            this.goaldataview.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(222)))), ((int)(((byte)(203)))));
            this.goaldataview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.goaldataview.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.goalIDDataGridViewTextBoxColumn,
            this.userIDDataGridViewTextBoxColumn,
            this.accountNameDataGridViewTextBoxColumn,
            this.ativityIDDataGridViewTextBoxColumn,
            this.activityNameDataGridViewTextBoxColumn,
            this.totalCalBumDataGridViewTextBoxColumn,
            this.goalDataGridViewTextBoxColumn,
            this.goalStatusDataGridViewTextBoxColumn,
            this.goalDateDataGridViewTextBoxColumn});
            this.goaldataview.DataSource = this.goaldummyBindingSource;
            this.goaldataview.Location = new System.Drawing.Point(57, 235);
            this.goaldataview.Name = "goaldataview";
            this.goaldataview.Size = new System.Drawing.Size(945, 369);
            this.goaldataview.TabIndex = 1;
            // 
            // fitnesstracker
            // 
            this.fitnesstracker.DataSetName = "Fitnesstracker";
            this.fitnesstracker.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // goaldummyBindingSource
            // 
            this.goaldummyBindingSource.DataMember = "goaldummy";
            this.goaldummyBindingSource.DataSource = this.fitnesstracker;
            // 
            // goaldummyTableAdapter
            // 
            this.goaldummyTableAdapter.ClearBeforeFill = true;
            // 
            // goalIDDataGridViewTextBoxColumn
            // 
            this.goalIDDataGridViewTextBoxColumn.DataPropertyName = "GoalID";
            this.goalIDDataGridViewTextBoxColumn.HeaderText = "GoalID";
            this.goalIDDataGridViewTextBoxColumn.Name = "goalIDDataGridViewTextBoxColumn";
            // 
            // userIDDataGridViewTextBoxColumn
            // 
            this.userIDDataGridViewTextBoxColumn.DataPropertyName = "UserID";
            this.userIDDataGridViewTextBoxColumn.HeaderText = "UserID";
            this.userIDDataGridViewTextBoxColumn.Name = "userIDDataGridViewTextBoxColumn";
            // 
            // accountNameDataGridViewTextBoxColumn
            // 
            this.accountNameDataGridViewTextBoxColumn.DataPropertyName = "AccountName";
            this.accountNameDataGridViewTextBoxColumn.HeaderText = "AccountName";
            this.accountNameDataGridViewTextBoxColumn.Name = "accountNameDataGridViewTextBoxColumn";
            // 
            // ativityIDDataGridViewTextBoxColumn
            // 
            this.ativityIDDataGridViewTextBoxColumn.DataPropertyName = "AtivityID";
            this.ativityIDDataGridViewTextBoxColumn.HeaderText = "AtivityID";
            this.ativityIDDataGridViewTextBoxColumn.Name = "ativityIDDataGridViewTextBoxColumn";
            // 
            // activityNameDataGridViewTextBoxColumn
            // 
            this.activityNameDataGridViewTextBoxColumn.DataPropertyName = "ActivityName";
            this.activityNameDataGridViewTextBoxColumn.HeaderText = "ActivityName";
            this.activityNameDataGridViewTextBoxColumn.Name = "activityNameDataGridViewTextBoxColumn";
            // 
            // totalCalBumDataGridViewTextBoxColumn
            // 
            this.totalCalBumDataGridViewTextBoxColumn.DataPropertyName = "TotalCalBum";
            this.totalCalBumDataGridViewTextBoxColumn.HeaderText = "TotalCalBum";
            this.totalCalBumDataGridViewTextBoxColumn.Name = "totalCalBumDataGridViewTextBoxColumn";
            // 
            // goalDataGridViewTextBoxColumn
            // 
            this.goalDataGridViewTextBoxColumn.DataPropertyName = "Goal";
            this.goalDataGridViewTextBoxColumn.HeaderText = "Goal";
            this.goalDataGridViewTextBoxColumn.Name = "goalDataGridViewTextBoxColumn";
            // 
            // goalStatusDataGridViewTextBoxColumn
            // 
            this.goalStatusDataGridViewTextBoxColumn.DataPropertyName = "GoalStatus";
            this.goalStatusDataGridViewTextBoxColumn.HeaderText = "GoalStatus";
            this.goalStatusDataGridViewTextBoxColumn.Name = "goalStatusDataGridViewTextBoxColumn";
            // 
            // goalDateDataGridViewTextBoxColumn
            // 
            this.goalDateDataGridViewTextBoxColumn.DataPropertyName = "GoalDate";
            this.goalDateDataGridViewTextBoxColumn.HeaderText = "GoalDate";
            this.goalDateDataGridViewTextBoxColumn.Name = "goalDateDataGridViewTextBoxColumn";
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(622, 157);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(111, 34);
            this.btnSearch.TabIndex = 41;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // txtusername
            // 
            this.txtusername.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.txtusername.Location = new System.Drawing.Point(383, 154);
            this.txtusername.Name = "txtusername";
            this.txtusername.Size = new System.Drawing.Size(199, 32);
            this.txtusername.TabIndex = 43;
            // 
            // lblactnaem
            // 
            this.lblactnaem.AutoSize = true;
            this.lblactnaem.BackColor = System.Drawing.Color.Transparent;
            this.lblactnaem.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblactnaem.Location = new System.Drawing.Point(215, 157);
            this.lblactnaem.Name = "lblactnaem";
            this.lblactnaem.Size = new System.Drawing.Size(159, 24);
            this.lblactnaem.TabIndex = 42;
            this.lblactnaem.Text = "Account Name";
            // 
            // ActivityLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1068, 653);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ActivityLog";
            this.Text = "ActivityLog";
            this.Load += new System.EventHandler(this.ActivityLog_Load);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.goaldataview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitnesstracker)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.goaldummyBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnhome;
        private System.Windows.Forms.Button btnactivity;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnaccount;
        private System.Windows.Forms.Button btnuser;
        private System.Windows.Forms.Button btnclsoe;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnstaffmanagement;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView goaldataview;
        private Fitnesstracker fitnesstracker;
        private System.Windows.Forms.BindingSource goaldummyBindingSource;
        private FitnesstrackerTableAdapters.goaldummyTableAdapter goaldummyTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn goalIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn userIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn accountNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ativityIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn activityNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalCalBumDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn goalDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn goalStatusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn goalDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtusername;
        private System.Windows.Forms.Label lblactnaem;
    }
}