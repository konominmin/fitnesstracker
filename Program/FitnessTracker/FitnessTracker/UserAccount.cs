using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FitnessTracker
{
    public partial class UserAccount : Form
    {
        FitnesstrackerTableAdapters.Fitness_UserTableAdapter User = new FitnesstrackerTableAdapters.Fitness_UserTableAdapter();
        DataTable UDta = new DataTable();
        public UserAccount()
        {
            InitializeComponent();
        }
        public void blackforecolor()
        {
            btnaccount.ForeColor = Color.Black;
            btnhome.ForeColor = Color.Black;
            btninformation.ForeColor = Color.Black;
            btnactivitylist.ForeColor = Color.Black;
            btngoals.ForeColor = Color.Black;
            btntheme.ForeColor = Color.Black;
            btnlogout.ForeColor = Color.Black;
            btnsetgoal.ForeColor = Color.Black;
            btncheckgoal.ForeColor = Color.Black;
            btnacth.ForeColor = Color.Black;
            btnSwimming.ForeColor = Color.Black;
            btncycling.ForeColor = Color.Black;
            btnwalking.ForeColor = Color.Black;
            btnjumpingrope.ForeColor = Color.Black;
            btnpushup.ForeColor = Color.Black;
            btnyoga.ForeColor = Color.Black;
            btnmaintheme.ForeColor = Color.Black;
            btnwallmount.ForeColor = Color.Black;
            btnsunset.ForeColor = Color.Black;
            btndark.ForeColor = Color.Black;
            btninformation.ForeColor = Color.Black;
            btnaccountname.ForeColor = Color.Black;
            BtnLogin.ForeColor = Color.Black;
            btnregister.ForeColor = Color.Black;

        }
        public void snowcolor()
        {
            btnaccount.ForeColor = Color.Snow;
            btnhome.ForeColor = Color.Snow;
            btninformation.ForeColor = Color.Black;
            btnactivitylist.ForeColor = Color.Snow;
            btngoals.ForeColor = Color.Snow;
            btntheme.ForeColor = Color.Snow;
            btnlogout.ForeColor = Color.Snow;
            btnsetgoal.ForeColor = Color.Snow;
            btncheckgoal.ForeColor = Color.Snow;
            btnacth.ForeColor = Color.Snow;
            btnSwimming.ForeColor = Color.Snow;
            btncycling.ForeColor = Color.Snow;
            btnwalking.ForeColor = Color.Snow;
            btnjumpingrope.ForeColor = Color.Snow;
            btnpushup.ForeColor = Color.Snow;
            btnyoga.ForeColor = Color.Snow;
            btnmaintheme.ForeColor = Color.Snow;
            btnwallmount.ForeColor = Color.Snow;
            btnsunset.ForeColor = Color.Snow;
            btndark.ForeColor = Color.Snow;
            btninformation.ForeColor = Color.Snow;
            btnaccountname.ForeColor = Color.Snow;
            BtnLogin.ForeColor = Color.Snow;
            btnregister.ForeColor = Color.Snow;

        }
        //to get rounded border
        public class NativeMethods
        {
            [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
            public static extern System.IntPtr CreateRoundRectRgn
             (
              int nLeftRect, // x-coordinate of upper-left corner
              int nTopRect, // y-coordinate of upper-left corner
              int nRightRect, // x-coordinate of lower-right corner
              int nBottomRect, // y-coordinate of lower-right corner
              int nWidthEllipse, // height of ellipse
              int nHeightEllipse // width of ellipse
             );
            //to get dragable
            [System.Runtime.InteropServices.DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
            public static extern bool DeleteObject(System.IntPtr hObject);
            [System.Runtime.InteropServices.DllImportAttribute("user32.dll")]
            public static extern bool ReleaseCapture();

            [System.Runtime.InteropServices.DllImportAttribute("user32.dll")]
            public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        }
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {
            IntPtr ptr = NativeMethods.CreateRoundRectRgn(15, 15, this.Width, this.Height, 20, 20); // _BoarderRaduis can be adjusted to your needs, try 15 to start.
            this.Region = System.Drawing.Region.FromHrgn(ptr);
            NativeMethods.DeleteObject(ptr);
        }

        private void Panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                NativeMethods.ReleaseCapture();
                NativeMethods.SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }

        }

        private void Panel2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                NativeMethods.ReleaseCapture();
                NativeMethods.SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }

        }

        private void Btnactivitylist_Click(object sender, EventArgs e)
        {
            if (activitypanel.Visible == false)
            {

                activitypanel.BringToFront();
                activitypanel.Visible = true;
                activitypanel.Enabled = true;
                Goalpanal.Visible = false;
                themepanel.Visible = false;
                accountpanal.Visible = false;
                activitypanel.Size = activitypanel.MaximumSize;
            }
            else if (activitypanel.Visible == true)
            {

                activitypanel.SendToBack();
                activitypanel.Visible = false;
                activitypanel.Enabled = false;
                activitypanel.Size = activitypanel.MinimumSize;
            }
        }

        private void Btngoals_Click(object sender, EventArgs e)
        {
            if (Goalpanal.Visible == false)
            {
                Goalpanal.BringToFront();
                Goalpanal.Visible = true;
                Goalpanal.Enabled = true;
                activitypanel.Visible = false;
                themepanel.Visible = false;
                accountpanal.Visible = false;
                Goalpanal.Size = Goalpanal.MaximumSize;
            }
            else if (Goalpanal.Visible == true)
            {
                Goalpanal.SendToBack();
                Goalpanal.Visible = false;
                Goalpanal.Enabled = false;
                Goalpanal.Size = Goalpanal.MinimumSize;
            }
        }

        private void Btnaccount_Click(object sender, EventArgs e)
        {
           
            if (accountpanal.Visible == false)
            {
                accountpanal.BringToFront();
                accountpanal.Visible = true;
                accountpanal.Enabled = true;
                activitypanel.Visible = false;
                themepanel.Visible = false;
                Goalpanal.Visible = false;
                accountpanal.Size = accountpanal.MaximumSize;
            }
            else if (accountpanal.Visible == true)
            {
                accountpanal.SendToBack();
                accountpanal.Visible = false;
                accountpanal.Enabled = false;
                accountpanal.Size = accountpanal.MinimumSize;
            }
        }

        private void Btntheme_Click(object sender, EventArgs e)
        {
            if (themepanel.Visible == false)
            {
                themepanel.BringToFront();
                themepanel.Visible = true;
                themepanel.Enabled = true;
                activitypanel.Visible = false;
                Goalpanal.Visible = false;
                accountpanal.Visible = false;
                themepanel.Size = themepanel.MaximumSize;

            }
            else if (themepanel.Visible == true)
            {
                themepanel.SendToBack();
                themepanel.Visible = false;
                themepanel.Enabled = false;
                themepanel.Size = themepanel.MinimumSize;

            }

        }

        private void Btnmaintheme_Click(object sender, EventArgs e)
        {
            btndark.Enabled = true;
            btnsunset.Enabled = true;
            btnwallmount.Enabled = true;
            btnmaintheme.Enabled = false;
            panel1.BackgroundImage = FitnessTracker.Properties.Resources._79004443_2308_w056_n005_320B_p15_320;
            panel2.BackColor = Color.FromArgb(208, 175, 166);
            themepanel.BackColor = Color.FromArgb(138, 116, 110);
            Goalpanal.BackColor = Color.FromArgb(138, 116, 110);
            activitypanel.BackColor = Color.FromArgb(138, 116, 110);
            accountpanal.BackColor = Color.FromArgb(138, 116, 110);
            blackforecolor();
        }

        private void Btnwallmount_Click(object sender, EventArgs e)
        {
            btndark.Enabled = true;
            btnsunset.Enabled = true;
            btnmaintheme.Enabled = true;
            btnwallmount.Enabled = false;
            panel1.BackgroundImage = FitnessTracker.Properties.Resources.pngtree_d_render_of_wall_mounted_sports_playground_bars_for_children_in_image_13558694;
            panel2.BackColor = Color.FromArgb(186, 211, 202);
            themepanel.BackColor = Color.FromArgb(89, 127, 119);
            Goalpanal.BackColor = Color.FromArgb(89, 127, 119);
            activitypanel.BackColor = Color.FromArgb(89, 127, 119);
            accountpanal.BackColor = Color.FromArgb(89, 127, 119);
            blackforecolor();
        }

        private void Btnsunset_Click(object sender, EventArgs e)
        {
            btndark.Enabled = true;
            btnwallmount.Enabled = true;
            btnmaintheme.Enabled = true;
            btnsunset.Enabled = false;
            panel1.BackgroundImage = FitnessTracker.Properties.Resources.sunset_silhouettes_trees_mountains_generative_ai;
            panel2.BackColor = Color.FromArgb(254, 159, 91);
            themepanel.BackColor = Color.FromArgb(233, 124, 86);
            Goalpanal.BackColor = Color.FromArgb(233, 124, 86);
            activitypanel.BackColor = Color.FromArgb(233, 124, 86);
            accountpanal.BackColor = Color.FromArgb(233, 124, 86);
            blackforecolor();
        }

        private void Btndark_Click(object sender, EventArgs e)
        {
            btndark.Enabled = false;
            btnwallmount.Enabled = true;
            btnmaintheme.Enabled = true;
            btnsunset.Enabled = true;
            panel1.BackgroundImage = FitnessTracker.Properties.Resources.wp3325889;
            panel2.BackColor = Color.FromArgb(71, 71, 73);
            themepanel.BackColor = Color.FromArgb(56, 56, 56);
            Goalpanal.BackColor = Color.FromArgb(56, 56, 56);
            activitypanel.BackColor = Color.FromArgb(56, 56, 56);
            accountpanal.BackColor = Color.FromArgb(56, 56, 56);
            snowcolor();
        }

        private void Btnclsoe_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void UserAccount_Load(object sender, EventArgs e)
        {
            btnmaintheme.Enabled = false;
            lblUserID.Text = UserLogin.LoginUserfid;
            txtrealname.Text = UserLogin.LoginUserRealname;
            txtAccountName.Text = UserLogin.LoginUsername;
            txtpassword.Text = UserLogin.LoginUserPassword;
            txtEmail.Text = UserLogin.LoginUserEmail;
            txtPhonenumber.Text = UserLogin.LoginsUserphonenumber;

            if (UserLogin.LoginUserfid != null)
            {
                btngoals.Enabled = true;
                btnaccountname.Visible = true;
                btnaccountname.Text = UserLogin.LoginUsername;
                btnlogout.Visible = true;
                BtnLogin.Visible = false;
                btnregister.Visible = false;
            }
            else if (UserLogin.LoginUserfid == null)
            {
                btngoals.Enabled = false;
                btnaccountname.Visible = false;
                btnlogout.Visible = false;
                BtnLogin.Visible = true;
                btnregister.Visible = true;
            }

        }

        private void Goalpanal_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Btnsetgoal_Click(object sender, EventArgs e)
        {
            SetGoal SG = new SetGoal();
            this.Hide();
            SG.ShowDialog();
        }

        private void Btncheckgoal_Click(object sender, EventArgs e)
        {
            CheckGoal CG = new CheckGoal();
            this.Hide();
            CG.ShowDialog();
        }

        private void Btnacth_Click(object sender, EventArgs e)
        {
            UserActivityLog UAL = new UserActivityLog();
            this.Hide();
            UAL.ShowDialog();
        }

        private void Btnhome_Click(object sender, EventArgs e)
        {
            Userwellcom UW = new Userwellcom();
            this.Hide();
            UW.ShowDialog();
        }
        // to update current user data
        private void Btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                string StafffPassword = txtpassword.Text;
                string UserName = txtAccountName.Text;
                if (txtrealname.Text == "")
                {
                    MessageBox.Show("Fill StaffName");
                    txtrealname.Focus();
                }
                else if (UserName == "")
                {
                    MessageBox.Show("Fill User Name");
                    txtAccountName.Focus();
                }
                else if (UserName.Length < 5)
                {
                    MessageBox.Show("User Name msut be at least 5 characters");
                    txtAccountName.Focus();
                }
                else if (UserName.Length > 8)
                {
                    MessageBox.Show("User Name msut be between 8 characters");
                    txtAccountName.Focus();
                }
                else if (!UserName.Any(char.IsUpper))
                {
                    MessageBox.Show("User Name msut be contain at least one uppercase");
                    txtAccountName.Focus();
                }
                else if (!UserName.Any(char.IsLower))
                {
                    MessageBox.Show("User Name must be contain at least one lowercase");
                    txtAccountName.Focus();
                }
                else if (!UserName.Any(char.IsDigit))
                {
                    MessageBox.Show("Password must be contain at least on digit");
                    txtAccountName.Focus();
                }
                else if (StafffPassword == "")
                {
                    MessageBox.Show("Fill password");
                    txtpassword.Focus();
                }
                else if (StafffPassword.Length < 8)
                {
                    MessageBox.Show("Password msut be at least 8 characters");
                    txtpassword.Focus();
                }
                else if (StafffPassword.Length > 16)
                {
                    MessageBox.Show("Password msut be between 16 characters");
                    txtpassword.Focus();
                }
                else if (!StafffPassword.Any(char.IsUpper))
                {
                    MessageBox.Show("Password msut be contain at least one uppercase");
                    txtpassword.Focus();
                }
                else if (!StafffPassword.Any(char.IsLower))
                {
                    MessageBox.Show("Password must be contain at least one lowercase");
                    txtpassword.Focus();
                }
                else if (!StafffPassword.Any(char.IsDigit))
                {
                    MessageBox.Show("Password must be contain at least on digit");
                    txtpassword.Focus();
                }
                else if (txtPhonenumber.Text == "")
                {
                    MessageBox.Show("Fill phonenumber");
                    txtPhonenumber.Focus();
                }
                else if (txtEmail.Text == "")
                {
                    MessageBox.Show("Fill emailaddress");
                    txtEmail.Focus();
                }
                else
                {
                    ClsUser uregister = new ClsUser();
                    uregister.UID = lblUserID.Text;
                    uregister.SN = txtrealname.Text;
                    uregister.AN = txtAccountName.Text;
                    uregister.SP = txtpassword.Text;
                    uregister.PN = txtPhonenumber.Text;
                    uregister.EM = txtEmail.Text;
                    int UpdateUser = User.UpdateUserInfo(uregister.SN, uregister.AN,
                        uregister.SP, uregister.EM, uregister.PN, uregister.UID);
                    if (UpdateUser > 0)
                    {
                        MessageBox.Show("Account Information Update Successfully!");
                        UserLogin.LoginUserfid = null;
                        UserLogin UL = new UserLogin();
                        this.Hide();
                        UL.ShowDialog();
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred: ", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btninformation_Click(object sender, EventArgs e)
        {
            Information I = new Information();
            this.Hide();
            I.ShowDialog();
        }

        private void BtnSwimming_Click(object sender, EventArgs e)
        {
            Swimming S = new Swimming();
            this.Hide();
            S.ShowDialog();
        }

        private void Btnwalking_Click(object sender, EventArgs e)
        {
            Walking w = new Walking();
            this.Hide();
            w.ShowDialog();
        }

        private void Btncycling_Click(object sender, EventArgs e)
        {
            Cycling c = new Cycling();
            this.Hide();
            c.ShowDialog();
        }

        private void Btnjumpingrope_Click(object sender, EventArgs e)
        {
            JumpRope jr = new JumpRope();
            this.Hide();
            jr.ShowDialog();
        }

        private void Btnyoga_Click(object sender, EventArgs e)
        {
            Yoga y = new Yoga();
            this.Hide();
            y.ShowDialog();

        }

        private void Btnpushup_Click(object sender, EventArgs e)
        {
            Pushup pu = new Pushup();
            this.Hide();
            pu.ShowDialog();
        }
    }
}
