namespace FrmClubRegistration
{
    partial class FrmUpdateMember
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
            cbStudentId = new ComboBox();
            label2 = new Label();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            label3 = new Label();
            txtMiddleName = new TextBox();
            label4 = new Label();
            txtAge = new TextBox();
            label5 = new Label();
            cbGender = new ComboBox();
            label6 = new Label();
            cbProgram = new ComboBox();
            label7 = new Label();
            BtnConfirm = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Poppins", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 23);
            label1.Name = "label1";
            label1.Size = new Size(96, 28);
            label1.TabIndex = 0;
            label1.Text = "Student ID:";
            // 
            // cbStudentId
            // 
            cbStudentId.Font = new Font("Poppins", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbStudentId.FormattingEnabled = true;
            cbStudentId.Location = new Point(19, 52);
            cbStudentId.Name = "cbStudentId";
            cbStudentId.Size = new Size(371, 31);
            cbStudentId.TabIndex = 1;
            cbStudentId.SelectedIndexChanged += cbStudentId_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Poppins", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(15, 103);
            label2.Name = "label2";
            label2.Size = new Size(99, 28);
            label2.TabIndex = 2;
            label2.Text = "Last Name:";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Poppins", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(19, 134);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(339, 31);
            txtLastName.TabIndex = 3;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Poppins", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(19, 214);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(339, 31);
            txtFirstName.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Poppins", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(15, 183);
            label3.Name = "label3";
            label3.Size = new Size(99, 28);
            label3.TabIndex = 4;
            label3.Text = "First Name:";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Poppins", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleName.Location = new Point(19, 297);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(339, 31);
            txtMiddleName.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Poppins", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(15, 266);
            label4.Name = "label4";
            label4.Size = new Size(121, 28);
            label4.TabIndex = 6;
            label4.Text = "Middle Name:";
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Poppins", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(19, 381);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(175, 31);
            txtAge.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Poppins", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(15, 350);
            label5.Name = "label5";
            label5.Size = new Size(47, 28);
            label5.TabIndex = 8;
            label5.Text = "Age:";
            // 
            // cbGender
            // 
            cbGender.Font = new Font("Poppins", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbGender.FormattingEnabled = true;
            cbGender.Location = new Point(19, 462);
            cbGender.Name = "cbGender";
            cbGender.Size = new Size(255, 31);
            cbGender.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Poppins", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(14, 433);
            label6.Name = "label6";
            label6.Size = new Size(74, 28);
            label6.TabIndex = 10;
            label6.Text = "Gender:";
            // 
            // cbProgram
            // 
            cbProgram.Font = new Font("Poppins", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbProgram.FormattingEnabled = true;
            cbProgram.Location = new Point(19, 539);
            cbProgram.Name = "cbProgram";
            cbProgram.Size = new Size(371, 31);
            cbProgram.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Poppins", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(14, 510);
            label7.Name = "label7";
            label7.Size = new Size(81, 28);
            label7.TabIndex = 12;
            label7.Text = "Program";
            // 
            // BtnConfirm
            // 
            BtnConfirm.Font = new Font("Poppins", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnConfirm.Location = new Point(132, 587);
            BtnConfirm.Name = "BtnConfirm";
            BtnConfirm.Size = new Size(125, 35);
            BtnConfirm.TabIndex = 14;
            BtnConfirm.Text = "Confirm";
            BtnConfirm.UseVisualStyleBackColor = true;
            BtnConfirm.Click += BtnConfirm_Click;
            // 
            // FrmUpdateMember
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(416, 641);
            Controls.Add(BtnConfirm);
            Controls.Add(cbProgram);
            Controls.Add(label7);
            Controls.Add(cbGender);
            Controls.Add(label6);
            Controls.Add(txtAge);
            Controls.Add(label5);
            Controls.Add(txtMiddleName);
            Controls.Add(label4);
            Controls.Add(txtFirstName);
            Controls.Add(label3);
            Controls.Add(txtLastName);
            Controls.Add(label2);
            Controls.Add(cbStudentId);
            Controls.Add(label1);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "FrmUpdateMember";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmUpdateMember";
            Load += FrmUpdateMember_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cbStudentId;
        private Label label2;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private Label label3;
        private TextBox txtMiddleName;
        private Label label4;
        private TextBox txtAge;
        private Label label5;
        private ComboBox cbGender;
        private Label label6;
        private ComboBox cbProgram;
        private Label label7;
        private Button BtnConfirm;
    }
}