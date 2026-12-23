namespace FrmClubRegistration
{
    partial class FrmClubRegistration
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
            components = new System.ComponentModel.Container();
            imageList1 = new ImageList(components);
            BtnRegister = new Button();
            BtnUpdate = new Button();
            panel1 = new Panel();
            cbProgram = new ComboBox();
            label7 = new Label();
            cbGender = new ComboBox();
            label6 = new Label();
            txtAge = new TextBox();
            label5 = new Label();
            txtMiddleName = new TextBox();
            label4 = new Label();
            txtFirstName = new TextBox();
            label3 = new Label();
            txtLastName = new TextBox();
            label2 = new Label();
            txtStudentId = new TextBox();
            label1 = new Label();
            panel2 = new Panel();
            BtnRefresh = new Button();
            dataGridView = new DataGridView();
            label8 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // BtnRegister
            // 
            BtnRegister.BackColor = Color.SeaGreen;
            BtnRegister.Font = new Font("Arial", 12F, FontStyle.Bold);
            BtnRegister.ForeColor = SystemColors.Control;
            BtnRegister.Location = new Point(853, 65);
            BtnRegister.Name = "BtnRegister";
            BtnRegister.Size = new Size(119, 48);
            BtnRegister.TabIndex = 14;
            BtnRegister.Text = "Register";
            BtnRegister.UseVisualStyleBackColor = false;
            BtnRegister.Click += BtnRegister_Click;
            // 
            // BtnUpdate
            // 
            BtnUpdate.BackColor = Color.Tomato;
            BtnUpdate.Font = new Font("Arial", 12F, FontStyle.Bold);
            BtnUpdate.ForeColor = SystemColors.Control;
            BtnUpdate.Location = new Point(853, 120);
            BtnUpdate.Name = "BtnUpdate";
            BtnUpdate.Size = new Size(119, 44);
            BtnUpdate.TabIndex = 15;
            BtnUpdate.Text = "Update";
            BtnUpdate.UseVisualStyleBackColor = false;
            BtnUpdate.Click += BtnUpdate_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightCyan;
            panel1.Controls.Add(cbProgram);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(cbGender);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtAge);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtMiddleName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtFirstName);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtLastName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtStudentId);
            panel1.Controls.Add(label1);
            panel1.ForeColor = SystemColors.ActiveCaptionText;
            panel1.Location = new Point(24, 26);
            panel1.Name = "panel1";
            panel1.Size = new Size(801, 255);
            panel1.TabIndex = 16;
            // 
            // cbProgram
            // 
            cbProgram.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProgram.Font = new Font("Arial", 9.75F);
            cbProgram.FormattingEnabled = true;
            cbProgram.Location = new Point(536, 39);
            cbProgram.Name = "cbProgram";
            cbProgram.Size = new Size(255, 24);
            cbProgram.TabIndex = 27;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial", 12F, FontStyle.Bold);
            label7.Location = new Point(532, 8);
            label7.Name = "label7";
            label7.Size = new Size(81, 19);
            label7.TabIndex = 26;
            label7.Text = "Program:";
            // 
            // cbGender
            // 
            cbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGender.Font = new Font("Arial", 9.75F);
            cbGender.FormattingEnabled = true;
            cbGender.Location = new Point(272, 200);
            cbGender.Name = "cbGender";
            cbGender.Size = new Size(181, 24);
            cbGender.TabIndex = 25;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial", 12F, FontStyle.Bold);
            label6.Location = new Point(267, 169);
            label6.Name = "label6";
            label6.Size = new Size(71, 19);
            label6.TabIndex = 24;
            label6.Text = "Gender:";
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(14, 200);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(239, 22);
            txtAge.TabIndex = 23;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial", 12F, FontStyle.Bold);
            label5.Location = new Point(9, 169);
            label5.Name = "label5";
            label5.Size = new Size(45, 19);
            label5.TabIndex = 22;
            label5.Text = "Age:";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleName.Location = new Point(536, 115);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(239, 22);
            txtMiddleName.TabIndex = 21;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 12F, FontStyle.Bold);
            label4.Location = new Point(531, 85);
            label4.Name = "label4";
            label4.Size = new Size(113, 19);
            label4.TabIndex = 20;
            label4.Text = "Middle Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Arial", 9.75F);
            txtFirstName.Location = new Point(272, 116);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(239, 22);
            txtFirstName.TabIndex = 19;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 12F, FontStyle.Bold);
            label3.Location = new Point(267, 85);
            label3.Name = "label3";
            label3.Size = new Size(97, 19);
            label3.TabIndex = 18;
            label3.Text = "First Name:";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Arial", 9.75F);
            txtLastName.Location = new Point(14, 116);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(239, 22);
            txtLastName.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 12F, FontStyle.Bold);
            label2.Location = new Point(9, 85);
            label2.Name = "label2";
            label2.Size = new Size(96, 19);
            label2.TabIndex = 16;
            label2.Text = "Last Name:";
            // 
            // txtStudentId
            // 
            txtStudentId.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentId.Location = new Point(14, 39);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(205, 22);
            txtStudentId.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 12F, FontStyle.Bold);
            label1.Location = new Point(9, 8);
            label1.Name = "label1";
            label1.Size = new Size(95, 19);
            label1.TabIndex = 14;
            label1.Text = "Student ID:";
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightCyan;
            panel2.Controls.Add(BtnRefresh);
            panel2.Controls.Add(dataGridView);
            panel2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel2.Location = new Point(24, 309);
            panel2.Name = "panel2";
            panel2.Size = new Size(957, 268);
            panel2.TabIndex = 17;
            // 
            // BtnRefresh
            // 
            BtnRefresh.BackColor = Color.Black;
            BtnRefresh.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnRefresh.ForeColor = SystemColors.Control;
            BtnRefresh.Location = new Point(829, 19);
            BtnRefresh.Name = "BtnRefresh";
            BtnRefresh.Size = new Size(119, 46);
            BtnRefresh.TabIndex = 18;
            BtnRefresh.Text = "Refresh";
            BtnRefresh.UseVisualStyleBackColor = false;
            BtnRefresh.Click += BtnRefresh_Click;
            // 
            // dataGridView
            // 
            dataGridView.BackgroundColor = Color.WhiteSmoke;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(14, 19);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(786, 232);
            dataGridView.TabIndex = 0;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.GhostWhite;
            label8.Font = new Font("Arial Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(37, 300);
            label8.Name = "label8";
            label8.Size = new Size(198, 23);
            label8.TabIndex = 18;
            label8.Text = "List Of Club Members";
            // 
            // FrmClubRegistration
            // 
            AccessibleRole = AccessibleRole.None;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(985, 589);
            Controls.Add(label8);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(BtnUpdate);
            Controls.Add(BtnRegister);
            Name = "FrmClubRegistration";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmClubRegistration";
            Load += FrmClubRegistration_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ImageList imageList1;
        private Button BtnRegister;
        private Button BtnUpdate;
        private Panel panel1;
        private ComboBox cbProgram;
        private Label label7;
        private ComboBox cbGender;
        private Label label6;
        private TextBox txtAge;
        private Label label5;
        private TextBox txtMiddleName;
        private Label label4;
        private TextBox txtFirstName;
        private Label label3;
        private TextBox txtLastName;
        private Label label2;
        private TextBox txtStudentId;
        private Label label1;
        private Panel panel2;
        private Button BtnRefresh;
        private DataGridView dataGridView;
        private Label label8;
    }
}
