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

        private void DisplayProgram()
        {
            string[] programs = { "BS in Hopitality Management", "BS in Information Technology",
                "BS in Computer Science", "BS in Computer Engineering", "BS in Tourism Management" };
            cbProgram.Items.AddRange(programs);
            cbProgram.SelectedIndex = 0;

        }

        private void DisplayGender()
        {
            string[] gender = { "Male", "Female", "Bakla", "Tomboy" };
            cbGender.Items.AddRange(gender);
            cbGender.SelectedIndex = 0;
        }

        private void RefreshListOfClubMembers()
        {
            clubRegistrationQuery.DisplayList();
            dataGridView.DataSource = clubRegistrationQuery.bindingSource;
        }

        private void FrmClubRegistration_Load(object sender, EventArgs e)
        {
            DisplayGender();
            DisplayProgram();
            clubRegistrationQuery = new ClubRegistrationQuery();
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
            ClearAllFields();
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

        private void ClearAllFields()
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

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete ALL student records?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                clubRegistrationQuery.DeleteAllStudents();

                MessageBox.Show("All records deleted successfully!");

                clubRegistrationQuery.DisplayList();
                dataGridView.DataSource = clubRegistrationQuery.bindingSource;
            }
        }
    }
}
