using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using ClinicManagement.Data;
using ClinicManagement.Core.Models;

namespace ClinicManagement.Desktop
{
    public partial class EmployeeProceduresForm : Form
    {
        public EmployeeProceduresForm()
        {
            InitializeComponent();
        }

        private void ClearFields()
        {
            cmbEmployee.SelectedIndex = -1;
            cmbProcedure.SelectedIndex = -1;

            dgvEmployeeProcedures.ClearSelection();
        }

        private bool ValidateFields()
        {
            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Select a medical employee.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbProcedure.SelectedValue == null)
            {
                MessageBox.Show("Select a medical procedure.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void LoadComboBoxes()
        {
            using var db = new ClinicDbContext();

            cmbEmployee.DataSource = db.MedicalEmployees
                .Select(e => new
                {
                    e.Id,
                    FullName = e.FirstName + " " + e.LastName
                })
                .ToList();

            cmbEmployee.DisplayMember = "FullName";
            cmbEmployee.ValueMember = "Id";

            cmbProcedure.DataSource = db.MedicalProcedures
                .ToList();

            cmbProcedure.DisplayMember = "Name";
            cmbProcedure.ValueMember = "Id";
        }

        private void LoadRelations()
        {
            using var db = new ClinicDbContext();

            dgvEmployeeProcedures.DataSource =
                db.MedicalEmployees
                .Include(e => e.Procedures)
               .SelectMany(e => e.Procedures.Select(p => new
               {
                   EmployeeId = e.Id,
                   ProcedureId = p.Id,
                   MedicalEmployee = e.FirstName + " " + e.LastName,
                   MedicalProcedure = p.Name
               }))
               .OrderBy(x => x.MedicalEmployee)
               .ThenBy(x => x.MedicalProcedure)
               .ToList();

            dgvEmployeeProcedures.Columns["EmployeeId"].Visible = false;
            dgvEmployeeProcedures.Columns["ProcedureId"].Visible = false;

            dgvEmployeeProcedures.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployeeProcedures.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployeeProcedures.MultiSelect = false;
            dgvEmployeeProcedures.ReadOnly = true;
            dgvEmployeeProcedures.AllowUserToAddRows = false;
        }

        private void EmployeeProceduresForm_Load(object sender, EventArgs e)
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

            int employeeId = (int)cmbEmployee.SelectedValue;
            int procedureId = (int)cmbProcedure.SelectedValue;

            using var db = new ClinicDbContext();

            var employee = db.MedicalEmployees
                .Include(e => e.Procedures)
                .FirstOrDefault(e => e.Id == employeeId);

            var procedure = db.MedicalProcedures.Find(procedureId);

            if (employee == null || procedure == null)
            {
                MessageBox.Show("No data found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (employee.Procedures.Any(p => p.Id == procedureId))
            {
                MessageBox.Show("The selected medical employee is already assigned to this procedure.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            employee.Procedures.Add(procedure);

            db.SaveChanges();

            LoadRelations();
            ClearFields();

            MessageBox.Show("Procedure assigned successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployeeProcedures.CurrentRow == null)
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

            int employeeId =
                (int)dgvEmployeeProcedures.CurrentRow.Cells["EmployeeId"].Value;

            int procedureId =
                (int)dgvEmployeeProcedures.CurrentRow.Cells["ProcedureId"].Value;

            using var db = new ClinicDbContext();

            bool hasAppointments = db.Appointments.Any(a =>
                a.MedicalEmployeeId == employeeId &&
                a.MedicalProcedureId == procedureId);

            if (hasAppointments)
            {
                MessageBox.Show(
                    "This assignment cannot be deleted because the procedure is used in existing appointments.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var employee = db.MedicalEmployees
                .Include(e => e.Procedures)
                .FirstOrDefault(e => e.Id == employeeId);

            if (employee == null)
            {
                MessageBox.Show("Medical employee not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var procedure =
                employee.Procedures.FirstOrDefault(p => p.Id == procedureId);

            if (procedure == null)
            {
                MessageBox.Show("Assignment not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            employee.Procedures.Remove(procedure);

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
