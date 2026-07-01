namespace ClinicManagement.Desktop
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnPatients = new Button();
            btnEmployees = new Button();
            btnOffices = new Button();
            btnProcedures = new Button();
            btnSchedules = new Button();
            btnAppointments = new Button();
            btnEmployeeProcedures = new Button();
            btnOfficeProcedures = new Button();
            SuspendLayout();
            // 
            // btnPatients
            // 
            btnPatients.BackColor = SystemColors.GradientActiveCaption;
            btnPatients.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnPatients.Location = new Point(377, 181);
            btnPatients.Name = "btnPatients";
            btnPatients.Size = new Size(243, 67);
            btnPatients.TabIndex = 0;
            btnPatients.Text = "Patients";
            btnPatients.UseVisualStyleBackColor = false;
            btnPatients.Click += btnPatients_Click;
            // 
            // btnEmployees
            // 
            btnEmployees.BackColor = SystemColors.GradientActiveCaption;
            btnEmployees.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnEmployees.Location = new Point(50, 181);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(243, 67);
            btnEmployees.TabIndex = 1;
            btnEmployees.Text = "Medical employees";
            btnEmployees.UseVisualStyleBackColor = false;
            btnEmployees.Click += btnEmployees_Click;
            // 
            // btnOffices
            // 
            btnOffices.BackColor = SystemColors.GradientActiveCaption;
            btnOffices.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnOffices.Location = new Point(50, 28);
            btnOffices.Name = "btnOffices";
            btnOffices.Size = new Size(243, 67);
            btnOffices.TabIndex = 2;
            btnOffices.Text = "Offices";
            btnOffices.UseVisualStyleBackColor = false;
            btnOffices.Click += btnOffices_Click;
            // 
            // btnProcedures
            // 
            btnProcedures.BackColor = SystemColors.GradientActiveCaption;
            btnProcedures.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnProcedures.Location = new Point(377, 28);
            btnProcedures.Name = "btnProcedures";
            btnProcedures.Size = new Size(243, 67);
            btnProcedures.TabIndex = 3;
            btnProcedures.Text = "Medical procedures";
            btnProcedures.UseVisualStyleBackColor = false;
            btnProcedures.Click += btnProcedures_Click;
            // 
            // btnSchedules
            // 
            btnSchedules.BackColor = SystemColors.GradientActiveCaption;
            btnSchedules.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnSchedules.Location = new Point(377, 103);
            btnSchedules.Name = "btnSchedules";
            btnSchedules.Size = new Size(243, 67);
            btnSchedules.TabIndex = 4;
            btnSchedules.Text = "Schedules";
            btnSchedules.UseVisualStyleBackColor = false;
            btnSchedules.Click += btnSchedules_Click;
            // 
            // btnAppointments
            // 
            btnAppointments.BackColor = SystemColors.GradientActiveCaption;
            btnAppointments.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnAppointments.Location = new Point(377, 261);
            btnAppointments.Name = "btnAppointments";
            btnAppointments.Size = new Size(243, 67);
            btnAppointments.TabIndex = 5;
            btnAppointments.Text = "Appointments";
            btnAppointments.UseVisualStyleBackColor = false;
            btnAppointments.Click += btnAppointments_Click;
            // 
            // btnEmployeeProcedures
            // 
            btnEmployeeProcedures.BackColor = SystemColors.GradientActiveCaption;
            btnEmployeeProcedures.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnEmployeeProcedures.Location = new Point(50, 261);
            btnEmployeeProcedures.Name = "btnEmployeeProcedures";
            btnEmployeeProcedures.Size = new Size(243, 67);
            btnEmployeeProcedures.TabIndex = 6;
            btnEmployeeProcedures.Text = "Employee Procedure Assignments";
            btnEmployeeProcedures.UseVisualStyleBackColor = false;
            btnEmployeeProcedures.Click += btnEmployeeProcedures_Click;
            // 
            // btnOfficeProcedures
            // 
            btnOfficeProcedures.BackColor = SystemColors.GradientActiveCaption;
            btnOfficeProcedures.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnOfficeProcedures.Location = new Point(50, 103);
            btnOfficeProcedures.Name = "btnOfficeProcedures";
            btnOfficeProcedures.Size = new Size(243, 67);
            btnOfficeProcedures.TabIndex = 7;
            btnOfficeProcedures.Text = "Office Procedure Assignments";
            btnOfficeProcedures.UseVisualStyleBackColor = false;
            btnOfficeProcedures.Click += btnOfficeProcedures_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(668, 369);
            Controls.Add(btnAppointments);
            Controls.Add(btnProcedures);
            Controls.Add(btnPatients);
            Controls.Add(btnEmployeeProcedures);
            Controls.Add(btnSchedules);
            Controls.Add(btnOffices);
            Controls.Add(btnOfficeProcedures);
            Controls.Add(btnEmployees);
            Name = "Form1";
            Text = "ClinicManagement";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnPatients;
        private Button btnEmployees;
        private Button btnOffices;
        private Button btnProcedures;
        private Button btnSchedules;
        private Button btnAppointments;
        private Button btnEmployeeProcedures;
        private Button btnOfficeProcedures;
    }
}
