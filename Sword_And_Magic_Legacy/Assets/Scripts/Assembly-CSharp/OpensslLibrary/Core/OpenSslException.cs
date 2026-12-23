using System;
using System.Collections.Generic;
using System.Text;

namespace OpensslLibrary.Core
{
	public class OpenSslException : Exception
	{
		private List<OpenSslError> errors = new List<OpenSslError>();

		public List<OpenSslError> Errors
		{
			get
			{
				return errors;
			}
		}

		private OpenSslException(List<OpenSslError> context)
			: base(GetErrorMessage(context))
		{
			errors = context;
		}

		public OpenSslException()
			: this(GetCurrentContext())
		{
		}

		private static List<OpenSslError> GetCurrentContext()
		{
			List<OpenSslError> list = new List<OpenSslError>();
			while (true)
			{
				uint num = Native.ERR_get_error();
				if (num == 0)
				{
					break;
				}
				list.Add(new OpenSslError(num));
			}
			return list;
		}

		private static string GetErrorMessage(List<OpenSslError> context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (OpenSslError item in context)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append("\n");
				}
				stringBuilder.Append(item.Message);
			}
			return stringBuilder.ToString();
		}
	}
}
