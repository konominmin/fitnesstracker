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
    public partial class UserRegister : Form
    {
        FitnesstrackerTableAdapters.Fitness_UserTableAdapter User = new FitnesstrackerTableAdapters.Fitness_UserTableAdapter();
        DataTable userdta = new DataTable();
        public UserRegister()
        {
            InitializeComponent();
        }
        //to clear all text box
        public void Clear()
        {
            txtAccountName.Text = "";
            txtconfirmPassword.Text = "";
            txtEmail.Text = "";
            txtpassword.Text = "";
            txtPhonenumber.Text = "";
            txtrealname.Text = "";
        }
        // to get autoID
        public void UserfAutoID()
        {
            userdta = User.GetData();
            if (userdta.Rows.Count == 0)
            {
                lblUserId.Text = "UI-001";
            }
            else
            {
                int size = userdta.Rows.Count - 1;
                string oldid = userdta.Rows[size][0].ToString();
                int newid = Convert.ToInt32(oldid.Substring(3, 3));
                if (newid >= 1 && newid < 9)
                {
                    lblUserId.Text = "UI-00" + (newid + 1);
                }
                else if (newid >= 9 && newid < 99)
                {
                    lblUserId.Text = "UI-0" + (newid + 1);
                }
                else if (newid >= 99 && newid < 999)
                {
                    lblUserId.Text = "UI-" + (newid + 1);
                }
                else
                {
                    MessageBox.Show("User List is full");
                }
            }
        }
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

        private void Btnclsoe_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Btnclear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void Cbpolicy_CheckedChanged(object sender, EventArgs e)
        {
            btnRegister.Enabled = true;
        }

        private void UserRegister_Load(object sender, EventArgs e)
        {
            UserfAutoID();
        }
        //to register new user account
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string Password = txtpassword.Text;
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
                else if (Password == "")
                {
                    MessageBox.Show("Fill password");
                    txtpassword.Focus();
                }
                else if (Password.Length < 8)
                {
                    MessageBox.Show("Password msut be at least 8 characters");
                    txtpassword.Focus();
                }
                else if (Password.Length > 16)
                {
                    MessageBox.Show("Password msut be between 16 characters");
                    txtpassword.Focus();
                }
                else if (!Password.Any(char.IsUpper))
                {
                    MessageBox.Show("Password msut be contain at least one uppercase");
                    txtpassword.Focus();
                }
                else if (!Password.Any(char.IsLower))
                {
                    MessageBox.Show("Password must be contain at least one lowercase");
                    txtpassword.Focus();
                }
                else if (!Password.Any(char.IsDigit))
                {
                    MessageBox.Show("Password must be contain at least on digit");
                    txtpassword.Focus();
                }
                else if (txtconfirmPassword.Text == "")
                {
                    MessageBox.Show("Enter confirm password");
                    txtpassword.Focus();
                }
                else if (txtconfirmPassword.Text != Password)
                {
                    MessageBox.Show("Password do not match");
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
                    uregister.UID = lblUserId.Text;
                    uregister.SN = txtrealname.Text;
                    uregister.AN = txtAccountName.Text;
                    uregister.SP = txtpassword.Text;
                    uregister.PN = txtPhonenumber.Text;
                    uregister.EM = txtEmail.Text;
                    int AddUser = User.UserRegister(uregister.UID, uregister.SN, uregister.AN,
                        uregister.SP, uregister.EM, uregister.PN);
                    if (AddUser > 0)
                    {
                        MessageBox.Show("Account Register Successfully!");
                        UserLogin UL = new UserLogin();
                        this.Hide();
                        UL.ShowDialog();
                       ;
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred: ", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btncancel_Click(object sender, EventArgs e)
        {
            Userwellcom UL = new Userwellcom();
            this.Hide();
            UL.ShowDialog();
        }
    }
}
