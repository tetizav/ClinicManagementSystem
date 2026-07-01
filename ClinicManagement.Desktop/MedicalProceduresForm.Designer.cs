namespace ClinicManagement.Desktop
{
    partial class MedicalProceduresForm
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
            label1 = new Label();
            label2 = new Label();
            txtName = new TextBox();
            txtDurationMinutes = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            dgvProcedures = new DataGridView();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvProcedures).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label1.Location = new Point(17, 25);
            label1.Name = "label1";
            label1.Size = new Size(164, 28);
            label1.TabIndex = 0;
            label1.Text = "Procedure name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label2.Location = new Point(17, 83);
            label2.Name = "label2";
            label2.Size = new Size(246, 28);
            label2.TabIndex = 1;
            label2.Text = "Procedure duration (min):";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 12F);
            txtName.Location = new Point(280, 22);
            txtName.Name = "txtName";
            txtName.Size = new Size(158, 34);
            txtName.TabIndex = 2;
            // 
            // txtDurationMinutes
            // 
            txtDurationMinutes.Font = new Font("Segoe UI", 12F);
            txtDurationMinutes.Location = new Point(280, 80);
            txtDurationMinutes.Name = "txtDurationMinutes";
            txtDurationMinutes.Size = new Size(158, 34);
            txtDurationMinutes.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.GradientActiveCaption;
            btnAdd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnAdd.Location = new Point(511, 37);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(243, 67);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = SystemColors.GradientActiveCaption;
            btnEdit.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnEdit.Location = new Point(12, 163);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(243, 67);
            btnEdit.TabIndex = 5;
            btnEdit.Text = "EDIT";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.GradientActiveCaption;
            btnDelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnDelete.Location = new Point(292, 163);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(243, 67);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.GradientActiveCaption;
            btnRefresh.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnRefresh.Location = new Point(567, 163);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(243, 67);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvProcedures
            // 
            dgvProcedures.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProcedures.Dock = DockStyle.Bottom;
            dgvProcedures.Location = new Point(0, 262);
            dgvProcedures.Name = "dgvProcedures";
            dgvProcedures.RowHeadersVisible = false;
            dgvProcedures.RowHeadersWidth = 51;
            dgvProcedures.Size = new Size(820, 188);
            dgvProcedures.TabIndex = 8;
            dgvProcedures.CellClick += dgvProcedures_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtDurationMinutes);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtName);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(493, 125);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            // 
            // MedicalProceduresForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 450);
            Controls.Add(groupBox1);
            Controls.Add(dgvProcedures);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Name = "MedicalProceduresForm";
            Text = "MedicalProceduresForm";
            Load += MedicalProceduresForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProcedures).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtName;
        private TextBox txtDurationMinutes;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private DataGridView dgvProcedures;
        private GroupBox groupBox1;
    }
}