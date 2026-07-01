namespace ClinicManagement.Desktop
{
    partial class AppointmentsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbPatient = new ComboBox();
            cmbEmployee = new ComboBox();
            cmbOffice = new ComboBox();
            cmbProcedure = new ComboBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            dgvAppointments = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnShowAvailableTimes = new Button();
            dgvAvailableSlots = new DataGridView();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableSlots).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // cmbPatient
            // 
            cmbPatient.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            cmbPatient.FormattingEnabled = true;
            cmbPatient.Location = new Point(12, 55);
            cmbPatient.Name = "cmbPatient";
            cmbPatient.Size = new Size(248, 36);
            cmbPatient.TabIndex = 0;
            // 
            // cmbEmployee
            // 
            cmbEmployee.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            cmbEmployee.FormattingEnabled = true;
            cmbEmployee.Location = new Point(14, 198);
            cmbEmployee.Name = "cmbEmployee";
            cmbEmployee.Size = new Size(248, 36);
            cmbEmployee.TabIndex = 1;
            // 
            // cmbOffice
            // 
            cmbOffice.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            cmbOffice.FormattingEnabled = true;
            cmbOffice.Location = new Point(12, 268);
            cmbOffice.Name = "cmbOffice";
            cmbOffice.Size = new Size(248, 36);
            cmbOffice.TabIndex = 2;
            // 
            // cmbProcedure
            // 
            cmbProcedure.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            cmbProcedure.FormattingEnabled = true;
            cmbProcedure.Location = new Point(14, 128);
            cmbProcedure.Name = "cmbProcedure";
            cmbProcedure.Size = new Size(248, 36);
            cmbProcedure.TabIndex = 3;
            cmbProcedure.SelectedIndexChanged += cmbProcedure_SelectedIndexChanged;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.GradientActiveCaption;
            btnAdd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnAdd.Location = new Point(11, 412);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(137, 67);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = SystemColors.GradientActiveCaption;
            btnEdit.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnEdit.Location = new Point(154, 412);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(136, 67);
            btnEdit.TabIndex = 7;
            btnEdit.Text = "EDIT";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.GradientActiveCaption;
            btnDelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnDelete.Location = new Point(12, 485);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(137, 67);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.GradientActiveCaption;
            btnRefresh.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnRefresh.Location = new Point(154, 485);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(136, 67);
            btnRefresh.TabIndex = 9;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvAppointments
            // 
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Dock = DockStyle.Bottom;
            dgvAppointments.Location = new Point(0, 596);
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.RowHeadersWidth = 51;
            dgvAppointments.Size = new Size(1924, 579);
            dgvAppointments.TabIndex = 10;
            dgvAppointments.CellClick += dgvAppointments_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label1.Location = new Point(12, 23);
            label1.Name = "label1";
            label1.Size = new Size(82, 28);
            label1.TabIndex = 11;
            label1.Text = "Patient:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label2.Location = new Point(14, 167);
            label2.Name = "label2";
            label2.Size = new Size(178, 28);
            label2.TabIndex = 12;
            label2.Text = "Medical employee:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label3.Location = new Point(12, 237);
            label3.Name = "label3";
            label3.Size = new Size(71, 28);
            label3.TabIndex = 13;
            label3.Text = "Office:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label4.Location = new Point(12, 94);
            label4.Name = "label4";
            label4.Size = new Size(182, 28);
            label4.TabIndex = 14;
            label4.Text = "Medical procedure:";
            // 
            // btnShowAvailableTimes
            // 
            btnShowAvailableTimes.BackColor = SystemColors.GradientActiveCaption;
            btnShowAvailableTimes.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnShowAvailableTimes.Location = new Point(17, 321);
            btnShowAvailableTimes.Name = "btnShowAvailableTimes";
            btnShowAvailableTimes.Size = new Size(243, 67);
            btnShowAvailableTimes.TabIndex = 18;
            btnShowAvailableTimes.Text = "Show available times";
            btnShowAvailableTimes.UseVisualStyleBackColor = false;
            btnShowAvailableTimes.Click += btnShowAvailableTimes_Click;
            // 
            // dgvAvailableSlots
            // 
            dgvAvailableSlots.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAvailableSlots.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgvAvailableSlots.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvailableSlots.ColumnHeadersVisible = false;
            dgvAvailableSlots.Dock = DockStyle.Fill;
            dgvAvailableSlots.Location = new Point(3, 23);
            dgvAvailableSlots.Name = "dgvAvailableSlots";
            dgvAvailableSlots.RowHeadersWidth = 51;
            dgvAvailableSlots.Size = new Size(1610, 506);
            dgvAvailableSlots.TabIndex = 19;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvAvailableSlots);
            groupBox1.Location = new Point(296, 18);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1616, 532);
            groupBox1.TabIndex = 20;
            groupBox1.TabStop = false;
            groupBox1.Text = "Available times";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnShowAvailableTimes);
            groupBox2.Controls.Add(cmbPatient);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(cmbEmployee);
            groupBox2.Controls.Add(cmbOffice);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(cmbProcedure);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(12, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(278, 394);
            groupBox2.TabIndex = 21;
            groupBox2.TabStop = false;
            // 
            // AppointmentsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1175);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dgvAppointments);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Name = "AppointmentsForm";
            Text = "AppointmentsForm";
            Load += AppointmentsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableSlots).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbPatient;
        private ComboBox cmbEmployee;
        private ComboBox cmbOffice;
        private ComboBox cmbProcedure;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private DataGridView dgvAppointments;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnShowAvailableTimes;
        private DataGridView dgvAvailableSlots;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
    }
}