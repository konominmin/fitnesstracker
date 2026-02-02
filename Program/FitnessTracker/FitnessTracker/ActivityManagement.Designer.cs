namespace FitnessTracker
{
    partial class ActivityManagement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ActivityManagement));
            this.activityBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.fitnesstracker = new FitnessTracker.Fitnesstracker();
            this.activityTableAdapter = new FitnessTracker.FitnesstrackerTableAdapters.ActivityTableAdapter();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnclear = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.txtMetric3 = new System.Windows.Forms.TextBox();
            this.txtMetric2 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtMetric1 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtActivityID = new System.Windows.Forms.TextBox();
            this.txtActivityname = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.DGVActivity = new System.Windows.Forms.DataGridView();
            this.ativityIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.activityNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metric1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metric2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metric3DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnuser = new System.Windows.Forms.Button();
            this.btnclsoe = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.btnaccount = new System.Windows.Forms.Button();
            this.btnactivity = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnstaffmanagement = new System.Windows.Forms.Button();
            this.btnhome = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.activityBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitnesstracker)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVActivity)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // activityBindingSource
            // 
            this.activityBindingSource.DataMember = "Activity";
            this.activityBindingSource.DataSource = this.fitnesstracker;
            // 
            // fitnesstracker
            // 
            this.fitnesstracker.DataSetName = "Fitnesstracker";
            this.fitnesstracker.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // activityTableAdapter
            // 
            this.activityTableAdapter.ClearBeforeFill = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panel1.BackgroundImage = global::FitnessTracker.Properties.Resources.pngtree_geometric_pattern_white_gold_minimalist_creative_background_image_879782;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.btnclear);
            this.panel1.Controls.Add(this.btndelete);
            this.panel1.Controls.Add(this.btnupdate);
            this.panel1.Controls.Add(this.btnRegister);
            this.panel1.Controls.Add(this.txtMetric3);
            this.panel1.Controls.Add(this.txtMetric2);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtMetric1);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.txtActivityID);
            this.panel1.Controls.Add(this.txtActivityname);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.DGVActivity);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1068, 653);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel1_Paint);
            this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel1_MouseDown);
            // 
            // btnclear
            // 
            this.btnclear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.Location = new System.Drawing.Point(729, 543);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(87, 34);
            this.btnclear.TabIndex = 48;
            this.btnclear.Text = "Clear";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.Btnclear_Click);
            // 
            // btndelete
            // 
            this.btndelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndelete.Location = new System.Drawing.Point(577, 543);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(87, 34);
            this.btndelete.TabIndex = 47;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.Btndelete_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdate.Location = new System.Drawing.Point(419, 543);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(87, 34);
            this.btnupdate.TabIndex = 46;
            this.btnupdate.Text = "Update";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.Btnupdate_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegister.Location = new System.Drawing.Point(265, 543);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(87, 34);
            this.btnRegister.TabIndex = 45;
            this.btnRegister.Text = "Register ";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.BtnRegister_Click);
            // 
            // txtMetric3
            // 
            this.txtMetric3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.txtMetric3.Location = new System.Drawing.Point(683, 476);
            this.txtMetric3.Name = "txtMetric3";
            this.txtMetric3.Size = new System.Drawing.Size(185, 32);
            this.txtMetric3.TabIndex = 44;
            // 
            // txtMetric2
            // 
            this.txtMetric2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.txtMetric2.Location = new System.Drawing.Point(683, 420);
            this.txtMetric2.Name = "txtMetric2";
            this.txtMetric2.Size = new System.Drawing.Size(185, 32);
            this.txtMetric2.TabIndex = 43;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(213)))), ((int)(((byte)(211)))));
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(568, 423);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(85, 24);
            this.label6.TabIndex = 42;
            this.label6.Text = "Metric2";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(213)))), ((int)(((byte)(211)))));
            this.label5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(568, 485);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 24);
            this.label5.TabIndex = 41;
            this.label5.Text = "Metric3";
            // 
            // txtMetric1
            // 
            this.txtMetric1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.txtMetric1.Location = new System.Drawing.Point(683, 358);
            this.txtMetric1.Name = "txtMetric1";
            this.txtMetric1.Size = new System.Drawing.Size(185, 32);
            this.txtMetric1.TabIndex = 40;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(213)))), ((int)(((byte)(211)))));
            this.label8.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(568, 367);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(85, 24);
            this.label8.TabIndex = 39;
            this.label8.Text = "Metric1";
            // 
            // txtActivityID
            // 
            this.txtActivityID.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.txtActivityID.Location = new System.Drawing.Point(357, 359);
            this.txtActivityID.Name = "txtActivityID";
            this.txtActivityID.Size = new System.Drawing.Size(185, 32);
            this.txtActivityID.TabIndex = 38;
            // 
            // txtActivityname
            // 
            this.txtActivityname.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.txtActivityname.Location = new System.Drawing.Point(357, 419);
            this.txtActivityname.Name = "txtActivityname";
            this.txtActivityname.Size = new System.Drawing.Size(185, 32);
            this.txtActivityname.TabIndex = 37;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(213)))), ((int)(((byte)(211)))));
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(170, 367);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 24);
            this.label2.TabIndex = 35;
            this.label2.Text = "Activity ID";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(213)))), ((int)(((byte)(211)))));
            this.label10.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(171, 428);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(149, 24);
            this.label10.TabIndex = 36;
            this.label10.Text = "Activity Name";
            // 
            // DGVActivity
            // 
            this.DGVActivity.AutoGenerateColumns = false;
            this.DGVActivity.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(222)))), ((int)(((byte)(203)))));
            this.DGVActivity.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVActivity.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ativityIDDataGridViewTextBoxColumn,
            this.activityNameDataGridViewTextBoxColumn,
            this.metric1DataGridViewTextBoxColumn,
            this.metric2DataGridViewTextBoxColumn,
            this.metric3DataGridViewTextBoxColumn});
            this.DGVActivity.DataSource = this.activityBindingSource;
            this.DGVActivity.Location = new System.Drawing.Point(268, 154);
            this.DGVActivity.Name = "DGVActivity";
            this.DGVActivity.Size = new System.Drawing.Size(545, 150);
            this.DGVActivity.TabIndex = 1;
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
            // metric1DataGridViewTextBoxColumn
            // 
            this.metric1DataGridViewTextBoxColumn.DataPropertyName = "Metric1";
            this.metric1DataGridViewTextBoxColumn.HeaderText = "Metric1";
            this.metric1DataGridViewTextBoxColumn.Name = "metric1DataGridViewTextBoxColumn";
            // 
            // metric2DataGridViewTextBoxColumn
            // 
            this.metric2DataGridViewTextBoxColumn.DataPropertyName = "Metric2";
            this.metric2DataGridViewTextBoxColumn.HeaderText = "Metric2";
            this.metric2DataGridViewTextBoxColumn.Name = "metric2DataGridViewTextBoxColumn";
            // 
            // metric3DataGridViewTextBoxColumn
            // 
            this.metric3DataGridViewTextBoxColumn.DataPropertyName = "Metric3";
            this.metric3DataGridViewTextBoxColumn.HeaderText = "Metric3";
            this.metric3DataGridViewTextBoxColumn.Name = "metric3DataGridViewTextBoxColumn";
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
            this.btnclsoe.Text = " ";
            this.btnclsoe.UseVisualStyleBackColor = false;
            this.btnclsoe.Click += new System.EventHandler(this.Btnclsoe_Click);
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
            // btnactivity
            // 
            this.btnactivity.Enabled = false;
            this.btnactivity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnactivity.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnactivity.Location = new System.Drawing.Point(459, 55);
            this.btnactivity.Name = "btnactivity";
            this.btnactivity.Size = new System.Drawing.Size(146, 42);
            this.btnactivity.TabIndex = 3;
            this.btnactivity.Text = "Activity";
            this.btnactivity.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.button2.Location = new System.Drawing.Point(611, 55);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(146, 42);
            this.button2.TabIndex = 2;
            this.button2.Text = "Activity Log";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.Button2_Click);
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
            // ActivityManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1068, 653);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ActivityManagement";
            this.Text = "ActivityManagement";
            this.Load += new System.EventHandler(this.ActivityManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.activityBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitnesstracker)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVActivity)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnuser;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnstaffmanagement;
        private System.Windows.Forms.Button btnaccount;
        private System.Windows.Forms.Button btnactivity;
        private System.Windows.Forms.Button btnclsoe;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnhome;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView DGVActivity;
        private System.Windows.Forms.TextBox txtActivityID;
        private System.Windows.Forms.TextBox txtActivityname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtMetric3;
        private System.Windows.Forms.TextBox txtMetric2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMetric1;
        private System.Windows.Forms.Label label8;
        private Fitnesstracker fitnesstracker;
        private System.Windows.Forms.BindingSource activityBindingSource;
        private FitnesstrackerTableAdapters.ActivityTableAdapter activityTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn ativityIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn activityNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn metric1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn metric2DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn metric3DataGridViewTextBoxColumn;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btnRegister;
    }
}