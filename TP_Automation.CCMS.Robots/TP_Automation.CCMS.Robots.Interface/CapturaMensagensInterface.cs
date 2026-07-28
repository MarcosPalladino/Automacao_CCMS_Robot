using System;
using System.Collections.Generic;
using System.Threading;
using TP_Automation.CCMS.Robots.Model;
using TP_Automation.CCMS.Robots.Request;
using TP_Automation.CCMS.Robots.Result;

namespace TP_Automation.CCMS.Robots.Interface
{
	public class CapturaMensagensInterface
	{
		public CapturaMensagensResult CapturaMensagens(string user, string pass, bool confirmarLeitura = false)
		{
			return CapturaMensagens(user, pass, confirmarLeitura, null, null, default(CancellationToken));
		}

		public CapturaMensagensResult CapturaMensagens(string user, string pass, bool confirmarLeitura, Action<List<Mensagem>> onMensagensListadas, Action<Mensagem> onMensagemProcessada, CancellationToken cancellationToken)
		{
			CapturaMensagensResult capturaMensagensResult = new CapturaMensagensResult();
			try
			{
				LoginResult loginResult = new LoginRequest().Login(user, pass);
				if (!loginResult.ProcessOk)
				{
					capturaMensagensResult.ProcessOk = false;
					capturaMensagensResult.Msg = loginResult.Msg;
					capturaMensagensResult.MsgCatch = loginResult.MsgCatch;
					capturaMensagensResult.ErroDetalhado = loginResult.ErroDetalhado;
					return capturaMensagensResult;
				}

				onMensagensListadas?.Invoke(loginResult.Mensagens);

				capturaMensagensResult = new CapturaMensagensRequest(loginResult.Sessao).CapturaMensagens(loginResult.Mensagens, confirmarLeitura, onMensagemProcessada, cancellationToken);
				if (!string.IsNullOrEmpty(loginResult.ErroDetalhado))
				{
					capturaMensagensResult.ErroDetalhado = string.IsNullOrEmpty(capturaMensagensResult.ErroDetalhado)
						? loginResult.ErroDetalhado
						: loginResult.ErroDetalhado + Environment.NewLine + capturaMensagensResult.ErroDetalhado;
				}
			}
			catch (Exception ex)
			{
				capturaMensagensResult.ProcessOk = false;
				capturaMensagensResult.MsgCatch = ex.Message;
				capturaMensagensResult.ErroDetalhado = ex.ToString();
			}
			return capturaMensagensResult;
		}
	}
}
