using System;
using TP_Automation.CCMS.Robots.Request;
using TP_Automation.CCMS.Robots.Result;

namespace TP_Automation.CCMS.Robots.Interface
{
	public class ConsultaColaboradorInterface
	{
		public ConsultaColaboradorResult ConsultaColaborador(string cpf, string user, string pass)
		{
			ConsultaColaboradorResult consultaColaboradorResult = new ConsultaColaboradorResult();
			try
			{
				LoginResult loginResult = new LoginRequest().Login(user, pass);
				if (!loginResult.ProcessOk)
				{
					consultaColaboradorResult.ProcessOk = false;
					consultaColaboradorResult.Msg = loginResult.Msg;
					consultaColaboradorResult.MsgCatch = loginResult.MsgCatch;
					return consultaColaboradorResult;
				}
				consultaColaboradorResult = new ConsultaColaboradorRequest(loginResult.Sessao).ConsultaColaborador(cpf);
			}
			catch (Exception ex)
			{
				consultaColaboradorResult.ProcessOk = false;
				consultaColaboradorResult.MsgCatch = ex.Message;
			}
			return consultaColaboradorResult;
		}
	}
}
