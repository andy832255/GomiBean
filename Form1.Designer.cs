
namespace GomiBean
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.export = new System.Windows.Forms.Button();
            this.import = new System.Windows.Forms.Button();
            this.delete = new System.Windows.Forms.Button();
            this.accounts = new System.Windows.Forms.ListBox();
            this.passwdInput = new System.Windows.Forms.TextBox();
            this.passLabel = new System.Windows.Forms.Label();
            this.accountLabel = new System.Windows.Forms.Label();
            this.accountInput = new System.Windows.Forms.TextBox();
            this.loginButton = new System.Windows.Forms.Button();
            this.btnQrLogin = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnGamestart = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            this.btnOneClick = new System.Windows.Forms.Button();
            this.lblTimeTitle = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.gamaotp_challenge_code_output = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radHK = new System.Windows.Forms.RadioButton();
            this.radTW = new System.Windows.Forms.RadioButton();
            this.loginSectionLabel = new System.Windows.Forms.Label();
            this.accountsSectionLabel = new System.Windows.Forms.Label();
            this.copyTokenButton = new System.Windows.Forms.Button();
            this.tokenLabel = new System.Windows.Forms.Label();
            this.tokenInput = new System.Windows.Forms.TextBox();
            this.tokenLoginButton = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // export
            // 
            this.export.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(65)))), ((int)(((byte)(82)))));
            this.export.FlatAppearance.BorderSize = 0;
            this.export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.export.ForeColor = System.Drawing.Color.White;
            this.export.Location = new System.Drawing.Point(370, 421);
            this.export.Name = "export";
            this.export.Size = new System.Drawing.Size(88, 36);
            this.export.TabIndex = 59;
            this.export.Text = "讀取";
            this.export.UseVisualStyleBackColor = false;
            this.export.Click += new System.EventHandler(this.export_Click);
            // 
            // import
            // 
            this.import.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(140)))));
            this.import.FlatAppearance.BorderSize = 0;
            this.import.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.import.ForeColor = System.Drawing.Color.White;
            this.import.Location = new System.Drawing.Point(469, 421);
            this.import.Name = "import";
            this.import.Size = new System.Drawing.Size(88, 36);
            this.import.TabIndex = 58;
            this.import.Text = "儲存";
            this.import.UseVisualStyleBackColor = false;
            this.import.Click += new System.EventHandler(this.import_Click);
            // 
            // delete
            // 
            this.delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(55)))), ((int)(((byte)(65)))));
            this.delete.FlatAppearance.BorderSize = 0;
            this.delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.delete.ForeColor = System.Drawing.Color.White;
            this.delete.Location = new System.Drawing.Point(568, 421);
            this.delete.Name = "delete";
            this.delete.Size = new System.Drawing.Size(88, 36);
            this.delete.TabIndex = 57;
            this.delete.Text = "刪除";
            this.delete.UseVisualStyleBackColor = false;
            this.delete.Click += new System.EventHandler(this.delete_Click);
            // 
            // accounts
            // 
            this.accounts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(55)))));
            this.accounts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.accounts.Font = new System.Drawing.Font("微軟正黑體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.accounts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.accounts.FormattingEnabled = true;
            this.accounts.ItemHeight = 17;
            this.accounts.Location = new System.Drawing.Point(370, 94);
            this.accounts.Name = "accounts";
            this.accounts.Size = new System.Drawing.Size(286, 308);
            this.accounts.TabIndex = 56;
            // 
            // passwdInput
            // 
            this.passwdInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(55)))));
            this.passwdInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.passwdInput.Font = new System.Drawing.Font("微軟正黑體", 11F);
            this.passwdInput.ForeColor = System.Drawing.Color.White;
            this.passwdInput.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.passwdInput.Location = new System.Drawing.Point(24, 266);
            this.passwdInput.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.passwdInput.Name = "passwdInput";
            this.passwdInput.PasswordChar = '*';
            this.passwdInput.Size = new System.Drawing.Size(300, 27);
            this.passwdInput.TabIndex = 50;
            // 
            // passLabel
            // 
            this.passLabel.Font = new System.Drawing.Font("微軟正黑體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.passLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.passLabel.Location = new System.Drawing.Point(24, 239);
            this.passLabel.Name = "passLabel";
            this.passLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.passLabel.Size = new System.Drawing.Size(120, 20);
            this.passLabel.TabIndex = 49;
            this.passLabel.Text = "密碼";
            this.passLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // accountLabel
            // 
            this.accountLabel.Font = new System.Drawing.Font("微軟正黑體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.accountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.accountLabel.Location = new System.Drawing.Point(24, 178);
            this.accountLabel.Name = "accountLabel";
            this.accountLabel.Size = new System.Drawing.Size(120, 20);
            this.accountLabel.TabIndex = 48;
            this.accountLabel.Text = "帳號";
            this.accountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // accountInput
            // 
            this.accountInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(55)))));
            this.accountInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.accountInput.Font = new System.Drawing.Font("微軟正黑體", 11F);
            this.accountInput.ForeColor = System.Drawing.Color.White;
            this.accountInput.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.accountInput.Location = new System.Drawing.Point(24, 205);
            this.accountInput.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.accountInput.Name = "accountInput";
            this.accountInput.Size = new System.Drawing.Size(300, 27);
            this.accountInput.TabIndex = 47;
            // 
            // loginButton
            // 
            this.loginButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(140)))));
            this.loginButton.FlatAppearance.BorderSize = 0;
            this.loginButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loginButton.Font = new System.Drawing.Font("微軟正黑體", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.loginButton.ForeColor = System.Drawing.Color.White;
            this.loginButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.loginButton.Location = new System.Drawing.Point(24, 311);
            this.loginButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(145, 42);
            this.loginButton.TabIndex = 46;
            this.loginButton.Text = "登入";
            this.loginButton.UseVisualStyleBackColor = false;
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);
            // 
            // btnQrLogin
            // 
            this.btnQrLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(65)))), ((int)(((byte)(82)))));
            this.btnQrLogin.FlatAppearance.BorderSize = 0;
            this.btnQrLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQrLogin.Font = new System.Drawing.Font("微軟正黑體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnQrLogin.ForeColor = System.Drawing.Color.White;
            this.btnQrLogin.Location = new System.Drawing.Point(179, 311);
            this.btnQrLogin.Name = "btnQrLogin";
            this.btnQrLogin.Size = new System.Drawing.Size(145, 42);
            this.btnQrLogin.TabIndex = 71;
            this.btnQrLogin.Text = "QR 登入";
            this.btnQrLogin.UseVisualStyleBackColor = false;
            this.btnQrLogin.Click += new System.EventHandler(this.qrLoginButton_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(65)))), ((int)(((byte)(82)))));
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("微軟正黑體", 10F);
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(231)))), ((int)(((byte)(255)))));
            this.button2.Location = new System.Drawing.Point(24, 111);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(300, 42);
            this.button2.TabIndex = 64;
            this.button2.Text = "*設定遊戲路徑";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnGamestart
            // 
            this.btnGamestart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnGamestart.FlatAppearance.BorderSize = 0;
            this.btnGamestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGamestart.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnGamestart.ForeColor = System.Drawing.Color.White;
            this.btnGamestart.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGamestart.Location = new System.Drawing.Point(24, 419);
            this.btnGamestart.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnGamestart.Name = "btnGamestart";
            this.btnGamestart.Size = new System.Drawing.Size(95, 29);
            this.btnGamestart.TabIndex = 65;
            this.btnGamestart.Text = "啟動遊戲";
            this.btnGamestart.UseVisualStyleBackColor = false;
            this.btnGamestart.Click += new System.EventHandler(this.btnGamestart_Click);
            // 
            // copyTokenButton
            // 
            this.copyTokenButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(65)))), ((int)(((byte)(82)))));
            this.copyTokenButton.FlatAppearance.BorderSize = 0;
            this.copyTokenButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.copyTokenButton.ForeColor = System.Drawing.Color.White;
            this.copyTokenButton.Location = new System.Drawing.Point(125, 419);
            this.copyTokenButton.Name = "copyTokenButton";
            this.copyTokenButton.Size = new System.Drawing.Size(199, 29);
            this.copyTokenButton.TabIndex = 74;
            this.copyTokenButton.Text = "複製目前登入 Token";
            this.copyTokenButton.UseVisualStyleBackColor = false;
            this.copyTokenButton.Click += new System.EventHandler(this.copyTokenButton_Click);
            // 
            // tokenLabel
            // 
            this.tokenLabel.AutoSize = true;
            this.tokenLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.tokenLabel.Location = new System.Drawing.Point(24, 465);
            this.tokenLabel.Name = "tokenLabel";
            this.tokenLabel.Size = new System.Drawing.Size(111, 16);
            this.tokenLabel.TabIndex = 75;
            this.tokenLabel.Text = "從其他裝置貼上 Token";
            // 
            // tokenInput
            // 
            this.tokenInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(55)))));
            this.tokenInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tokenInput.ForeColor = System.Drawing.Color.White;
            this.tokenInput.Location = new System.Drawing.Point(24, 486);
            this.tokenInput.Name = "tokenInput";
            this.tokenInput.PasswordChar = '*';
            this.tokenInput.Size = new System.Drawing.Size(300, 23);
            this.tokenInput.TabIndex = 76;
            // 
            // tokenLoginButton
            // 
            this.tokenLoginButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(140)))));
            this.tokenLoginButton.FlatAppearance.BorderSize = 0;
            this.tokenLoginButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tokenLoginButton.ForeColor = System.Drawing.Color.White;
            this.tokenLoginButton.Location = new System.Drawing.Point(24, 518);
            this.tokenLoginButton.Name = "tokenLoginButton";
            this.tokenLoginButton.Size = new System.Drawing.Size(300, 32);
            this.tokenLoginButton.TabIndex = 77;
            this.tokenLoginButton.Text = "使用 Token 登入";
            this.tokenLoginButton.UseVisualStyleBackColor = false;
            this.tokenLoginButton.Click += new System.EventHandler(this.tokenLoginButton_Click);
            // 
            // lblMessage
            // 
            this.lblMessage.Font = new System.Drawing.Font("微軟正黑體", 10F);
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(220)))), ((int)(((byte)(255)))));
            this.lblMessage.Location = new System.Drawing.Point(24, 563);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(632, 48);
            this.lblMessage.TabIndex = 66;
            // 
            // btnOneClick
            // 
            this.btnOneClick.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(87)))), ((int)(((byte)(68)))), ((int)(((byte)(181)))));
            this.btnOneClick.FlatAppearance.BorderSize = 0;
            this.btnOneClick.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOneClick.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.btnOneClick.ForeColor = System.Drawing.Color.White;
            this.btnOneClick.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOneClick.Location = new System.Drawing.Point(24, 365);
            this.btnOneClick.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnOneClick.Name = "btnOneClick";
            this.btnOneClick.Size = new System.Drawing.Size(300, 42);
            this.btnOneClick.TabIndex = 67;
            this.btnOneClick.Text = "一鍵登入";
            this.btnOneClick.UseVisualStyleBackColor = false;
            this.btnOneClick.Click += new System.EventHandler(this.btnOneClick_Click);
            // 
            // lblTimeTitle
            // 
            this.lblTimeTitle.AutoSize = true;
            this.lblTimeTitle.Font = new System.Drawing.Font("微軟正黑體", 9F);
            this.lblTimeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblTimeTitle.Location = new System.Drawing.Point(370, 472);
            this.lblTimeTitle.Name = "lblTimeTitle";
            this.lblTimeTitle.Size = new System.Drawing.Size(55, 16);
            this.lblTimeTitle.TabIndex = 68;
            this.lblTimeTitle.Text = "耗時(ms)";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Bold);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(234)))), ((int)(((byte)(212)))));
            this.lblTime.Location = new System.Drawing.Point(438, 472);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(0, 16);
            this.lblTime.TabIndex = 69;
            // 
            // gamaotp_challenge_code_output
            // 
            this.gamaotp_challenge_code_output.AutoSize = true;
            this.gamaotp_challenge_code_output.Font = new System.Drawing.Font("微軟正黑體", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.gamaotp_challenge_code_output.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(191)))), ((int)(((byte)(36)))));
            this.gamaotp_challenge_code_output.Location = new System.Drawing.Point(24, 548);
            this.gamaotp_challenge_code_output.Name = "gamaotp_challenge_code_output";
            this.gamaotp_challenge_code_output.Size = new System.Drawing.Size(0, 18);
            this.gamaotp_challenge_code_output.TabIndex = 60;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radHK);
            this.groupBox1.Controls.Add(this.radTW);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.groupBox1.Location = new System.Drawing.Point(24, 42);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(300, 54);
            this.groupBox1.TabIndex = 70;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "遊戲區域";
            // 
            // radHK
            // 
            this.radHK.AutoSize = true;
            this.radHK.ForeColor = System.Drawing.Color.White;
            this.radHK.Location = new System.Drawing.Point(144, 23);
            this.radHK.Name = "radHK";
            this.radHK.Size = new System.Drawing.Size(41, 20);
            this.radHK.TabIndex = 1;
            this.radHK.Text = "HK";
            this.radHK.UseVisualStyleBackColor = false;
            this.radHK.CheckedChanged += new System.EventHandler(this.radHK_CheckedChanged);
            // 
            // radTW
            // 
            this.radTW.AutoSize = true;
            this.radTW.Checked = true;
            this.radTW.ForeColor = System.Drawing.Color.White;
            this.radTW.Location = new System.Drawing.Point(70, 23);
            this.radTW.Name = "radTW";
            this.radTW.Size = new System.Drawing.Size(44, 20);
            this.radTW.TabIndex = 0;
            this.radTW.TabStop = true;
            this.radTW.Text = "TW";
            this.radTW.UseVisualStyleBackColor = false;
            this.radTW.CheckedChanged += new System.EventHandler(this.radTW_CheckedChanged);
            // 
            // loginSectionLabel
            // 
            this.loginSectionLabel.AutoSize = true;
            this.loginSectionLabel.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.loginSectionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.loginSectionLabel.Location = new System.Drawing.Point(24, 14);
            this.loginSectionLabel.Name = "loginSectionLabel";
            this.loginSectionLabel.Size = new System.Drawing.Size(86, 24);
            this.loginSectionLabel.TabIndex = 72;
            this.loginSectionLabel.Text = "帳號登入";
            // 
            // accountsSectionLabel
            // 
            this.accountsSectionLabel.AutoSize = true;
            this.accountsSectionLabel.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.accountsSectionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.accountsSectionLabel.Location = new System.Drawing.Point(370, 60);
            this.accountsSectionLabel.Name = "accountsSectionLabel";
            this.accountsSectionLabel.Size = new System.Drawing.Size(105, 24);
            this.accountsSectionLabel.TabIndex = 73;
            this.accountsSectionLabel.Text = "已儲存帳號";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(25)))), ((int)(((byte)(34)))));
            this.ClientSize = new System.Drawing.Size(680, 630);
            this.Controls.Add(this.tokenLoginButton);
            this.Controls.Add(this.tokenInput);
            this.Controls.Add(this.tokenLabel);
            this.Controls.Add(this.copyTokenButton);
            this.Controls.Add(this.accountsSectionLabel);
            this.Controls.Add(this.loginSectionLabel);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.lblTimeTitle);
            this.Controls.Add(this.btnOneClick);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnGamestart);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.gamaotp_challenge_code_output);
            this.Controls.Add(this.export);
            this.Controls.Add(this.import);
            this.Controls.Add(this.delete);
            this.Controls.Add(this.accounts);
            this.Controls.Add(this.passwdInput);
            this.Controls.Add(this.passLabel);
            this.Controls.Add(this.accountLabel);
            this.Controls.Add(this.accountInput);
            this.Controls.Add(this.btnQrLogin);
            this.Controls.Add(this.loginButton);
            this.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GomiBean";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button export;
        private System.Windows.Forms.Button import;
        private System.Windows.Forms.Button delete;
        private System.Windows.Forms.ListBox accounts;
        private System.Windows.Forms.TextBox passwdInput;
        private System.Windows.Forms.Label passLabel;
        private System.Windows.Forms.Label accountLabel;
        private System.Windows.Forms.TextBox accountInput;
        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.Button btnQrLogin;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnGamestart;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Button btnOneClick;
        private System.Windows.Forms.Label lblTimeTitle;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label gamaotp_challenge_code_output;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radHK;
        private System.Windows.Forms.RadioButton radTW;
        private System.Windows.Forms.Label loginSectionLabel;
        private System.Windows.Forms.Label accountsSectionLabel;
        private System.Windows.Forms.Button copyTokenButton;
        private System.Windows.Forms.Label tokenLabel;
        private System.Windows.Forms.TextBox tokenInput;
        private System.Windows.Forms.Button tokenLoginButton;
    }
}
