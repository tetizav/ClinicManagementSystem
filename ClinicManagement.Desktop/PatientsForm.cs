using System;
using System.Linq;
using System.Windows.Forms;
using ClinicManagement.Core.Models;
using ClinicManagement.Data;

namespace ClinicManagement.Desktop
{
    public partial class PatientsForm : Form
    {
        public PatientsForm()
        {
            InitializeComponent();
        }

        private void LoadPatients()
        {
            using var db = new ClinicDbContext();

            dgvPatients.DataSource = db.Patients
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .Select(p => new
                {
                    p.Id,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    PESEL = p.Pesel,
                    BirthYear = p.BirthYear,
                    Address = p.Address,
                    Phone = p.PhoneNumber,
                    Email = p.Email
                })
                .ToList();

            dgvPatients.Columns["Id"].Visible = false;

            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.MultiSelect = false;
            dgvPatients.ReadOnly = true;
            dgvPatients.AllowUserToAddRows = false;
        }

        private void LoadPatientsToAuthorizedComboBox()
        {
            using var db = new ClinicDbContext();

            cmbAuthorizedPatient.DataSource = db.Patients
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .Select(p => new
                {
                    p.Id,
                    FullName = p.FirstName + " " + p.LastName + " (" + p.Pesel + ")"
                })
                .ToList();

            cmbAuthorizedPatient.DisplayMember = "FullName";
            cmbAuthorizedPatient.ValueMember = "Id";
        }

        private void LoadAuthorizedPersons()
        {
            using var db = new ClinicDbContext();

            dgvAuthorizedPersons.DataSource = db.AuthorizedPersons
                .Select(a => new
                {
                    a.Id,
                    Patient = a.Patient.FirstName + " " + a.Patient.LastName,
                    AuthorizedPerson = a.FullName,
                    HealthInformation = a.CanReceiveHealthInfo,
                    Documentation = a.CanReceiveDocumentation
                })
                .OrderBy(a => a.Patient)
                .ThenBy(a => a.AuthorizedPerson)
                .ToList();

            dgvAuthorizedPersons.Columns["Id"].Visible = false;

            dgvAuthorizedPersons.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvAuthorizedPersons.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvAuthorizedPersons.MultiSelect = false;
            dgvAuthorizedPersons.ReadOnly = true;
            dgvAuthorizedPersons.AllowUserToAddRows = false;
        }

        private void ClearAuthorizedFields()
        {
            cmbAuthorizedPatient.SelectedIndex = -1;
            txtAuthorizedFullName.Clear();
            chkHealthInfo.Checked = false;
            chkDocumentation.Checked = false;

            dgvAuthorizedPersons.ClearSelection();
        }

        private bool ValidateAuthorizedFields()
        {
            if (cmbAuthorizedPatient.SelectedValue == null)
            {
                MessageBox.Show("Select a patient.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAuthorizedFullName.Text))
            {
                MessageBox.Show("Enter the authorized person's full name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!chkHealthInfo.Checked && !chkDocumentation.Checked)
            {
                MessageBox.Show("Select at least one authorization type.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPesel.Clear();
            txtBirthYear.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            txtEmail.Clear();

            dgvPatients.ClearSelection();
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Enter the first name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Enter the last name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPesel.Text))
            {
                MessageBox.Show("Enter the PESEL number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtPesel.Text.Length != 11)
            {
                MessageBox.Show("The PESEL number must contain 11 digits.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!txtPesel.Text.All(char.IsDigit))
            {
                MessageBox.Show("The PESEL number can contain digits only.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtBirthYear.Text))
            {
                MessageBox.Show("Enter the birth year.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtBirthYear.Text, out int birthYear))
            {
                MessageBox.Show("The birth year must be a number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (birthYear < 1900 || birthYear > DateTime.Now.Year)
            {
                MessageBox.Show("Enter a valid birth year.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Enter the phone number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Enter the email address.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void PatientsForm_Load(object sender, EventArgs e)
        {
            LoadPatients();
            LoadPatientsToAuthorizedComboBox();
            LoadAuthorizedPersons();
            ClearFields();
            ClearAuthorizedFields();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPatients();
            LoadPatientsToAuthorizedComboBox();
            LoadAuthorizedPersons();
            ClearFields();
            ClearAuthorizedFields();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
            {
                return;
            }

            int birthYear = int.Parse(txtBirthYear.Text);

            using var db = new ClinicDbContext();

            bool peselExists = db.Patients.Any(p =>
                p.Pesel == txtPesel.Text.Trim());

            if (peselExists)
            {
                MessageBox.Show("A patient with this PESEL number already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var patient = new Patient
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Pesel = txtPesel.Text.Trim(),
                BirthYear = birthYear,
                Address = txtAddress.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            db.Patients.Add(patient);
            db.SaveChanges();

            LoadPatients();
            LoadPatientsToAuthorizedComboBox();
            ClearFields();

            MessageBox.Show("Patient added successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow == null)
            {
                MessageBox.Show("Select a patient to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this patient?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            int id = (int)dgvPatients.CurrentRow.Cells["Id"].Value;

            using var db = new ClinicDbContext();

            bool hasAppointments = db.Appointments
                .Any(a => a.PatientId == id);

            if (hasAppointments)
            {
                MessageBox.Show("This patient cannot be deleted because they have assigned appointments.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool hasAuthorizedPersons = db.AuthorizedPersons
                .Any(a => a.PatientId == id);

            if (hasAuthorizedPersons)
            {
                MessageBox.Show("This patient cannot be deleted because they have assigned authorized persons.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var patient = db.Patients.Find(id);

            if (patient == null)
            {
                MessageBox.Show("Patient not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            db.Patients.Remove(patient);
            db.SaveChanges();

            LoadPatients();
            LoadPatientsToAuthorizedComboBox();
            ClearFields();

            MessageBox.Show("Patient deleted successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvPatients.CurrentRow == null)
                return;

            txtFirstName.Text = dgvPatients.CurrentRow.Cells["FirstName"].Value?.ToString();
            txtLastName.Text = dgvPatients.CurrentRow.Cells["LastName"].Value?.ToString();
            txtPesel.Text = dgvPatients.CurrentRow.Cells["PESEL"].Value?.ToString();
            txtBirthYear.Text = dgvPatients.CurrentRow.Cells["BirthYear"].Value?.ToString();
            txtAddress.Text = dgvPatients.CurrentRow.Cells["Address"].Value?.ToString();
            txtPhone.Text = dgvPatients.CurrentRow.Cells["Phone"].Value?.ToString();
            txtEmail.Text = dgvPatients.CurrentRow.Cells["Email"].Value?.ToString();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
            {
                return;
            }

            if (dgvPatients.CurrentRow == null)
            {
                MessageBox.Show("Select a patient to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int birthYear = int.Parse(txtBirthYear.Text);
            int id = (int)dgvPatients.CurrentRow.Cells["Id"].Value;

            using var db = new ClinicDbContext();

            var patient = db.Patients.Find(id);

            if (patient == null)
            {
                MessageBox.Show("Patient not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool peselExists = db.Patients.Any(p =>
                p.Pesel == txtPesel.Text.Trim() &&
                p.Id != id);

            if (peselExists)
            {
                MessageBox.Show("Another patient already has this PESEL number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            patient.FirstName = txtFirstName.Text.Trim();
            patient.LastName = txtLastName.Text.Trim();
            patient.Pesel = txtPesel.Text.Trim();
            patient.BirthYear = birthYear;
            patient.Address = txtAddress.Text.Trim();
            patient.PhoneNumber = txtPhone.Text.Trim();
            patient.Email = txtEmail.Text.Trim();

            db.SaveChanges();

            LoadPatients();
            LoadPatientsToAuthorizedComboBox();
            ClearFields();

            MessageBox.Show("Patient updated successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAddAuthorized_Click(object sender, EventArgs e)
        {
            if (!ValidateAuthorizedFields())
            {
                return;
            }

            int patientId = (int)cmbAuthorizedPatient.SelectedValue;

            using var db = new ClinicDbContext();

            bool authorizedPersonExists = db.AuthorizedPersons.Any(a =>
                a.PatientId == patientId &&
                a.FullName.ToLower() == txtAuthorizedFullName.Text.Trim().ToLower() &&
                a.CanReceiveHealthInfo == chkHealthInfo.Checked &&
                a.CanReceiveDocumentation == chkDocumentation.Checked);

            if (authorizedPersonExists)
            {
                MessageBox.Show("This authorized person is already assigned to the selected patient with the same authorization type.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var authorizedPerson = new AuthorizedPerson
            {
                PatientId = patientId,
                FullName = txtAuthorizedFullName.Text.Trim(),
                CanReceiveHealthInfo = chkHealthInfo.Checked,
                CanReceiveDocumentation = chkDocumentation.Checked
            };

            db.AuthorizedPersons.Add(authorizedPerson);
            db.SaveChanges();

            LoadAuthorizedPersons();
            ClearAuthorizedFields();

            MessageBox.Show("Authorized person added successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteAuthorized_Click(object sender, EventArgs e)
        {
            if (dgvAuthorizedPersons.CurrentRow == null)
            {
                MessageBox.Show("Select an authorized person.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this authorized person?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            int id = (int)dgvAuthorizedPersons.CurrentRow.Cells["Id"].Value;

            using var db = new ClinicDbContext();

            var authorizedPerson = db.AuthorizedPersons.Find(id);

            if (authorizedPerson == null)
            {
                MessageBox.Show("Authorized person not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            db.AuthorizedPersons.Remove(authorizedPerson);
            db.SaveChanges();

            LoadAuthorizedPersons();
            ClearAuthorizedFields();

            MessageBox.Show("Authorized person deleted successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}