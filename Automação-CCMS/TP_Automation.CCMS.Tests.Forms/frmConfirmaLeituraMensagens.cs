using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Serilog;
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

		private DataTable tabelaMensagens;

		private bool executando;

		private int totalMensagens;

		private int processadas;

		private DateTime? ultimaExecucao;

		private DateTime proximaExecucao;

		private CancellationTokenSource ctsExecucao;

		private readonly CredentialStore credentialStore = new CredentialStore();

		private IContainer components = null;

		private Label lblUsuario;

		private Label lblSenha;

		private TextBox txtUsuario;

		private TextBox txtSenha;

		private Button btnExecutar;

		private Button btnCancelar;

		private CheckBox chkConfirmarLeitura;

		private DataGridView dgvMensagens;

		private GroupBox grpControles;

		private GroupBox grpMensagens;

		private GroupBox grmConteudo;

		private SplitContainer splConteudo;

		private TextBox txtConteudo;

		private StatusStrip sttStatus;

		private System.Windows.Forms.Timer tmrUpdate;

		private System.Windows.Forms.Timer tmrRetry;

		private ToolStripStatusLabel lblStatus;

		private ToolStripStatusLabel lblExecucoes;

		private ToolStripProgressBar prgProgresso;

		public frmConfirmaLeituraMensagens()
		{
			InitializeComponent();
			CriarTabelaMensagens();
			ConfigurarIntervaloChecagemMensagens();
			CarregarCredenciais();
			this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
			this.FormClosing += frmConfirmaLeituraMensagens_FormClosing;
			this.Load += frmConfirmaLeituraMensagens_Load;
			proximaExecucao = DateTime.Now.AddMilliseconds(tmrUpdate.Interval);
			AtualizarRotuloExecucoes();
		}

		private void CriarTabelaMensagens()
		{
			tabelaMensagens = new DataTable();
			tabelaMensagens.Columns.Add("ID", typeof(string));
			tabelaMensagens.Columns.Add("Data", typeof(DateTime));
			tabelaMensagens.Columns.Add("Assunto", typeof(string));
			tabelaMensagens.Columns.Add("Confirmação", typeof(string));
			tabelaMensagens.Columns.Add("Status", typeof(string));
			tabelaMensagens.DefaultView.Sort = "Data DESC";

			dgvMensagens.DataSource = tabelaMensagens;
			dgvMensagens.Columns["ID"].Width = 90;
			dgvMensagens.Columns["Data"].Width = 115;
			dgvMensagens.Columns["Data"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
			dgvMensagens.Columns["Assunto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			dgvMensagens.Columns["Confirmação"].Width = 100;
			dgvMensagens.Columns["Status"].Width = 90;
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

		private void frmConfirmaLeituraMensagens_Load(object sender, EventArgs e)
		{
			splConteudo.SplitterDistance = (int)(splConteudo.Height * 0.40);
		}

		private async void btnExecutar_Click(object sender, EventArgs e)
		{
			await ExecutarAutomacaoAsync();
		}

		private void btnCancelar_Click(object sender, EventArgs e)
		{
			if (executando && ctsExecucao != null && !ctsExecucao.IsCancellationRequested)
			{
				ctsExecucao.Cancel();
				AtualizaStatus("Cancelando ao final da mensagem atual...");
			}
		}

		private async Task ExecutarAutomacaoAsync(bool automatico = false, bool ehRetry = false)
		{
			if (executando)
			{
				return;
			}

			AtualizaStatus("Iniciando processo");
			if (ValidaCampos())
			{
				AtualizaStatus("Necessario preencher todos os campos");
				if (automatico)
				{
					Log.Warning("Execucao automatica abortada: credenciais nao preenchidas");
				}
				return;
			}

			string usuario = txtUsuario.Text;
			string senha = txtSenha.Text;
			bool confirmarLeitura = chkConfirmarLeitura.Checked;
			string origem = automatico ? (ehRetry ? "retry" : "timer") : "manual";
			Stopwatch cronometro = Stopwatch.StartNew();
			bool processoOk = false;
			bool cancelado = false;
			Log.Information("Execucao iniciada (origem: {Origem}, confirmarLeitura: {ConfirmarLeitura})", origem, confirmarLeitura);

			try
			{
				executando = true;
				btnExecutar.Enabled = false;
				btnCancelar.Enabled = true;
				ctsExecucao = new CancellationTokenSource();
				CancellationToken token = ctsExecucao.Token;
				totalMensagens = 0;
				processadas = 0;
				AtualizaStatus("Autenticando no CCMS...");

				IProgress<List<Mensagem>> progressoLista = new Progress<List<Mensagem>>(PreencherGridCabecalhos);
				IProgress<Mensagem> progressoMensagem = new Progress<Mensagem>(AtualizarMensagemProcessada);

				CapturaMensagensResult capturaMensagensResult = await Task.Run(() => new CapturaMensagensInterface().CapturaMensagens(
					usuario,
					senha,
					confirmarLeitura,
					lista => progressoLista.Report(lista),
					mensagem => progressoMensagem.Report(mensagem),
					token));

				processoOk = capturaMensagensResult.ProcessOk;
				cancelado = capturaMensagensResult.Cancelado;

				if (!capturaMensagensResult.ProcessOk)
				{
					AtualizaStatus("Falha ao executar a automacao: " + (capturaMensagensResult.Msg ?? capturaMensagensResult.MsgCatch));
					Log.Error("Falha ao executar a automacao: {Msg}{NovaLinha}{Detalhe}",
						capturaMensagensResult.Msg ?? capturaMensagensResult.MsgCatch,
						Environment.NewLine,
						capturaMensagensResult.ErroDetalhado ?? "sem detalhe");
					return;
				}

				if (capturaMensagensResult.Mensagens == null || capturaMensagensResult.Mensagens.Count == 0)
				{
					if (totalMensagens == 0)
					{
						AtualizaStatus(capturaMensagensResult.Cancelado ? "Processo cancelado pelo usuario" : "Nao foi localizada nenhuma mensagem");
					}
					else
					{
						AtualizaStatus("Processo cancelado pelo usuario");
					}
					return;
				}

				int erros = capturaMensagensResult.Mensagens.Count(x => !string.IsNullOrEmpty(x.ErroCaptura));
				if (capturaMensagensResult.Cancelado)
				{
					AtualizaStatus("Processo cancelado pelo usuario apos " + capturaMensagensResult.Mensagens.Count + " de " + totalMensagens + " mensagens");
				}
				else if (erros > 0)
				{
					AtualizaStatus("Processo finalizado com " + erros + " erro(s) em " + capturaMensagensResult.Mensagens.Count + " mensagens");
					Log.Warning("Detalhe dos erros por mensagem:{NovaLinha}{Detalhe}", Environment.NewLine, capturaMensagensResult.ErroDetalhado ?? "sem detalhe");
				}
				else
				{
					AtualizaStatus("Processo finalizado com sucesso - " + capturaMensagensResult.Mensagens.Count + " mensagens");
				}
			}
			catch (Exception ex)
			{
				AtualizaStatus("Falha ao executar a automacao: " + ex.Message);
				Log.Error(ex, "Excecao nao tratada na execucao da automacao");
			}
			finally
			{
				cronometro.Stop();
				Log.Information("Execucao finalizada (origem: {Origem}, sucesso: {Sucesso}, cancelada: {Cancelada}, duracao: {Duracao}s, mensagens: {Processadas}/{Total})",
					origem, processoOk, cancelado, (int)cronometro.Elapsed.TotalSeconds, processadas, totalMensagens);

				btnExecutar.Enabled = true;
				btnCancelar.Enabled = false;
				prgProgresso.Visible = false;
				if (ctsExecucao != null)
				{
					ctsExecucao.Dispose();
					ctsExecucao = null;
				}
				executando = false;
				ultimaExecucao = DateTime.Now;
				AtualizarRotuloExecucoes();

				if (!processoOk && !cancelado && automatico && !ehRetry)
				{
					Log.Warning("Execucao automatica falhou - nova tentativa em 30 segundos");
					AtualizaStatus("Falha na execucao automatica - nova tentativa em 30 segundos");
					tmrRetry.Start();
				}
			}
		}

		private bool ValidaCampos()
		{
			return string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtSenha.Text);
		}

		private void PreencherGridCabecalhos(List<Mensagem> mensagens)
		{
			Mensagens = new List<Mensagem>(mensagens ?? new List<Mensagem>());
			totalMensagens = Mensagens.Count;
			processadas = 0;

			tabelaMensagens.Rows.Clear();
			foreach (Mensagem mensagem in Mensagens)
			{
				tabelaMensagens.Rows.Add(
					mensagem.Ident ?? string.Empty,
					mensagem.Data,
					mensagem.Titulo ?? string.Empty,
					mensagem.NecessitaConfirmacaoDeLeitura ? "Requer leitura" : "-",
					"Pendente");
			}

			prgProgresso.Minimum = 0;
			prgProgresso.Maximum = Math.Max(totalMensagens, 1);
			prgProgresso.Value = 0;
			prgProgresso.Visible = totalMensagens > 0;
			AtualizaStatus("Login OK - " + totalMensagens + " mensagens localizadas, capturando conteudo...");
			Log.Information("Login OK - {Total} mensagens localizadas", totalMensagens);
		}

		private void AtualizarMensagemProcessada(Mensagem mensagem)
		{
			if (mensagem == null)
			{
				return;
			}

			int indice = Mensagens.FindIndex(x => string.Equals(x.Ident, mensagem.Ident, StringComparison.Ordinal));
			if (indice >= 0)
			{
				Mensagens[indice] = mensagem;
			}

			foreach (DataRow row in tabelaMensagens.Rows)
			{
				if (string.Equals(row["ID"] as string, mensagem.Ident, StringComparison.Ordinal) && (row["Status"] as string) == "Pendente")
				{
					row["Status"] = ObterStatusMensagem(mensagem);
					if (mensagem.LeituraConfirmada)
					{
						row["Confirmação"] = "Confirmada";
					}
					break;
				}
			}

			processadas++;
			if (processadas <= prgProgresso.Maximum)
			{
				prgProgresso.Value = processadas;
			}
			AtualizaStatus("Mensagem " + processadas + " de " + totalMensagens + " processada");

			if (!string.IsNullOrEmpty(mensagem.ErroCaptura))
			{
				Log.Warning("Mensagem {Ident} com erro ({Titulo}): {Erro}", mensagem.Ident, mensagem.Titulo, mensagem.ErroCaptura);
			}
			else
			{
				Log.Information("Mensagem {Ident} {Status} ({Titulo})", mensagem.Ident, ObterStatusMensagem(mensagem).ToLowerInvariant(), mensagem.Titulo);
			}
		}

		private string ObterStatusMensagem(Mensagem mensagem)
		{
			if (!string.IsNullOrEmpty(mensagem.ErroCaptura))
			{
				return "Erro";
			}

			return mensagem.LeituraConfirmada ? "Confirmada" : "Capturada";
		}

		private void dgvMensagens_SelectionChanged(object sender, EventArgs e)
		{
			if (dgvMensagens.CurrentRow == null)
			{
				return;
			}

			string ident = dgvMensagens.CurrentRow.Cells["ID"].Value?.ToString();
			ExibirConteudoMensagem(ident);
		}

		private void ExibirConteudoMensagem(string ident)
		{
			Mensagem mensagem = Mensagens.FirstOrDefault(x => string.Equals(x.Ident, ident, StringComparison.Ordinal));
			if (mensagem == null)
			{
				return;
			}

			string titulo = mensagem.Titulo ?? string.Empty;
			if (titulo.Length > 70)
			{
				titulo = titulo.Substring(0, 70) + "...";
			}
			grmConteudo.Text = string.IsNullOrEmpty(titulo) ? "Conteudo" : "Conteudo - " + titulo;

			if (!string.IsNullOrEmpty(mensagem.ErroCaptura))
			{
				txtConteudo.Text = "Falha ao capturar esta mensagem:" + Environment.NewLine + mensagem.ErroCaptura;
			}
			else if (string.IsNullOrEmpty(mensagem.Conteudo))
			{
				txtConteudo.Text = "Conteudo ainda nao capturado...";
			}
			else
			{
				txtConteudo.Text = mensagem.Conteudo.Replace("\r\n", Environment.NewLine).Replace("\t", "    ");
			}
		}

		private void AtualizaStatus(string texto)
		{
			lblStatus.Text = DateTime.Now.ToString("HH:mm") + " - " + texto;
		}

		private void AtualizarRotuloExecucoes()
		{
			string ultima = ultimaExecucao.HasValue ? ultimaExecucao.Value.ToString("HH:mm") : "-";
			lblExecucoes.Text = "Ultima execucao: " + ultima + "  |  Proxima: " + proximaExecucao.ToString("HH:mm");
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
			this.btnCancelar = new System.Windows.Forms.Button();
			this.chkConfirmarLeitura = new System.Windows.Forms.CheckBox();
			this.dgvMensagens = new System.Windows.Forms.DataGridView();
			this.grpControles = new System.Windows.Forms.GroupBox();
			this.grpMensagens = new System.Windows.Forms.GroupBox();
			this.grmConteudo = new System.Windows.Forms.GroupBox();
			this.splConteudo = new System.Windows.Forms.SplitContainer();
			this.sttStatus = new System.Windows.Forms.StatusStrip();
			this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
			this.lblExecucoes = new System.Windows.Forms.ToolStripStatusLabel();
			this.prgProgresso = new System.Windows.Forms.ToolStripProgressBar();
			this.txtConteudo = new System.Windows.Forms.TextBox();
			this.tmrUpdate = new System.Windows.Forms.Timer(this.components);
			this.tmrRetry = new System.Windows.Forms.Timer(this.components);
			((System.ComponentModel.ISupportInitialize)(this.dgvMensagens)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.splConteudo)).BeginInit();
			this.splConteudo.Panel1.SuspendLayout();
			this.splConteudo.Panel2.SuspendLayout();
			this.splConteudo.SuspendLayout();
			this.grpControles.SuspendLayout();
			this.grpMensagens.SuspendLayout();
			this.grmConteudo.SuspendLayout();
			this.sttStatus.SuspendLayout();
			this.SuspendLayout();
			//
			// lblUsuario
			//
			this.lblUsuario.AutoSize = true;
			this.lblUsuario.Location = new System.Drawing.Point(15, 26);
			this.lblUsuario.Name = "lblUsuario";
			this.lblUsuario.TabIndex = 0;
			this.lblUsuario.Text = "Usuario:";
			//
			// lblSenha
			//
			this.lblSenha.AutoSize = true;
			this.lblSenha.Location = new System.Drawing.Point(15, 55);
			this.lblSenha.Name = "lblSenha";
			this.lblSenha.TabIndex = 1;
			this.lblSenha.Text = "Senha:";
			//
			// txtUsuario
			//
			this.txtUsuario.Location = new System.Drawing.Point(75, 23);
			this.txtUsuario.Name = "txtUsuario";
			this.txtUsuario.Size = new System.Drawing.Size(180, 23);
			this.txtUsuario.TabIndex = 2;
			//
			// txtSenha
			//
			this.txtSenha.Location = new System.Drawing.Point(75, 52);
			this.txtSenha.Name = "txtSenha";
			this.txtSenha.PasswordChar = '*';
			this.txtSenha.Size = new System.Drawing.Size(180, 23);
			this.txtSenha.TabIndex = 3;
			//
			// btnExecutar
			//
			this.btnExecutar.Location = new System.Drawing.Point(270, 22);
			this.btnExecutar.Name = "btnExecutar";
			this.btnExecutar.Size = new System.Drawing.Size(95, 53);
			this.btnExecutar.TabIndex = 5;
			this.btnExecutar.Text = "Executar";
			this.btnExecutar.UseVisualStyleBackColor = true;
			this.btnExecutar.Click += new System.EventHandler(this.btnExecutar_Click);
			//
			// btnCancelar
			//
			this.btnCancelar.Enabled = false;
			this.btnCancelar.Location = new System.Drawing.Point(371, 22);
			this.btnCancelar.Name = "btnCancelar";
			this.btnCancelar.Size = new System.Drawing.Size(95, 53);
			this.btnCancelar.TabIndex = 6;
			this.btnCancelar.Text = "Cancelar";
			this.btnCancelar.UseVisualStyleBackColor = true;
			this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
			//
			// chkConfirmarLeitura
			//
			this.chkConfirmarLeitura.AutoSize = true;
			this.chkConfirmarLeitura.Location = new System.Drawing.Point(75, 81);
			this.chkConfirmarLeitura.Name = "chkConfirmarLeitura";
			this.chkConfirmarLeitura.TabIndex = 4;
			this.chkConfirmarLeitura.Text = "Confirmar leitura";
			this.chkConfirmarLeitura.UseVisualStyleBackColor = true;
			//
			// dgvMensagens
			//
			this.dgvMensagens.AllowUserToAddRows = false;
			this.dgvMensagens.AllowUserToDeleteRows = false;
			this.dgvMensagens.AllowUserToResizeRows = false;
			this.dgvMensagens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvMensagens.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvMensagens.MultiSelect = false;
			this.dgvMensagens.Name = "dgvMensagens";
			this.dgvMensagens.ReadOnly = true;
			this.dgvMensagens.RowHeadersVisible = false;
			this.dgvMensagens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvMensagens.TabIndex = 0;
			this.dgvMensagens.SelectionChanged += new System.EventHandler(this.dgvMensagens_SelectionChanged);
			//
			// grpControles
			//
			this.grpControles.Controls.Add(this.txtUsuario);
			this.grpControles.Controls.Add(this.lblUsuario);
			this.grpControles.Controls.Add(this.chkConfirmarLeitura);
			this.grpControles.Controls.Add(this.lblSenha);
			this.grpControles.Controls.Add(this.btnExecutar);
			this.grpControles.Controls.Add(this.btnCancelar);
			this.grpControles.Controls.Add(this.txtSenha);
			this.grpControles.Dock = System.Windows.Forms.DockStyle.Top;
			this.grpControles.Name = "grpControles";
			this.grpControles.Size = new System.Drawing.Size(834, 108);
			this.grpControles.TabIndex = 0;
			this.grpControles.TabStop = false;
			this.grpControles.Text = "Controles";
			//
			// grpMensagens
			//
			this.grpMensagens.Controls.Add(this.dgvMensagens);
			this.grpMensagens.Dock = System.Windows.Forms.DockStyle.Fill;
			this.grpMensagens.Name = "grpMensagens";
			this.grpMensagens.TabIndex = 0;
			this.grpMensagens.TabStop = false;
			this.grpMensagens.Text = "Mensagens";
			//
			// grmConteudo
			//
			this.grmConteudo.Controls.Add(this.txtConteudo);
			this.grmConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
			this.grmConteudo.Name = "grmConteudo";
			this.grmConteudo.TabIndex = 0;
			this.grmConteudo.TabStop = false;
			this.grmConteudo.Text = "Conteudo";
			//
			// splConteudo
			//
			this.splConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
			this.splConteudo.Name = "splConteudo";
			this.splConteudo.Orientation = System.Windows.Forms.Orientation.Horizontal;
			this.splConteudo.Panel1.Controls.Add(this.grpMensagens);
			this.splConteudo.Panel2.Controls.Add(this.grmConteudo);
			this.splConteudo.Panel1MinSize = 100;
			this.splConteudo.Panel2MinSize = 100;
			this.splConteudo.SplitterDistance = 180;
			this.splConteudo.TabIndex = 1;
			//
			// sttStatus
			//
			this.sttStatus.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.lblStatus,
			this.prgProgresso,
			this.lblExecucoes});
			this.sttStatus.Name = "sttStatus";
			this.sttStatus.TabIndex = 2;
			//
			// lblStatus
			//
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Spring = true;
			this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			//
			// lblExecucoes
			//
			this.lblExecucoes.Name = "lblExecucoes";
			this.lblExecucoes.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
			//
			// prgProgresso
			//
			this.prgProgresso.Name = "prgProgresso";
			this.prgProgresso.Size = new System.Drawing.Size(150, 16);
			this.prgProgresso.Visible = false;
			//
			// txtConteudo
			//
			this.txtConteudo.BackColor = System.Drawing.SystemColors.Window;
			this.txtConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
			this.txtConteudo.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.txtConteudo.ForeColor = System.Drawing.SystemColors.WindowText;
			this.txtConteudo.Multiline = true;
			this.txtConteudo.Name = "txtConteudo";
			this.txtConteudo.ReadOnly = true;
			this.txtConteudo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.txtConteudo.TabIndex = 0;
			//
			// tmrUpdate
			//
			this.tmrUpdate.Enabled = true;
			this.tmrUpdate.Interval = 300000;
			this.tmrUpdate.Tick += new System.EventHandler(this.tmrUpdate_Tick);
			//
			// tmrRetry
			//
			this.tmrRetry.Interval = 30000;
			this.tmrRetry.Tick += new System.EventHandler(this.tmrRetry_Tick);
			//
			// frmConfirmaLeituraMensagens
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.ClientSize = new System.Drawing.Size(834, 561);
			this.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.MinimumSize = new System.Drawing.Size(700, 500);
			this.Controls.Add(this.splConteudo);
			this.Controls.Add(this.sttStatus);
			this.Controls.Add(this.grpControles);
			this.Name = "frmConfirmaLeituraMensagens";
			this.Text = "Mensagens CCMS";
			((System.ComponentModel.ISupportInitialize)(this.dgvMensagens)).EndInit();
			this.splConteudo.Panel1.ResumeLayout(false);
			this.splConteudo.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splConteudo)).EndInit();
			this.splConteudo.ResumeLayout(false);
			this.grpControles.ResumeLayout(false);
			this.grpControles.PerformLayout();
			this.grpMensagens.ResumeLayout(false);
			this.grmConteudo.ResumeLayout(false);
			this.grmConteudo.PerformLayout();
			this.sttStatus.ResumeLayout(false);
			this.sttStatus.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		private async void tmrUpdate_Tick(object sender, EventArgs e)
		{
			proximaExecucao = DateTime.Now.AddMilliseconds(tmrUpdate.Interval);
			AtualizarRotuloExecucoes();
			await ExecutarAutomacaoAsync(true);
		}

		private async void tmrRetry_Tick(object sender, EventArgs e)
		{
			tmrRetry.Stop();
			await ExecutarAutomacaoAsync(true, true);
		}
	}
}
