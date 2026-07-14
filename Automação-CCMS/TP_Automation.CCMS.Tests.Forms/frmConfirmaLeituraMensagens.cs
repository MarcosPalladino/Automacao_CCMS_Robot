using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TP_Automation.CCMS.Tests;
using TP_Automation.CCMS.Robots.Interface;
using TP_Automation.CCMS.Robots.Model;
using TP_Automation.CCMS.Robots.Result;

namespace TP_Automation.CCMS.Tests.Forms
{
	public class frmConfirmaLeituraMensagens : Form
	{
		private const int DefaultMessageCheckIntervalMinutes = 5;

		private List<Mensagem> Mensagens = new List<Mensagem>();

		private bool executando;

		private readonly CredentialStore credentialStore = new CredentialStore();

		private IContainer components = null;

		private Label lblUsuario;

		private Label lblSenha;

		private TextBox txtUsuario;

		private TextBox txtSenha;

		private Button btnExecutar;

		private CheckBox chkConfirmarLeitura;

		private DataGridView dgvMensagens;

		private GroupBox grpControles;

		private GroupBox grpMensagens;

		private GroupBox grmConteudo;

		private TextBox txtConteudo;

		private StatusStrip sttStatus;

		private Timer tmrUpdate;

		private ToolStripStatusLabel lblStatus;

		public frmConfirmaLeituraMensagens()
		{
			InitializeComponent();
			ConfigurarIntervaloChecagemMensagens();
			CarregarCredenciais();
			this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
			this.FormClosing += frmConfirmaLeituraMensagens_FormClosing;
		}

		private void ConfigurarIntervaloChecagemMensagens()
		{
			int intervaloMinutos;
			if (!int.TryParse(ConfigurationManager.AppSettings["CCMS.MessageCheckIntervalMinutes"], out intervaloMinutos) || intervaloMinutos <= 0)
			{
				intervaloMinutos = DefaultMessageCheckIntervalMinutes;
			}

			tmrUpdate.Interval = intervaloMinutos * 60 * 1000;
		}

		private void CarregarCredenciais()
		{
			SavedCredentials credentials = credentialStore.Load();
			txtUsuario.Text = credentials.User;
			txtSenha.Text = credentials.Pass;
		}

		private void frmConfirmaLeituraMensagens_FormClosing(object sender, FormClosingEventArgs e)
		{
			credentialStore.Save(txtUsuario.Text, txtSenha.Text);
		}

		private async void btnExecutar_Click(object sender, EventArgs e)
		{
			await ExecutarAutomacaoAsync();
		}

		private async Task ExecutarAutomacaoAsync()
		{
			if (executando)
			{
				return;
			}

			AtualizaStatus("Iniciando processo");
			if (ValidaCampos())
			{
				AtualizaStatus("Necessario preencher todos os campos");
				return;
			}

			string usuario = txtUsuario.Text;
			string senha = txtSenha.Text;
			bool confirmarLeitura = chkConfirmarLeitura.Checked;

			try
			{
				executando = true;
				btnExecutar.Enabled = false;
				AtualizaStatus("Executando a automacao...");

				CapturaMensagensResult capturaMensagensResult = await Task.Run(() => new CapturaMensagensInterface().CapturaMensagens(usuario, senha, confirmarLeitura));
				if (!capturaMensagensResult.ProcessOk)
				{
					AtualizaStatus("Falha ao executar a automacao: " + (capturaMensagensResult.Msg ?? capturaMensagensResult.MsgCatch));
					return;
				}

				if (capturaMensagensResult.Mensagens == null || capturaMensagensResult.Mensagens.Count == 0)
				{
					AtualizaStatus("Nao foi localizada nenhuma mensagem");
					return;
				}

				AtualizaStatus("Preenchendo os resultados...");
				Mensagens = capturaMensagensResult.Mensagens;
				PreencherGridMensagens(Mensagens);
				AtualizaStatus("Processo finalizado com sucesso");
			}
			catch (Exception ex)
			{
				AtualizaStatus("Falha ao executar a automacao: " + ex.Message);
			}
			finally
			{
				btnExecutar.Enabled = true;
				executando = false;
			}
		}

		private bool ValidaCampos()
		{
			return string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtSenha.Text);
		}

		private void PreencherGridMensagens(List<Mensagem> mensagens)
		{
			dgvMensagens.Columns.Clear();
			DataTable dataTable = new DataTable();
			DataColumn column = new DataColumn("ID");
			DataColumn column2 = new DataColumn("Data");
			DataColumn column3 = new DataColumn("Assunto");
			dataTable.Columns.Add(column);
			dataTable.Columns.Add(column2);
			dataTable.Columns.Add(column3);

			foreach (Mensagem mensagem in mensagens)
			{
				DataRow row = dataTable.NewRow();
				row[column] = mensagem.Ident ?? string.Empty;
				row[column2] = mensagem.Data.ToString("dd/MM/yyyy HH:mm:ss");
				row[column3] = mensagem.Titulo ?? string.Empty;
				dataTable.Rows.Add(row);
			}

			dgvMensagens.DataSource = dataTable;
			dgvMensagens.AutoResizeColumns();
			dgvMensagens.Refresh();
		}

		private void dgvMensagens_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				string ident = dgvMensagens.Rows[e.RowIndex].Cells[0].Value?.ToString();
				Mensagem mensagem = Mensagens.FirstOrDefault(x => string.Equals(x.Ident, ident, StringComparison.Ordinal));
				if (mensagem != null)
				{
					txtConteudo.Text = (mensagem.Conteudo ?? string.Empty).Replace("\r\n", Environment.NewLine).Replace("\t", "    ");
				}
			}
		}

		private void AtualizaStatus(string texto)
		{
			lblStatus.Text = DateTime.Now.ToString("HH:mm") + " - " + texto;
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}

			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.lblUsuario = new System.Windows.Forms.Label();
			this.lblSenha = new System.Windows.Forms.Label();
			this.txtUsuario = new System.Windows.Forms.TextBox();
			this.txtSenha = new System.Windows.Forms.TextBox();
			this.btnExecutar = new System.Windows.Forms.Button();
			this.chkConfirmarLeitura = new System.Windows.Forms.CheckBox();
			this.dgvMensagens = new System.Windows.Forms.DataGridView();
			this.grpControles = new System.Windows.Forms.GroupBox();
			this.grpMensagens = new System.Windows.Forms.GroupBox();
			this.grmConteudo = new System.Windows.Forms.GroupBox();
			this.sttStatus = new System.Windows.Forms.StatusStrip();
			this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
			this.txtConteudo = new System.Windows.Forms.TextBox();
			this.tmrUpdate = new System.Windows.Forms.Timer(this.components);
			((System.ComponentModel.ISupportInitialize)(this.dgvMensagens)).BeginInit();
			this.grpControles.SuspendLayout();
			this.grpMensagens.SuspendLayout();
			this.grmConteudo.SuspendLayout();
			this.sttStatus.SuspendLayout();
			this.SuspendLayout();
			//
			// lblUsuario
			//
			this.lblUsuario.AutoSize = true;
			this.lblUsuario.Location = new System.Drawing.Point(15, 22);
			this.lblUsuario.Name = "lblUsuario";
			this.lblUsuario.Size = new System.Drawing.Size(46, 13);
			this.lblUsuario.TabIndex = 0;
			this.lblUsuario.Text = "Usuario:";
			//
			// lblSenha
			//
			this.lblSenha.AutoSize = true;
			this.lblSenha.Location = new System.Drawing.Point(15, 45);
			this.lblSenha.Name = "lblSenha";
			this.lblSenha.Size = new System.Drawing.Size(41, 13);
			this.lblSenha.TabIndex = 1;
			this.lblSenha.Text = "Senha:";
			//
			// txtUsuario
			//
			this.txtUsuario.Location = new System.Drawing.Point(67, 19);
			this.txtUsuario.Name = "txtUsuario";
			this.txtUsuario.Size = new System.Drawing.Size(162, 20);
			this.txtUsuario.TabIndex = 2;
			//
			// txtSenha
			//
			this.txtSenha.Location = new System.Drawing.Point(67, 42);
			this.txtSenha.Name = "txtSenha";
			this.txtSenha.PasswordChar = '*';
			this.txtSenha.Size = new System.Drawing.Size(162, 20);
			this.txtSenha.TabIndex = 3;
			//
			// btnExecutar
			//
			this.btnExecutar.Location = new System.Drawing.Point(235, 19);
			this.btnExecutar.Name = "btnExecutar";
			this.btnExecutar.Size = new System.Drawing.Size(87, 43);
			this.btnExecutar.TabIndex = 4;
			this.btnExecutar.Text = "Executar";
			this.btnExecutar.UseVisualStyleBackColor = true;
			this.btnExecutar.Click += new System.EventHandler(this.btnExecutar_Click);
			//
			// chkConfirmarLeitura
			//
			this.chkConfirmarLeitura.AutoSize = true;
			this.chkConfirmarLeitura.Location = new System.Drawing.Point(67, 68);
			this.chkConfirmarLeitura.Name = "chkConfirmarLeitura";
			this.chkConfirmarLeitura.Size = new System.Drawing.Size(101, 17);
			this.chkConfirmarLeitura.TabIndex = 5;
			this.chkConfirmarLeitura.Text = "Confirmar leitura";
			this.chkConfirmarLeitura.UseVisualStyleBackColor = true;
			//
			// dgvMensagens
			//
			this.dgvMensagens.AllowUserToAddRows = false;
			this.dgvMensagens.AllowUserToDeleteRows = false;
			this.dgvMensagens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvMensagens.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvMensagens.Location = new System.Drawing.Point(3, 16);
			this.dgvMensagens.Name = "dgvMensagens";
			this.dgvMensagens.ReadOnly = true;
			this.dgvMensagens.Size = new System.Drawing.Size(629, 104);
			this.dgvMensagens.TabIndex = 6;
			this.dgvMensagens.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMensagens_CellClick);
			//
			// grpControles
			//
			this.grpControles.Controls.Add(this.txtUsuario);
			this.grpControles.Controls.Add(this.lblUsuario);
			this.grpControles.Controls.Add(this.chkConfirmarLeitura);
			this.grpControles.Controls.Add(this.lblSenha);
			this.grpControles.Controls.Add(this.btnExecutar);
			this.grpControles.Controls.Add(this.txtSenha);
			this.grpControles.Dock = System.Windows.Forms.DockStyle.Top;
			this.grpControles.Location = new System.Drawing.Point(0, 0);
			this.grpControles.Name = "grpControles";
			this.grpControles.Size = new System.Drawing.Size(635, 94);
			this.grpControles.TabIndex = 7;
			this.grpControles.TabStop = false;
			this.grpControles.Text = "Controles";
			//
			// grpMensagens
			//
			this.grpMensagens.Controls.Add(this.dgvMensagens);
			this.grpMensagens.Dock = System.Windows.Forms.DockStyle.Top;
			this.grpMensagens.Location = new System.Drawing.Point(0, 94);
			this.grpMensagens.Name = "grpMensagens";
			this.grpMensagens.Size = new System.Drawing.Size(635, 123);
			this.grpMensagens.TabIndex = 8;
			this.grpMensagens.TabStop = false;
			this.grpMensagens.Text = "Mensagens";
			//
			// grmConteudo
			//
			this.grmConteudo.Controls.Add(this.sttStatus);
			this.grmConteudo.Controls.Add(this.txtConteudo);
			this.grmConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
			this.grmConteudo.Location = new System.Drawing.Point(0, 217);
			this.grmConteudo.Name = "grmConteudo";
			this.grmConteudo.Size = new System.Drawing.Size(635, 206);
			this.grmConteudo.TabIndex = 9;
			this.grmConteudo.TabStop = false;
			this.grmConteudo.Text = "Conteudo";
			//
			// sttStatus
			//
			this.sttStatus.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.lblStatus});
			this.sttStatus.Location = new System.Drawing.Point(3, 181);
			this.sttStatus.Name = "sttStatus";
			this.sttStatus.Size = new System.Drawing.Size(629, 22);
			this.sttStatus.TabIndex = 1;
			this.sttStatus.Text = "statusStrip1";
			//
			// lblStatus
			//
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Size = new System.Drawing.Size(0, 17);
			//
			// txtConteudo
			//
			this.txtConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtConteudo.Enabled = false;
			this.txtConteudo.Location = new System.Drawing.Point(3, 16);
			this.txtConteudo.Multiline = true;
			this.txtConteudo.Name = "txtConteudo";
			this.txtConteudo.Size = new System.Drawing.Size(629, 187);
			this.txtConteudo.TabIndex = 0;
			//
			// tmrUpdate
			//
			this.tmrUpdate.Enabled = true;
			this.tmrUpdate.Interval = 300000;
			this.tmrUpdate.Tick += new System.EventHandler(this.tmrUpdate_Tick);
			//
			// frmConfirmaLeituraMensagens
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(635, 423);
			this.Controls.Add(this.grmConteudo);
			this.Controls.Add(this.grpMensagens);
			this.Controls.Add(this.grpControles);
			this.Name = "frmConfirmaLeituraMensagens";
			this.Text = "Mensagens CCMS";
			((System.ComponentModel.ISupportInitialize)(this.dgvMensagens)).EndInit();
			this.grpControles.ResumeLayout(false);
			this.grpControles.PerformLayout();
			this.grpMensagens.ResumeLayout(false);
			this.grmConteudo.ResumeLayout(false);
			this.grmConteudo.PerformLayout();
			this.sttStatus.ResumeLayout(false);
			this.sttStatus.PerformLayout();
			this.ResumeLayout(false);
		}

		private void tmrUpdate_Tick(object sender, EventArgs e)
		{
			btnExecutar_Click(null, EventArgs.Empty);
		}
	}
}
