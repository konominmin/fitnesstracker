    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Runtime.InteropServices;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;

    namespace FitnessTracker
    {
        public partial class StaffManagement : Form
        {
            FitnesstrackerTableAdapters.StaffTableAdapter staff = new FitnesstrackerTableAdapters.StaffTableAdapter();
            DataTable staffdta = new DataTable();
            [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
            private extern static void ReleaseCapture();
            [DllImport("user32.DLL", EntryPoint = "SendMessage")]
            private extern static void SendMessage(System.IntPtr one, int two, int three, int four);
            public StaffManagement()
            {
                InitializeComponent();
            }
            public void Clear()
            {
                txtStaffID.Text = "";
                txtAccountName.Text = "";
                txtaddress.Text = "";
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
                    txtStaffID.Text = "ST-001";
                }
                else
                {
                    int size = staffdta.Rows.Count - 1;
                    string oldid = staffdta.Rows[size][0].ToString();
                    int newid = Convert.ToInt32(oldid.Substring(3, 3));
                    if (newid >= 1 && newid < 9)
                    {
                        txtStaffID.Text = "ST-00" + (newid + 1);
                    }
                    else if (newid >= 9 && newid < 99)
                    {
                        txtStaffID.Text = "ST-0" + (newid + 1);
                    }
                    else if (newid >= 99 && newid < 999)
                    {
                        txtStaffID.Text = "ST-" + (newid + 1);
                    }
                    else
                    {
                        MessageBox.Show("Staff List is full");
                    }
                }
            }
            public class NativeMethods
            {
                [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
                public static extern System.IntPtr CreateRoundRectRgn
                 (
                  int nLeftRect, // x-coordinate of upper-left corner
                  int nTopRect, // y-coordinate of upper-left corner
                  int nRightRect, // x-coordinate of lower-right corner
                  int nBottomRect, // y-coordinate of lower-right corner
                  int nWidthEllipse, // height of ellipse
                  int nHeightEllipse // width of ellipse
                 );

                [DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
                public static extern bool DeleteObject(System.IntPtr hObject);
                [DllImportAttribute("user32.dll")]
                public static extern bool ReleaseCapture();

                [DllImportAttribute("user32.dll")]
                public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
            }

            private void Panel1_Paint(object sender, PaintEventArgs e)
            {
                IntPtr ptr = NativeMethods.CreateRoundRectRgn(15, 15, this.Width, this.Height, 20, 20); // _BoarderRaduis can be adjusted to your needs, try 15 to start.
                this.Region = System.Drawing.Region.FromHrgn(ptr);
                NativeMethods.DeleteObject(ptr);
            }

            private void Panel1_MouseDown(object sender, MouseEventArgs e)
            {
                ReleaseCapture();
                SendMessage(Handle, 0x112, 0xf012, 0);
            }

            private void Panel2_MouseDown(object sender, MouseEventArgs e)
            {
                ReleaseCapture();
                SendMessage(Handle, 0x112, 0xf012, 0);
            }

            private void Btnhome_Click(object sender, EventArgs e)
            {
                StaffDashboard SD = new StaffDashboard();
                this.Hide();
                SD.ShowDialog();
            }

            private void Button4_Click(object sender, EventArgs e)
            {
                StaffLogin SL = new StaffLogin();
                this.Hide();
                SL.ShowDialog();
            }

            private void StaffManagement_Load(object sender, EventArgs e)
            {
                // TODO: This line of code loads data into the 'fitnesstracker.Staff' table. You can move, or remove it, as needed.
                this.staffTableAdapter.Fill(this.fitnesstracker.Staff);
                staffdta = staff.GetData();
                btnaccount.Text = StaffLogin.LoginStaffname;
                StaffDGV.DataSource = staff.GetDataByStaffID(StaffLogin.LoginStaffid);
                StaffAutoID();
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
                        sregister.SID = txtStaffID.Text;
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
                            Clear();
                            StaffDGV.Refresh();
                            StaffDGV.DataSource = staff.GetDataByStaffID(StaffLogin.LoginStaffid);
                            StaffAutoID();
                        }
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("An error occurred: ", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void StaffDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {
                int row = StaffDGV.CurrentRow.Index;
                txtStaffID.Text = StaffDGV[0, row].Value.ToString();
                txtrealname.Text = StaffDGV[1, row].Value.ToString();
                txtAccountName.Text = StaffDGV[2, row].Value.ToString();
                txtpassword.Text = StaffDGV[3, row].Value.ToString();
                txtEmail.Text = StaffDGV[4, row].Value.ToString();
                txtPhonenumber.Text = StaffDGV[5, row].Value.ToString();
                txtaddress.Text = StaffDGV[6, row].Value.ToString();
            }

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
                    else if (txtaddress.Text == "")
                    {
                        MessageBox.Show("Fill Address");
                        txtaddress.Focus();
                    }
                    else
                    {
                        Staff sregister = new Staff();
                        sregister.SID = txtStaffID.Text;
                        sregister.SN = txtrealname.Text;
                        sregister.AN = txtAccountName.Text;
                        sregister.SP = txtpassword.Text;
                        sregister.PN = txtPhonenumber.Text;
                        sregister.EM = txtEmail.Text;
                        sregister.A = txtaddress.Text;
                        int UpdateStaff = staff.UpdateStaffInfo( sregister.SN, sregister.AN,
                            sregister.SP, sregister.EM, sregister.PN, sregister.A, sregister.SID);
                        if (UpdateStaff > 0)
                        {
                            MessageBox.Show("Account Information Update Successfully!");
                            Clear();
                            StaffDGV.Refresh();
                            StaffDGV.DataSource = staff.GetDataByStaffID(StaffLogin.LoginStaffid);
                            StaffAutoID();
                        }
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("An error occurred: ", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }   
            }

            private void Btndelete_Click(object sender, EventArgs e)
            {
                try
                {
                    int deleteRow = StaffDGV.CurrentCell.RowIndex;
                    StaffDGV.Rows.RemoveAt(deleteRow);
                    staff.DeleteStaff(txtStaffID.Text);
                    MessageBox.Show("Staff Successfull Deleted");
                    StaffDGV.Refresh();
                    StaffDGV.DataSource = staff.GetDataByStaffID(StaffLogin.LoginStaffid);
                }
                catch (Exception)
                {
                    MessageBox.Show("An error occurred: ", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void Btnusermanagement_Click(object sender, EventArgs e)
            {
                UserManagement UM = new UserManagement();
                this.Hide();
                UM.ShowDialog();
            }

            private void Btnactivity_Click(object sender, EventArgs e)
            {
                ActivityManagement AM = new ActivityManagement();
                this.Hide();
                AM.ShowDialog();
            }

            private void Btnaccount_Click(object sender, EventArgs e)
            {
                LoginedStaffinformation LSI = new LoginedStaffinformation();
                this.Hide();
                LSI.ShowDialog();
            }

            private void Button2_Click(object sender, EventArgs e)
            {
                ActivityLog AL = new ActivityLog();
                this.Hide();
                AL.ShowDialog();
            }
        }
    }
