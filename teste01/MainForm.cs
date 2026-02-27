/*
 * Created by SharpDevelop.
 * User: samua
 * Date: 23/02/2026
 * Time: 21:49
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
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		string idToken;
		string jsonBanco;
		
		int BuscarIdPorNome(string jsonBanco, string nomeProcurado)
		{
		    var usuarios = new JavaScriptSerializer()
		        .Deserialize<List<Dictionary<string, object>>>(jsonBanco);
		
		    for (int i = 0; i < usuarios.Count; i++)
		    {
		        if (usuarios[i] == null)
		            continue;
		
		        if (usuarios[i]["nome"].ToString() == nomeProcurado)
		            return Convert.ToInt32(usuarios[i]["id"]);
		    }
		
		    return -1;
		}
		
		public MainForm(
			bool contaCriada)
		{
			
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
			if(contaCriada)
			{
				lbl_Error.ForeColor = Color.Green;
				lbl_Error.Text = "Conta criada com sucesso.";
			}
			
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
			
			txt_User.AutoSize = false;
			txt_User.Height = 39;
			
			txt_Pass.AutoSize = false;
			txt_Pass.Height = 39;
			txt_Pass.UseSystemPasswordChar = true;
			txt_Pass.PasswordChar = '•';
			
		}
		void Txt_UserTextChanged(object sender, EventArgs e)
		{
			lbl_Error.Text = "";
			
			if(txt_User.Text != "" && txt_Pass.Text != "")
			{
				btn_Login.Enabled = true;
			}
			else
			{
				btn_Login.Enabled = false;
			}
		}
		void Txt_PassTextChanged(object sender, EventArgs e)
		{
			lbl_Error.Text = "";
			
			if(txt_User.Text != "" && txt_Pass.Text != "")
			{
				btn_Login.Enabled = true;
			}
			else
			{
				btn_Login.Enabled = false;
			}
		}
		void Btn_LoginClick(object sender, EventArgs e)
		{
			string tentativa_nome = txt_User.Text.ToLower();
			string tentativa_senha = txt_Pass.Text;
			
			var usuarios = new JavaScriptSerializer().Deserialize<List<Dictionary<string, object>>>(jsonBanco);
			
			foreach (var usuario in usuarios)
			{
			    if (usuario == null)
			        continue;
			
			    if (usuario["nome"].ToString() == tentativa_nome)
			    {
			        int id_Find = Convert.ToInt32(usuario["id"]);
			        string nome_Find = usuario["nome"].ToString();
			        string cpf_Find = usuario["cpf"].ToString();
			        string email_Find = usuario["email"].ToString();
			        string senha_Find = usuario["senha"].ToString();
			        
			        if(senha_Find == tentativa_senha)
			        {
			        	task_Form janela = new task_Form(id_Find, nome_Find, cpf_Find, email_Find, senha_Find);
			        	janela.Show();
			        	this.Hide();
			        }
			        else
			        {
			        	lbl_Error.Text = "Usuário ou senha incorreto.";
			        }
			        
			        return;
			    }
			    else
			    {
			    	lbl_Error.Text = "Usuário ou senha incorreto.";
			    }
			}
			
			lbl_Error.Text = "Usuário ou senha incorretos.";
			
		}
		void Btn_ExitClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
		void LblSignInLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			string tentativa_nome = txt_User.Text;
			string tentativa_senha = txt_Pass.Text;
			
			sigin_Form janela_Sigin = new sigin_Form(tentativa_nome, tentativa_senha);
			janela_Sigin.Show();
			this.Hide();
		}
		void Lbl_ErrorClick(object sender, EventArgs e)
		{
	
		}
		void Lbl_LoginClick(object sender, EventArgs e)
		{
	
		}
	}
}
