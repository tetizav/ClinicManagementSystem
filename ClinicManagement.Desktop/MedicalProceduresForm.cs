using System;
using System.Linq;
using System.Windows.Forms;
using ClinicManagement.Core.Models;
using ClinicManagement.Data;

namespace ClinicManagement.Desktop
{
    public partial class MedicalProceduresForm : Form
    {
        public MedicalProceduresForm()
        {
            InitializeComponent();
        }

        private void LoadProcedures()
        {
            using var db = new ClinicDbContext();

            dgvProcedures.DataSource = db.MedicalProcedures
                .OrderBy(p => p.Name)
                .Select(p => new
                {
                    p.Id,
                    Name = p.Name,
                    DurationMinutes = p.DurationMinutes
                })
                .ToList();

            dgvProcedures.Columns["Id"].Visible = false;

            dgvProcedures.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProcedures.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProcedures.MultiSelect = false;
            dgvProcedures.ReadOnly = true;
            dgvProcedures.AllowUserToAddRows = false;
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtDurationMinutes.Clear();

            dgvProcedures.ClearSelection();
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Enter the medical procedure name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDurationMinutes.Text))
            {
                MessageBox.Show("Enter the procedure duration.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtDurationMinutes.Text, out int duration))
            {
                MessageBox.Show("The procedure duration must be a number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (duration <= 0)
            {
                MessageBox.Show("The procedure duration must be greater than 0.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void MedicalProceduresForm_Load(object sender, EventArgs e)
        {
            LoadProcedures();
            ClearFields();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
            {
                return;
            }

            int duration = int.Parse(txtDurationMinutes.Text);

            using var db = new ClinicDbContext();

            bool nameExists = db.MedicalProcedures.Any(p =>
                p.Name.ToLower() == txtName.Text.Trim().ToLower());

            if (nameExists)
            {
                MessageBox.Show("A medical procedure with this name already exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var procedure = new MedicalProcedure
            {
                Name = txtName.Text.Trim(),
                DurationMinutes = duration
            };

            db.MedicalProcedures.Add(procedure);
            db.SaveChanges();

            LoadProcedures();
            ClearFields();

            MessageBox.Show("Medical procedure added successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvProcedures_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvProcedures.CurrentRow == null)
                return;

            txtName.Text = dgvProcedures.CurrentRow.Cells["Name"].Value?.ToString();
            txtDurationMinutes.Text = dgvProcedures.CurrentRow.Cells["DurationMinutes"].Value?.ToString();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
            {
                return;
            }

            if (dgvProcedures.CurrentRow == null)
            {
                MessageBox.Show("Select a medical procedure to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int duration = int.Parse(txtDurationMinutes.Text);
            int id = (int)dgvProcedures.CurrentRow.Cells["Id"].Value;

            using var db = new ClinicDbContext();

            bool nameExists = db.MedicalProcedures.Any(p =>
                p.Name.ToLower() == txtName.Text.Trim().ToLower() &&
                p.Id != id);

            if (nameExists)
            {
                MessageBox.Show("Another medical procedure already has this name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var procedure = db.MedicalProcedures.Find(id);

            if (procedure == null)
            {
                MessageBox.Show("Medical procedure not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            procedure.Name = txtName.Text.Trim();
            procedure.DurationMinutes = duration;

            db.SaveChanges();

            LoadProcedures();
            ClearFields();

            MessageBox.Show("Medical procedure updated successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProcedures.CurrentRow == null)
            {
                MessageBox.Show("Select a medical procedure to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this medical procedure?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            int id = (int)dgvProcedures.CurrentRow.Cells["Id"].Value;

            using var db = new ClinicDbContext();

            bool hasAppointments = db.Appointments
                .Any(a => a.MedicalProcedureId == id);

            if (hasAppointments)
            {
                MessageBox.Show("This medical procedure cannot be deleted because it is used in existing appointments.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var procedure = db.MedicalProcedures.Find(id);

            if (procedure == null)
            {
                MessageBox.Show("Medical procedure not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            db.MedicalProcedures.Remove(procedure);
            db.SaveChanges();

            LoadProcedures();
            ClearFields();

            MessageBox.Show("Medical procedure deleted successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProcedures();
            ClearFields();
        }
    }
}