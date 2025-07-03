using System;
using TP_Automation.CCMS.Robots.Request;
using TP_Automation.CCMS.Robots.Result;

namespace TP_Automation.CCMS.Robots.Interface
{
	public class LoginCCMSInterface
	{
		public LoginResult Login(string user, string pass)
		{
			LoginResult loginResult = new LoginResult();
			try
			{
				loginResult = new LoginRequest().Login(user, pass);
			}
			catch (Exception ex)
			{
				loginResult.ProcessOk = false;
				loginResult.MsgCatch = ex.Message;
			}
			return loginResult;
		}
	}
}
