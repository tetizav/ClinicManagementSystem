namespace ClinicManagement.Desktop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            PatientsForm form = new PatientsForm();
            form.ShowDialog();
        }

        private void btnOffices_Click(object sender, EventArgs e)
        {
            OfficesForm form = new OfficesForm();
            form.ShowDialog();
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            MedicalEmployeesForm form = new MedicalEmployeesForm();
            form.ShowDialog();
        }

        private void btnProcedures_Click(object sender, EventArgs e)
        {
            MedicalProceduresForm form = new MedicalProceduresForm();
            form.ShowDialog();
        }

        private void btnSchedules_Click(object sender, EventArgs e)
        {
            WorkSchedulesForm form = new WorkSchedulesForm();
            form.ShowDialog();
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            AppointmentsForm form = new AppointmentsForm();
            form.ShowDialog();
        }

        private void btnEmployeeProcedures_Click(object sender, EventArgs e)
        {
            EmployeeProceduresForm form =
        new EmployeeProceduresForm();

            form.ShowDialog();
        }

        private void btnOfficeProcedures_Click(object sender, EventArgs e)
        {
            OfficeProceduresForm form = new OfficeProceduresForm();
            form.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
