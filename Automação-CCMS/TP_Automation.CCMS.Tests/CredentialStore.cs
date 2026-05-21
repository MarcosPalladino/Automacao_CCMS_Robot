using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace TP_Automation.CCMS.Tests
{
	internal class CredentialStore
	{
		private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("TP_Automation.CCMS.Credentials.v1");

		private readonly string filePath;

		internal CredentialStore()
		{
			string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			string folder = Path.Combine(appData, "TP_Automation", "CCMS");
			filePath = Path.Combine(folder, "credentials.dat");
		}

		internal SavedCredentials Load()
		{
			try
			{
				if (!File.Exists(filePath))
				{
					return SavedCredentials.Empty;
				}

				string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
				if (lines.Length < 2)
				{
					return SavedCredentials.Empty;
				}

				string user = DecodeBase64(lines[0]);
				string pass = Unprotect(lines[1]);
				return new SavedCredentials(user, pass);
			}
			catch
			{
				return SavedCredentials.Empty;
			}
		}

		internal void Save(string user, string pass)
		{
			if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
			{
				return;
			}

			string folder = Path.GetDirectoryName(filePath);
			if (!Directory.Exists(folder))
			{
				Directory.CreateDirectory(folder);
			}

			string[] lines =
			{
				EncodeBase64(user),
				Protect(pass)
			};

			File.WriteAllLines(filePath, lines, Encoding.UTF8);
		}

		private static string EncodeBase64(string value)
		{
			return Convert.ToBase64String(Encoding.UTF8.GetBytes(value ?? string.Empty));
		}

		private static string DecodeBase64(string value)
		{
			return Encoding.UTF8.GetString(Convert.FromBase64String(value ?? string.Empty));
		}

		private static string Protect(string value)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
			byte[] encrypted = ProtectedData.Protect(bytes, Entropy, DataProtectionScope.CurrentUser);
			return Convert.ToBase64String(encrypted);
		}

		private static string Unprotect(string value)
		{
			byte[] encrypted = Convert.FromBase64String(value ?? string.Empty);
			byte[] bytes = ProtectedData.Unprotect(encrypted, Entropy, DataProtectionScope.CurrentUser);
			return Encoding.UTF8.GetString(bytes);
		}
	}

	internal class SavedCredentials
	{
		internal static readonly SavedCredentials Empty = new SavedCredentials(string.Empty, string.Empty);

		internal SavedCredentials(string user, string pass)
		{
			User = user ?? string.Empty;
			Pass = pass ?? string.Empty;
		}

		internal string User
		{
			get;
		}

		internal string Pass
		{
			get;
		}
	}
}
