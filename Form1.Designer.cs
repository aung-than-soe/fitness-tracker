namespace Fitness_Tracker
{
    partial class Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            linkToRegister = new LinkLabel();
            linkToRegistration = new LinkLabel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnLogin = new Button();
            tbPassword = new TextBox();
            tbUsername = new TextBox();
            panelCard = new Panel();
            cbShowPassword = new CheckBox();
            label10 = new Label();
            pictureBox1 = new PictureBox();
            panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // linkToRegister
            // 
            linkToRegister.Location = new Point(0, 0);
            linkToRegister.Name = "linkToRegister";
            linkToRegister.Size = new Size(100, 23);
            linkToRegister.TabIndex = 0;
            // 
            // linkToRegistration
            // 
            linkToRegistration.ActiveLinkColor = Color.MediumBlue;
            linkToRegistration.AutoSize = true;
            linkToRegistration.BackColor = Color.Transparent;
            linkToRegistration.Font = new Font("Rockwell", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkToRegistration.LinkColor = Color.RoyalBlue;
            linkToRegistration.Location = new Point(756, 421);
            linkToRegistration.Name = "linkToRegistration";
            linkToRegistration.Size = new Size(111, 18);
            linkToRegistration.TabIndex = 13;
            linkToRegistration.TabStop = true;
            linkToRegistration.Text = "Register Here";
            linkToRegistration.VisitedLinkColor = Color.RoyalBlue;
            linkToRegistration.LinkClicked += linkToRegistration_LinkClicked_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Rockwell", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(555, 421);
            label3.Name = "label3";
            label3.Size = new Size(182, 18);
            label3.TabIndex = 12;
            label3.Text = "Don't have an account ?";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Rockwell", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(24, 76);
            label2.Name = "label2";
            label2.Size = new Size(80, 18);
            label2.TabIndex = 11;
            label2.Text = "Password";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Rockwell", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(24, 16);
            label1.Name = "label1";
            label1.Size = new Size(84, 18);
            label1.TabIndex = 10;
            label1.Text = "Username";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.RoyalBlue;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Rockwell Extra Bold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(24, 160);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(312, 36);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += button1_Click;
            // 
            // tbPassword
            // 
            tbPassword.Location = new Point(24, 98);
            tbPassword.Name = "tbPassword";
            tbPassword.PasswordChar = '*';
            tbPassword.PlaceholderText = "Enter your password";
            tbPassword.Size = new Size(312, 23);
            tbPassword.TabIndex = 2;
            // 
            // tbUsername
            // 
            tbUsername.Location = new Point(24, 38);
            tbUsername.Name = "tbUsername";
            tbUsername.PlaceholderText = "Enter your username";
            tbUsername.Size = new Size(312, 23);
            tbUsername.TabIndex = 1;
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.Transparent;
            panelCard.Controls.Add(label1);
            panelCard.Controls.Add(tbUsername);
            panelCard.Controls.Add(label2);
            panelCard.Controls.Add(tbPassword);
            panelCard.Controls.Add(cbShowPassword);
            panelCard.Controls.Add(btnLogin);
            panelCard.Location = new Point(531, 196);
            panelCard.Name = "panelCard";
            panelCard.Padding = new Padding(12);
            panelCard.Size = new Size(360, 210);
            panelCard.TabIndex = 15;
            // 
            // cbShowPassword
            // 
            cbShowPassword.AutoSize = true;
            cbShowPassword.Location = new Point(24, 127);
            cbShowPassword.Name = "cbShowPassword";
            cbShowPassword.Size = new Size(108, 19);
            cbShowPassword.TabIndex = 4;
            cbShowPassword.Text = "Show Password";
            cbShowPassword.UseVisualStyleBackColor = true;
            cbShowPassword.CheckedChanged += cbShowPassword_CheckedChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Bernard MT Condensed", 24F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label10.Location = new Point(605, 138);
            label10.Name = "label10";
            label10.Size = new Size(216, 38);
            label10.TabIndex = 16;
            label10.Text = "Fitness Tracker";
            label10.Click += label10_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(19, 31);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(506, 518);
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // Main
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(984, 561);
            Controls.Add(pictureBox1);
            Controls.Add(label10);
            Controls.Add(panelCard);
            Controls.Add(linkToRegistration);
            Controls.Add(label3);
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fitness Tracker";
            Load += Main_Load;
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private LinkLabel linkToRegister;
        private LinkLabel linkToRegistration;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnLogin;
        private TextBox tbPassword;
        private TextBox tbUsername;
        // added
        private Panel panelCard;
        private CheckBox cbShowPassword;
        private ToolTip toolTip1;
        private Label label10;
        private PictureBox pictureBox1;
    }
}
