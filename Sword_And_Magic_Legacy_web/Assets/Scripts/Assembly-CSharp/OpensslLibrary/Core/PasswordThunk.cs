using System;
using System.Runtime.InteropServices;
using System.Text;

namespace OpensslLibrary.Core
{
	internal class PasswordThunk
	{
		private PasswordHandler OnPassword;

		private object arg;

		public Native.pem_password_cb Callback
		{
			get
			{
				if (OnPassword == null)
				{
					return null;
				}
				return OnPasswordThunk;
			}
		}

		public PasswordThunk(PasswordHandler client, object arg)
		{
			OnPassword = client;
			this.arg = arg;
		}

		internal int OnPasswordThunk(IntPtr buf, int size, int rwflag, IntPtr userdata)
		{
			try
			{
				string s = OnPassword(rwflag != 0, arg);
				byte[] bytes = Encoding.ASCII.GetBytes(s);
				int num = bytes.Length;
				if (num > size)
				{
					num = size;
				}
				Marshal.Copy(bytes, 0, buf, num);
				return num;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				return -1;
			}
		}
	}
}
