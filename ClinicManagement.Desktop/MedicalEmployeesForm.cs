using System;
using System.Linq;
using System.Windows.Forms;
using ClinicManagement.Core.Models;
using ClinicManagement.Data;

namespace ClinicManagement.Desktop
{
    public partial class MedicalEmployeesForm : Form
    {
        public MedicalEmployeesForm()
        {
            InitializeComponent();
        }

        private void LoadEmployees()
        {
            using var db = new ClinicDbContext();

            dgvEmployees.DataSource = db.MedicalEmployees
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
                .Select(e => new
                {
                    e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    WorkStartYear = e.WorkStartYear
                })
                .ToList();

            dgvEmployees.Columns["Id"].Visible = false;

            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.MultiSelect = false;
            dgvEmployees.ReadOnly = true;
            dgvEmployees.AllowUserToAddRows = false;
        }

        private void ClearFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtWorkStartYear.Clear();

            dgvEmployees.ClearSelection();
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

            if (string.IsNullOrWhiteSpace(txtWorkStartYear.Text))
            {
                MessageBox.Show("Enter the work start year.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtWorkStartYear.Text, out int workStartYear))
            {
                MessageBox.Show("The work start year must be a number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (workStartYear < 1900 || workStartYear > DateTime.Now.Year)
            {
                MessageBox.Show("Enter a valid work start year.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void MedicalEmployeesForm_Load(object sender, EventArgs e)
        {
            LoadEmployees();
            ClearFields();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
            {
                return;
            }

            if (!int.TryParse(txtWorkStartYear.Text, out int workStartYear))
            {
                MessageBox.Show("The work start year must be a number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new ClinicDbContext();

            bool employeeExists = db.MedicalEmployees.Any(e =>
                e.FirstName.ToLower() == txtFirstName.Text.Trim().ToLower() &&
                e.LastName.ToLower() == txtLastName.Text.Trim().ToLower());

            if (employeeExists)
            {
                MessageBox.Show("This medical employee already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var employee = new MedicalEmployee
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                WorkStartYear = workStartYear
            };

            db.MedicalEmployees.Add(employee);
            db.SaveChanges();

            LoadEmployees();
            ClearFields();

            MessageBox.Show("Medical employee added successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvEmployees_CelClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvEmployees.CurrentRow == null)
                return;

            txtFirstName.Text = dgvEmployees.CurrentRow.Cells["FirstName"].Value?.ToString();
            txtLastName.Text = dgvEmployees.CurrentRow.Cells["LastName"].Value?.ToString();
            txtWorkStartYear.Text = dgvEmployees.CurrentRow.Cells["WorkStartYear"].Value?.ToString();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
            {
                return;
            }

            if (dgvEmployees.CurrentRow == null)
            {
                MessageBox.Show("Select a medical employee to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtWorkStartYear.Text, out int workStartYear))
            {
                MessageBox.Show("The work start year must be a number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvEmployees.CurrentRow.Cells["Id"].Value;

            using var db = new ClinicDbContext();

            bool employeeExists = db.MedicalEmployees.Any(e =>
                e.FirstName.ToLower() == txtFirstName.Text.Trim().ToLower() &&
                e.LastName.ToLower() == txtLastName.Text.Trim().ToLower() &&
                e.Id != id);

            if (employeeExists)
            {
                MessageBox.Show("Another medical employee already has this first name and last name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var employee = db.MedicalEmployees.Find(id);

            if (employee == null)
            {
                MessageBox.Show("Medical employee not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            employee.FirstName = txtFirstName.Text.Trim();
            employee.LastName = txtLastName.Text.Trim();
            employee.WorkStartYear = workStartYear;

            db.SaveChanges();

            LoadEmployees();
            ClearFields();

            MessageBox.Show("Medical employee updated successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null)
            {
                MessageBox.Show("Select a medical employee to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this medical employee?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            int id = (int)dgvEmployees.CurrentRow.Cells["Id"].Value;

            using var db = new ClinicDbContext();

            bool hasAppointments = db.Appointments
                .Any(a => a.MedicalEmployeeId == id);

            if (hasAppointments)
            {
                MessageBox.Show("This medical employee cannot be deleted because they have assigned appointments.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool hasSchedules = db.WorkSchedules
                .Any(s => s.MedicalEmployeeId == id);

            if (hasSchedules)
            {
                MessageBox.Show("This medical employee cannot be deleted because they have a work schedule.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var employee = db.MedicalEmployees.Find(id);

            if (employee == null)
            {
                MessageBox.Show("Medical employee not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            db.MedicalEmployees.Remove(employee);
            db.SaveChanges();

            LoadEmployees();
            ClearFields();

            MessageBox.Show("Medical employee deleted successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEmployees();
            ClearFields();
        }
    }
}