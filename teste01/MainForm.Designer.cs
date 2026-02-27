/*
 * Created by SharpDevelop.
 * User: samua
 * Date: 23/02/2026
 * Time: 21:49
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace teste01
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Button btn_Login;
		private System.Windows.Forms.Label lbl_User;
		private System.Windows.Forms.TextBox txt_User;
		private System.Windows.Forms.TextBox txt_Pass;
		private System.Windows.Forms.Label lbl_Pass;
		private System.Windows.Forms.Label lbl_Error;
		private System.Windows.Forms.Label lbl_Login;
		private System.Windows.Forms.Button btn_Exit;
		private System.Windows.Forms.LinkLabel lblSigin;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.btn_Login = new System.Windows.Forms.Button();
			this.lblSigin = new System.Windows.Forms.LinkLabel();
			this.lbl_User = new System.Windows.Forms.Label();
			this.txt_User = new System.Windows.Forms.TextBox();
			this.txt_Pass = new System.Windows.Forms.TextBox();
			this.lbl_Pass = new System.Windows.Forms.Label();
			this.lbl_Error = new System.Windows.Forms.Label();
			this.lbl_Login = new System.Windows.Forms.Label();
			this.btn_Exit = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// btn_Login
			// 
			this.btn_Login.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btn_Login.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btn_Login.Enabled = false;
			this.btn_Login.Location = new System.Drawing.Point(474, 344);
			this.btn_Login.Name = "btn_Login";
			this.btn_Login.Size = new System.Drawing.Size(213, 45);
			this.btn_Login.TabIndex = 0;
			this.btn_Login.Text = "LOGIN";
			this.btn_Login.UseVisualStyleBackColor = true;
			this.btn_Login.Click += new System.EventHandler(this.Btn_LoginClick);
			// 
			// lblSigin
			// 
			this.lblSigin.ActiveLinkColor = System.Drawing.Color.Silver;
			this.lblSigin.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lblSigin.LinkColor = System.Drawing.Color.Black;
			this.lblSigin.Location = new System.Drawing.Point(474, 392);
			this.lblSigin.Name = "lblSigin";
			this.lblSigin.Size = new System.Drawing.Size(114, 23);
			this.lblSigin.TabIndex = 1;
			this.lblSigin.TabStop = true;
			this.lblSigin.Text = "Criar conta.";
			this.lblSigin.VisitedLinkColor = System.Drawing.Color.Black;
			this.lblSigin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LblSignInLinkClicked);
			// 
			// lbl_User
			// 
			this.lbl_User.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lbl_User.Location = new System.Drawing.Point(474, 181);
			this.lbl_User.Name = "lbl_User";
			this.lbl_User.Size = new System.Drawing.Size(100, 23);
			this.lbl_User.TabIndex = 2;
			this.lbl_User.Text = "USER";
			this.lbl_User.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			// 
			// txt_User
			// 
			this.txt_User.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txt_User.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txt_User.Location = new System.Drawing.Point(474, 207);
			this.txt_User.Name = "txt_User";
			this.txt_User.Size = new System.Drawing.Size(213, 27);
			this.txt_User.TabIndex = 3;
			this.txt_User.TextChanged += new System.EventHandler(this.Txt_UserTextChanged);
			// 
			// txt_Pass
			// 
			this.txt_Pass.AcceptsReturn = true;
			this.txt_Pass.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txt_Pass.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txt_Pass.Location = new System.Drawing.Point(474, 273);
			this.txt_Pass.Name = "txt_Pass";
			this.txt_Pass.Size = new System.Drawing.Size(213, 24);
			this.txt_Pass.TabIndex = 4;
			this.txt_Pass.UseSystemPasswordChar = true;
			this.txt_Pass.TextChanged += new System.EventHandler(this.Txt_PassTextChanged);
			// 
			// lbl_Pass
			// 
			this.lbl_Pass.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lbl_Pass.Location = new System.Drawing.Point(474, 247);
			this.lbl_Pass.Name = "lbl_Pass";
			this.lbl_Pass.Size = new System.Drawing.Size(100, 23);
			this.lbl_Pass.TabIndex = 5;
			this.lbl_Pass.Text = "PASSWORD";
			this.lbl_Pass.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			// 
			// lbl_Error
			// 
			this.lbl_Error.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lbl_Error.ForeColor = System.Drawing.Color.DarkRed;
			this.lbl_Error.Location = new System.Drawing.Point(474, 313);
			this.lbl_Error.Name = "lbl_Error";
			this.lbl_Error.Size = new System.Drawing.Size(213, 23);
			this.lbl_Error.TabIndex = 6;
			this.lbl_Error.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lbl_Error.Click += new System.EventHandler(this.Lbl_ErrorClick);
			// 
			// lbl_Login
			// 
			this.lbl_Login.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.lbl_Login.BackColor = System.Drawing.Color.Transparent;
			this.lbl_Login.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
			this.lbl_Login.Location = new System.Drawing.Point(533, 40);
			this.lbl_Login.Name = "lbl_Login";
			this.lbl_Login.Size = new System.Drawing.Size(96, 36);
			this.lbl_Login.TabIndex = 7;
			this.lbl_Login.Text = "LOGIN";
			this.lbl_Login.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lbl_Login.Click += new System.EventHandler(this.Lbl_LoginClick);
			// 
			// btn_Exit
			// 
			this.btn_Exit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btn_Exit.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btn_Exit.Image = ((System.Drawing.Image)(resources.GetObject("btn_Exit.Image")));
			this.btn_Exit.Location = new System.Drawing.Point(1098, 542);
			this.btn_Exit.Name = "btn_Exit";
			this.btn_Exit.Size = new System.Drawing.Size(52, 45);
			this.btn_Exit.TabIndex = 8;
			this.btn_Exit.UseVisualStyleBackColor = true;
			this.btn_Exit.Click += new System.EventHandler(this.Btn_ExitClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			this.ClientSize = new System.Drawing.Size(1162, 599);
			this.Controls.Add(this.btn_Exit);
			this.Controls.Add(this.lbl_Login);
			this.Controls.Add(this.lbl_Error);
			this.Controls.Add(this.lbl_Pass);
			this.Controls.Add(this.txt_Pass);
			this.Controls.Add(this.txt_User);
			this.Controls.Add(this.lbl_User);
			this.Controls.Add(this.lblSigin);
			this.Controls.Add(this.btn_Login);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Steam";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
