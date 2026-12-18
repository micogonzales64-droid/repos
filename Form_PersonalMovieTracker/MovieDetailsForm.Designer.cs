namespace Form_PersonalMovieTracker
{
    partial class MovieDetailsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MovieDetailsForm));
            lblTitle = new Label();
            lblDescription = new Label();
            lblPrice = new Label();
            btnPurchase = new Button();
            btnBack = new Button();
            picPoster = new PictureBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)picPoster).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ButtonHighlight;
            lblTitle.Location = new Point(11, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(60, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblDescription.ForeColor = SystemColors.ButtonHighlight;
            lblDescription.Location = new Point(11, 118);
            lblDescription.MaximumSize = new Size(400, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(114, 25);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Description:";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.BackColor = SystemColors.ActiveCaptionText;
            lblPrice.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblPrice.ForeColor = SystemColors.ButtonHighlight;
            lblPrice.Location = new Point(11, 227);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(59, 25);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Price:";
            // 
            // btnPurchase
            // 
            btnPurchase.BackColor = Color.FromArgb(192, 0, 0);
            btnPurchase.FlatAppearance.BorderSize = 0;
            btnPurchase.FlatStyle = FlatStyle.Flat;
            btnPurchase.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPurchase.ForeColor = SystemColors.ButtonHighlight;
            btnPurchase.Location = new Point(411, 277);
            btnPurchase.Name = "btnPurchase";
            btnPurchase.Size = new Size(94, 29);
            btnPurchase.TabIndex = 3;
            btnPurchase.Text = "Purchase";
            btnPurchase.UseVisualStyleBackColor = false;
            btnPurchase.Click += btnPurchase_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = SystemColors.ButtonShadow;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = SystemColors.Control;
            btnBack.Location = new Point(288, 277);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // picPoster
            // 
            picPoster.Location = new Point(12, 51);
            picPoster.Name = "picPoster";
            picPoster.Size = new Size(223, 320);
            picPoster.TabIndex = 6;
            picPoster.TabStop = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.AppWorkspace;
            flowLayoutPanel1.Location = new Point(235, 51);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(10, 320);
            flowLayoutPanel1.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(lblPrice);
            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(lblDescription);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnPurchase);
            panel1.Location = new Point(241, 51);
            panel1.Name = "panel1";
            panel1.Size = new Size(533, 320);
            panel1.TabIndex = 8;
            // 
            // MovieDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(picPoster);
            Controls.Add(panel1);
            Name = "MovieDetailsForm";
            Text = "MovieDetailsForm";
            ((System.ComponentModel.ISupportInitialize)picPoster).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblDescription;
        private Label lblPrice;
        private Button btnPurchase;
        private Button btnBack;
        private PictureBox picPoster;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel1;
    }
}