namespace OpensslLibrary.Core
{
	public class PasswordCallback
	{
		private string password;

		public PasswordCallback(string password)
		{
			this.password = password;
		}

		public string OnPassword(bool verify, object userdata)
		{
			return password;
		}
	}
}
