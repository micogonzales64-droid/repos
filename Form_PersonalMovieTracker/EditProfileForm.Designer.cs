namespace Form_PersonalMovieTracker
{
    partial class EditProfileForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditProfileForm));
            lblTitle = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label1 = new Label();
            btnSaveChanges = new Button();
            btnBack = new Button();
            txtCurrentPassword = new TextBox();
            txtNewPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnDeleteAccount = new Button();
            panel1 = new Panel();
            pcb = new PictureBox();
            picCurrentAvatar = new PictureBox();
            label5 = new Label();
            pnlRedLine = new Panel();
            label6 = new Label();
            picAvatar1 = new PictureBox();
            picAvatar2 = new PictureBox();
            picAvatar3 = new PictureBox();
            picAvatar4 = new PictureBox();
            txtUsername = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCurrentAvatar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picAvatar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picAvatar2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picAvatar3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picAvatar4).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(343, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(140, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "EDIT PROFILE";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(289, 241);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 1;
            label2.Text = "Username:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(242, 283);
            label3.Name = "label3";
            label3.Size = new Size(125, 20);
            label3.TabIndex = 2;
            label3.Text = "Current Password:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(251, 321);
            label4.Name = "label4";
            label4.Size = new Size(107, 20);
            label4.TabIndex = 3;
            label4.Text = "New Password:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(251, 358);
            label1.Name = "label1";
            label1.Size = new Size(130, 20);
            label1.TabIndex = 4;
            label1.Text = "Confirm Password:";
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.BackColor = Color.FromArgb(229, 9, 20);
            btnSaveChanges.FlatAppearance.BorderSize = 0;
            btnSaveChanges.FlatStyle = FlatStyle.Flat;
            btnSaveChanges.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveChanges.ForeColor = Color.White;
            btnSaveChanges.Location = new Point(375, 409);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(138, 29);
            btnSaveChanges.TabIndex = 5;
            btnSaveChanges.Text = "Save Changes";
            btnSaveChanges.UseVisualStyleBackColor = false;
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Gray;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(255, 409);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.BackColor = SystemColors.WindowFrame;
            txtCurrentPassword.BorderStyle = BorderStyle.None;
            txtCurrentPassword.ForeColor = Color.Black;
            txtCurrentPassword.Location = new Point(387, 283);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.PasswordChar = '*';
            txtCurrentPassword.Size = new Size(264, 20);
            txtCurrentPassword.TabIndex = 8;
            // 
            // txtNewPassword
            // 
            txtNewPassword.BackColor = SystemColors.WindowFrame;
            txtNewPassword.BorderStyle = BorderStyle.None;
            txtNewPassword.ForeColor = Color.Transparent;
            txtNewPassword.Location = new Point(387, 321);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PasswordChar = '*';
            txtNewPassword.Size = new Size(264, 20);
            txtNewPassword.TabIndex = 9;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BackColor = SystemColors.WindowFrame;
            txtConfirmPassword.BorderStyle = BorderStyle.None;
            txtConfirmPassword.ForeColor = Color.Transparent;
            txtConfirmPassword.Location = new Point(387, 351);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.Size = new Size(264, 20);
            txtConfirmPassword.TabIndex = 10;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.ForeColor = Color.White;
            chkShowPassword.Location = new Point(519, 384);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(132, 24);
            chkShowPassword.TabIndex = 11;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // btnDeleteAccount
            // 
            btnDeleteAccount.BackColor = Color.Red;
            btnDeleteAccount.FlatAppearance.BorderSize = 0;
            btnDeleteAccount.FlatStyle = FlatStyle.Flat;
            btnDeleteAccount.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteAccount.ForeColor = SystemColors.Control;
            btnDeleteAccount.Location = new Point(639, 12);
            btnDeleteAccount.Name = "btnDeleteAccount";
            btnDeleteAccount.Size = new Size(140, 29);
            btnDeleteAccount.TabIndex = 12;
            btnDeleteAccount.Text = "Delete Account";
            btnDeleteAccount.UseVisualStyleBackColor = false;
            btnDeleteAccount.Click += btnDeleteAccount_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(69, 0, 8);
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(pcb);
            panel1.Location = new Point(0, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(220, 455);
            panel1.TabIndex = 13;
            // 
            // pcb
            // 
            pcb.BackColor = Color.Transparent;
            pcb.BackgroundImage = (Image)resources.GetObject("pcb.BackgroundImage");
            pcb.BackgroundImageLayout = ImageLayout.Center;
            pcb.Image = (Image)resources.GetObject("pcb.Image");
            pcb.Location = new Point(-10, 113);
            pcb.Name = "pcb";
            pcb.Size = new Size(227, 189);
            pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.TabIndex = 0;
            pcb.TabStop = false;
            // 
            // picCurrentAvatar
            // 
            picCurrentAvatar.BackColor = Color.Transparent;
            picCurrentAvatar.Location = new Point(226, 12);
            picCurrentAvatar.Name = "picCurrentAvatar";
            picCurrentAvatar.Size = new Size(95, 83);
            picCurrentAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            picCurrentAvatar.TabIndex = 14;
            picCurrentAvatar.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(343, 50);
            label5.Name = "label5";
            label5.Size = new Size(167, 20);
            label5.TabIndex = 15;
            label5.Text = "Customize your account";
            // 
            // pnlRedLine
            // 
            pnlRedLine.BackColor = Color.FromArgb(229, 9, 20);
            pnlRedLine.Location = new Point(242, 101);
            pnlRedLine.Name = "pnlRedLine";
            pnlRedLine.Size = new Size(546, 2);
            pnlRedLine.TabIndex = 16;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(242, 114);
            label6.Name = "label6";
            label6.Size = new Size(200, 25);
            label6.TabIndex = 17;
            label6.Text = "Choose Profile Picture";
            // 
            // picAvatar1
            // 
            picAvatar1.BackColor = Color.Transparent;
            picAvatar1.Location = new Point(264, 142);
            picAvatar1.Name = "picAvatar1";
            picAvatar1.Size = new Size(85, 79);
            picAvatar1.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar1.TabIndex = 18;
            picAvatar1.TabStop = false;
            // 
            // picAvatar2
            // 
            picAvatar2.BackColor = Color.Transparent;
            picAvatar2.Location = new Point(402, 142);
            picAvatar2.Name = "picAvatar2";
            picAvatar2.Size = new Size(85, 79);
            picAvatar2.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar2.TabIndex = 20;
            picAvatar2.TabStop = false;
            // 
            // picAvatar3
            // 
            picAvatar3.BackColor = Color.Transparent;
            picAvatar3.Location = new Point(554, 142);
            picAvatar3.Name = "picAvatar3";
            picAvatar3.Size = new Size(85, 79);
            picAvatar3.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar3.TabIndex = 21;
            picAvatar3.TabStop = false;
            // 
            // picAvatar4
            // 
            picAvatar4.BackColor = Color.Transparent;
            picAvatar4.Location = new Point(681, 142);
            picAvatar4.Name = "picAvatar4";
            picAvatar4.Size = new Size(85, 79);
            picAvatar4.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar4.TabIndex = 22;
            picAvatar4.TabStop = false;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = SystemColors.WindowFrame;
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Location = new Point(387, 241);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(264, 20);
            txtUsername.TabIndex = 23;
            // 
            // EditProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 20, 20);
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(txtUsername);
            Controls.Add(txtCurrentPassword);
            Controls.Add(picAvatar4);
            Controls.Add(picAvatar3);
            Controls.Add(picAvatar2);
            Controls.Add(picAvatar1);
            Controls.Add(label6);
            Controls.Add(pnlRedLine);
            Controls.Add(label5);
            Controls.Add(picCurrentAvatar);
            Controls.Add(panel1);
            Controls.Add(btnDeleteAccount);
            Controls.Add(chkShowPassword);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtNewPassword);
            Controls.Add(btnBack);
            Controls.Add(btnSaveChanges);
            Controls.Add(label1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblTitle);
            Name = "EditProfileForm";
            Text = "EditProfileForm";
            Load += EditProfileForm_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pcb).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCurrentAvatar).EndInit();
            ((System.ComponentModel.ISupportInitialize)picAvatar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picAvatar2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picAvatar3).EndInit();
            ((System.ComponentModel.ISupportInitialize)picAvatar4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label1;
        private Button btnSaveChanges;
        private Button btnBack;
        private TextBox txtCurrentPassword;
        private TextBox txtNewPassword;
        private TextBox txtConfirmPassword;
        private CheckBox chkShowPassword;
        private Button btnDeleteAccount;
        private Panel panel1;
        private PictureBox pcb;
        private PictureBox picCurrentAvatar;
        private Label label5;
        private Panel pnlRedLine;
        private Label label6;
        private PictureBox picAvatar1;
        private PictureBox picAvatar2;
        private PictureBox picAvatar3;
        private PictureBox picAvatar4;
        private TextBox txtUsername;
    }
}