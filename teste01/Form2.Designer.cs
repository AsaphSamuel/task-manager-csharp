/*
 * Created by SharpDevelop.
 * User: 1068153
 * Date: 24/02/2026
 * Time: 16:22
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace teste01
{
	partial class sigin_Form
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Button btn_Exit;
		private System.Windows.Forms.Label lbl_Sigin;
		private System.Windows.Forms.Label lbl_Error;
		private System.Windows.Forms.Label lbl_Cpf;
		private System.Windows.Forms.TextBox txt_User;
		private System.Windows.Forms.Label lbl_User;
		private System.Windows.Forms.Button btn_Sigin;
		private System.Windows.Forms.Label lbl_Email;
		private System.Windows.Forms.TextBox txt_Email;
		private System.Windows.Forms.TextBox txt_Pass;
		private System.Windows.Forms.Label lbl_Pass;
		private System.Windows.Forms.MaskedTextBox txt_Cpf;
		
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sigin_Form));
			this.btn_Exit = new System.Windows.Forms.Button();
			this.lbl_Sigin = new System.Windows.Forms.Label();
			this.lbl_Error = new System.Windows.Forms.Label();
			this.lbl_Cpf = new System.Windows.Forms.Label();
			this.txt_User = new System.Windows.Forms.TextBox();
			this.lbl_User = new System.Windows.Forms.Label();
			this.btn_Sigin = new System.Windows.Forms.Button();
			this.lbl_Email = new System.Windows.Forms.Label();
			this.txt_Email = new System.Windows.Forms.TextBox();
			this.txt_Pass = new System.Windows.Forms.TextBox();
			this.lbl_Pass = new System.Windows.Forms.Label();
			this.txt_Cpf = new System.Windows.Forms.MaskedTextBox();
			this.SuspendLayout();
			// 
			// btn_Exit
			// 
			this.btn_Exit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btn_Exit.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btn_Exit.Image = ((System.Drawing.Image)(resources.GetObject("btn_Exit.Image")));
			this.btn_Exit.Location = new System.Drawing.Point(1019, 535);
			this.btn_Exit.Name = "btn_Exit";
			this.btn_Exit.Size = new System.Drawing.Size(52, 45);
			this.btn_Exit.TabIndex = 10;
			this.btn_Exit.UseVisualStyleBackColor = true;
			this.btn_Exit.Click += new System.EventHandler(this.Btn_ExitClick);
			// 
			// lbl_Sigin
			// 
			this.lbl_Sigin.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.lbl_Sigin.BackColor = System.Drawing.Color.Transparent;
			this.lbl_Sigin.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
			this.lbl_Sigin.Location = new System.Drawing.Point(435, 45);
			this.lbl_Sigin.Name = "lbl_Sigin";
			this.lbl_Sigin.Size = new System.Drawing.Size(213, 36);
			this.lbl_Sigin.TabIndex = 17;
			this.lbl_Sigin.Text = "SIGIN";
			this.lbl_Sigin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lbl_Error
			// 
			this.lbl_Error.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lbl_Error.BackColor = System.Drawing.Color.Transparent;
			this.lbl_Error.ForeColor = System.Drawing.Color.DarkRed;
			this.lbl_Error.Location = new System.Drawing.Point(435, 400);
			this.lbl_Error.Name = "lbl_Error";
			this.lbl_Error.Size = new System.Drawing.Size(213, 47);
			this.lbl_Error.TabIndex = 16;
			this.lbl_Error.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lbl_Cpf
			// 
			this.lbl_Cpf.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lbl_Cpf.BackColor = System.Drawing.Color.Transparent;
			this.lbl_Cpf.Location = new System.Drawing.Point(435, 186);
			this.lbl_Cpf.Name = "lbl_Cpf";
			this.lbl_Cpf.Size = new System.Drawing.Size(100, 23);
			this.lbl_Cpf.TabIndex = 15;
			this.lbl_Cpf.Text = "CPF";
			this.lbl_Cpf.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			// 
			// txt_User
			// 
			this.txt_User.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txt_User.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
			this.txt_User.ForeColor = System.Drawing.SystemColors.ControlText;
			this.txt_User.Location = new System.Drawing.Point(435, 146);
			this.txt_User.MaxLength = 20;
			this.txt_User.Name = "txt_User";
			this.txt_User.Size = new System.Drawing.Size(213, 24);
			this.txt_User.TabIndex = 1;
			this.txt_User.TextChanged += new System.EventHandler(this.Txt_UserTextChanged);
			// 
			// lbl_User
			// 
			this.lbl_User.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lbl_User.BackColor = System.Drawing.Color.Transparent;
			this.lbl_User.ForeColor = System.Drawing.SystemColors.ControlText;
			this.lbl_User.Location = new System.Drawing.Point(435, 107);
			this.lbl_User.Name = "lbl_User";
			this.lbl_User.Size = new System.Drawing.Size(213, 36);
			this.lbl_User.TabIndex = 12;
			this.lbl_User.Text = "USER";
			this.lbl_User.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			// 
			// btn_Sigin
			// 
			this.btn_Sigin.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btn_Sigin.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btn_Sigin.Enabled = false;
			this.btn_Sigin.Location = new System.Drawing.Point(435, 450);
			this.btn_Sigin.Name = "btn_Sigin";
			this.btn_Sigin.Size = new System.Drawing.Size(213, 45);
			this.btn_Sigin.TabIndex = 5;
			this.btn_Sigin.Text = "SIGIN";
			this.btn_Sigin.UseVisualStyleBackColor = true;
			this.btn_Sigin.Click += new System.EventHandler(this.Btn_SiginClick);
			// 
			// lbl_Email
			// 
			this.lbl_Email.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lbl_Email.BackColor = System.Drawing.Color.Transparent;
			this.lbl_Email.Location = new System.Drawing.Point(435, 252);
			this.lbl_Email.Name = "lbl_Email";
			this.lbl_Email.Size = new System.Drawing.Size(213, 23);
			this.lbl_Email.TabIndex = 12;
			this.lbl_Email.Text = "EMAIL";
			this.lbl_Email.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			// 
			// txt_Email
			// 
			this.txt_Email.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txt_Email.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
			this.txt_Email.Location = new System.Drawing.Point(435, 278);
			this.txt_Email.MaxLength = 45;
			this.txt_Email.Name = "txt_Email";
			this.txt_Email.Size = new System.Drawing.Size(213, 24);
			this.txt_Email.TabIndex = 3;
			this.txt_Email.TextChanged += new System.EventHandler(this.Txt_EmailTextChanged);
			// 
			// txt_Pass
			// 
			this.txt_Pass.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txt_Pass.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
			this.txt_Pass.Location = new System.Drawing.Point(435, 347);
			this.txt_Pass.MaxLength = 15;
			this.txt_Pass.Name = "txt_Pass";
			this.txt_Pass.Size = new System.Drawing.Size(213, 24);
			this.txt_Pass.TabIndex = 4;
			this.txt_Pass.UseSystemPasswordChar = true;
			this.txt_Pass.TextChanged += new System.EventHandler(this.Txt_PassTextChanged);
			// 
			// lbl_Pass
			// 
			this.lbl_Pass.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lbl_Pass.BackColor = System.Drawing.Color.Transparent;
			this.lbl_Pass.Location = new System.Drawing.Point(435, 318);
			this.lbl_Pass.Name = "lbl_Pass";
			this.lbl_Pass.Size = new System.Drawing.Size(213, 26);
			this.lbl_Pass.TabIndex = 15;
			this.lbl_Pass.Text = "PASSWORD";
			this.lbl_Pass.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			// 
			// txt_Cpf
			// 
			this.txt_Cpf.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txt_Cpf.Location = new System.Drawing.Point(435, 212);
			this.txt_Cpf.Mask = "999.999.999-99";
			this.txt_Cpf.Name = "txt_Cpf";
			this.txt_Cpf.Size = new System.Drawing.Size(213, 20);
			this.txt_Cpf.TabIndex = 2;
			this.txt_Cpf.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.Txt_CpfMaskInputRejected);
			// 
			// sigin_Form
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			this.ClientSize = new System.Drawing.Size(1083, 592);
			this.Controls.Add(this.txt_Cpf);
			this.Controls.Add(this.lbl_Sigin);
			this.Controls.Add(this.lbl_Error);
			this.Controls.Add(this.lbl_Pass);
			this.Controls.Add(this.lbl_Cpf);
			this.Controls.Add(this.txt_Pass);
			this.Controls.Add(this.txt_Email);
			this.Controls.Add(this.lbl_Email);
			this.Controls.Add(this.txt_User);
			this.Controls.Add(this.lbl_User);
			this.Controls.Add(this.btn_Sigin);
			this.Controls.Add(this.btn_Exit);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "sigin_Form";
			this.Text = "Steam";
			this.TransparencyKey = System.Drawing.SystemColors.ActiveCaption;
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
