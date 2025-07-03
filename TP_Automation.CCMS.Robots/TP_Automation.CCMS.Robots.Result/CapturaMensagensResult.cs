using System.Collections.Generic;
using System.Net;
using TP_Automation.CCMS.Robots.Model;

namespace TP_Automation.CCMS.Robots.Result
{
	public class CapturaMensagensResult : BaseResult
	{
		public CookieContainer Sessao
		{
			get;
			set;
		}

		public List<Mensagem> Mensagens
		{
			get;
			set;
		}
	}
}
