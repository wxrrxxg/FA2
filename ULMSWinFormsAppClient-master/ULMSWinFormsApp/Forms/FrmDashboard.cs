using ULMSWinFormsApp.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp
{
    public partial class FrmDashboard : Form
    {
        // Current logged-in user
        public static User? CurrentUser { get; set; }

        public FrmDashboard()
        {
            InitializeComponent();

            // Show User Management button only for Admin users
            btnUserManagement.Visible = (CurrentUser?.Role == "Admin");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FrmLogin login = new FrmLogin();
            login.Show();
            this.Close();
        }

        private void btnStudentRegistration_Click(object sender, EventArgs e)
        {
            FrmStudentRegistration registrationForm = new FrmStudentRegistration();
            registrationForm.ShowDialog();
        }

        private void btnCourseEnrollment_Click(object sender, EventArgs e)
        {
            FrmCourseEnrollment enrollmentForm = new FrmCourseEnrollment();
            enrollmentForm.ShowDialog();
        }

        private void btnMarksCapture_Click(object sender, EventArgs e)
        {
            FrmMarksCapture marksForm = new FrmMarksCapture();
            marksForm.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            FrmReports reportsForm = new FrmReports();
            reportsForm.ShowDialog();
        }

        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            MessageBox.Show("User Management Form not created yet.");
        }
    }
}