namespace FitnessTracker
{
    partial class UserActivityLog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserActivityLog));
            this.btntheme = new System.Windows.Forms.Button();
            this.btnclsoe = new System.Windows.Forms.Button();
            this.btnaccount = new System.Windows.Forms.Button();
            this.btngoals = new System.Windows.Forms.Button();
            this.btninformation = new System.Windows.Forms.Button();
            this.btnhome = new System.Windows.Forms.Button();
            this.btnacth = new System.Windows.Forms.Button();
            this.btncheckgoal = new System.Windows.Forms.Button();
            this.btnactivitylist = new System.Windows.Forms.Button();
            this.btnsetgoal = new System.Windows.Forms.Button();
            this.Goalpanal = new System.Windows.Forms.Panel();
            this.btnwallmount = new System.Windows.Forms.Button();
            this.btndark = new System.Windows.Forms.Button();
            this.btnsunset = new System.Windows.Forms.Button();
            this.btnmaintheme = new System.Windows.Forms.Button();
            this.themepanel = new System.Windows.Forms.Panel();
            this.BtnLogin = new System.Windows.Forms.Button();
            this.btnregister = new System.Windows.Forms.Button();
            this.btnaccountname = new System.Windows.Forms.Button();
            this.btnlogout = new System.Windows.Forms.Button();
            this.accountpanal = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.activitypanel = new System.Windows.Forms.Panel();
            this.btnpushup = new System.Windows.Forms.Button();
            this.btnyoga = new System.Windows.Forms.Button();
            this.btnjumpingrope = new System.Windows.Forms.Button();
            this.btncycling = new System.Windows.Forms.Button();
            this.btnwalking = new System.Windows.Forms.Button();
            this.btnSwimming = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtactname = new System.Windows.Forms.TextBox();
            this.lblactnaem = new System.Windows.Forms.Label();
            this.goaldataview = new System.Windows.Forms.DataGridView();
            this.goalIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.userIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.accountNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ativityIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.activityNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalCalBumDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.goalDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.goalStatusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.goalDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.goaldummyBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.fitnesstracker = new FitnessTracker.Fitnesstracker();
            this.goaldummyTableAdapter = new FitnessTracker.FitnesstrackerTableAdapters.goaldummyTableAdapter();
            this.Goalpanal.SuspendLayout();
            this.themepanel.SuspendLayout();
            this.accountpanal.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.activitypanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.goaldataview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.goaldummyBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitnesstracker)).BeginInit();
            this.SuspendLayout();
            // 
            // btntheme
            // 
            this.btntheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btntheme.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btntheme.Location = new System.Drawing.Point(908, 55);
            this.btntheme.Name = "btntheme";
            this.btntheme.Size = new System.Drawing.Size(146, 42);
            this.btntheme.TabIndex = 2;
            this.btntheme.Text = "Theme";
            this.btntheme.UseVisualStyleBackColor = true;
            this.btntheme.Click += new System.EventHandler(this.Btntheme_Click);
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
            // btnaccount
            // 
            this.btnaccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnaccount.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnaccount.Location = new System.Drawing.Point(728, 55);
            this.btnaccount.Name = "btnaccount";
            this.btnaccount.Size = new System.Drawing.Size(148, 42);
            this.btnaccount.TabIndex = 5;
            this.btnaccount.Text = "Account";
            this.btnaccount.UseVisualStyleBackColor = true;
            this.btnaccount.Click += new System.EventHandler(this.Btnaccount_Click);
            // 
            // btngoals
            // 
            this.btngoals.Enabled = false;
            this.btngoals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btngoals.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btngoals.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btngoals.Location = new System.Drawing.Point(547, 55);
            this.btngoals.Name = "btngoals";
            this.btngoals.Size = new System.Drawing.Size(146, 42);
            this.btngoals.TabIndex = 3;
            this.btngoals.Text = "Goals";
            this.btngoals.UseVisualStyleBackColor = true;
            this.btngoals.Click += new System.EventHandler(this.Btngoals_Click);
            // 
            // btninformation
            // 
            this.btninformation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btninformation.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btninformation.Location = new System.Drawing.Point(198, 54);
            this.btninformation.Name = "btninformation";
            this.btninformation.Size = new System.Drawing.Size(146, 42);
            this.btninformation.TabIndex = 1;
            this.btninformation.Text = "Information";
            this.btninformation.UseVisualStyleBackColor = true;
            this.btninformation.Click += new System.EventHandler(this.Btninformation_Click);
            // 
            // btnhome
            // 
            this.btnhome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnhome.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnhome.Location = new System.Drawing.Point(24, 54);
            this.btnhome.Name = "btnhome";
            this.btnhome.Size = new System.Drawing.Size(146, 42);
            this.btnhome.TabIndex = 0;
            this.btnhome.Text = "Home";
            this.btnhome.UseVisualStyleBackColor = true;
            this.btnhome.Click += new System.EventHandler(this.Btnhome_Click);
            // 
            // btnacth
            // 
            this.btnacth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnacth.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnacth.Location = new System.Drawing.Point(427, 3);
            this.btnacth.Name = "btnacth";
            this.btnacth.Size = new System.Drawing.Size(213, 54);
            this.btnacth.TabIndex = 31;
            this.btnacth.Text = "Activity History";
            this.btnacth.UseVisualStyleBackColor = true;
            // 
            // btncheckgoal
            // 
            this.btncheckgoal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btncheckgoal.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btncheckgoal.Location = new System.Drawing.Point(215, 3);
            this.btncheckgoal.Name = "btncheckgoal";
            this.btncheckgoal.Size = new System.Drawing.Size(213, 54);
            this.btncheckgoal.TabIndex = 32;
            this.btncheckgoal.Text = "Check Goal";
            this.btncheckgoal.UseVisualStyleBackColor = true;
            this.btncheckgoal.Click += new System.EventHandler(this.Btncheckgoal_Click);
            // 
            // btnactivitylist
            // 
            this.btnactivitylist.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnactivitylist.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnactivitylist.Location = new System.Drawing.Point(376, 54);
            this.btnactivitylist.Name = "btnactivitylist";
            this.btnactivitylist.Size = new System.Drawing.Size(146, 42);
            this.btnactivitylist.TabIndex = 27;
            this.btnactivitylist.Text = "Activity";
            this.btnactivitylist.UseVisualStyleBackColor = true;
            this.btnactivitylist.Click += new System.EventHandler(this.Btnactivitylist_Click);
            // 
            // btnsetgoal
            // 
            this.btnsetgoal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnsetgoal.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnsetgoal.Location = new System.Drawing.Point(3, 3);
            this.btnsetgoal.Name = "btnsetgoal";
            this.btnsetgoal.Size = new System.Drawing.Size(213, 54);
            this.btnsetgoal.TabIndex = 33;
            this.btnsetgoal.Text = "Set Goals";
            this.btnsetgoal.UseVisualStyleBackColor = true;
            this.btnsetgoal.Click += new System.EventHandler(this.Btnsetgoal_Click);
            // 
            // Goalpanal
            // 
            this.Goalpanal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(116)))), ((int)(((byte)(110)))));
            this.Goalpanal.Controls.Add(this.btnacth);
            this.Goalpanal.Controls.Add(this.btncheckgoal);
            this.Goalpanal.Controls.Add(this.btnsetgoal);
            this.Goalpanal.Enabled = false;
            this.Goalpanal.Location = new System.Drawing.Point(190, 106);
            this.Goalpanal.MaximumSize = new System.Drawing.Size(644, 60);
            this.Goalpanal.Name = "Goalpanal";
            this.Goalpanal.Size = new System.Drawing.Size(644, 10);
            this.Goalpanal.TabIndex = 35;
            this.Goalpanal.Visible = false;
            // 
            // btnwallmount
            // 
            this.btnwallmount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnwallmount.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnwallmount.Location = new System.Drawing.Point(3, 63);
            this.btnwallmount.Name = "btnwallmount";
            this.btnwallmount.Size = new System.Drawing.Size(213, 54);
            this.btnwallmount.TabIndex = 37;
            this.btnwallmount.Text = "Wall Mounted";
            this.btnwallmount.UseVisualStyleBackColor = true;
            this.btnwallmount.Click += new System.EventHandler(this.Btnwallmount_Click);
            // 
            // btndark
            // 
            this.btndark.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btndark.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btndark.Location = new System.Drawing.Point(3, 183);
            this.btndark.Name = "btndark";
            this.btndark.Size = new System.Drawing.Size(213, 54);
            this.btndark.TabIndex = 36;
            this.btndark.Text = "Dark Mode";
            this.btndark.UseVisualStyleBackColor = true;
            this.btndark.Click += new System.EventHandler(this.Btndark_Click);
            // 
            // btnsunset
            // 
            this.btnsunset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnsunset.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnsunset.Location = new System.Drawing.Point(3, 123);
            this.btnsunset.Name = "btnsunset";
            this.btnsunset.Size = new System.Drawing.Size(213, 54);
            this.btnsunset.TabIndex = 35;
            this.btnsunset.Text = "Sunset";
            this.btnsunset.UseVisualStyleBackColor = true;
            this.btnsunset.Click += new System.EventHandler(this.Btnsunset_Click);
            // 
            // btnmaintheme
            // 
            this.btnmaintheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnmaintheme.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnmaintheme.Location = new System.Drawing.Point(3, 3);
            this.btnmaintheme.Name = "btnmaintheme";
            this.btnmaintheme.Size = new System.Drawing.Size(213, 54);
            this.btnmaintheme.TabIndex = 34;
            this.btnmaintheme.Text = "Light Gym Room";
            this.btnmaintheme.UseVisualStyleBackColor = true;
            this.btnmaintheme.Click += new System.EventHandler(this.Btnmaintheme_Click);
            // 
            // themepanel
            // 
            this.themepanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(116)))), ((int)(((byte)(110)))));
            this.themepanel.Controls.Add(this.btnwallmount);
            this.themepanel.Controls.Add(this.btndark);
            this.themepanel.Controls.Add(this.btnsunset);
            this.themepanel.Controls.Add(this.btnmaintheme);
            this.themepanel.Enabled = false;
            this.themepanel.Location = new System.Drawing.Point(848, 103);
            this.themepanel.MaximumSize = new System.Drawing.Size(220, 243);
            this.themepanel.Name = "themepanel";
            this.themepanel.Size = new System.Drawing.Size(220, 10);
            this.themepanel.TabIndex = 36;
            this.themepanel.Visible = false;
            // 
            // BtnLogin
            // 
            this.BtnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnLogin.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.BtnLogin.Location = new System.Drawing.Point(3, 3);
            this.BtnLogin.Name = "BtnLogin";
            this.BtnLogin.Size = new System.Drawing.Size(146, 42);
            this.BtnLogin.TabIndex = 36;
            this.BtnLogin.Text = "Login";
            this.BtnLogin.UseVisualStyleBackColor = true;
            // 
            // btnregister
            // 
            this.btnregister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnregister.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnregister.Location = new System.Drawing.Point(3, 51);
            this.btnregister.Name = "btnregister";
            this.btnregister.Size = new System.Drawing.Size(146, 42);
            this.btnregister.TabIndex = 34;
            this.btnregister.Text = "Register";
            this.btnregister.UseVisualStyleBackColor = true;
            // 
            // btnaccountname
            // 
            this.btnaccountname.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnaccountname.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnaccountname.Location = new System.Drawing.Point(3, 99);
            this.btnaccountname.Name = "btnaccountname";
            this.btnaccountname.Size = new System.Drawing.Size(146, 42);
            this.btnaccountname.TabIndex = 35;
            this.btnaccountname.UseVisualStyleBackColor = true;
            this.btnaccountname.Click += new System.EventHandler(this.Btnaccountname_Click);
            // 
            // btnlogout
            // 
            this.btnlogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlogout.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnlogout.Location = new System.Drawing.Point(3, 147);
            this.btnlogout.MaximumSize = new System.Drawing.Size(154, 93);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(148, 42);
            this.btnlogout.TabIndex = 6;
            this.btnlogout.Text = "Logout";
            this.btnlogout.UseVisualStyleBackColor = true;
            this.btnlogout.Click += new System.EventHandler(this.Btnlogout_Click);
            // 
            // accountpanal
            // 
            this.accountpanal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(116)))), ((int)(((byte)(110)))));
            this.accountpanal.Controls.Add(this.BtnLogin);
            this.accountpanal.Controls.Add(this.btnregister);
            this.accountpanal.Controls.Add(this.btnaccountname);
            this.accountpanal.Controls.Add(this.btnlogout);
            this.accountpanal.Location = new System.Drawing.Point(707, 103);
            this.accountpanal.MaximumSize = new System.Drawing.Size(154, 93);
            this.accountpanal.Name = "accountpanal";
            this.accountpanal.Size = new System.Drawing.Size(154, 93);
            this.accountpanal.TabIndex = 37;
            this.accountpanal.Visible = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(175)))), ((int)(((byte)(166)))));
            this.panel2.Controls.Add(this.btnactivitylist);
            this.panel2.Controls.Add(this.btntheme);
            this.panel2.Controls.Add(this.btnclsoe);
            this.panel2.Controls.Add(this.btnaccount);
            this.panel2.Controls.Add(this.btngoals);
            this.panel2.Controls.Add(this.btninformation);
            this.panel2.Controls.Add(this.btnhome);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1068, 100);
            this.panel2.TabIndex = 0;
            this.panel2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel2_MouseDown);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panel1.BackgroundImage = global::FitnessTracker.Properties.Resources._79004443_2308_w056_n005_320B_p15_320;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.accountpanal);
            this.panel1.Controls.Add(this.activitypanel);
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.txtactname);
            this.panel1.Controls.Add(this.lblactnaem);
            this.panel1.Controls.Add(this.goaldataview);
            this.panel1.Controls.Add(this.themepanel);
            this.panel1.Controls.Add(this.Goalpanal);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1068, 653);
            this.panel1.TabIndex = 2;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel1_Paint);
            this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel1_MouseDown);
            // 
            // activitypanel
            // 
            this.activitypanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(116)))), ((int)(((byte)(110)))));
            this.activitypanel.Controls.Add(this.btnpushup);
            this.activitypanel.Controls.Add(this.btnyoga);
            this.activitypanel.Controls.Add(this.btnjumpingrope);
            this.activitypanel.Controls.Add(this.btncycling);
            this.activitypanel.Controls.Add(this.btnwalking);
            this.activitypanel.Controls.Add(this.btnSwimming);
            this.activitypanel.Enabled = false;
            this.activitypanel.Location = new System.Drawing.Point(78, 118);
            this.activitypanel.MaximumSize = new System.Drawing.Size(910, 48);
            this.activitypanel.Name = "activitypanel";
            this.activitypanel.Size = new System.Drawing.Size(910, 10);
            this.activitypanel.TabIndex = 41;
            this.activitypanel.Visible = false;
            // 
            // btnpushup
            // 
            this.btnpushup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnpushup.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnpushup.Location = new System.Drawing.Point(762, 3);
            this.btnpushup.Name = "btnpushup";
            this.btnpushup.Size = new System.Drawing.Size(146, 42);
            this.btnpushup.TabIndex = 28;
            this.btnpushup.Text = "Pushup";
            this.btnpushup.UseVisualStyleBackColor = true;
            this.btnpushup.Click += new System.EventHandler(this.Btnpushup_Click);
            // 
            // btnyoga
            // 
            this.btnyoga.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnyoga.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnyoga.Location = new System.Drawing.Point(610, 3);
            this.btnyoga.Name = "btnyoga";
            this.btnyoga.Size = new System.Drawing.Size(146, 42);
            this.btnyoga.TabIndex = 29;
            this.btnyoga.Text = "Yoga";
            this.btnyoga.UseVisualStyleBackColor = true;
            this.btnyoga.Click += new System.EventHandler(this.Btnyoga_Click);
            // 
            // btnjumpingrope
            // 
            this.btnjumpingrope.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnjumpingrope.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnjumpingrope.Location = new System.Drawing.Point(458, 3);
            this.btnjumpingrope.Name = "btnjumpingrope";
            this.btnjumpingrope.Size = new System.Drawing.Size(146, 42);
            this.btnjumpingrope.TabIndex = 30;
            this.btnjumpingrope.Text = "JumpRope";
            this.btnjumpingrope.UseVisualStyleBackColor = true;
            this.btnjumpingrope.Click += new System.EventHandler(this.Btnjumpingrope_Click);
            // 
            // btncycling
            // 
            this.btncycling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btncycling.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btncycling.Location = new System.Drawing.Point(306, 3);
            this.btncycling.Name = "btncycling";
            this.btncycling.Size = new System.Drawing.Size(146, 42);
            this.btncycling.TabIndex = 31;
            this.btncycling.Text = "Cycling";
            this.btncycling.UseVisualStyleBackColor = true;
            this.btncycling.Click += new System.EventHandler(this.Btncycling_Click);
            // 
            // btnwalking
            // 
            this.btnwalking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnwalking.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnwalking.Location = new System.Drawing.Point(154, 3);
            this.btnwalking.Name = "btnwalking";
            this.btnwalking.Size = new System.Drawing.Size(146, 42);
            this.btnwalking.TabIndex = 32;
            this.btnwalking.Text = "Walking";
            this.btnwalking.UseVisualStyleBackColor = true;
            this.btnwalking.Click += new System.EventHandler(this.Btnwalking_Click);
            // 
            // btnSwimming
            // 
            this.btnSwimming.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSwimming.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.btnSwimming.Location = new System.Drawing.Point(2, 3);
            this.btnSwimming.Name = "btnSwimming";
            this.btnSwimming.Size = new System.Drawing.Size(146, 42);
            this.btnSwimming.TabIndex = 33;
            this.btnSwimming.Text = "Swimming";
            this.btnSwimming.UseVisualStyleBackColor = true;
            this.btnSwimming.Click += new System.EventHandler(this.BtnSwimming_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(593, 160);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(111, 34);
            this.btnSearch.TabIndex = 30;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // txtactname
            // 
            this.txtactname.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.txtactname.Location = new System.Drawing.Point(354, 160);
            this.txtactname.Name = "txtactname";
            this.txtactname.Size = new System.Drawing.Size(199, 32);
            this.txtactname.TabIndex = 40;
            // 
            // lblactnaem
            // 
            this.lblactnaem.AutoSize = true;
            this.lblactnaem.BackColor = System.Drawing.Color.Transparent;
            this.lblactnaem.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblactnaem.Location = new System.Drawing.Point(186, 163);
            this.lblactnaem.Name = "lblactnaem";
            this.lblactnaem.Size = new System.Drawing.Size(149, 24);
            this.lblactnaem.TabIndex = 39;
            this.lblactnaem.Text = "Activity Name";
            // 
            // goaldataview
            // 
            this.goaldataview.AutoGenerateColumns = false;
            this.goaldataview.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(175)))), ((int)(((byte)(166)))));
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
            this.goaldataview.Location = new System.Drawing.Point(60, 226);
            this.goaldataview.Name = "goaldataview";
            this.goaldataview.Size = new System.Drawing.Size(945, 377);
            this.goaldataview.TabIndex = 38;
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
            // goaldummyBindingSource
            // 
            this.goaldummyBindingSource.DataMember = "goaldummy";
            this.goaldummyBindingSource.DataSource = this.fitnesstracker;
            // 
            // fitnesstracker
            // 
            this.fitnesstracker.DataSetName = "Fitnesstracker";
            this.fitnesstracker.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // goaldummyTableAdapter
            // 
            this.goaldummyTableAdapter.ClearBeforeFill = true;
            // 
            // UserActivityLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1068, 653);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "UserActivityLog";
            this.Text = "UserActivityLog";
            this.Load += new System.EventHandler(this.UserActivityLog_Load);
            this.Goalpanal.ResumeLayout(false);
            this.themepanel.ResumeLayout(false);
            this.accountpanal.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.activitypanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.goaldataview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.goaldummyBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitnesstracker)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btntheme;
        private System.Windows.Forms.Button btnclsoe;
        private System.Windows.Forms.Button btnaccount;
        private System.Windows.Forms.Button btngoals;
        private System.Windows.Forms.Button btninformation;
        private System.Windows.Forms.Button btnhome;
        private System.Windows.Forms.Button btnacth;
        private System.Windows.Forms.Button btncheckgoal;
        private System.Windows.Forms.Button btnactivitylist;
        private System.Windows.Forms.Button btnsetgoal;
        private System.Windows.Forms.Panel Goalpanal;
        private System.Windows.Forms.Button btnwallmount;
        private System.Windows.Forms.Button btndark;
        private System.Windows.Forms.Button btnsunset;
        private System.Windows.Forms.Button btnmaintheme;
        private System.Windows.Forms.Panel themepanel;
        private System.Windows.Forms.Button BtnLogin;
        private System.Windows.Forms.Button btnregister;
        private System.Windows.Forms.Button btnaccountname;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.FlowLayoutPanel accountpanal;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView goaldataview;
        private System.Windows.Forms.Label lblactnaem;
        private System.Windows.Forms.TextBox txtactname;
        private System.Windows.Forms.Button btnSearch;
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
        private System.Windows.Forms.Panel activitypanel;
        private System.Windows.Forms.Button btnpushup;
        private System.Windows.Forms.Button btnyoga;
        private System.Windows.Forms.Button btnjumpingrope;
        private System.Windows.Forms.Button btncycling;
        private System.Windows.Forms.Button btnwalking;
        private System.Windows.Forms.Button btnSwimming;
    }
}