namespace FrmClubRegistration
{
    public partial class FrmClubRegistration : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;
        private int ID, Age, count;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();
            dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void RefreshListOfClubMembers()
        {
            clubRegistrationQuery.DisplayList();
            dataGridView.DataSource = clubRegistrationQuery.bindingSource;
        }

        private void FrmClubRegistration_Load(object sender, EventArgs e)
        {
            string[] programs = {  "BS in Information Technology",
                "BS in Computer Science", "BS in Computer Engineering", "BS in Tourism Management", "BS in Hopitality Management", "BS in Business  Administration"};
            cbProgram.Items.AddRange(programs);

            string[] gender = { "Male", "Female"};
            cbGender.Items.AddRange(gender);

            cbGender.SelectedIndex = 0;
            cbProgram.SelectedIndex = 0;
            clubRegistrationQuery = new ClubRegistrationQuery();

            clubRegistrationQuery.DeleteAllStudents();
            RefreshListOfClubMembers();
        }

        private int RegistrationID()
        {
            return ++count;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            StudentId = Convert.ToInt32(txtStudentId.Text);
            FirstName = txtFirstName.Text;
            MiddleName = txtMiddleName.Text;
            LastName = txtLastName.Text;
            Age = Convert.ToInt32(txtAge.Text);
            Gender = cbGender.Text;
            Program = cbProgram.Text;

            clubRegistrationQuery.RegisterStudent(RegistrationID(), StudentId, FirstName, MiddleName, LastName, Age, Gender, Program);
            RefreshListOfClubMembers();
            MessageBox.Show("Student registered successfully.", "Registration Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Clear();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            FrmUpdateMember frmUpdateMember = new FrmUpdateMember();
            frmUpdateMember.Show();
            RefreshListOfClubMembers();
        }

        private void Clear()
        {
            txtStudentId.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtFirstName.Text = string.Empty;
            txtMiddleName.Text = string.Empty;
            txtFirstName.Text = string.Empty;
            txtAge.Text = string.Empty;
            cbGender.SelectedIndex = -1;
            cbProgram.SelectedIndex = -1;
        }
    }
}
