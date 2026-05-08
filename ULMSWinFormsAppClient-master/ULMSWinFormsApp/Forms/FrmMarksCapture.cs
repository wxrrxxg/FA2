using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmMarksCapture : Form
    {
        public FrmMarksCapture()
        {
            InitializeComponent();
        }

        private void btnCalculateResults_Click(object sender, EventArgs e)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(txtMarkStudentId.Text) ||
                string.IsNullOrWhiteSpace(txtMarkStudentName.Text))
            {
                MessageBox.Show("Please enter Student ID and Name.");
                return;
            }

            if (!double.TryParse(txtSubject1.Text, out double s1) ||
                !double.TryParse(txtSubject2.Text, out double s2) ||
                !double.TryParse(txtSubject3.Text, out double s3))
            {
                MessageBox.Show("Please enter valid numeric marks.");
                return;
            }

            if (s1 < 0 || s1 > 100 || s2 < 0 || s2 > 100 || s3 < 0 || s3 > 100)
            {
                MessageBox.Show("Marks must be between 0 and 100.");
                return;
            }

            MarkRecord record = new MarkRecord();
            record.StudentId = txtMarkStudentId.Text;
            record.StudentName = txtMarkStudentName.Text;
            record.Subject1 = s1;
            record.Subject2 = s2;
            record.Subject3 = s3;
            // Correct average calculation
            record.Average = (s1 + s2 + s3) / 3.0;
            record.ResultStatus = record.Average >= 50 ? "PASS" : "FAIL";

            txtMarksOutput.Text =
                "Marks processed successfully!" + Environment.NewLine +
                "Student ID: " + record.StudentId + Environment.NewLine +
                "Student Name: " + record.StudentName + Environment.NewLine +
                "Subject 1: " + record.Subject1 + Environment.NewLine +
                "Subject 2: " + record.Subject2 + Environment.NewLine +
                "Subject 3: " + record.Subject3 + Environment.NewLine +
                "Average: " + record.Average.ToString("F2") + Environment.NewLine +
                "Final Result: " + record.ResultStatus;
        }

        private void btnClearMarks_Click(object sender, EventArgs e)
        {
            txtMarkStudentId.Clear();
            txtMarkStudentName.Clear();
            txtSubject1.Clear();
            txtSubject2.Clear();
            txtSubject3.Clear();
            txtMarksOutput.Clear();
            txtMarkStudentId.Focus();
        }

        private void btnBackMarks_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}