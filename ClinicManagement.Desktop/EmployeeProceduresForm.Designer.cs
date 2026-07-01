namespace ClinicManagement.Desktop
{
    partial class EmployeeProceduresForm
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
            cmbEmployee = new ComboBox();
            cmbProcedure = new ComboBox();
            btnAssign = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            dgvEmployeeProcedures = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvEmployeeProcedures).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // cmbEmployee
            // 
            cmbEmployee.Font = new Font("Segoe UI", 12F);
            cmbEmployee.FormattingEnabled = true;
            cmbEmployee.Location = new Point(208, 23);
            cmbEmployee.Name = "cmbEmployee";
            cmbEmployee.Size = new Size(217, 36);
            cmbEmployee.TabIndex = 0;
            // 
            // cmbProcedure
            // 
            cmbProcedure.Font = new Font("Segoe UI", 12F);
            cmbProcedure.FormattingEnabled = true;
            cmbProcedure.Location = new Point(208, 74);
            cmbProcedure.Name = "cmbProcedure";
            cmbProcedure.Size = new Size(217, 36);
            cmbProcedure.TabIndex = 1;
            // 
            // btnAssign
            // 
            btnAssign.BackColor = SystemColors.GradientActiveCaption;
            btnAssign.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnAssign.Location = new Point(23, 161);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(243, 67);
            btnAssign.TabIndex = 2;
            btnAssign.Text = "ASSIGN";
            btnAssign.UseVisualStyleBackColor = false;
            btnAssign.Click += btnAssign_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.GradientActiveCaption;
            btnDelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnDelete.Location = new Point(291, 161);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(243, 67);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.GradientActiveCaption;
            btnRefresh.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnRefresh.Location = new Point(557, 161);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(243, 67);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvEmployeeProcedures
            // 
            dgvEmployeeProcedures.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployeeProcedures.Dock = DockStyle.Bottom;
            dgvEmployeeProcedures.Location = new Point(0, 262);
            dgvEmployeeProcedures.Name = "dgvEmployeeProcedures";
            dgvEmployeeProcedures.RowHeadersVisible = false;
            dgvEmployeeProcedures.RowHeadersWidth = 51;
            dgvEmployeeProcedures.Size = new Size(820, 188);
            dgvEmployeeProcedures.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label1.Location = new Point(5, 26);
            label1.Name = "label1";
            label1.Size = new Size(169, 28);
            label1.TabIndex = 6;
            label1.Text = "Medial employee:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label2.Location = new Point(6, 77);
            label2.Name = "label2";
            label2.Size = new Size(182, 28);
            label2.TabIndex = 7;
            label2.Text = "Medical procedure:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbProcedure);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cmbEmployee);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(23, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(446, 125);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            // 
            // EmployeeProceduresForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 450);
            Controls.Add(groupBox1);
            Controls.Add(dgvEmployeeProcedures);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnAssign);
            Name = "EmployeeProceduresForm";
            Text = "EmployeeProceduresForm";
            Load += EmployeeProceduresForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEmployeeProcedures).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbEmployee;
        private ComboBox cmbProcedure;
        private Button btnAssign;
        private Button btnDelete;
        private Button btnRefresh;
        private DataGridView dgvEmployeeProcedures;
        private Label label1;
        private Label label2;
        private GroupBox groupBox1;
    }
}