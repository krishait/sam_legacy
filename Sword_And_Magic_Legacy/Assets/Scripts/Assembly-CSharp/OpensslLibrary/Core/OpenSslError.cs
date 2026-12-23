using System.Text;

namespace OpensslLibrary.Core
{
	public struct OpenSslError
	{
		private uint err;

		public uint ErrorCode
		{
			get
			{
				return err;
			}
		}

		public string Library
		{
			get
			{
				return Native.PtrToStringAnsi(Native.ERR_lib_error_string(err), false);
			}
		}

		public string Reason
		{
			get
			{
				return Native.PtrToStringAnsi(Native.ERR_reason_error_string(err), false);
			}
		}

		public string Function
		{
			get
			{
				return Native.PtrToStringAnsi(Native.ERR_func_error_string(err), false);
			}
		}

		public string Message
		{
			get
			{
				byte[] array = new byte[1024];
				array.Initialize();
				Native.ERR_error_string_n(err, array, array.Length);
				int i;
				for (i = 0; i < array.Length && array[i] != 0; i++)
				{
				}
				return Encoding.ASCII.GetString(array, 0, i);
			}
		}

		public OpenSslError(uint err)
		{
			this.err = err;
		}
	}
}
