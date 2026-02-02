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
    public partial class ActivityManagement : Form
    {
        FitnesstrackerTableAdapters.ActivityTableAdapter activity = new FitnesstrackerTableAdapters.ActivityTableAdapter();
        DataTable activitydta = new DataTable();
        // to get dragable
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr one, int two, int three, int four);
        public ActivityManagement()
        {
            InitializeComponent();
        }
        //to clear text boxs
        public void Clear()
        {
            txtActivityID.Text = "";
            txtActivityname.Text = "";
            txtMetric1.Text = "";
            txtMetric2.Text = "";
            txtMetric3.Text = "";
           
        }
        // to get auto assign id for activity 
        public void ActivityAutoID()
        {
            activitydta = activity.GetData();
            if (activitydta.Rows.Count == 0)
            {
                txtActivityID.Text = "AT-001";
            }
            else
            {
                int size = activitydta.Rows.Count - 1;
                string oldid = activitydta.Rows[size][0].ToString();
                int newid = Convert.ToInt32(oldid.Substring(3, 3));
                if (newid >= 1 && newid < 9)
                {
                    txtActivityID.Text = "AT-00" + (newid + 1);
                }
                else if (newid >= 9 && newid < 99)
                {
                    txtActivityID.Text = "AT-0" + (newid + 1);
                }
                else if (newid >= 99 && newid < 999)
                {
                    txtActivityID.Text = "At-" + (newid + 1);
                }
                else
                {
                    MessageBox.Show("Activity List is full");
                }
            }
        }
        // to get rounded border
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
        //to get data when form loaded
        private void ActivityManagement_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'fitnesstracker.Activity' table. You can move, or remove it, as needed.
            this.activityTableAdapter.Fill(this.fitnesstracker.Activity);
            btnaccount.Text = StaffLogin.LoginStaffname;
            activitydta = activity.GetData();
            DGVActivity.DataSource= activity.GetData();
            ActivityAutoID();
        }

        private void Btnclsoe_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Btnhome_Click(object sender, EventArgs e)
        {
            StaffDashboard SD = new StaffDashboard();
            this.Hide();
            SD.ShowDialog();
        }

        private void Btnstaffmanagement_Click(object sender, EventArgs e)
        {
            StaffManagement SM = new StaffManagement();
            this.Hide();
            SM.ShowDialog();
        }

        private void Btnuser_Click(object sender, EventArgs e)
        {
            UserManagement UM = new UserManagement();
            this.Hide();
            UM.ShowDialog();
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            StaffLogin SL = new StaffLogin();
            this.Hide();
            SL.ShowDialog();
        }

        private void Btnclear_Click(object sender, EventArgs e)
        {
            Clear();
        }
        //to register teh new activity
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string ActivityName = txtActivityname.Text;
                if (ActivityName == "")
                {
                    MessageBox.Show("Fill ActivityName");
                    txtActivityname.Focus();
                }
                else if (txtMetric1.Text == "")
                {
                    MessageBox.Show("Fill Metric1");
                    txtMetric1.Focus();
                }
                else if (txtMetric2.Text == "")
                {
                    MessageBox.Show("Fill Metric2");
                    txtMetric2.Focus();
                }
                else if (txtMetric3.Text == "")
                {
                    MessageBox.Show("Fill Metric3 Name");
                    txtMetric3.Focus();
                }
                else
                {
                    ClsActivity aupdate = new ClsActivity();
                    aupdate.AID = txtActivityID.Text;
                    aupdate.AN = txtActivityname.Text;
                    aupdate.M1 = txtMetric1.Text;
                    aupdate.M2 = txtMetric2.Text;
                    aupdate.M3 = txtMetric3.Text;
                    int AddActivity = activity.AddActivity(aupdate.AID, aupdate.AN, aupdate.M1, aupdate.M2, aupdate.M3);
                    MessageBox.Show("Activity information is AdD!");
                    DGVActivity.DataSource = activity.GetData();
                    DGVActivity.Refresh();
                    Clear();
                    ActivityAutoID();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred: ", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // to update information on existing activity 
        private void Btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                string ActivityName = txtActivityname.Text;
                if (ActivityName == "")
                {
                    MessageBox.Show("Fill ActivityName");
                    txtActivityname.Focus();
                }
                else if (txtMetric1.Text == "")
                {
                    MessageBox.Show("Fill Metric1");
                    txtMetric1.Focus();
                }
                else if (txtMetric2.Text == "")
                {
                    MessageBox.Show("Fill Metric2");
                    txtMetric2.Focus();
                }
                else if (txtMetric3.Text == "")
                {
                    MessageBox.Show("Fill Metric3 Name");
                    txtMetric3.Focus();
                }
                else
                {
                    ClsActivity aupdate = new ClsActivity();
                    aupdate.AID = txtActivityID.Text;
                    aupdate.AN = txtActivityname.Text;
                    aupdate.M1 = txtMetric1.Text;
                    aupdate.M2 = txtMetric2.Text;
                    aupdate.M3 = txtMetric3.Text;
                    int UpdateActivity = activity.Updateactivityinfo(aupdate.AN, aupdate.M1, aupdate.M2, aupdate.M3, aupdate.AID);
                    MessageBox.Show("Activity information is Update!");
                    DGVActivity.DataSource = activity.GetData();
                    DGVActivity.Refresh();
                    Clear();
                    ActivityAutoID();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred: ", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // to delete the existing activity
        private void Btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                int deleteRow = DGVActivity.CurrentCell.RowIndex;
                DGVActivity.Rows.RemoveAt(deleteRow);
                activity.DeleteActivity(txtActivityID.Text);
                MessageBox.Show("User Successfull Deleted");
                DGVActivity.Refresh();
                DGVActivity.DataSource = activity.GetData();
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred: ", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
