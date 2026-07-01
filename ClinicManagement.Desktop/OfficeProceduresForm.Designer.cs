namespace ClinicManagement.Desktop
{
    partial class OfficeProceduresForm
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
            btnAssign = new Button();
            btnRefresh = new Button();
            btnDelete = new Button();
            cmbOffice = new ComboBox();
            cmbProcedure = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            dgvOfficeProcedures = new DataGridView();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvOfficeProcedures).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnAssign
            // 
            btnAssign.BackColor = SystemColors.GradientActiveCaption;
            btnAssign.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnAssign.Location = new Point(7, 148);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(243, 67);
            btnAssign.TabIndex = 0;
            btnAssign.Text = "ASSIGN";
            btnAssign.UseVisualStyleBackColor = false;
            btnAssign.Click += btnAssign_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.GradientActiveCaption;
            btnRefresh.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnRefresh.Location = new Point(526, 148);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(243, 67);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.GradientActiveCaption;
            btnDelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnDelete.Location = new Point(268, 148);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(243, 67);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // cmbOffice
            // 
            cmbOffice.Font = new Font("Segoe UI", 12F);
            cmbOffice.FormattingEnabled = true;
            cmbOffice.Location = new Point(202, 10);
            cmbOffice.Name = "cmbOffice";
            cmbOffice.Size = new Size(186, 36);
            cmbOffice.TabIndex = 3;
            // 
            // cmbProcedure
            // 
            cmbProcedure.Font = new Font("Segoe UI", 12F);
            cmbProcedure.FormattingEnabled = true;
            cmbProcedure.Location = new Point(202, 67);
            cmbProcedure.Name = "cmbProcedure";
            cmbProcedure.Size = new Size(186, 36);
            cmbProcedure.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label1.Location = new Point(0, 18);
            label1.Name = "label1";
            label1.Size = new Size(147, 28);
            label1.TabIndex = 5;
            label1.Text = "Office number:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            label2.Location = new Point(0, 67);
            label2.Name = "label2";
            label2.Size = new Size(182, 28);
            label2.TabIndex = 6;
            label2.Text = "Medical procedure:";
            // 
            // dgvOfficeProcedures
            // 
            dgvOfficeProcedures.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOfficeProcedures.Dock = DockStyle.Bottom;
            dgvOfficeProcedures.Location = new Point(0, 241);
            dgvOfficeProcedures.Name = "dgvOfficeProcedures";
            dgvOfficeProcedures.RowHeadersVisible = false;
            dgvOfficeProcedures.RowHeadersWidth = 51;
            dgvOfficeProcedures.Size = new Size(800, 209);
            dgvOfficeProcedures.TabIndex = 7;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbProcedure);
            groupBox1.Controls.Add(cmbOffice);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(388, 107);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            // 
            // OfficeProceduresForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(dgvOfficeProcedures);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(btnAssign);
            Name = "OfficeProceduresForm";
            Text = "OfficeProceduresForm";
            Load += OfficeProceduresForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOfficeProcedures).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnAssign;
        private Button btnRefresh;
        private Button btnDelete;
        private ComboBox cmbOffice;
        private ComboBox cmbProcedure;
        private Label label1;
        private Label label2;
        private DataGridView dgvOfficeProcedures;
        private GroupBox groupBox1;
    }
}