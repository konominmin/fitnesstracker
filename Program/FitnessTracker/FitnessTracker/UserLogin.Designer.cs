namespace FitnessTracker
{
    partial class UserLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserLogin));
            this.panel1 = new System.Windows.Forms.Panel();
            this.linkregister = new System.Windows.Forms.LinkLabel();
            this.btnshow = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.txtAccountName = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.txtpassword = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnclsoe = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnhide = new System.Windows.Forms.Button();
            this.BtnBackS = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::FitnessTracker.Properties.Resources._545589;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.BtnBackS);
            this.panel1.Controls.Add(this.linkregister);
            this.panel1.Controls.Add(this.btnshow);
            this.panel1.Controls.Add(this.btnclear);
            this.panel1.Controls.Add(this.txtAccountName);
            this.panel1.Controls.Add(this.btnLogin);
            this.panel1.Controls.Add(this.txtpassword);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.btnclsoe);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnhide);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(530, 448);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel1_Paint);
            this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel1_MouseDown);
            // 
            // linkregister
            // 
            this.linkregister.ActiveLinkColor = System.Drawing.Color.Blue;
            this.linkregister.AutoSize = true;
            this.linkregister.BackColor = System.Drawing.Color.Transparent;
            this.linkregister.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkregister.LinkColor = System.Drawing.Color.Black;
            this.linkregister.Location = new System.Drawing.Point(54, 332);
            this.linkregister.Name = "linkregister";
            this.linkregister.Size = new System.Drawing.Size(175, 17);
            this.linkregister.TabIndex = 33;
            this.linkregister.TabStop = true;
            this.linkregister.Text = "Account Register Here";
            this.linkregister.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.linkregister.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.Linkregister_LinkClicked);
            // 
            // btnshow
            // 
            this.btnshow.BackgroundImage = global::FitnessTracker.Properties.Resources.icons8_hide_50;
            this.btnshow.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnshow.Location = new System.Drawing.Point(450, 278);
            this.btnshow.Name = "btnshow";
            this.btnshow.Size = new System.Drawing.Size(34, 32);
            this.btnshow.TabIndex = 31;
            this.btnshow.UseVisualStyleBackColor = true;
            this.btnshow.Click += new System.EventHandler(this.Btnshow_Click);
            // 
            // btnclear
            // 
            this.btnclear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.Location = new System.Drawing.Point(218, 368);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(87, 34);
            this.btnclear.TabIndex = 26;
            this.btnclear.Text = "Clear";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.Btnclear_Click);
            // 
            // txtAccountName
            // 
            this.txtAccountName.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.txtAccountName.Location = new System.Drawing.Point(259, 194);
            this.txtAccountName.Name = "txtAccountName";
            this.txtAccountName.Size = new System.Drawing.Size(185, 32);
            this.txtAccountName.TabIndex = 29;
            // 
            // btnLogin
            // 
            this.btnLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.Location = new System.Drawing.Point(76, 368);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(87, 34);
            this.btnLogin.TabIndex = 25;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);
            // 
            // txtpassword
            // 
            this.txtpassword.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F);
            this.txtpassword.Location = new System.Drawing.Point(259, 275);
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.PasswordChar = '*';
            this.txtpassword.Size = new System.Drawing.Size(185, 32);
            this.txtpassword.TabIndex = 28;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(53, 194);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(159, 24);
            this.label9.TabIndex = 27;
            this.label9.Text = "Account Name";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(53, 278);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(110, 24);
            this.label8.TabIndex = 26;
            this.label8.Text = "Password";
            // 
            // btnclsoe
            // 
            this.btnclsoe.BackColor = System.Drawing.Color.Transparent;
            this.btnclsoe.BackgroundImage = global::FitnessTracker.Properties.Resources.icons8_close_50;
            this.btnclsoe.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnclsoe.FlatAppearance.BorderSize = 0;
            this.btnclsoe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclsoe.Location = new System.Drawing.Point(495, 15);
            this.btnclsoe.Name = "btnclsoe";
            this.btnclsoe.Size = new System.Drawing.Size(32, 31);
            this.btnclsoe.TabIndex = 25;
            this.btnclsoe.UseVisualStyleBackColor = false;
            this.btnclsoe.Click += new System.EventHandler(this.Btnclsoe_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::FitnessTracker.Properties.Resources.phoenix;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(218, 51);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(75, 65);
            this.pictureBox1.TabIndex = 24;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(80, 131);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(350, 32);
            this.label1.TabIndex = 23;
            this.label1.Text = "Log in Your Account Here";
            // 
            // btnhide
            // 
            this.btnhide.BackgroundImage = global::FitnessTracker.Properties.Resources.icons8_show_password_50;
            this.btnhide.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnhide.Location = new System.Drawing.Point(450, 278);
            this.btnhide.Name = "btnhide";
            this.btnhide.Size = new System.Drawing.Size(34, 32);
            this.btnhide.TabIndex = 32;
            this.btnhide.UseVisualStyleBackColor = true;
            this.btnhide.Click += new System.EventHandler(this.Btnhide_Click);
            // 
            // BtnBackS
            // 
            this.BtnBackS.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnBackS.Location = new System.Drawing.Point(357, 368);
            this.BtnBackS.Name = "BtnBackS";
            this.BtnBackS.Size = new System.Drawing.Size(87, 34);
            this.BtnBackS.TabIndex = 34;
            this.BtnBackS.Text = "Back";
            this.BtnBackS.UseVisualStyleBackColor = true;
            this.BtnBackS.Click += new System.EventHandler(this.BtnBackS_Click);
            // 
            // UserLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(530, 448);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "UserLogin";
            this.Text = "UserLogin";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtpassword;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.LinkLabel linkregister;
        private System.Windows.Forms.Button btnshow;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.TextBox txtAccountName;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnclsoe;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnhide;
        private System.Windows.Forms.Button BtnBackS;
    }
}