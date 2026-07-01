using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using ClinicManagement.Data;

namespace ClinicManagement.Desktop
{
    public partial class OfficeProceduresForm : Form
    {
        public OfficeProceduresForm()
        {
            InitializeComponent();
        }

        private void LoadComboBoxes()
        {
            using var db = new ClinicDbContext();

            cmbOffice.DataSource = db.Offices
                .Select(o => new
                {
                    o.Id,
                    Number = o.Number
                })
                .ToList();

            cmbOffice.DisplayMember = "Number";
            cmbOffice.ValueMember = "Id";

            cmbProcedure.DataSource = db.MedicalProcedures
                .OrderBy(p => p.Name)
                .ToList();

            cmbProcedure.DisplayMember = "Name";
            cmbProcedure.ValueMember = "Id";
        }

        private void LoadRelations()
        {
            using var db = new ClinicDbContext();

            dgvOfficeProcedures.DataSource = db.Offices
                .Include(o => o.Procedures)
                .SelectMany(o => o.Procedures.Select(p => new
                {
                    OfficeId = o.Id,
                    ProcedureId = p.Id,
                    Office = o.Number,
                    Procedure = p.Name
                }))
                .OrderBy(x => x.Office)
                .ThenBy(x => x.Procedure)
                .ToList();

            dgvOfficeProcedures.Columns["OfficeId"].Visible = false;
            dgvOfficeProcedures.Columns["ProcedureId"].Visible = false;

            dgvOfficeProcedures.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOfficeProcedures.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOfficeProcedures.MultiSelect = false;
            dgvOfficeProcedures.ReadOnly = true;
            dgvOfficeProcedures.AllowUserToAddRows = false;
        }

        private void ClearFields()
        {
            cmbOffice.SelectedIndex = -1;
            cmbProcedure.SelectedIndex = -1;

            dgvOfficeProcedures.ClearSelection();
        }

        private bool ValidateFields()
        {
            if (cmbOffice.SelectedValue == null)
            {
                MessageBox.Show("Select an office.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbProcedure.SelectedValue == null)
            {
                MessageBox.Show("Select a medical procedure.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void OfficeProceduresForm_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadRelations();
            ClearFields();
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
            {
                return;
            }

            int officeId = (int)cmbOffice.SelectedValue;
            int procedureId = (int)cmbProcedure.SelectedValue;

            using var db = new ClinicDbContext();

            var office = db.Offices
                .Include(o => o.Procedures)
                .FirstOrDefault(o => o.Id == officeId);

            var procedure = db.MedicalProcedures.Find(procedureId);

            if (office == null || procedure == null)
            {
                MessageBox.Show("No data found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (office.Procedures.Any(p => p.Id == procedureId))
            {
                MessageBox.Show("The selected office is already assigned to this procedure.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            office.Procedures.Add(procedure);
            db.SaveChanges();

            LoadRelations();
            ClearFields();

            MessageBox.Show("Procedure assigned to office successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOfficeProcedures.CurrentRow == null)
            {
                MessageBox.Show("Select an assignment.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this assignment?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            int officeId = (int)dgvOfficeProcedures.CurrentRow.Cells["OfficeId"].Value;
            int procedureId = (int)dgvOfficeProcedures.CurrentRow.Cells["ProcedureId"].Value;

            using var db = new ClinicDbContext();

            bool hasAppointments = db.Appointments.Any(a =>
                a.OfficeId == officeId &&
                a.MedicalProcedureId == procedureId);

            if (hasAppointments)
            {
                MessageBox.Show(
                    "This assignment cannot be deleted because the procedure is used in existing appointments.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var office = db.Offices
                .Include(o => o.Procedures)
                .FirstOrDefault(o => o.Id == officeId);

            if (office == null)
            {
                MessageBox.Show("Office not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var procedure = office.Procedures
                .FirstOrDefault(p => p.Id == procedureId);

            if (procedure == null)
            {
                MessageBox.Show("Assignment not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            office.Procedures.Remove(procedure);
            db.SaveChanges();

            LoadRelations();
            ClearFields();

            MessageBox.Show("Assignment deleted successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadRelations();
            ClearFields();
        }

    }
}