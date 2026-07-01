using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using ClinicManagement.Data;

namespace ClinicManagement.Web.Controllers
{
    public class BookingController : Controller
    {
        private readonly ClinicDbContext _db;

        public BookingController(ClinicDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            ViewBag.Procedures = new SelectList(
                _db.MedicalProcedures
                    .OrderBy(p => p.Name)
                    .ToList(),
                "Id",
                "Name"
            );

            return View();
        }

        [HttpPost]
        public IActionResult Index(int procedureId)
        {
            ViewBag.Procedures = new SelectList(
                _db.MedicalProcedures
                    .OrderBy(p => p.Name)
                    .ToList(),
                "Id",
                "Name",
                procedureId
            );

            var employees = _db.MedicalEmployees
                .Where(e => e.Procedures.Any(p => p.Id == procedureId))
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
                .Select(e => new
                {
                    e.Id,
                    FullName = e.FirstName + " " + e.LastName
                })
                .ToList();

            ViewBag.Employees = employees;
            ViewBag.ProcedureId = procedureId;

            return View();
        }

        public IActionResult Terms(int procedureId, int employeeId)
        {
            var procedure = _db.MedicalProcedures.Find(procedureId);
            var employee = _db.MedicalEmployees.Find(employeeId);

            if (procedure == null || employee == null)
            {
                ViewBag.Message = "No data found.";
                return View("Result");
            }

            int procedureDuration = procedure.DurationMinutes;

            if (procedureDuration <= 0)
            {
                ViewBag.Message = "The selected procedure has an invalid duration.";
                return View("Result");
            }

            var today = DateOnly.FromDateTime(DateTime.Today);

            var schedules = _db.WorkSchedules
                .Where(s =>
                    s.MedicalEmployeeId == employeeId &&
                    s.WorkDate >= today)
                .OrderBy(s => s.WorkDate)
                .ThenBy(s => s.StartTime)
                .ToList();

            var appointments = _db.Appointments
                .Include(a => a.MedicalProcedure)
                .Where(a => a.MedicalEmployeeId == employeeId)
                .ToList();

            List<dynamic> freeSlots = new();

            foreach (var schedule in schedules)
            {
                var current = schedule.StartTime;

                while (current < schedule.EndTime)
                {
                    bool isPastTime =
                        schedule.WorkDate == DateOnly.FromDateTime(DateTime.Today) &&
                        current <= TimeOnly.FromDateTime(DateTime.Now);

                    if (isPastTime)
                    {
                        current = current.AddMinutes(procedureDuration);
                        continue;
                    }

                    TimeOnly newEnd = current.AddMinutes(procedureDuration);

                    if (newEnd > schedule.EndTime)
                    {
                        current = current.AddMinutes(procedureDuration);
                        continue;
                    }

                    bool busy = appointments.Any(a =>
                    {
                        TimeOnly appointmentEnd =
                            a.Time.AddMinutes(a.MedicalProcedure.DurationMinutes);

                        return a.Date == schedule.WorkDate &&
                               current < appointmentEnd &&
                               newEnd > a.Time;
                    });

                    if (!busy)
                    {
                        freeSlots.Add(new
                        {
                            Date = schedule.WorkDate,
                            Time = current
                        });
                    }

                    current = current.AddMinutes(procedureDuration);
                }
            }

            ViewBag.Procedure = procedure;
            ViewBag.Employee = employee;
            ViewBag.FreeSlots = freeSlots;

            return View();
        }

        public IActionResult Book(int procedureId, int employeeId, string date, string time)
        {
            var procedure = _db.MedicalProcedures.Find(procedureId);
            var employee = _db.MedicalEmployees.Find(employeeId);

            if (procedure == null || employee == null)
            {
                ViewBag.Message = "No data found.";
                return View("Result");
            }

            ViewBag.Procedure = procedure;
            ViewBag.Employee = employee;
            ViewBag.Date = date;
            ViewBag.Time = time;

            return View();
        }

        [HttpPost]
        public IActionResult Book(
            int procedureId,
            int employeeId,
            string date,
            string time,
            string pesel,
            string address)
        {
            if (string.IsNullOrWhiteSpace(pesel))
            {
                ViewBag.Message = "Enter the PESEL number.";
                return View("Result");
            }

            if (pesel.Length != 11 || !pesel.All(char.IsDigit))
            {
                ViewBag.Message = "The PESEL number must contain 11 digits.";
                return View("Result");
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                ViewBag.Message = "Enter the address.";
                return View("Result");
            }

            var patient = _db.Patients.FirstOrDefault(p =>
                p.Pesel == pesel.Trim() &&
                p.Address == address.Trim());

            if (patient == null)
            {
                ViewBag.Message = "Patient not found. Please contact the clinic reception.";
                return View("Result");
            }

            var procedure = _db.MedicalProcedures.Find(procedureId);

            if (procedure == null)
            {
                ViewBag.Message = "Medical procedure not found.";
                return View("Result");
            }

            DateOnly appointmentDate = DateOnly.Parse(date);
            TimeOnly appointmentTime = TimeOnly.Parse(time);
            int procedureDuration = procedure.DurationMinutes;

            if (procedureDuration <= 0)
            {
                ViewBag.Message = "The selected procedure has an invalid duration.";
                return View("Result");
            }

            var employeeAppointments = _db.Appointments
                .Include(a => a.MedicalProcedure)
                .Where(a =>
                    a.MedicalEmployeeId == employeeId &&
                    a.Date == appointmentDate)
                .ToList();

            bool employeeBusy = employeeAppointments.Any(a =>
            {
                TimeOnly newEnd = appointmentTime.AddMinutes(procedureDuration);
                TimeOnly existingEnd = a.Time.AddMinutes(a.MedicalProcedure.DurationMinutes);

                return appointmentTime < existingEnd && newEnd > a.Time;
            });

            if (employeeBusy)
            {
                ViewBag.Message = "The selected medical employee already has an appointment at this time.";
                return View("Result");
            }

            var possibleOffices = _db.Offices
                .Where(o => o.Procedures.Any(p => p.Id == procedureId))
                .OrderBy(o => o.Number)
                .ToList();

            var office = possibleOffices.FirstOrDefault(o =>
            {
                var officeAppointments = _db.Appointments
                    .Include(a => a.MedicalProcedure)
                    .Where(a =>
                        a.OfficeId == o.Id &&
                        a.Date == appointmentDate)
                    .ToList();

                return !officeAppointments.Any(a =>
                {
                    TimeOnly newEnd = appointmentTime.AddMinutes(procedureDuration);
                    TimeOnly existingEnd = a.Time.AddMinutes(a.MedicalProcedure.DurationMinutes);

                    return appointmentTime < existingEnd && newEnd > a.Time;
                });
            });

            if (office == null)
            {
                ViewBag.Message = "No available office for the selected procedure and time.";
                return View("Result");
            }

            var appointment = new ClinicManagement.Core.Models.Appointment
            {
                PatientId = patient.Id,
                MedicalEmployeeId = employeeId,
                OfficeId = office.Id,
                MedicalProcedureId = procedureId,
                Date = appointmentDate,
                Time = appointmentTime
            };

            _db.Appointments.Add(appointment);
            _db.SaveChanges();

            ViewBag.ProcedureName = procedure.Name;
            ViewBag.EmployeeName =
                _db.MedicalEmployees.Find(employeeId)?.FirstName + " " +
                _db.MedicalEmployees.Find(employeeId)?.LastName;

            ViewBag.OfficeNumber = office.Number;
            ViewBag.Date = appointmentDate;
            ViewBag.Time = appointmentTime;
            ViewBag.ProcedureId = procedureId;
            ViewBag.EmployeeId = employeeId;

            ViewBag.Message = "Appointment booked successfully.";

            return View("Result");
        }
    }
}