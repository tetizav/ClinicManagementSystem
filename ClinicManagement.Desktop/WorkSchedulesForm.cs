using System;
using System.Linq;
using System.Windows.Forms;
using ClinicManagement.Core.Models;
using ClinicManagement.Data;

namespace ClinicManagement.Desktop
{
    public partial class WorkSchedulesForm : Form
    {
        public WorkSchedulesForm()
        {
            InitializeComponent();
        }

        private void LoadEmployeesToComboBox()
        {
            using var db = new ClinicDbContext();

            cmbEmployee.DataSource = db.MedicalEmployees
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
                .Select(e => new
                {
                    e.Id,
                    FullName = e.FirstName + " " + e.LastName
                })
                .ToList();

            cmbEmployee.DisplayMember = "FullName";
            cmbEmployee.ValueMember = "Id";
        }

        private void LoadSchedules()
        {
            using var db = new ClinicDbContext();

            dgvSchedules.DataSource = db.WorkSchedules
                .OrderBy(s => s.WorkDate)
                .ThenBy(s => s.StartTime)
                .Select(s => new
                {
                    s.Id,
                    MedicalEmployee = s.MedicalEmployee.FirstName + " " + s.MedicalEmployee.LastName,
                    Date = s.WorkDate,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    MedicalEmployeeId = s.MedicalEmployeeId
                })
                .ToList();

            dgvSchedules.Columns["Id"].Visible = false;
            dgvSchedules.Columns["MedicalEmployeeId"].Visible = false;

            dgvSchedules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedules.MultiSelect = false;
            dgvSchedules.ReadOnly = true;
            dgvSchedules.AllowUserToAddRows = false;
        }

        private void ClearFields()
        {
            cmbEmployee.SelectedIndex = -1;
            dtpWorkDate.Value = DateTime.Today;
            dtpStartTime.Value = DateTime.Today.AddHours(8);
            dtpEndTime.Value = DateTime.Today.AddHours(16);

            dgvSchedules.ClearSelection();
        }

        private bool ValidateFields()
        {
            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Select a medical employee.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            TimeOnly startTime = TimeOnly.FromDateTime(dtpStartTime.Value);
            TimeOnly endTime = TimeOnly.FromDateTime(dtpEndTime.Value);

            if (startTime >= endTime)
            {
                MessageBox.Show("The start time must be earlier than the end time.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void WorkSchedulesForm_Load(object sender, EventArgs e)
        {
            LoadEmployeesToComboBox();
            LoadSchedules();
            ClearFields();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            int employeeId = (int)cmbEmployee.SelectedValue;
            DateOnly workDate = DateOnly.FromDateTime(dtpWorkDate.Value);

            using var db = new ClinicDbContext();

            bool scheduleExists = db.WorkSchedules.Any(s =>
                s.MedicalEmployeeId == employeeId &&
                s.WorkDate == workDate);

            if (scheduleExists)
            {
                MessageBox.Show("This medical employee already has a work schedule for this date.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var schedule = new WorkSchedule
            {
                MedicalEmployeeId = employeeId,
                WorkDate = workDate,
                StartTime = TimeOnly.FromDateTime(dtpStartTime.Value),
                EndTime = TimeOnly.FromDateTime(dtpEndTime.Value)
            };

            db.WorkSchedules.Add(schedule);
            db.SaveChanges();

            LoadSchedules();
            ClearFields();

            MessageBox.Show("Work schedule added successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvSchedules_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvSchedules.CurrentRow == null)
                return;

            cmbEmployee.SelectedValue = (int)dgvSchedules.CurrentRow.Cells["MedicalEmployeeId"].Value;

            dtpWorkDate.Value = DateTime.Parse(dgvSchedules.CurrentRow.Cells["Date"].Value.ToString());

            dtpStartTime.Value = DateTime.Today.Add(
                TimeSpan.Parse(dgvSchedules.CurrentRow.Cells["StartTime"].Value.ToString()));

            dtpEndTime.Value = DateTime.Today.Add(
                TimeSpan.Parse(dgvSchedules.CurrentRow.Cells["EndTime"].Value.ToString()));
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            if (dgvSchedules.CurrentRow == null)
            {
                MessageBox.Show("Select a work schedule to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvSchedules.CurrentRow.Cells["Id"].Value;
            int employeeId = (int)cmbEmployee.SelectedValue;
            DateOnly workDate = DateOnly.FromDateTime(dtpWorkDate.Value);

            using var db = new ClinicDbContext();

            bool scheduleExists = db.WorkSchedules.Any(s =>
                s.MedicalEmployeeId == employeeId &&
                s.WorkDate == workDate &&
                s.Id != id);

            if (scheduleExists)
            {
                MessageBox.Show("This medical employee already has another work schedule for this date.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var schedule = db.WorkSchedules.Find(id);

            if (schedule == null)
            {
                MessageBox.Show("Work schedule not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            schedule.MedicalEmployeeId = employeeId;
            schedule.WorkDate = workDate;
            schedule.StartTime = TimeOnly.FromDateTime(dtpStartTime.Value);
            schedule.EndTime = TimeOnly.FromDateTime(dtpEndTime.Value);

            db.SaveChanges();

            LoadSchedules();
            ClearFields();

            MessageBox.Show("Work schedule updated successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSchedules.CurrentRow == null)
            {
                MessageBox.Show("Select a work schedule to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this work schedule?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            int id = (int)dgvSchedules.CurrentRow.Cells["Id"].Value;

            using var db = new ClinicDbContext();

            var schedule = db.WorkSchedules.Find(id);

            if (schedule == null)
            {
                MessageBox.Show("Work schedule not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool hasAppointments = db.Appointments.Any(a =>
                a.MedicalEmployeeId == schedule.MedicalEmployeeId &&
                a.Date == schedule.WorkDate &&
                a.Time >= schedule.StartTime &&
                a.Time < schedule.EndTime);

            if (hasAppointments)
            {
                MessageBox.Show("This work schedule cannot be deleted because appointments are planned during this time.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            db.WorkSchedules.Remove(schedule);
            db.SaveChanges();

            LoadSchedules();
            ClearFields();

            MessageBox.Show("Work schedule deleted successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEmployeesToComboBox();
            LoadSchedules();
            ClearFields();
        }
    }
}