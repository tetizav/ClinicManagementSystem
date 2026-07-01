namespace ClinicManagement.Desktop
{
    partial class WorkSchedulesForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            cmbEmployee = new ComboBox();
            label1 = new Label();
            dtpWorkDate = new DateTimePicker();
            dtpStartTime = new DateTimePicker();
            dtpEndTime = new DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnAdd = new Button();
            btnRefresh = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            dgvSchedules = new DataGridView();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvSchedules).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // cmbEmployee
            // 
            cmbEmployee.Font = new Font("Segoe UI", 12F);
            cmbEmployee.FormattingEnabled = true;
            cmbEmployee.Location = new Point(191, 31);
            cmbEmployee.Name = "cmbEmployee";
            cmbEmployee.Size = new Size(227, 36);
            cmbEmployee.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label1.Location = new Point(7, 34);
            label1.Name = "label1";
            label1.Size = new Size(178, 28);
            label1.TabIndex = 1;
            label1.Text = "Medical employee:";
            // 
            // dtpWorkDate
            // 
            dtpWorkDate.Font = new Font("Segoe UI", 12F);
            dtpWorkDate.Location = new Point(191, 91);
            dtpWorkDate.Name = "dtpWorkDate";
            dtpWorkDate.Size = new Size(227, 34);
            dtpWorkDate.TabIndex = 2;
            // 
            // dtpStartTime
            // 
            dtpStartTime.Font = new Font("Segoe UI", 12F);
            dtpStartTime.Format = DateTimePickerFormat.Time;
            dtpStartTime.Location = new Point(191, 150);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.ShowUpDown = true;
            dtpStartTime.Size = new Size(227, 34);
            dtpStartTime.TabIndex = 3;
            // 
            // dtpEndTime
            // 
            dtpEndTime.Font = new Font("Segoe UI", 12F);
            dtpEndTime.Format = DateTimePickerFormat.Time;
            dtpEndTime.Location = new Point(191, 200);
            dtpEndTime.Name = "dtpEndTime";
            dtpEndTime.ShowUpDown = true;
            dtpEndTime.Size = new Size(227, 34);
            dtpEndTime.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label2.Location = new Point(15, 96);
            label2.Name = "label2";
            label2.Size = new Size(110, 28);
            label2.TabIndex = 5;
            label2.Text = "Work date:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label3.Location = new Point(15, 205);
            label3.Name = "label3";
            label3.Size = new Size(96, 28);
            label3.TabIndex = 6;
            label3.Text = "End time:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label4.Location = new Point(15, 155);
            label4.Name = "label4";
            label4.Size = new Size(106, 28);
            label4.TabIndex = 7;
            label4.Text = "Start time:";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.GradientActiveCaption;
            btnAdd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnAdd.Location = new Point(442, 26);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(243, 67);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.GradientActiveCaption;
            btnRefresh.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnRefresh.Location = new Point(710, 26);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(243, 67);
            btnRefresh.TabIndex = 9;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.GradientActiveCaption;
            btnDelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnDelete.Location = new Point(710, 116);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(243, 67);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = SystemColors.GradientActiveCaption;
            btnEdit.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnEdit.Location = new Point(442, 116);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(243, 67);
            btnEdit.TabIndex = 11;
            btnEdit.Text = "EDIT";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // dgvSchedules
            // 
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dgvSchedules.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSchedules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSchedules.Dock = DockStyle.Bottom;
            dgvSchedules.Location = new Point(0, 321);
            dgvSchedules.Name = "dgvSchedules";
            dgvSchedules.RowHeadersVisible = false;
            dgvSchedules.RowHeadersWidth = 51;
            dgvSchedules.Size = new Size(969, 272);
            dgvSchedules.TabIndex = 12;
            dgvSchedules.CellContentClick += dgvSchedules_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cmbEmployee);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(dtpWorkDate);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(dtpStartTime);
            groupBox1.Controls.Add(dtpEndTime);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(12, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(424, 247);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // WorkSchedulesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(969, 593);
            Controls.Add(groupBox1);
            Controls.Add(dgvSchedules);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(btnAdd);
            Name = "WorkSchedulesForm";
            Text = "WorkSchedulesForm";
            Load += WorkSchedulesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSchedules).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbEmployee;
        private Label label1;
        private DateTimePicker dtpWorkDate;
        private DateTimePicker dtpStartTime;
        private DateTimePicker dtpEndTime;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnAdd;
        private Button btnRefresh;
        private Button btnDelete;
        private Button btnEdit;
        private DataGridView dgvSchedules;
        private GroupBox groupBox1;
    }
}