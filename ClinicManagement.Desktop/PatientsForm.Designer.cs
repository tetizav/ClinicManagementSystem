namespace ClinicManagement.Desktop
{
    partial class PatientsForm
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            label1 = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            label2 = new Label();
            txtPesel = new TextBox();
            label3 = new Label();
            txtBirthYear = new TextBox();
            label4 = new Label();
            txtAddress = new TextBox();
            label5 = new Label();
            txtPhone = new TextBox();
            label6 = new Label();
            txtEmail = new TextBox();
            label7 = new Label();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnAdd = new Button();
            dgvPatients = new DataGridView();
            btnEdit = new Button();
            cmbAuthorizedPatient = new ComboBox();
            label8 = new Label();
            txtAuthorizedFullName = new TextBox();
            label9 = new Label();
            chkHealthInfo = new CheckBox();
            chkDocumentation = new CheckBox();
            btnAddAuthorized = new Button();
            btnDeleteAuthorized = new Button();
            dgvAuthorizedPersons = new DataGridView();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAuthorizedPersons).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label1.Location = new Point(51, 52);
            label1.Name = "label1";
            label1.Size = new Size(112, 28);
            label1.TabIndex = 0;
            label1.Text = "First name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 12F);
            txtFirstName.Location = new Point(168, 46);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(169, 34);
            txtFirstName.TabIndex = 1;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 12F);
            txtLastName.Location = new Point(168, 94);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(169, 34);
            txtLastName.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label2.Location = new Point(51, 100);
            label2.Name = "label2";
            label2.Size = new Size(109, 28);
            label2.TabIndex = 2;
            label2.Text = "Last name:";
            // 
            // txtPesel
            // 
            txtPesel.Font = new Font("Segoe UI", 12F);
            txtPesel.Location = new Point(168, 150);
            txtPesel.Name = "txtPesel";
            txtPesel.Size = new Size(169, 34);
            txtPesel.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label3.Location = new Point(51, 150);
            label3.Name = "label3";
            label3.Size = new Size(69, 28);
            label3.TabIndex = 4;
            label3.Text = "PESEL:";
            // 
            // txtBirthYear
            // 
            txtBirthYear.Font = new Font("Segoe UI", 12F);
            txtBirthYear.Location = new Point(168, 194);
            txtBirthYear.Name = "txtBirthYear";
            txtBirthYear.Size = new Size(169, 34);
            txtBirthYear.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label4.Location = new Point(50, 197);
            label4.Name = "label4";
            label4.Size = new Size(106, 28);
            label4.TabIndex = 6;
            label4.Text = "Birth year:";
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI", 12F);
            txtAddress.Location = new Point(168, 244);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(169, 34);
            txtAddress.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label5.Location = new Point(53, 244);
            label5.Name = "label5";
            label5.Size = new Size(86, 28);
            label5.TabIndex = 8;
            label5.Text = "Address:";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 12F);
            txtPhone.Location = new Point(168, 293);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(169, 34);
            txtPhone.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label6.Location = new Point(51, 299);
            label6.Name = "label6";
            label6.Size = new Size(74, 28);
            label6.TabIndex = 10;
            label6.Text = "Phone:";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 12F);
            txtEmail.Location = new Point(168, 340);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(169, 34);
            txtEmail.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label7.Location = new Point(51, 346);
            label7.Name = "label7";
            label7.Size = new Size(68, 28);
            label7.TabIndex = 12;
            label7.Text = "Email:";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.GradientActiveCaption;
            btnDelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnDelete.Location = new Point(317, 448);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(243, 67);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.GradientActiveCaption;
            btnRefresh.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnRefresh.Location = new Point(837, 448);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(243, 67);
            btnRefresh.TabIndex = 15;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.GradientActiveCaption;
            btnAdd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnAdd.Location = new Point(48, 448);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(243, 67);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvPatients
            // 
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dgvPatients.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Dock = DockStyle.Bottom;
            dgvPatients.Location = new Point(0, 593);
            dgvPatients.Name = "dgvPatients";
            dgvPatients.RowHeadersVisible = false;
            dgvPatients.RowHeadersWidth = 51;
            dgvPatients.Size = new Size(1924, 582);
            dgvPatients.TabIndex = 17;
            dgvPatients.CellClick += dgvPatients_CellClick;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = SystemColors.GradientActiveCaption;
            btnEdit.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnEdit.Location = new Point(576, 448);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(243, 67);
            btnEdit.TabIndex = 18;
            btnEdit.Text = "EDIT";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // cmbAuthorizedPatient
            // 
            cmbAuthorizedPatient.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            cmbAuthorizedPatient.FormattingEnabled = true;
            cmbAuthorizedPatient.Location = new Point(163, 46);
            cmbAuthorizedPatient.Name = "cmbAuthorizedPatient";
            cmbAuthorizedPatient.Size = new Size(333, 36);
            cmbAuthorizedPatient.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label8.Location = new Point(6, 54);
            label8.Name = "label8";
            label8.Size = new Size(82, 28);
            label8.TabIndex = 20;
            label8.Text = "Patient:";
            // 
            // txtAuthorizedFullName
            // 
            txtAuthorizedFullName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            txtAuthorizedFullName.Location = new Point(307, 102);
            txtAuthorizedFullName.Name = "txtAuthorizedFullName";
            txtAuthorizedFullName.Size = new Size(189, 34);
            txtAuthorizedFullName.TabIndex = 21;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label9.Location = new Point(5, 105);
            label9.Name = "label9";
            label9.Size = new Size(286, 28);
            label9.TabIndex = 22;
            label9.Text = "Authorized person's full name:";
            // 
            // chkHealthInfo
            // 
            chkHealthInfo.AutoSize = true;
            chkHealthInfo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            chkHealthInfo.Location = new Point(5, 152);
            chkHealthInfo.Name = "chkHealthInfo";
            chkHealthInfo.Size = new Size(209, 32);
            chkHealthInfo.TabIndex = 23;
            chkHealthInfo.Text = "Health information";
            chkHealthInfo.UseVisualStyleBackColor = true;
            // 
            // chkDocumentation
            // 
            chkDocumentation.AutoSize = true;
            chkDocumentation.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            chkDocumentation.Location = new Point(5, 199);
            chkDocumentation.Name = "chkDocumentation";
            chkDocumentation.Size = new Size(174, 32);
            chkDocumentation.TabIndex = 24;
            chkDocumentation.Text = "Medical records";
            chkDocumentation.UseVisualStyleBackColor = true;
            // 
            // btnAddAuthorized
            // 
            btnAddAuthorized.BackColor = SystemColors.GradientActiveCaption;
            btnAddAuthorized.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnAddAuthorized.Location = new Point(5, 252);
            btnAddAuthorized.Name = "btnAddAuthorized";
            btnAddAuthorized.Size = new Size(243, 67);
            btnAddAuthorized.TabIndex = 25;
            btnAddAuthorized.Text = "ADD";
            btnAddAuthorized.UseVisualStyleBackColor = false;
            btnAddAuthorized.Click += btnAddAuthorized_Click;
            // 
            // btnDeleteAuthorized
            // 
            btnDeleteAuthorized.BackColor = SystemColors.GradientActiveCaption;
            btnDeleteAuthorized.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnDeleteAuthorized.Location = new Point(281, 249);
            btnDeleteAuthorized.Name = "btnDeleteAuthorized";
            btnDeleteAuthorized.Size = new Size(243, 67);
            btnDeleteAuthorized.TabIndex = 26;
            btnDeleteAuthorized.Text = "DELETE";
            btnDeleteAuthorized.UseVisualStyleBackColor = false;
            btnDeleteAuthorized.Click += btnDeleteAuthorized_Click;
            // 
            // dgvAuthorizedPersons
            // 
            dgvAuthorizedPersons.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAuthorizedPersons.Location = new Point(621, 17);
            dgvAuthorizedPersons.Name = "dgvAuthorizedPersons";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAuthorizedPersons.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAuthorizedPersons.RowHeadersVisible = false;
            dgvAuthorizedPersons.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dgvAuthorizedPersons.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvAuthorizedPersons.Size = new Size(803, 337);
            dgvAuthorizedPersons.TabIndex = 28;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvAuthorizedPersons);
            groupBox1.Controls.Add(cmbAuthorizedPatient);
            groupBox1.Controls.Add(btnDeleteAuthorized);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(btnAddAuthorized);
            groupBox1.Controls.Add(txtAuthorizedFullName);
            groupBox1.Controls.Add(chkDocumentation);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(chkHealthInfo);
            groupBox1.Location = new Point(393, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1519, 372);
            groupBox1.TabIndex = 29;
            groupBox1.TabStop = false;
            groupBox1.Text = "AUTHORIZED PERSON";
            // 
            // PatientsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1175);
            Controls.Add(groupBox1);
            Controls.Add(btnEdit);
            Controls.Add(dgvPatients);
            Controls.Add(btnAdd);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(txtEmail);
            Controls.Add(label7);
            Controls.Add(txtPhone);
            Controls.Add(label6);
            Controls.Add(txtAddress);
            Controls.Add(label5);
            Controls.Add(txtBirthYear);
            Controls.Add(label4);
            Controls.Add(txtPesel);
            Controls.Add(label3);
            Controls.Add(txtLastName);
            Controls.Add(label2);
            Controls.Add(txtFirstName);
            Controls.Add(label1);
            Name = "PatientsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PatientsForm";
            WindowState = FormWindowState.Maximized;
            Load += PatientsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAuthorizedPersons).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private Label label2;
        private TextBox txtPesel;
        private Label label3;
        private TextBox txtBirthYear;
        private Label label4;
        private TextBox txtAddress;
        private Label label5;
        private TextBox txtPhone;
        private Label label6;
        private TextBox txtEmail;
        private Label label7;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnAdd;
        private DataGridView dgvPatients;
        private Button btnEdit;
        private ComboBox cmbAuthorizedPatient;
        private Label label8;
        private TextBox txtAuthorizedFullName;
        private Label label9;
        private CheckBox chkHealthInfo;
        private CheckBox chkDocumentation;
        private Button btnAddAuthorized;
        private Button btnDeleteAuthorized;
        private DataGridView dgvAuthorizedPersons;
        private GroupBox groupBox1;
    }
}