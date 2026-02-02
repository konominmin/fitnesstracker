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
    public partial class ActivityLog : Form
    {
        FitnesstrackerTableAdapters.goaldummyTableAdapter Goaldumm = new FitnesstrackerTableAdapters.goaldummyTableAdapter();
        DataTable Goaldta = new DataTable();
        public ActivityLog()
        {
            InitializeComponent();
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

        private void Button4_Click(object sender, EventArgs e)
        {
            StaffLogin SL = new StaffLogin();
            this.Hide();
            SL.ShowDialog();
        }

        private void Btnclsoe_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ActivityLog_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'fitnesstracker.goaldummy' table. You can move, or remove it, as needed.
            this.goaldummyTableAdapter.Fill(this.fitnesstracker.goaldummy);
            btnaccount.Text = StaffLogin.LoginStaffname;
        }
        //to search with account name
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
               
                goaldataview.DataSource = Goaldumm.GetDataByAccountName(txtusername.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Something was worng");
            }
        }
    }
}
