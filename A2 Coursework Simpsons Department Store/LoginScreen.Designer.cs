
namespace A2_Coursework_Simpsons_Department_Store
{
    partial class LoginScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginScreen));
            this.CreateUsernameBtn = new System.Windows.Forms.Button();
            this.PassWordLbl = new System.Windows.Forms.Label();
            this.UserNameLbl = new System.Windows.Forms.Label();
            this.passwordTxtBox = new System.Windows.Forms.TextBox();
            this.usernameTxtBox = new System.Windows.Forms.TextBox();
            this.Logo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.Logo)).BeginInit();
            this.SuspendLayout();
            // 
            // CreateUsernameBtn
            // 
            this.CreateUsernameBtn.Location = new System.Drawing.Point(212, 267);
            this.CreateUsernameBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.CreateUsernameBtn.Name = "CreateUsernameBtn";
            this.CreateUsernameBtn.Size = new System.Drawing.Size(170, 20);
            this.CreateUsernameBtn.TabIndex = 24;
            this.CreateUsernameBtn.Text = "LOGIN";
            this.CreateUsernameBtn.UseVisualStyleBackColor = true;
            this.CreateUsernameBtn.Click += new System.EventHandler(this.CreateUsernameBtn_Click);
            // 
            // PassWordLbl
            // 
            this.PassWordLbl.AutoSize = true;
            this.PassWordLbl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PassWordLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PassWordLbl.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.PassWordLbl.Location = new System.Drawing.Point(209, 223);
            this.PassWordLbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.PassWordLbl.Name = "PassWordLbl";
            this.PassWordLbl.Size = new System.Drawing.Size(83, 20);
            this.PassWordLbl.TabIndex = 22;
            this.PassWordLbl.Text = "Password";
            // 
            // UserNameLbl
            // 
            this.UserNameLbl.AutoSize = true;
            this.UserNameLbl.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.UserNameLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserNameLbl.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.UserNameLbl.Location = new System.Drawing.Point(209, 186);
            this.UserNameLbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.UserNameLbl.Name = "UserNameLbl";
            this.UserNameLbl.Size = new System.Drawing.Size(86, 20);
            this.UserNameLbl.TabIndex = 21;
            this.UserNameLbl.Text = "Username";
            // 
            // passwordTxtBox
            // 
            this.passwordTxtBox.Location = new System.Drawing.Point(212, 240);
            this.passwordTxtBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.passwordTxtBox.Name = "passwordTxtBox";
            this.passwordTxtBox.Size = new System.Drawing.Size(171, 20);
            this.passwordTxtBox.TabIndex = 20;
            // 
            // usernameTxtBox
            // 
            this.usernameTxtBox.Location = new System.Drawing.Point(212, 202);
            this.usernameTxtBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.usernameTxtBox.Name = "usernameTxtBox";
            this.usernameTxtBox.Size = new System.Drawing.Size(171, 20);
            this.usernameTxtBox.TabIndex = 19;
            // 
            // Logo
            // 
            this.Logo.ErrorImage = ((System.Drawing.Image)(resources.GetObject("Logo.ErrorImage")));
            this.Logo.Image = global::A2_Coursework_Simpsons_Department_Store.Properties.Resources.Screenshot_2023_01_13_122940;
            this.Logo.Location = new System.Drawing.Point(213, 38);
            this.Logo.Margin = new System.Windows.Forms.Padding(2);
            this.Logo.Name = "Logo";
            this.Logo.Size = new System.Drawing.Size(152, 134);
            this.Logo.TabIndex = 23;
            this.Logo.TabStop = false;
            this.Logo.Click += new System.EventHandler(this.Logo_Click);
            // 
            // LoginScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.CreateUsernameBtn);
            this.Controls.Add(this.Logo);
            this.Controls.Add(this.PassWordLbl);
            this.Controls.Add(this.UserNameLbl);
            this.Controls.Add(this.passwordTxtBox);
            this.Controls.Add(this.usernameTxtBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "LoginScreen";
            this.Text = "LoginScreen";
            this.Load += new System.EventHandler(this.LoginScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button CreateUsernameBtn;
        private System.Windows.Forms.PictureBox Logo;
        private System.Windows.Forms.Label PassWordLbl;
        private System.Windows.Forms.Label UserNameLbl;
        private System.Windows.Forms.TextBox passwordTxtBox;
        private System.Windows.Forms.TextBox usernameTxtBox;
    }
}