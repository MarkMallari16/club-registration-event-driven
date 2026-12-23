using System.Data;

namespace FrmClubRegistration
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;

        public FrmUpdateMember()
        {
            InitializeComponent();
        }

        private void DisplayProgram()
        {
            string[] programs = { "BS in Hopitality Management", "BS in Information Technology",
                "BS in Computer Science", "BS in Computer Engineering", "BS in Tourism Management" };
            cbProgram.Items.AddRange(programs);
            cbProgram.SelectedIndex = 0;

        }

        private void DisplayGender()
        {
            string[] gender = { "Male", "Female" };
            cbGender.Items.AddRange(gender);
            cbGender.SelectedIndex = 0;
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            long StudentID = Convert.ToInt64(cbStudentId.SelectedValue);
            string FirstName = txtFirstName.Text;
            string MiddleName = txtMiddleName.Text;
            string LastName = txtLastName.Text;
            int Age = Convert.ToInt32(txtAge.Text);
            string Gender = cbGender.Text;
            string Program = cbProgram.Text;

            clubRegistrationQuery.UpdateStudent(StudentID, FirstName, MiddleName, LastName, Age, Gender, Program);
            MessageBox.Show("Student information updated successfully.", "Update Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cbStudentId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbStudentId.SelectedValue == null || cbStudentId.SelectedValue is DataRowView)
                return;

            long StudentID = Convert.ToInt64(cbStudentId.SelectedValue);

            DataTable dt = clubRegistrationQuery.GetStudentDetails(StudentID);

            if (dt.Rows.Count > 0)
            {
                txtLastName.Text = dt.Rows[0]["LastName"].ToString();
                txtFirstName.Text = dt.Rows[0]["FirstName"].ToString();
                txtMiddleName.Text = dt.Rows[0]["MiddleName"].ToString();
                txtAge.Text = dt.Rows[0]["Age"].ToString();

                cbGender.Text = dt.Rows[0]["Gender"].ToString();
                cbProgram.Text = dt.Rows[0]["Program"].ToString();
            }
        }

        private void DisplayStudentID()
        {
            cbStudentId.DataSource = clubRegistrationQuery.GetStudentIDs();

            cbStudentId.DisplayMember = "StudentId";
            cbStudentId.ValueMember = "StudentId";

            cbStudentId.SelectedIndex = -1;
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            DisplayGender();
            DisplayProgram();
            clubRegistrationQuery = new ClubRegistrationQuery();
            DisplayStudentID();
        }
    }
}
