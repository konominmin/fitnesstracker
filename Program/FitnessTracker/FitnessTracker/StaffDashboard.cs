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
    public partial class StaffDashboard : Form
    {
        FitnesstrackerTableAdapters.goaldummyTableAdapter Goaldum = new FitnesstrackerTableAdapters.goaldummyTableAdapter();
        DataTable goaldta= new DataTable();
        FitnesstrackerTableAdapters.Fitness_UserTableAdapter User = new FitnesstrackerTableAdapters.Fitness_UserTableAdapter();
        DataTable userdta = new DataTable();
        FitnesstrackerTableAdapters.StaffTableAdapter staff = new FitnesstrackerTableAdapters.StaffTableAdapter();
        DataTable staffdta = new DataTable();
        //to get dragable
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr one, int two, int three, int four);
        public StaffDashboard()
        {
            InitializeComponent();
        }      
        //to get rounded border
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
        private void StaffDashboard_Load(object sender, EventArgs e)
        {
            staffdta = staff.GetData();
            userdta = User.GetData();
            goaldta = Goaldum.GetData();
            btnaccount.Text = StaffLogin.LoginStaffname;
            lblStaffId.Text = StaffLogin.LoginStaffid;
            lblusername.Text = StaffLogin.LoginStaffname;
            lbltotalstaff.Text = staffdta.Rows.Count.ToString();
            lbltotaluser.Text = userdta.Rows.Count.ToString();
            lbltotalactivitylog.Text = goaldta.Rows.Count.ToString();
        }

        private void Btnclsoe_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            StaffLogin SL = new StaffLogin();
            this.Hide();
            SL.ShowDialog();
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
