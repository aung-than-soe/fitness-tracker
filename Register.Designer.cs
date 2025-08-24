namespace Fitness_Tracker
{
    partial class Register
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            tbUsername = new TextBox();
            tbEmail = new TextBox();
            tbPassword = new TextBox();
            tbConfirmPassword = new TextBox();
            btnRegistration = new Button();
            btnReset = new Button();
            panel1 = new Panel();
            label10 = new Label();
            label8 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            linkToLogin = new LinkLabel();
            label4 = new Label();
            panelForm = new Panel();
            label7 = new Label();
            label6 = new Label();
            label12 = new Label();
            label11 = new Label();
            cbShowPassword = new CheckBox();
            toolTip1 = new ToolTip(components);
            panel1.SuspendLayout();
            panelForm.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Rockwell", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(95, 16);
            label1.Name = "label1";
            label1.Size = new Size(202, 23);
            label1.TabIndex = 0;
            label1.Text = "Create New Account";
            // 
            // tbUsername
            // 
            tbUsername.Location = new Point(24, 98);
            tbUsername.Name = "tbUsername";
            tbUsername.PlaceholderText = "Username";
            tbUsername.Size = new Size(320, 23);
            tbUsername.TabIndex = 3;
            toolTip1.SetToolTip(tbUsername, "Letters and numbers only");
            // 
            // tbEmail
            // 
            tbEmail.Location = new Point(24, 176);
            tbEmail.Name = "tbEmail";
            tbEmail.PlaceholderText = "email@example.com";
            tbEmail.Size = new Size(320, 23);
            tbEmail.TabIndex = 4;
            toolTip1.SetToolTip(tbEmail, "We'll never share your email");
            // 
            // tbPassword
            // 
            tbPassword.Location = new Point(24, 252);
            tbPassword.Name = "tbPassword";
            tbPassword.PasswordChar = '*';
            tbPassword.PlaceholderText = "12 characters; mixed case";
            tbPassword.Size = new Size(320, 23);
            tbPassword.TabIndex = 5;
            toolTip1.SetToolTip(tbPassword, "Exactly 12 chars, lower + upper case");
            // 
            // tbConfirmPassword
            // 
            tbConfirmPassword.Location = new Point(24, 324);
            tbConfirmPassword.Name = "tbConfirmPassword";
            tbConfirmPassword.PasswordChar = '*';
            tbConfirmPassword.PlaceholderText = "Re-enter password";
            tbConfirmPassword.Size = new Size(320, 23);
            tbConfirmPassword.TabIndex = 6;
            // 
            // btnRegistration
            // 
            btnRegistration.BackColor = Color.RoyalBlue;
            btnRegistration.FlatAppearance.BorderSize = 0;
            btnRegistration.FlatStyle = FlatStyle.Flat;
            btnRegistration.Font = new Font("Rockwell", 11.25F, FontStyle.Bold);
            btnRegistration.ForeColor = Color.White;
            btnRegistration.Location = new Point(24, 367);
            btnRegistration.Name = "btnRegistration";
            btnRegistration.Size = new Size(150, 36);
            btnRegistration.TabIndex = 7;
            btnRegistration.Text = "Registration";
            btnRegistration.UseVisualStyleBackColor = false;
            btnRegistration.Click += btnRegistration_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.LightSteelBlue;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Rockwell", 11.25F, FontStyle.Bold);
            btnReset.Location = new Point(194, 367);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(150, 36);
            btnReset.TabIndex = 8;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(linkToLogin);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(499, 562);
            panel1.TabIndex = 12;
            panel1.Paint += panel1_Paint;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Bernard MT Condensed", 24F, FontStyle.Bold | FontStyle.Underline);
            label10.Location = new Point(110, 153);
            label10.Name = "label10";
            label10.Size = new Size(216, 38);
            label10.TabIndex = 12;
            label10.Text = "Fitness Tracker";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Rockwell", 11.25F, FontStyle.Bold);
            label8.Location = new Point(39, 326);
            label8.Name = "label8";
            label8.Size = new Size(398, 18);
            label8.TabIndex = 18;
            label8.Text = "Password must contain at least one uppercase letter.";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Rockwell", 11.25F, FontStyle.Bold);
            label5.Location = new Point(39, 289);
            label5.Name = "label5";
            label5.Size = new Size(353, 18);
            label5.TabIndex = 17;
            label5.Text = "Password must contain at least one lowercase.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Rockwell", 11.25F, FontStyle.Bold);
            label3.Location = new Point(39, 221);
            label3.Name = "label3";
            label3.Size = new Size(366, 18);
            label3.TabIndex = 15;
            label3.Text = "Username can only contain letters and numbers.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Rockwell", 11.25F, FontStyle.Bold);
            label2.Location = new Point(39, 362);
            label2.Name = "label2";
            label2.Size = new Size(197, 18);
            label2.TabIndex = 13;
            label2.Text = "Already have an account?";
            // 
            // linkToLogin
            // 
            linkToLogin.AutoSize = true;
            linkToLogin.Font = new Font("Rockwell", 11.25F, FontStyle.Bold);
            linkToLogin.LinkColor = Color.RoyalBlue;
            linkToLogin.Location = new Point(242, 362);
            linkToLogin.Name = "linkToLogin";
            linkToLogin.Size = new Size(50, 18);
            linkToLogin.TabIndex = 14;
            linkToLogin.TabStop = true;
            linkToLogin.Text = "Login";
            linkToLogin.LinkClicked += linkToLogin_LinkClicked_1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Rockwell", 11.25F, FontStyle.Bold);
            label4.Location = new Point(39, 254);
            label4.Name = "label4";
            label4.Size = new Size(344, 18);
            label4.TabIndex = 16;
            label4.Text = "Password must be exactly 12 characters long.";
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(label7);
            panelForm.Controls.Add(label6);
            panelForm.Controls.Add(label12);
            panelForm.Controls.Add(label11);
            panelForm.Controls.Add(label1);
            panelForm.Controls.Add(tbUsername);
            panelForm.Controls.Add(tbEmail);
            panelForm.Controls.Add(tbPassword);
            panelForm.Controls.Add(cbShowPassword);
            panelForm.Controls.Add(tbConfirmPassword);
            panelForm.Controls.Add(btnRegistration);
            panelForm.Controls.Add(btnReset);
            panelForm.Location = new Point(520, 70);
            panelForm.Name = "panelForm";
            panelForm.Padding = new Padding(16);
            panelForm.Size = new Size(380, 422);
            panelForm.TabIndex = 18;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Rockwell", 11.25F, FontStyle.Bold);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(27, 303);
            label7.Name = "label7";
            label7.Size = new Size(146, 18);
            label7.TabIndex = 20;
            label7.Text = "Confirm Password";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Rockwell", 11.25F, FontStyle.Bold);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(27, 231);
            label6.Name = "label6";
            label6.Size = new Size(80, 18);
            label6.TabIndex = 19;
            label6.Text = "Password";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Rockwell", 11.25F, FontStyle.Bold);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(27, 155);
            label12.Name = "label12";
            label12.Size = new Size(52, 18);
            label12.TabIndex = 18;
            label12.Text = "Email";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Rockwell", 11.25F, FontStyle.Bold);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(27, 77);
            label11.Name = "label11";
            label11.Size = new Size(84, 18);
            label11.TabIndex = 13;
            label11.Text = "Username";
            // 
            // cbShowPassword
            // 
            cbShowPassword.AutoSize = true;
            cbShowPassword.Location = new Point(289, 281);
            cbShowPassword.Name = "cbShowPassword";
            cbShowPassword.Size = new Size(55, 19);
            cbShowPassword.TabIndex = 17;
            cbShowPassword.Text = "Show";
            cbShowPassword.UseVisualStyleBackColor = true;
            cbShowPassword.CheckedChanged += cbShowPassword_CheckedChanged;
            // 
            // Register
            // 
            AcceptButton = btnRegistration;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(984, 561);
            Controls.Add(panelForm);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Register";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Register";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ResumeLayout(false);
            // custom layout handled inside panels
        }

        #endregion

        private Label label1;
        private TextBox tbUsername;
        private TextBox tbEmail;
        private TextBox tbPassword;
        private TextBox tbConfirmPassword;
        private Button btnRegistration;
        private Button btnReset;
        private Panel panel1;
        private Label label6;
        private Label label7;
        private Label label9;
        private Panel panelForm;
        private CheckBox cbShowPassword;
        private ToolTip toolTip1;
        private Label label10;
        private Label label12;
        private Label label11;
        private Label label5;
        private Label label3;
        private Label label2;
        private LinkLabel linkToLogin;
        private Label label4;
        private Label label8;
    }
}