namespace JoyyMahalKitaJoyyy
{
    partial class StudentList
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
            lblStudentMaster = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvStudents = new DataGridView();
            btnRefresh = new Button();
            lblUpdateStudent = new Label();
            lblId = new Label();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblCourse = new Label();
            lblSection = new Label();
            lblAge = new Label();
            btnSaveRecord = new Button();
            btnDeleteRecord = new Button();
            txtId = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            cmdCourse = new ComboBox();
            cmdSection = new ComboBox();
            txtAge = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblStudentMaster
            // 
            lblStudentMaster.AutoSize = true;
            lblStudentMaster.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentMaster.Location = new Point(57, 39);
            lblStudentMaster.Name = "lblStudentMaster";
            lblStudentMaster.Size = new Size(138, 15);
            lblStudentMaster.TabIndex = 0;
            lblStudentMaster.Text = "STUDENT MASTER LIST";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(57, 74);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(232, 23);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ActiveBorder;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(295, 74);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(57, 103);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(361, 186);
            dgvStudents.TabIndex = 3;
            dgvStudents.CellClick += dgvStudents_CellClick;
            dgvStudents.CellContentClick += dgvStudents_CellContentClick;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.ActiveBorder;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(437, 39);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblUpdateStudent
            // 
            lblUpdateStudent.AutoSize = true;
            lblUpdateStudent.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUpdateStudent.Location = new Point(665, 47);
            lblUpdateStudent.Name = "lblUpdateStudent";
            lblUpdateStudent.Size = new Size(195, 15);
            lblUpdateStudent.TabIndex = 5;
            lblUpdateStudent.Text = "UPDATE STUDENT INFORMATION";
            // 
            // lblId
            // 
            lblId.BackColor = Color.Transparent;
            lblId.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblId.Location = new Point(710, 114);
            lblId.Name = "lblId";
            lblId.Size = new Size(100, 23);
            lblId.TabIndex = 6;
            lblId.Text = "ID:";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(671, 137);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(65, 15);
            lblFirstName.TabIndex = 7;
            lblFirstName.Text = "Firstname:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(671, 161);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(63, 15);
            lblLastName.TabIndex = 8;
            lblLastName.Text = "Lastname:";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourse.Location = new Point(683, 187);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(51, 15);
            lblCourse.TabIndex = 9;
            lblCourse.Text = "Course: ";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSection.Location = new Point(679, 213);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(55, 15);
            lblSection.TabIndex = 10;
            lblSection.Text = "Section: ";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAge.Location = new Point(696, 243);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(35, 15);
            lblAge.TabIndex = 11;
            lblAge.Text = "Age: ";
            // 
            // btnSaveRecord
            // 
            btnSaveRecord.BackColor = SystemColors.ActiveBorder;
            btnSaveRecord.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveRecord.Location = new Point(733, 266);
            btnSaveRecord.Name = "btnSaveRecord";
            btnSaveRecord.Size = new Size(147, 23);
            btnSaveRecord.TabIndex = 12;
            btnSaveRecord.Text = "SAVE RECORD";
            btnSaveRecord.UseVisualStyleBackColor = false;
            btnSaveRecord.Click += btnSaveRecord_Click;
            // 
            // btnDeleteRecord
            // 
            btnDeleteRecord.BackColor = SystemColors.ActiveBorder;
            btnDeleteRecord.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteRecord.Location = new Point(733, 296);
            btnDeleteRecord.Name = "btnDeleteRecord";
            btnDeleteRecord.Size = new Size(147, 23);
            btnDeleteRecord.TabIndex = 13;
            btnDeleteRecord.Text = "DELETE RECORD";
            btnDeleteRecord.UseVisualStyleBackColor = false;
            btnDeleteRecord.Click += btnDeleteRecord_Click;
            // 
            // txtId
            // 
            txtId.Location = new Point(733, 111);
            txtId.Name = "txtId";
            txtId.Size = new Size(147, 23);
            txtId.TabIndex = 14;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(740, 139);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(140, 23);
            txtFirstName.TabIndex = 15;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(740, 167);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(140, 23);
            txtLastName.TabIndex = 16;
            // 
            // cmdCourse
            // 
            cmdCourse.FormattingEnabled = true;
            cmdCourse.Location = new Point(734, 192);
            cmdCourse.Name = "cmdCourse";
            cmdCourse.Size = new Size(146, 23);
            cmdCourse.TabIndex = 17;
            // 
            // cmdSection
            // 
            cmdSection.FormattingEnabled = true;
            cmdSection.Location = new Point(733, 213);
            cmdSection.Name = "cmdSection";
            cmdSection.Size = new Size(147, 23);
            cmdSection.TabIndex = 18;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(740, 243);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(120, 23);
            txtAge.TabIndex = 19;
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1032, 529);
            Controls.Add(txtAge);
            Controls.Add(cmdSection);
            Controls.Add(cmdCourse);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(txtId);
            Controls.Add(btnDeleteRecord);
            Controls.Add(btnSaveRecord);
            Controls.Add(lblAge);
            Controls.Add(lblSection);
            Controls.Add(lblCourse);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Controls.Add(lblId);
            Controls.Add(lblUpdateStudent);
            Controls.Add(btnRefresh);
            Controls.Add(dgvStudents);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblStudentMaster);
            Name = "StudentList";
            Text = "StudentList";
            Load += StudentList_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentMaster;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvStudents;
        private Button btnRefresh;
        private Label lblUpdateStudent;
        private Label lblId;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblCourse;
        private Label lblSection;
        private Label lblAge;
        private Button btnSaveRecord;
        private Button btnDeleteRecord;
        private TextBox txtId;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private ComboBox cmdCourse;
        private ComboBox cmdSection;
        private TextBox txtAge;
    }
}