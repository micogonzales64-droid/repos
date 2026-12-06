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
            lblTitle = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label1 = new Label();
            btnSaveChanges = new Button();
            btnBack = new Button();
            txtUsername = new TextBox();
            txtCurrentPassword = new TextBox();
            txtNewPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnDeleteAccount = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(23, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(140, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "EDIT PROFILE";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 83);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 1;
            label2.Text = "Username:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 151);
            label3.Name = "label3";
            label3.Size = new Size(125, 20);
            label3.TabIndex = 2;
            label3.Text = "Current Password:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 215);
            label4.Name = "label4";
            label4.Size = new Size(107, 20);
            label4.TabIndex = 3;
            label4.Text = "New Password:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 277);
            label1.Name = "label1";
            label1.Size = new Size(130, 20);
            label1.TabIndex = 4;
            label1.Text = "Confirm Password:";
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.Location = new Point(122, 383);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(138, 29);
            btnSaveChanges.TabIndex = 5;
            btnSaveChanges.Text = "Save Changes";
            btnSaveChanges.UseVisualStyleBackColor = true;
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(342, 383);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(199, 76);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(264, 27);
            txtUsername.TabIndex = 7;
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.Location = new Point(199, 148);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.PasswordChar = '*';
            txtCurrentPassword.Size = new Size(264, 27);
            txtCurrentPassword.TabIndex = 8;
            // 
            // txtNewPassword
            // 
            txtNewPassword.Location = new Point(199, 215);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PasswordChar = '*';
            txtNewPassword.Size = new Size(264, 27);
            txtNewPassword.TabIndex = 9;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(199, 270);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.Size = new Size(264, 27);
            txtConfirmPassword.TabIndex = 10;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(304, 323);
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
            btnDeleteAccount.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteAccount.Location = new Point(639, 12);
            btnDeleteAccount.Name = "btnDeleteAccount";
            btnDeleteAccount.Size = new Size(140, 29);
            btnDeleteAccount.TabIndex = 12;
            btnDeleteAccount.Text = "Delete Account";
            btnDeleteAccount.UseVisualStyleBackColor = false;
            btnDeleteAccount.Click += btnDeleteAccount_Click;
            // 
            // EditProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDeleteAccount);
            Controls.Add(chkShowPassword);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtNewPassword);
            Controls.Add(txtCurrentPassword);
            Controls.Add(txtUsername);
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
        private TextBox txtUsername;
        private TextBox txtCurrentPassword;
        private TextBox txtNewPassword;
        private TextBox txtConfirmPassword;
        private CheckBox chkShowPassword;
        private Button btnDeleteAccount;
    }
}