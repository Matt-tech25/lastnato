namespace JoyyMahalKitaJoyyy
{
    partial class Dashboard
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
            btnRegister = new Button();
            btnStudentList = new Button();
            SuspendLayout();
            // 
            // btnRegister
            // 
            btnRegister.BackColor = SystemColors.ActiveBorder;
            btnRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.Location = new Point(37, 169);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(355, 61);
            btnRegister.TabIndex = 0;
            btnRegister.Text = "Register Student";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnStudentList
            // 
            btnStudentList.BackColor = SystemColors.ActiveBorder;
            btnStudentList.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudentList.Location = new Point(398, 169);
            btnStudentList.Name = "btnStudentList";
            btnStudentList.Size = new Size(355, 58);
            btnStudentList.TabIndex = 1;
            btnStudentList.Text = "Student List";
            btnStudentList.UseVisualStyleBackColor = false;
            btnStudentList.Click += btnStudentList_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStudentList);
            Controls.Add(btnRegister);
            Name = "Dashboard";
            Text = "Dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnRegister;
        private Button btnList;
        private Button btnStudentList;
    }
}
