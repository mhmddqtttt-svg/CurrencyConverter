namespace CurrencyConverter
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.pnlLogin.SuspendLayout();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.pnlAccent.SuspendLayout();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.pnlLogin.Location = new System.Drawing.Point(60, 44);
            this.pnlLogin.Size = new System.Drawing.Size(420, 400);
            this.pnlLogin.TabIndex = 0;
            this.pnlLogin.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlAccent.Size = new System.Drawing.Size(420, 6);
            this.pnlAccent.TabIndex = 1;
            this.pnlAccent.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.BackColor = System.Drawing.Color.FromArgb(0, 119, 112);
            this.lblTitle.Location = new System.Drawing.Point(30, 28);
            this.lblTitle.Size = new System.Drawing.Size(360, 56);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "نظام تحويل العملات";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(22, 49, 78);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblUsername.Location = new System.Drawing.Point(40, 104);
            this.lblUsername.Size = new System.Drawing.Size(340, 30);
            this.lblUsername.TabIndex = 3;
            this.lblUsername.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Text = "اسم المستخدم";
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(22, 49, 78);
            this.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtUsername.Location = new System.Drawing.Point(40, 140);
            this.txtUsername.Size = new System.Drawing.Size(340, 34);
            this.txtUsername.TabIndex = 4;
            this.txtUsername.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular);
            this.lblPassword.Location = new System.Drawing.Point(40, 198);
            this.lblPassword.Size = new System.Drawing.Size(340, 30);
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "كلمة المرور";
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(22, 49, 78);
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPassword.Location = new System.Drawing.Point(40, 234);
            this.txtPassword.Size = new System.Drawing.Size(340, 34);
            this.txtPassword.TabIndex = 6;
            this.txtPassword.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular);
            this.txtPassword.UseSystemPasswordChar = true;
            this.btnLogin.Location = new System.Drawing.Point(40, 310);
            this.btnLogin.Size = new System.Drawing.Size(340, 44);
            this.btnLogin.TabIndex = 7;
            this.btnLogin.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Text = "تسجيل الدخول";
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(0, 119, 112);
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.UseVisualStyleBackColor = false;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(242, 246, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ClientSize = new System.Drawing.Size(540, 488);
            this.Name = "LoginForm";
            this.Text = "تسجيل الدخول";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.pnlLogin);
            this.pnlLogin.Controls.Add(this.pnlAccent);
            this.pnlLogin.Controls.Add(this.lblTitle);
            this.pnlLogin.Controls.Add(this.lblUsername);
            this.pnlLogin.Controls.Add(this.txtUsername);
            this.pnlLogin.Controls.Add(this.lblPassword);
            this.pnlLogin.Controls.Add(this.txtPassword);
            this.pnlLogin.Controls.Add(this.btnLogin);
            this.pnlAccent.ResumeLayout(false);
            this.pnlAccent.PerformLayout();
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
    }
}
