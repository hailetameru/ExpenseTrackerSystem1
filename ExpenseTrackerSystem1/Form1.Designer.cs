namespace ExpenseTrackerSystem1
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            welcome = new Panel();
            LoginBtn = new Button();
            label3 = new Label();
            CreateAccountBtn = new Button();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            Login = new Panel();
            createAccountlink = new LinkLabel();
            label5 = new Label();
            pictureBox4 = new PictureBox();
            insideLogin = new Panel();
            LoginTotabBtn = new Button();
            Passwordtxt = new TextBox();
            label7 = new Label();
            Usernametxt = new TextBox();
            label6 = new Label();
            pictureBox3 = new PictureBox();
            label4 = new Label();
            create = new Panel();
            errortxt = new Label();
            finishBtn = new Button();
            RSP = new Panel();
            CConfirmTxt = new TextBox();
            label15 = new Label();
            CpasswordTxt = new TextBox();
            label12 = new Label();
            CUserIDTxt = new TextBox();
            label13 = new Label();
            CEmailTxt = new TextBox();
            label14 = new Label();
            LSP = new Panel();
            DOB_Picker = new DateTimePicker();
            label11 = new Label();
            CLastTxt = new TextBox();
            label10 = new Label();
            Cfristtxt = new TextBox();
            label9 = new Label();
            label8 = new Label();
            pictureBox5 = new PictureBox();
            MainTab = new TabControl();
            Dashboardtab = new TabPage();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            loginerro = new Label();
            welcome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            Login.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            insideLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            create.SuspendLayout();
            RSP.SuspendLayout();
            LSP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            MainTab.SuspendLayout();
            SuspendLayout();
            // 
            // welcome
            // 
            welcome.Controls.Add(LoginBtn);
            welcome.Controls.Add(label3);
            welcome.Controls.Add(CreateAccountBtn);
            welcome.Controls.Add(label2);
            welcome.Controls.Add(pictureBox2);
            welcome.Controls.Add(pictureBox1);
            welcome.Controls.Add(label1);
            welcome.Dock = DockStyle.Fill;
            welcome.Location = new Point(0, 0);
            welcome.Name = "welcome";
            welcome.Size = new Size(800, 537);
            welcome.TabIndex = 0;
            welcome.Click += LoginBtn_Click;
            // 
            // LoginBtn
            // 
            LoginBtn.BackColor = Color.SkyBlue;
            LoginBtn.FlatAppearance.BorderSize = 0;
            LoginBtn.FlatAppearance.MouseDownBackColor = Color.Blue;
            LoginBtn.FlatAppearance.MouseOverBackColor = Color.DeepSkyBlue;
            LoginBtn.FlatStyle = FlatStyle.Flat;
            LoginBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LoginBtn.ForeColor = Color.White;
            LoginBtn.Location = new Point(404, 307);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.Size = new Size(292, 64);
            LoginBtn.TabIndex = 7;
            LoginBtn.Text = "Login";
            LoginBtn.UseVisualStyleBackColor = false;
            LoginBtn.Click += LoginBtn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(447, 266);
            label3.Name = "label3";
            label3.Size = new Size(213, 25);
            label3.TabIndex = 6;
            label3.Text = "Already have an account?";
            // 
            // CreateAccountBtn
            // 
            CreateAccountBtn.BackColor = Color.CornflowerBlue;
            CreateAccountBtn.FlatAppearance.BorderSize = 0;
            CreateAccountBtn.FlatAppearance.MouseDownBackColor = Color.DodgerBlue;
            CreateAccountBtn.FlatAppearance.MouseOverBackColor = Color.RoyalBlue;
            CreateAccountBtn.FlatStyle = FlatStyle.Flat;
            CreateAccountBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CreateAccountBtn.ForeColor = Color.White;
            CreateAccountBtn.Location = new Point(404, 186);
            CreateAccountBtn.Name = "CreateAccountBtn";
            CreateAccountBtn.Size = new Size(292, 64);
            CreateAccountBtn.TabIndex = 4;
            CreateAccountBtn.Text = "Create Account";
            CreateAccountBtn.UseVisualStyleBackColor = false;
            CreateAccountBtn.Click += CreateAccountBtn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(251, 95);
            label2.Name = "label2";
            label2.Size = new Size(425, 28);
            label2.TabIndex = 3;
            label2.Text = "\"Manage your income and expenses esaily\"";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(0, 197);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(328, 340);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(87, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(112, 99);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.RoyalBlue;
            label1.Location = new Point(187, 32);
            label1.Name = "label1";
            label1.Size = new Size(538, 54);
            label1.TabIndex = 0;
            label1.Text = "EXPENSE TRACKER SYSTEM";
            label1.Click += label1_Click;
            // 
            // Login
            // 
            Login.BackColor = Color.White;
            Login.Controls.Add(loginerro);
            Login.Controls.Add(createAccountlink);
            Login.Controls.Add(label5);
            Login.Controls.Add(pictureBox4);
            Login.Controls.Add(insideLogin);
            Login.Controls.Add(pictureBox3);
            Login.Controls.Add(label4);
            Login.Dock = DockStyle.Fill;
            Login.Location = new Point(0, 0);
            Login.Name = "Login";
            Login.Size = new Size(800, 537);
            Login.TabIndex = 8;
            Login.Visible = false;
            // 
            // createAccountlink
            // 
            createAccountlink.AutoSize = true;
            createAccountlink.Location = new Point(165, 469);
            createAccountlink.Name = "createAccountlink";
            createAccountlink.Size = new Size(137, 25);
            createAccountlink.TabIndex = 6;
            createAccountlink.TabStop = true;
            createAccountlink.Text = "Create Account ";
            createAccountlink.LinkClicked += createAccountlink_LinkClicked;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(121, 444);
            label5.Name = "label5";
            label5.Size = new Size(219, 25);
            label5.TabIndex = 5;
            label5.Text = "Dont't hava an accoount ?";
            label5.Click += label5_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(459, 211);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(341, 326);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 4;
            pictureBox4.TabStop = false;
            // 
            // insideLogin
            // 
            insideLogin.BackColor = Color.AliceBlue;
            insideLogin.Controls.Add(LoginTotabBtn);
            insideLogin.Controls.Add(Passwordtxt);
            insideLogin.Controls.Add(label7);
            insideLogin.Controls.Add(Usernametxt);
            insideLogin.Controls.Add(label6);
            insideLogin.Location = new Point(12, 97);
            insideLogin.Name = "insideLogin";
            insideLogin.Size = new Size(429, 334);
            insideLogin.TabIndex = 3;
            // 
            // LoginTotabBtn
            // 
            LoginTotabBtn.BackColor = Color.CornflowerBlue;
            LoginTotabBtn.FlatAppearance.BorderSize = 0;
            LoginTotabBtn.FlatAppearance.MouseDownBackColor = Color.DodgerBlue;
            LoginTotabBtn.FlatAppearance.MouseOverBackColor = Color.RoyalBlue;
            LoginTotabBtn.FlatStyle = FlatStyle.Flat;
            LoginTotabBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LoginTotabBtn.ForeColor = Color.White;
            LoginTotabBtn.Location = new Point(60, 225);
            LoginTotabBtn.Name = "LoginTotabBtn";
            LoginTotabBtn.Size = new Size(268, 49);
            LoginTotabBtn.TabIndex = 5;
            LoginTotabBtn.Text = "Login";
            LoginTotabBtn.UseVisualStyleBackColor = false;
            LoginTotabBtn.Click += LoginTotabBtn_Click;
            // 
            // Passwordtxt
            // 
            Passwordtxt.Cursor = Cursors.IBeam;
            Passwordtxt.Location = new Point(37, 154);
            Passwordtxt.Multiline = true;
            Passwordtxt.Name = "Passwordtxt";
            Passwordtxt.PasswordChar = '*';
            Passwordtxt.PlaceholderText = "Enter your password";
            Passwordtxt.Size = new Size(310, 48);
            Passwordtxt.TabIndex = 3;
            Passwordtxt.TextChanged += Passwordtxt_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(3, 114);
            label7.Name = "label7";
            label7.Size = new Size(101, 28);
            label7.TabIndex = 2;
            label7.Text = "Password";
            // 
            // Usernametxt
            // 
            Usernametxt.Cursor = Cursors.IBeam;
            Usernametxt.Location = new Point(37, 61);
            Usernametxt.Multiline = true;
            Usernametxt.Name = "Usernametxt";
            Usernametxt.PlaceholderText = "Enter your name";
            Usernametxt.Size = new Size(310, 48);
            Usernametxt.TabIndex = 1;
            Usernametxt.TextChanged += textBox1_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(3, 15);
            label6.Name = "label6";
            label6.Size = new Size(116, 28);
            label6.TabIndex = 0;
            label6.Text = "User Name";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(3, 3);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(101, 88);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.RoyalBlue;
            label4.Location = new Point(110, 12);
            label4.Name = "label4";
            label4.Size = new Size(118, 54);
            label4.TabIndex = 1;
            label4.Text = "login";
            // 
            // create
            // 
            create.BackColor = Color.White;
            create.Controls.Add(errortxt);
            create.Controls.Add(finishBtn);
            create.Controls.Add(RSP);
            create.Controls.Add(LSP);
            create.Controls.Add(label8);
            create.Controls.Add(pictureBox5);
            create.Dock = DockStyle.Fill;
            create.Location = new Point(0, 0);
            create.Name = "create";
            create.Size = new Size(800, 537);
            create.TabIndex = 8;
            create.Visible = false;
            // 
            // errortxt
            // 
            errortxt.AutoSize = true;
            errortxt.Location = new Point(187, 112);
            errortxt.Name = "errortxt";
            errortxt.Size = new Size(0, 25);
            errortxt.TabIndex = 9;
            // 
            // finishBtn
            // 
            finishBtn.BackColor = Color.FromArgb(20, 192, 0);
            finishBtn.FlatAppearance.BorderSize = 0;
            finishBtn.FlatAppearance.MouseDownBackColor = Color.LightGreen;
            finishBtn.FlatAppearance.MouseOverBackColor = Color.Lime;
            finishBtn.FlatStyle = FlatStyle.Flat;
            finishBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            finishBtn.ForeColor = Color.White;
            finishBtn.Location = new Point(239, 448);
            finishBtn.Name = "finishBtn";
            finishBtn.Size = new Size(292, 53);
            finishBtn.TabIndex = 8;
            finishBtn.Text = "Finish";
            finishBtn.UseVisualStyleBackColor = false;
            finishBtn.Click += finishBtn_Click;
            // 
            // RSP
            // 
            RSP.BackColor = Color.AliceBlue;
            RSP.Controls.Add(CConfirmTxt);
            RSP.Controls.Add(label15);
            RSP.Controls.Add(CpasswordTxt);
            RSP.Controls.Add(label12);
            RSP.Controls.Add(CUserIDTxt);
            RSP.Controls.Add(label13);
            RSP.Controls.Add(CEmailTxt);
            RSP.Controls.Add(label14);
            RSP.Location = new Point(404, 143);
            RSP.Name = "RSP";
            RSP.Size = new Size(361, 299);
            RSP.TabIndex = 3;
            // 
            // CConfirmTxt
            // 
            CConfirmTxt.Location = new Point(141, 184);
            CConfirmTxt.Multiline = true;
            CConfirmTxt.Name = "CConfirmTxt";
            CConfirmTxt.PlaceholderText = " Confirm password";
            CConfirmTxt.Size = new Size(206, 46);
            CConfirmTxt.TabIndex = 7;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(29, 184);
            label15.Name = "label15";
            label15.Size = new Size(106, 28);
            label15.TabIndex = 6;
            label15.Text = "Confirm :";
            label15.Click += label15_Click;
            // 
            // CpasswordTxt
            // 
            CpasswordTxt.Location = new Point(141, 131);
            CpasswordTxt.Multiline = true;
            CpasswordTxt.Name = "CpasswordTxt";
            CpasswordTxt.PasswordChar = '*';
            CpasswordTxt.PlaceholderText = "Enter your Password";
            CpasswordTxt.Size = new Size(206, 46);
            CpasswordTxt.TabIndex = 5;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(15, 128);
            label12.Name = "label12";
            label12.Size = new Size(120, 28);
            label12.TabIndex = 4;
            label12.Text = "Password :";
            // 
            // CUserIDTxt
            // 
            CUserIDTxt.Location = new Point(141, 77);
            CUserIDTxt.Multiline = true;
            CUserIDTxt.Name = "CUserIDTxt";
            CUserIDTxt.PlaceholderText = "Enter your User Name";
            CUserIDTxt.Size = new Size(206, 46);
            CUserIDTxt.TabIndex = 3;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(3, 81);
            label13.Name = "label13";
            label13.Size = new Size(132, 28);
            label13.TabIndex = 2;
            label13.Text = "User Name :";
            // 
            // CEmailTxt
            // 
            CEmailTxt.Location = new Point(141, 20);
            CEmailTxt.Multiline = true;
            CEmailTxt.Name = "CEmailTxt";
            CEmailTxt.PlaceholderText = "Enter your Email";
            CEmailTxt.Size = new Size(206, 46);
            CEmailTxt.TabIndex = 1;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(58, 20);
            label14.Name = "label14";
            label14.Size = new Size(77, 28);
            label14.TabIndex = 0;
            label14.Text = "Email :";
            label14.Click += label14_Click;
            // 
            // LSP
            // 
            LSP.BackColor = Color.AliceBlue;
            LSP.Controls.Add(DOB_Picker);
            LSP.Controls.Add(label11);
            LSP.Controls.Add(CLastTxt);
            LSP.Controls.Add(label10);
            LSP.Controls.Add(Cfristtxt);
            LSP.Controls.Add(label9);
            LSP.Location = new Point(12, 143);
            LSP.Name = "LSP";
            LSP.Size = new Size(361, 299);
            LSP.TabIndex = 2;
            // 
            // DOB_Picker
            // 
            DOB_Picker.Location = new Point(141, 133);
            DOB_Picker.Name = "DOB_Picker";
            DOB_Picker.Size = new Size(206, 31);
            DOB_Picker.TabIndex = 5;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(51, 131);
            label11.Name = "label11";
            label11.Size = new Size(68, 28);
            label11.TabIndex = 4;
            label11.Text = "DOB :";
            // 
            // CLastTxt
            // 
            CLastTxt.Location = new Point(141, 77);
            CLastTxt.Multiline = true;
            CLastTxt.Name = "CLastTxt";
            CLastTxt.PlaceholderText = "Enter your Last Name";
            CLastTxt.Size = new Size(206, 46);
            CLastTxt.TabIndex = 3;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(3, 77);
            label10.Name = "label10";
            label10.Size = new Size(127, 28);
            label10.TabIndex = 2;
            label10.Text = "Last Name :";
            // 
            // Cfristtxt
            // 
            Cfristtxt.Location = new Point(141, 20);
            Cfristtxt.Multiline = true;
            Cfristtxt.Name = "Cfristtxt";
            Cfristtxt.PlaceholderText = "Enter your Frist Name";
            Cfristtxt.Size = new Size(206, 46);
            Cfristtxt.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(3, 20);
            label9.Name = "label9";
            label9.Size = new Size(131, 28);
            label9.TabIndex = 0;
            label9.Text = "Frist Name :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.RoyalBlue;
            label8.Location = new Point(165, 41);
            label8.Name = "label8";
            label8.Size = new Size(311, 54);
            label8.TabIndex = 1;
            label8.Text = "Create Account";
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(12, 3);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(128, 111);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 0;
            pictureBox5.TabStop = false;
            // 
            // MainTab
            // 
            MainTab.Appearance = TabAppearance.Buttons;
            MainTab.Controls.Add(Dashboardtab);
            MainTab.Controls.Add(tabPage2);
            MainTab.Controls.Add(tabPage3);
            MainTab.Controls.Add(tabPage4);
            MainTab.Dock = DockStyle.Fill;
            MainTab.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            MainTab.ItemSize = new Size(195, 50);
            MainTab.Location = new Point(0, 0);
            MainTab.Name = "MainTab";
            MainTab.SelectedIndex = 0;
            MainTab.Size = new Size(800, 537);
            MainTab.SizeMode = TabSizeMode.Fixed;
            MainTab.TabIndex = 9;
            // 
            // Dashboardtab
            // 
            Dashboardtab.BackColor = Color.Transparent;
            Dashboardtab.ForeColor = Color.DarkRed;
            Dashboardtab.Location = new Point(4, 54);
            Dashboardtab.Name = "Dashboardtab";
            Dashboardtab.Padding = new Padding(3);
            Dashboardtab.Size = new Size(792, 479);
            Dashboardtab.TabIndex = 0;
            Dashboardtab.Text = "Dasboard";
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 54);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 479);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 54);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(792, 479);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "tabPage3";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            tabPage4.Location = new Point(4, 54);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(792, 479);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "tabPage4";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // loginerro
            // 
            loginerro.AutoSize = true;
            loginerro.Location = new Point(499, 134);
            loginerro.Name = "loginerro";
            loginerro.Size = new Size(0, 25);
            loginerro.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 537);
            Controls.Add(Login);
            Controls.Add(create);
            Controls.Add(welcome);
            Controls.Add(MainTab);
            Name = "Form1";
            Text = "Form1";
            welcome.ResumeLayout(false);
            welcome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            Login.ResumeLayout(false);
            Login.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            insideLogin.ResumeLayout(false);
            insideLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            create.ResumeLayout(false);
            create.PerformLayout();
            RSP.ResumeLayout(false);
            RSP.PerformLayout();
            LSP.ResumeLayout(false);
            LSP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            MainTab.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel welcome;
        private Label label1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label label3;
        private Button CreateAccountBtn;
        private Label label2;
        private Button LoginBtn;
        private Panel Login;
        private PictureBox pictureBox3;
        private Label label4;
        private LinkLabel createAccountlink;
        private Label label5;
        private PictureBox pictureBox4;
        private Panel insideLogin;
        private TextBox Usernametxt;
        private Label label6;
        private TextBox Passwordtxt;
        private Label label7;
        private Button LoginTotabBtn;
        private Panel create;
        private Panel LSP;
        private Label label8;
        private PictureBox pictureBox5;
        private Panel RSP;
        private Label label9;
        private Button finishBtn;
       
        private TextBox CConfirmTxt;
        private Label label15;
        private TextBox CpasswordTxt;
        private Label label12;
        private TextBox CUserIDTxt;
        private Label label13;
        private TextBox CEmailTxt;
        private Label label14;
        private Label label11;
        private TextBox CLastTxt;
        private Label label10;
        private TextBox Cfristtxt;
        private DateTimePicker DOB_Picker;
        private TabControl MainTab;
        private TabPage Dashboardtab;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Label errortxt;
        private Label loginerro;
    }
}
