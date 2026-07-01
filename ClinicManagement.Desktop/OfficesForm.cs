using System;
using System.Linq;
using System.Windows.Forms;
using ClinicManagement.Core.Models;
using ClinicManagement.Data;

namespace ClinicManagement.Desktop
{
    public partial class OfficesForm : Form
    {
        public OfficesForm()
        {
            InitializeComponent();
        }

        private void LoadOffices()
        {
            using var db = new ClinicDbContext();

            dgvOffices.DataSource = db.Offices
                .OrderBy(o => o.Number)
                .Select(o => new
                {
                    o.Id,
                    Number = o.Number
                })
                .ToList();

            dgvOffices.Columns["Id"].Visible = false;

            dgvOffices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOffices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOffices.MultiSelect = false;
            dgvOffices.ReadOnly = true;
            dgvOffices.AllowUserToAddRows = false;
        }

        private void ClearFields()
        {
            txtNumber.Clear();
            dgvOffices.ClearSelection();
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtNumber.Text))
            {
                MessageBox.Show("Enter the office number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void OfficesForm_Load(object sender, EventArgs e)
        {
            LoadOffices();
            ClearFields();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            using var db = new ClinicDbContext();

            bool numberExists = db.Offices.Any(o =>
                o.Number.ToLower() == txtNumber.Text.Trim().ToLower());

            if (numberExists)
            {
                MessageBox.Show("An office with this number already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var office = new Office
            {
                Number = txtNumber.Text.Trim()
            };

            db.Offices.Add(office);
            db.SaveChanges();

            LoadOffices();
            ClearFields();

            MessageBox.Show("Office added successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvOffices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvOffices.CurrentRow == null)
                return;

            txtNumber.Text = dgvOffices.CurrentRow.Cells["Number"].Value?.ToString();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            if (dgvOffices.CurrentRow == null)
            {
                MessageBox.Show("Select an office to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvOffices.CurrentRow.Cells["Id"].Value;

            using var db = new ClinicDbContext();

            bool numberExists = db.Offices.Any(o =>
                o.Number.ToLower() == txtNumber.Text.Trim().ToLower() &&
                o.Id != id);

            if (numberExists)
            {
                MessageBox.Show("Another office already has this number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var office = db.Offices.Find(id);

            if (office == null)
            {
                MessageBox.Show("Office not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            office.Number = txtNumber.Text.Trim();

            db.SaveChanges();

            LoadOffices();
            ClearFields();

            MessageBox.Show("Office updated successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOffices.CurrentRow == null)
            {
                MessageBox.Show("Select an office to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this office?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            int id = (int)dgvOffices.CurrentRow.Cells["Id"].Value;

            using var db = new ClinicDbContext();

            bool hasAppointments = db.Appointments
                .Any(a => a.OfficeId == id);

            if (hasAppointments)
            {
                MessageBox.Show("This office cannot be deleted because it has assigned appointments.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var office = db.Offices.Find(id);

            if (office == null)
            {
                MessageBox.Show("Office not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            db.Offices.Remove(office);
            db.SaveChanges();

            LoadOffices();
            ClearFields();

            MessageBox.Show("Office deleted successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOffices();
            ClearFields();
        }
    }
}