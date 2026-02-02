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
    public partial class UserLogin : Form
    {
        FitnesstrackerTableAdapters.Fitness_UserTableAdapter User = new FitnesstrackerTableAdapters.Fitness_UserTableAdapter();
        DataTable userdta = new DataTable();
        int Logincount = 0;
        public static string LoginUserfid, LoginUserRealname, LoginUsername, LoginUserPassword, LoginUserEmail, LoginsUserphonenumber;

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

        private void Btnhide_Click(object sender, EventArgs e)
        {
            if (txtpassword.PasswordChar == '\0')
            {
                btnshow.BringToFront();
                txtpassword.PasswordChar = '*';
            }
        }

        private void Btnshow_Click(object sender, EventArgs e)
        {
            if (txtpassword.PasswordChar == '*')
            {
                btnhide.BringToFront();
                txtpassword.PasswordChar = '\0';
            }
        }

        private void Btnclsoe_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Btnclear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void Linkregister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            UserRegister UR = new UserRegister();
            this.Hide();
            UR.ShowDialog();
        }
        // to check login data
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (Logincount == 3)
            {
                MessageBox.Show("Try Again Later");
                Application.Exit();
            }
            else
            {
                if (txtAccountName.Text == "")
                {
                    MessageBox.Show("Please fill UserName");
                    txtAccountName.Focus();
                }
                else if (txtpassword.Text == "")
                {
                    MessageBox.Show("Please fill Password");
                    txtpassword.Focus();
                }
                else
                {
                    ClsUser Userlogin = new ClsUser();
                    Userlogin.AN = txtAccountName.Text;
                    Userlogin.SP = txtpassword.Text;
                    userdta = User.UserLogin(Userlogin.AN, Userlogin.SP);
                    if (userdta.Rows.Count > 0)
                    {
                        MessageBox.Show("Login Successful.");
                        LoginUserfid = userdta.Rows[0][0].ToString();
                        LoginUserRealname = userdta.Rows[0][1].ToString();
                        LoginUsername = userdta.Rows[0][2].ToString();
                        LoginUserPassword = userdta.Rows[0][3].ToString();
                        LoginUserEmail = userdta.Rows[0][4].ToString();
                        LoginsUserphonenumber = userdta.Rows[0][5].ToString();
                        Userwellcom UW = new Userwellcom();
                        this.Hide();
                        UW.ShowDialog();
                     
                    }
                    else
                    {
                        Logincount += 1;
                        MessageBox.Show("Something worng login time" + Logincount);
                    }
                }
            }
        }

        private void BtnBackS_Click(object sender, EventArgs e)
        {
            Userwellcom UW = new Userwellcom();
            this.Hide();
            UW.ShowDialog();
        }

        public UserLogin()
        {
            InitializeComponent();
        }
        public void Clear()
        {
            txtAccountName.Text = "";
            txtpassword.Text = "";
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
    }
}
