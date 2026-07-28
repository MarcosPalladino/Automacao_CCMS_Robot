using System;

namespace TP_Automation.CCMS.Robots.Model
{
	public class Mensagem
	{
		public string Ident
		{
			get;
			set;
		}

		public string EmployeeIdent
		{
			get;
			set;
		}

		public DateTime Data
		{
			get;
			set;
		}

		public string Titulo
		{
			get;
			set;
		}

		public string Conteudo
		{
			get;
			set;
		}

		public bool NecessitaConfirmacaoDeLeitura
		{
			get;
			set;
		}

		public bool CapturadaComSucesso
		{
			get;
			set;
		}

		public bool LeituraConfirmada
		{
			get;
			set;
		}

		public string ErroCaptura
		{
			get;
			set;
		}
	}
}
