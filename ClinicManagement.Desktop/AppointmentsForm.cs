using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using ClinicManagement.Core.Models;
using ClinicManagement.Data;

namespace ClinicManagement.Desktop
{
    public partial class AppointmentsForm : Form
    {
        public AppointmentsForm()
        {
            InitializeComponent();
        }

        private void AppointmentsForm_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadAppointments();
            ClearFields();
        }

        private void LoadComboBoxes()
        {
            using var db = new ClinicDbContext();

            cmbPatient.DataSource = db.Patients
                .Select(p => new
                {
                    p.Id,
                    FullName = p.FirstName + " " + p.LastName
                })
                .ToList();

            cmbPatient.DisplayMember = "FullName";
            cmbPatient.ValueMember = "Id";

            cmbProcedure.DataSource = db.MedicalProcedures
                .Select(p => new
                {
                    p.Id,
                    p.Name
                })
                .ToList();

            cmbProcedure.DisplayMember = "Name";
            cmbProcedure.ValueMember = "Id";

            cmbEmployee.DataSource = null;
            cmbOffice.DataSource = null;
        }

        private void LoadEmployeesAndOfficesForProcedure()
        {
            if (cmbProcedure.SelectedValue == null)
                return;

            if (!(cmbProcedure.SelectedValue is int procedureId))
                return;

            using var db = new ClinicDbContext();

            cmbEmployee.DataSource = db.MedicalEmployees
                .Where(e => e.Procedures.Any(p => p.Id == procedureId))
                .Select(e => new
                {
                    e.Id,
                    FullName = e.FirstName + " " + e.LastName
                })
                .ToList();

            cmbEmployee.DisplayMember = "FullName";
            cmbEmployee.ValueMember = "Id";

            cmbOffice.DataSource = db.Offices
                .Where(o => o.Procedures.Any(p => p.Id == procedureId))
                .Select(o => new
                {
                    o.Id,
                    o.Number
                })
                .ToList();

            cmbOffice.DisplayMember = "Number";
            cmbOffice.ValueMember = "Id";

            dgvAvailableSlots.DataSource = null;
        }

        private void LoadAppointments()
        {
            using var db = new ClinicDbContext();

            dgvAppointments.DataSource = db.Appointments
                .Include(a => a.Patient)
                .Include(a => a.MedicalEmployee)
                .Include(a => a.Office)
                .Include(a => a.MedicalProcedure)
                .OrderBy(a => a.Date)
                .ThenBy(a => a.Time)
                .Select(a => new
                {
                    a.Id,
                    Patient = a.Patient.FirstName + " " + a.Patient.LastName,
                    MedicalEmployee = a.MedicalEmployee.FirstName + " " + a.MedicalEmployee.LastName,
                    Office = a.Office.Number,
                    Procedure = a.MedicalProcedure.Name,
                    Date = a.Date,
                    Time = a.Time
                })
                .ToList();

            dgvAppointments.Columns["Id"].Visible = false;

            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.MultiSelect = false;
            dgvAppointments.ReadOnly = true;
            dgvAppointments.AllowUserToAddRows = false;
        }

        private bool AppointmentOverlaps(
            DateOnly date,
            TimeOnly newStart,
            int durationMinutes,
            TimeOnly existingStart,
            int existingDurationMinutes)
        {
            TimeOnly newEnd = newStart.AddMinutes(durationMinutes);
            TimeOnly existingEnd = existingStart.AddMinutes(existingDurationMinutes);

            return newStart < existingEnd && newEnd > existingStart;
        }

        private void LoadAvailableSlots()
        {
            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Select a medical employee.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbProcedure.SelectedValue == null)
            {
                MessageBox.Show("Select a medical procedure.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int employeeId = (int)cmbEmployee.SelectedValue;
            int procedureId = (int)cmbProcedure.SelectedValue;

            using var db = new ClinicDbContext();

            int procedureDuration = db.MedicalProcedures
                .Where(p => p.Id == procedureId)
                .Select(p => p.DurationMinutes)
                .FirstOrDefault();

            if (procedureDuration <= 0)
            {
                MessageBox.Show("The procedure duration is invalid.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var schedules = db.WorkSchedules
                .Where(s => s.MedicalEmployeeId == employeeId)
                .OrderBy(s => s.WorkDate)
                .ToList();

            if (!schedules.Any())
            {
                MessageBox.Show("The selected medical employee has no work schedule.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgvAvailableSlots.DataSource = null;
                return;
            }

            var busyAppointments = db.Appointments
                .Include(a => a.MedicalProcedure)
                .Where(a => a.MedicalEmployeeId == employeeId)
                .Select(a => new
                {
                    a.Date,
                    a.Time,
                    Duration = a.MedicalProcedure.DurationMinutes
                })
                .ToList();

            var groupedSlots = new Dictionary<DateOnly, List<string>>();

            foreach (var schedule in schedules)
            {
                TimeOnly current = schedule.StartTime;

                while (current < schedule.EndTime)
                {
                    TimeOnly newEnd = current.AddMinutes(procedureDuration);

                    if (newEnd > schedule.EndTime)
                    {
                        break;
                    }

                    bool isBusy = busyAppointments.Any(a =>
                        a.Date == schedule.WorkDate &&
                        AppointmentOverlaps(
                            schedule.WorkDate,
                            current,
                            procedureDuration,
                            a.Time,
                            a.Duration));

                    if (!isBusy)
                    {
                        if (!groupedSlots.ContainsKey(schedule.WorkDate))
                        {
                            groupedSlots[schedule.WorkDate] = new List<string>();
                        }

                        groupedSlots[schedule.WorkDate].Add(current.ToString("HH:mm"));
                    }

                    current = current.AddMinutes(procedureDuration);
                }
            }

            var table = new DataTable();
            table.Columns.Add("Date");

            int maxSlots = groupedSlots.Any()
                ? groupedSlots.Max(g => g.Value.Count)
                : 0;

            for (int i = 1; i <= maxSlots; i++)
            {
                table.Columns.Add($"Time {i}");
            }

            foreach (var group in groupedSlots)
            {
                var row = table.NewRow();

                row["Date"] = group.Key.ToString("dd.MM.yyyy");

                for (int i = 0; i < group.Value.Count; i++)
                {
                    row[$"Time {i + 1}"] = group.Value[i];
                }

                table.Rows.Add(row);
            }

            dgvAvailableSlots.DataSource = table;

            foreach (DataGridViewColumn column in dgvAvailableSlots.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            dgvAvailableSlots.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAvailableSlots.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvAvailableSlots.MultiSelect = false;
            dgvAvailableSlots.ReadOnly = true;
            dgvAvailableSlots.AllowUserToAddRows = false;
            dgvAvailableSlots.RowHeadersVisible = false;

            dgvAvailableSlots.ClearSelection();
        }

        private bool TryGetSelectedSlot(out DateOnly date, out TimeOnly time)
        {
            date = default;
            time = default;

            if (dgvAvailableSlots.CurrentCell == null)
            {
                MessageBox.Show("Select an available time slot.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int rowIndex = dgvAvailableSlots.CurrentCell.RowIndex;
            int columnIndex = dgvAvailableSlots.CurrentCell.ColumnIndex;

            if (columnIndex == 0)
            {
                MessageBox.Show("Select a time, not a date.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string? timeText = dgvAvailableSlots.CurrentCell.Value?.ToString();

            if (string.IsNullOrWhiteSpace(timeText))
            {
                MessageBox.Show("Select a cell containing a time.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string? dateText = dgvAvailableSlots.Rows[rowIndex].Cells["Date"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(dateText))
            {
                MessageBox.Show("Failed to read the date.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            date = DateOnly.Parse(dateText);
            time = TimeOnly.Parse(timeText);

            return true;
        }

        private void ClearFields()
        {
            cmbPatient.SelectedIndex = -1;
            cmbProcedure.SelectedIndex = -1;
            cmbEmployee.DataSource = null;
            cmbOffice.DataSource = null;

            dgvAvailableSlots.DataSource = null;
            dgvAppointments.ClearSelection();
        }

        private bool ValidateFields()
        {
            if (cmbPatient.SelectedValue == null)
            {
                MessageBox.Show("Select a patient.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbProcedure.SelectedValue == null)
            {
                MessageBox.Show("Select a medical procedure.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Select a medical employee.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbOffice.SelectedValue == null)
            {
                MessageBox.Show("Select an office.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dgvAvailableSlots.CurrentCell == null)
            {
                MessageBox.Show("Select an available time slot.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void cmbProcedure_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProcedure.SelectedIndex < 0)
                return;

            LoadEmployeesAndOfficesForProcedure();
        }

        private void cmbEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvAvailableSlots.DataSource = null;
        }

        private void btnShowAvailableTimes_Click(object sender, EventArgs e)
        {
            LoadAvailableSlots();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            int patientId = (int)cmbPatient.SelectedValue;
            int employeeId = (int)cmbEmployee.SelectedValue;
            int officeId = (int)cmbOffice.SelectedValue;
            int procedureId = (int)cmbProcedure.SelectedValue;

            if (!TryGetSelectedSlot(out DateOnly date, out TimeOnly time))
            {
                return;
            }

            using var db = new ClinicDbContext();

            int procedureDuration = db.MedicalProcedures
                .Where(p => p.Id == procedureId)
                .Select(p => p.DurationMinutes)
                .FirstOrDefault();

            var employeeAppointments = db.Appointments
                .Include(a => a.MedicalProcedure)
                .Where(a =>
                    a.MedicalEmployeeId == employeeId &&
                    a.Date == date)
                .ToList();

            bool employeeBusy = employeeAppointments.Any(a =>
                AppointmentOverlaps(
                    date,
                    time,
                    procedureDuration,
                    a.Time,
                    a.MedicalProcedure.DurationMinutes));

            if (employeeBusy)
            {
                MessageBox.Show("The selected medical employee already has an appointment at this time.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool employeeCanDoProcedure = db.MedicalEmployees
                .Include(e => e.Procedures)
                .Any(e => e.Id == employeeId &&
                          e.Procedures.Any(p => p.Id == procedureId));

            if (!employeeCanDoProcedure)
            {
                MessageBox.Show("The selected medical employee cannot perform this procedure.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool officeCanDoProcedure = db.Offices
                .Include(o => o.Procedures)
                .Any(o => o.Id == officeId &&
                          o.Procedures.Any(p => p.Id == procedureId));

            if (!officeCanDoProcedure)
            {
                MessageBox.Show("The selected office cannot perform this procedure.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var patientAppointments = db.Appointments
                .Include(a => a.MedicalProcedure)
                .Where(a =>
                    a.PatientId == patientId &&
                    a.Date == date)
                .ToList();

            bool patientBusy = patientAppointments.Any(a =>
                AppointmentOverlaps(
                    date,
                    time,
                    procedureDuration,
                    a.Time,
                    a.MedicalProcedure.DurationMinutes));

            if (patientBusy)
            {
                MessageBox.Show("The selected patient already has an appointment at this time.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var officeAppointments = db.Appointments
                .Include(a => a.MedicalProcedure)
                .Where(a =>
                    a.OfficeId == officeId &&
                    a.Date == date)
                .ToList();

            bool officeBusy = officeAppointments.Any(a =>
                AppointmentOverlaps(
                    date,
                    time,
                    procedureDuration,
                    a.Time,
                    a.MedicalProcedure.DurationMinutes));

            if (officeBusy)
            {
                MessageBox.Show("The selected office is already in use at this time.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var appointment = new Appointment
            {
                PatientId = patientId,
                MedicalEmployeeId = employeeId,
                OfficeId = officeId,
                MedicalProcedureId = procedureId,
                Date = date,
                Time = time
            };

            db.Appointments.Add(appointment);
            db.SaveChanges();

            LoadAppointments();
            ClearFields();

            MessageBox.Show("Appointment added successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null)
            {
                MessageBox.Show("Select an appointment to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateFields())
                return;

            int id = (int)dgvAppointments.CurrentRow.Cells["Id"].Value;

            int patientId = (int)cmbPatient.SelectedValue;
            int employeeId = (int)cmbEmployee.SelectedValue;
            int officeId = (int)cmbOffice.SelectedValue;
            int procedureId = (int)cmbProcedure.SelectedValue;

            if (!TryGetSelectedSlot(out DateOnly date, out TimeOnly time))
            {
                return;
            }

            using var db = new ClinicDbContext();

            var appointment = db.Appointments.Find(id);

            if (appointment == null)
            {
                MessageBox.Show("Appointment not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int procedureDuration = db.MedicalProcedures
                .Where(p => p.Id == procedureId)
                .Select(p => p.DurationMinutes)
                .FirstOrDefault();

            var employeeAppointments = db.Appointments
                .Include(a => a.MedicalProcedure)
                .Where(a =>
                    a.Id != id &&
                    a.MedicalEmployeeId == employeeId &&
                    a.Date == date)
                .ToList();

            bool employeeBusy = employeeAppointments.Any(a =>
                AppointmentOverlaps(
                    date,
                    time,
                    procedureDuration,
                    a.Time,
                    a.MedicalProcedure.DurationMinutes));

            if (employeeBusy)
            {
                MessageBox.Show("The selected medical employee already has an appointment at this time.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var patientAppointments = db.Appointments
                .Include(a => a.MedicalProcedure)
                .Where(a =>
                    a.Id != id &&
                    a.PatientId == patientId &&
                    a.Date == date)
                .ToList();

            bool patientBusy = patientAppointments.Any(a =>
                AppointmentOverlaps(
                    date,
                    time,
                    procedureDuration,
                    a.Time,
                    a.MedicalProcedure.DurationMinutes));

            if (patientBusy)
            {
                MessageBox.Show("The selected patient already has an appointment at this time.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var officeAppointments = db.Appointments
                .Include(a => a.MedicalProcedure)
                .Where(a =>
                    a.Id != id &&
                    a.OfficeId == officeId &&
                    a.Date == date)
                .ToList();

            bool officeBusy = officeAppointments.Any(a =>
                AppointmentOverlaps(
                    date,
                    time,
                    procedureDuration,
                    a.Time,
                    a.MedicalProcedure.DurationMinutes));

            if (officeBusy)
            {
                MessageBox.Show("The selected office is already in use at this time.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            appointment.PatientId = patientId;
            appointment.MedicalEmployeeId = employeeId;
            appointment.OfficeId = officeId;
            appointment.MedicalProcedureId = procedureId;
            appointment.Date = date;
            appointment.Time = time;

            db.SaveChanges();

            LoadAppointments();
            ClearFields();

            MessageBox.Show("Appointment updated successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null)
            {
                MessageBox.Show("Select an appointment.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this appointment?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            int id = (int)dgvAppointments.CurrentRow.Cells["Id"].Value;

            using var db = new ClinicDbContext();

            var appointment = db.Appointments.Find(id);

            if (appointment == null)
            {
                MessageBox.Show("Appointment not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            db.Appointments.Remove(appointment);
            db.SaveChanges();

            LoadAppointments();
            ClearFields();

            MessageBox.Show("Appointment deleted successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadAppointments();
            ClearFields();
        }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvAppointments.CurrentRow == null)
                return;

            int id = (int)dgvAppointments.CurrentRow.Cells["Id"].Value;

            using var db = new ClinicDbContext();

            var appointment = db.Appointments.Find(id);

            if (appointment == null)
                return;

            cmbPatient.SelectedValue = appointment.PatientId;
            cmbProcedure.SelectedValue = appointment.MedicalProcedureId;

            LoadEmployeesAndOfficesForProcedure();

            cmbEmployee.SelectedValue = appointment.MedicalEmployeeId;
            cmbOffice.SelectedValue = appointment.OfficeId;

            var table = new DataTable();
            table.Columns.Add("Date");
            table.Columns.Add("Time");

            var row = table.NewRow();
            row["Date"] = appointment.Date.ToString("dd.MM.yyyy");
            row["Time"] = appointment.Time.ToString("HH:mm");
            table.Rows.Add(row);

            dgvAvailableSlots.DataSource = table;
            dgvAvailableSlots.ClearSelection();

            if (dgvAvailableSlots.Rows.Count > 0)
            {
                dgvAvailableSlots.CurrentCell = dgvAvailableSlots.Rows[0].Cells["Time"];
            }
        }
    }
}