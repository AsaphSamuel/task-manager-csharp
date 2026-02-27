/*
 * Created by SharpDevelop.
 * User: 1068153
 * Date: 24/02/2026
 * Time: 13:47
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace teste01
{
	partial class task_Form
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lbl_NomeUsuario;
		private System.Windows.Forms.Button btn_Exit;
		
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(task_Form));
			this.lbl_NomeUsuario = new System.Windows.Forms.Label();
			this.btn_Exit = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lbl_NomeUsuario
			// 
			this.lbl_NomeUsuario.Location = new System.Drawing.Point(12, 9);
			this.lbl_NomeUsuario.Name = "lbl_NomeUsuario";
			this.lbl_NomeUsuario.Size = new System.Drawing.Size(193, 102);
			this.lbl_NomeUsuario.TabIndex = 0;
			// 
			// btn_Exit
			// 
			this.btn_Exit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.btn_Exit.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btn_Exit.Image = ((System.Drawing.Image)(resources.GetObject("btn_Exit.Image")));
			this.btn_Exit.Location = new System.Drawing.Point(605, 12);
			this.btn_Exit.Name = "btn_Exit";
			this.btn_Exit.Size = new System.Drawing.Size(52, 45);
			this.btn_Exit.TabIndex = 9;
			this.btn_Exit.UseVisualStyleBackColor = true;
			this.btn_Exit.Click += new System.EventHandler(this.Btn_ExitClick);
			// 
			// task_Form
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(669, 512);
			this.Controls.Add(this.btn_Exit);
			this.Controls.Add(this.lbl_NomeUsuario);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "task_Form";
			this.Text = "Steam";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Load += new System.EventHandler(this.Task_FormLoad);
			this.ResumeLayout(false);

		}
	}
}
