/*
 * Created by SharpDevelop.
 * User: 1068153
 * Date: 24/02/2026
 * Time: 16:22
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Web.Script.Serialization;
using System.Net;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace teste01
{
	/// <summary>
	/// Description of Form2.
	/// </summary>
	public partial class sigin_Form : Form
	{		
		string posNome;
		string posSenha;
		
		string jsonBanco;
		string idToken;
		
		bool enable_User = false;
		bool enable_Cpf = false;
		bool enable_Email = false;
		bool enable_Pass = false;
		
		bool Vazio(params TextBoxBase[] caixas)
		{
			foreach(TextBoxBase caixa in caixas)
			{				
				if(string.IsNullOrWhiteSpace(caixa.Text))
				{
					return true;
				}
			}
				return false;
			}
		public sigin_Form(
				string posNomeRecebio,
				string posSenhaRecebido)
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
			ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

		    string apiKey = "AIzaSyDkiOVI8z93DJj4_WUUi0Q_V2dYko5Xm2E";
		
		    // USUÁRIO FIXO DO APP (não é digitado)
		    string appEmail = "samu.riot08@gmail.com";
		    string appSenha = "iOpkl@2008A";
		
		    var loginData = new
		    {
		        email = appEmail,
		        password = appSenha,
		        returnSecureToken = true
		    };
		
		    string jsonLogin = new JavaScriptSerializer().Serialize(loginData);
		
		    try
		    {
		        string responseLogin;
		
		        using (WebClient authClient = new WebClient())
		        {
		            authClient.Headers[HttpRequestHeader.ContentType] = "application/json";
		
		            responseLogin = authClient.UploadString(
		                "https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key=" + apiKey,
		                "POST",
		                jsonLogin
		            );
		        }
		
		        var data = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(responseLogin);
		
		        idToken = data["idToken"].ToString();
		
		        string url = "https://cstaskmanager-asaph-default-rtdb.firebaseio.com/usuarios.json?auth=" + idToken;
		
		        using (WebClient dbClient = new WebClient())
		        {
		            jsonBanco = dbClient.DownloadString(url);
		        }
		        
		        string urlVerificar = "https://cstaskmanager-asaph-default-rtdb.firebaseio.com/usuarios/1.json?auth=" + idToken;
		        using (WebClient dbClient = new WebClient())
				{
				    string resposta = dbClient.DownloadString(urlVerificar);
				
				    // Se não existir, Firebase retorna "null"
				    if (resposta == "null")
				    {
				        string jsonAdmin = @"{
				            ""id"": 1,
				            ""nome"": ""admin"",
				            ""cpf"": ""admin"",
				            ""email"": ""admin"",
				            ""senha"": ""admin""
				        }";
				
				        string urlCriar = "https://cstaskmanager-asaph-default-rtdb.firebaseio.com/usuarios/1.json?auth=" + idToken;
				
				        dbClient.Headers[HttpRequestHeader.ContentType] = "application/json";
				        dbClient.UploadString(urlCriar, "PUT", jsonAdmin);
				    }
				}
		    }
		    catch (WebException ex)
		    {
		        MessageBox.Show("Erro ao acessar Firebase:\n\n" + ex.Message);
		    }
			
			txt_User.Leave += Txt_UserLeave;
			txt_Cpf.TextChanged += Txt_CpfTextChanged;
			txt_Cpf.Leave += Txt_CpfLeave;
			txt_Email.Leave += Txt_EmailLeave;
			txt_Pass.Leave += Txt_PassLeave;
			
			txt_User.AutoSize = false;
			txt_Cpf.AutoSize = false;
			txt_Email.AutoSize = false;
			txt_Pass.AutoSize = false;
			txt_User.Height = 39;
			txt_Cpf.Height = 39;
			txt_Email.Height = 39;
			txt_Pass.Height = 39;
			
			posNome = posNomeRecebio;
			posSenha = posSenhaRecebido;
			
			txt_User.Text = posNome;
			txt_Pass.Text = posSenha;
			
		}
		void Txt_UserTextChanged(object sender, EventArgs e)
		{
			if(Regex.IsMatch(txt_User.Text, @"^[a-zA-Z_.]{5,}$"))
			{
				lbl_User.ForeColor = SystemColors.ControlText;
				lbl_User.Text = "USER";
				
		   		enable_User = true;
			}
			else
			{
				lbl_User.ForeColor = Color.Red;
				lbl_User.Text = "O nome deve conter no mínimo 6 letras e não pode conter espaços";
				enable_User = false;
				btn_Sigin.Enabled = false;
			}
			if(enable_User && enable_Cpf && enable_Email && enable_Pass)
			{
				btn_Sigin.Enabled = true;
			}
		}
		void Txt_UserLeave(object sender, EventArgs e)
		{
			if(txt_User.Text.Length < 5)
			{
				lbl_User.ForeColor = Color.Red;
				lbl_User.Text = "Usuário Inválido (min. 6 letras)";
				enable_User = false;
			}
		}
		void Txt_CpfTextChanged(object sender, EventArgs e)
		{	
			if(txt_Cpf.MaskFull)
			{
				lbl_Cpf.ForeColor = SystemColors.ControlText;
				lbl_Cpf.Text = "CPF";
				
				enable_Cpf = true;
			}
			else
			{
				enable_Cpf = false;
				btn_Sigin.Enabled = false;
			}
			
			if(enable_User && enable_Cpf && enable_Email && enable_Pass)
			{
				btn_Sigin.Enabled = true;
			}
		}
		void Txt_CpfLeave(object sender, EventArgs e)
		{
			if(!txt_Cpf.MaskFull)
			{
				lbl_Cpf.ForeColor = Color.Red;
				lbl_Cpf.Text = "CPF Inválido";
				enable_Cpf = false;
			}
		}
		void Txt_EmailTextChanged(object sender, EventArgs e)
		{
			if(Regex.IsMatch(txt_Email.Text, @"^[0-9a-zA-Z._-]{5,}@[a-zA-Z]{3,}\.[a-zA-Z]{2,}$"))
			{
				lbl_Email.ForeColor = SystemColors.ControlText;
				lbl_Email.Text = "EMAIL";
				
				enable_Email = true;
			}
			else
			{
				enable_Email = false;
				btn_Sigin.Enabled = false;
			}
			
			if(enable_User && enable_Cpf && enable_Email && enable_Pass)
			{
				btn_Sigin.Enabled = true;
			}
		}
		void Txt_EmailLeave(object sender, EventArgs e)
		{
			if(!Regex.IsMatch(txt_Email.Text, @"^[0-9a-zA-Z._-]+@[a-zA-Z]{3,}\.[a-zA-Z]{2,}$"))
			{
				lbl_Email.ForeColor = Color.Red;
				lbl_Email.Text = "Digite um email válido";
				enable_Email = false;
			}
		}
		void Txt_PassTextChanged(object sender, EventArgs e)
		{
			if(Regex.IsMatch(txt_Pass.Text, @"^(?=.*[0-9])(?=.*[a-z])(?=.*[A-Z])(?=.*[-._@!#$%&*,]).+$"))
			{
				lbl_Pass.Text = "PASSWORD";
				lbl_Pass.ForeColor = SystemColors.ControlText;
				
				if(!Vazio(txt_Email, txt_Pass, txt_User) &&  txt_Cpf.MaskFull)
				{
				   	enable_Pass = true;
				}
				else
				{
					enable_Pass = false;
				}
			}
			else
			{
				lbl_Pass.Text = "A senha precisa conter: Letra maiúscula e minúscula, números e simbolos especiais.";
				lbl_Pass.ForeColor = Color.Red;
				enable_Pass = false;
				btn_Sigin.Enabled = false;
			}
			if(enable_User && enable_Cpf && enable_Email && enable_Pass)
			{
				btn_Sigin.Enabled = true;
			}
		}
		void Txt_PassLeave(object sender, EventArgs e)
		{
			if(!Regex.IsMatch(txt_Pass.Text, @"^(?=.*[0-9])(?=.*[a-z])(?=.*[A-Z])(?=.*[-._@!#$%&*,]).+$"))
			{
				lbl_Pass.Text = "A senha precisa conter: Letra maiúscula e minúscula, números e simbolos especiais.";
				lbl_Pass.ForeColor = Color.Red;
				enable_Pass = false;
			}
		}
		void Btn_SiginClick(object sender, EventArgs e)
		{
		    bool nomeExiste = false;
		    bool cpfOuEmailExiste = false;
		
		    string nome_New = txt_User.Text.Trim().ToLower();
		    string cpf_New = txt_Cpf.Text.Trim();
		    string email_New = txt_Email.Text.Trim().ToLower();
		    string senha_New = txt_Pass.Text.Trim();
		
		    var usuarios = new JavaScriptSerializer().Deserialize<List<Dictionary<string, object>>>(jsonBanco);
		
		    int id_Last = 0;
		
		    foreach (var usuario in usuarios)
		    {
		        if (usuario == null)
		            continue;
		
		        id_Last = Math.Max(id_Last, Convert.ToInt32(usuario["id"]));
		
		        string nomeBanco = usuario["nome"].ToString().Trim().ToLower();
		        string cpfBanco = usuario["cpf"].ToString();
		        string emailBanco = usuario["email"].ToString().Trim().ToLower();
		
		        if (nomeBanco == nome_New)
		        {
		            nomeExiste = true;
		            break; 
		        }
		
		        if (cpfBanco == cpf_New || emailBanco == email_New)
		        {
		            cpfOuEmailExiste = true;
		            break;
		        }
		    }
		
		    if (nomeExiste)
		    {
		        lbl_Error.ForeColor = Color.Red;
		        lbl_Error.Text = "Já existe um usuário com o nome " + txt_User.Text.Trim() + ".";
		    }
		
		    if (cpfOuEmailExiste)
		    {
		        lbl_Error.ForeColor = Color.Red;
		        lbl_Error.Text = "Já existe um usuário com esse CPF ou EMAIL.";
		    }
		    if(nomeExiste == false && cpfOuEmailExiste == false)
		    {
				string chaveUsuario = (id_Last + 1).ToString();
			    string urlCriar = "https://cstaskmanager-asaph-default-rtdb.firebaseio.com/usuarios/" + chaveUsuario + ".json?auth=" + idToken + "";
			
			    var newUser = new
			    {
			        id = id_Last + 1,
			        nome = nome_New,
			        cpf = cpf_New,
			        email = email_New,
			        senha = senha_New
			    };
			
			    string jsonNewUser = new JavaScriptSerializer().Serialize(newUser);
			
			    using (WebClient dbClient = new WebClient())
			    {
			        dbClient.Headers[HttpRequestHeader.ContentType] = "application/json";
			        dbClient.UploadString(urlCriar, "PUT", jsonNewUser);
			    }
			
			    lbl_Error.ForeColor = Color.LightGreen;
			    lbl_Error.Text = "Conta criada com sucesso.";
			    
			    bool contaCriada = true;
			    
			    MainForm janela_login = new MainForm(contaCriada);
			    janela_login.Show();
			    this.Hide();
		    }
		}
		void Btn_ExitClick(object sender, EventArgs e)
		{
			MainForm exit_janela = new MainForm(false);
			exit_janela.Show();
			this.Hide();
		}
		void Txt_CpfMaskInputRejected(object sender, MaskInputRejectedEventArgs e)
		{
	
		}
	}
}
