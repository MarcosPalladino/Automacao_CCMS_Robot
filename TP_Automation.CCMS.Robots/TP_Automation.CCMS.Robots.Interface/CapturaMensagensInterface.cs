using System;
using TP_Automation.CCMS.Robots.Request;
using TP_Automation.CCMS.Robots.Result;

namespace TP_Automation.CCMS.Robots.Interface
{
	public class CapturaMensagensInterface
	{
		public CapturaMensagensResult CapturaMensagens(string user, string pass, bool confirmarLeitura = false)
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
					return capturaMensagensResult;
				}
				capturaMensagensResult = new CapturaMensagensRequest(loginResult.Sessao).CapturaMensagens(loginResult.Mensagens, confirmarLeitura);
			}
			catch (Exception ex)
			{
				capturaMensagensResult.ProcessOk = false;
				capturaMensagensResult.MsgCatch = ex.Message;
			}
			return capturaMensagensResult;
		}
	}
}
