/*
 * Created by SharpDevelop.
 * User: 1068153
 * Date: 24/02/2026
 * Time: 13:47
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;

namespace teste01
{
	/// <summary>
	/// Description of Form1.
	/// </summary>
	public partial class task_Form : Form
	{
		int id;
    	string nome;
    	string cpf;
    	string email;
    	string senha;
    	
    	public task_Form(int idRecebido,
    	                 string nomeRecebido,
    	                 string cpfRecebido,
    	                 string emailRecebido,
    	                 string senhaRecebido)
    	{
    		//
    		// The InitializeComponent() call is required for Windows Forms designer support.
    		//
    		InitializeComponent();
    		
    		//
    		// TODO: Add constructor code after the InitializeComponent() call.
    		//
    		
    		id = idRecebido;
    		nome = nomeRecebido;
    		cpf = cpfRecebido;
    		email = emailRecebido;
    		senha = senhaRecebido;
    			
    		
    		lbl_NomeUsuario.Text = "Nome: "+nome+"\nCPF: "+cpf+"\nEmail: "+email;
    	}
		void Task_FormLoad(object sender, EventArgs e)
		{
	
		}
		void Btn_ExitClick(object sender, EventArgs e)
		{	
			MainForm janela = new MainForm(false);
			janela.Show();
			this.Hide();
		}
	}
}
