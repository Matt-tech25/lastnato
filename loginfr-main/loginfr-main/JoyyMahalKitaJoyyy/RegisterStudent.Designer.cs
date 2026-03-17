namespace JoyyMahalKitaJoyyy
{
    partial class RegisterStudent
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
            lblRegisterStudent = new Label();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblCourse = new Label();
            lblSection = new Label();
            lblAge = new Label();
            btnSave = new Button();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            cmbCourse = new ComboBox();
            cmbSection = new ComboBox();
            txtAge = new TextBox();
            SuspendLayout();
            // 
            // lblRegisterStudent
            // 
            lblRegisterStudent.AutoSize = true;
            lblRegisterStudent.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRegisterStudent.Location = new Point(259, 60);
            lblRegisterStudent.Name = "lblRegisterStudent";
            lblRegisterStudent.Size = new Size(172, 15);
            lblRegisterStudent.TabIndex = 0;
            lblRegisterStudent.Text = "Register Student Information";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(163, 119);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(68, 15);
            lblFirstName.TabIndex = 1;
            lblFirstName.Text = "Firstname: ";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(163, 144);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(66, 15);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Lastname: ";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse.Location = new Point(178, 169);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(51, 15);
            lblCourse.TabIndex = 3;
            lblCourse.Text = "Course: ";
            lblCourse.Click += label4_Click;
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSection.Location = new Point(176, 202);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(55, 15);
            lblSection.TabIndex = 4;
            lblSection.Text = "Section: ";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAge.Location = new Point(191, 231);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(35, 15);
            lblAge.TabIndex = 5;
            lblAge.Text = "Age: ";
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.ActiveBorder;
            btnSave.Location = new Point(259, 257);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(111, 23);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save Record";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(231, 111);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(191, 23);
            txtFirstName.TabIndex = 7;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(231, 140);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(191, 23);
            txtLastName.TabIndex = 8;
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Items.AddRange(new object[] { "ACT", "BSOA", "HM" });
            cmbCourse.Location = new Point(231, 170);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(191, 23);
            cmbCourse.TabIndex = 9;
            // 
            // cmbSection
            // 
            cmbSection.FormattingEnabled = true;
            cmbSection.Items.AddRange(new object[] { "1A", "1B", "1C", "1D" });
            cmbSection.Location = new Point(232, 199);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(190, 23);
            cmbSection.TabIndex = 10;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(232, 228);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(190, 23);
            txtAge.TabIndex = 11;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtAge);
            Controls.Add(cmbSection);
            Controls.Add(cmbCourse);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(btnSave);
            Controls.Add(lblAge);
            Controls.Add(lblSection);
            Controls.Add(lblCourse);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Controls.Add(lblRegisterStudent);
            Name = "RegisterStudent";
            Text = " ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRegisterStudent;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblCourse;
        private Label lblSection;
        private Label lblAge;
        private Button btnSave;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private ComboBox cmbCourse;
        private ComboBox cmbSection;
        private TextBox txtAge;
    }
}