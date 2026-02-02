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
    public partial class Staffregister : Form
    {
        FitnesstrackerTableAdapters.StaffTableAdapter staff = new FitnesstrackerTableAdapters.StaffTableAdapter();
        DataTable staffdta = new DataTable();
        public Staffregister()
        {
            InitializeComponent();
        }
        public void Clear()
        {
            txtAccountName.Text = "";
            txtaddress.Text = "";
            txtconfirmPassword.Text = "";
            txtEmail.Text = "";
            txtpassword.Text = "";
            txtPhonenumber.Text = "";
            txtrealname.Text = "";
        }
        public void StaffAutoID()
        {
            staffdta = staff.GetData();
            if (staffdta.Rows.Count == 0)
            {
                lblStaffId.Text = "ST-001";
            }
            else
            {
                int size = staffdta.Rows.Count - 1;
                string oldid = staffdta.Rows[size][0].ToString();
                int newid = Convert.ToInt32(oldid.Substring(3, 3));
                if (newid >= 1 && newid < 9)
                {
                    lblStaffId.Text = "ST-00" + (newid + 1);
                }
                else if (newid >= 9 && newid < 99)
                {
                    lblStaffId.Text = "ST-0" + (newid + 1);
                }
                else if (newid >= 99 && newid < 999)
                {
                    lblStaffId.Text = "ST-" + (newid + 1);
                }
                else
                {
                    MessageBox.Show("Staff List is full");
                }
            }
        }
        private void Panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                NativeMethods.ReleaseCapture();
                NativeMethods.SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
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

        private void Btnclsoe_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Btnclear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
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
                else if (txtconfirmPassword.Text == "")
                {
                    MessageBox.Show("Enter confirm password");
                    txtpassword.Focus();
                }
                else if (txtconfirmPassword.Text != StafffPassword)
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
                else if (txtaddress.Text == "")
                {
                    MessageBox.Show("Fill Address");
                    txtaddress.Focus();
                }
                else
                {
                    Staff sregister = new Staff();
                    sregister.SID = lblStaffId.Text;
                    sregister.SN = txtrealname.Text;
                    sregister.AN = txtAccountName.Text;
                    sregister.SP = txtpassword.Text;
                    sregister.PN = txtPhonenumber.Text;
                    sregister.EM = txtEmail.Text;
                    sregister.A = txtaddress.Text;
                    int AddStaff = staff.StaffRegister(sregister.SID, sregister.SN, sregister.AN,
                        sregister.SP, sregister.EM, sregister.PN, sregister.A);
                    if (AddStaff > 0)
                    {
                        MessageBox.Show("Account Register Successfully!");
                        StaffLogin SL = new StaffLogin();
                        this.Hide();
                        SL.ShowDialog();
                    }
                }   
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred: ", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Staffregister_Load(object sender, EventArgs e)
        {
            StaffAutoID();
        }

        private void Btncancel_Click(object sender, EventArgs e)
        {
            StaffLogin SL = new StaffLogin();
            this.Hide();
            SL.ShowDialog();
        }
    }
}
