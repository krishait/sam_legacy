using System;
using OpensslLibrary.Core;

namespace OpensslLibrary.SSL
{
	public class SslMethod : Base
	{
		public static SslMethod SSLv2_method = new SslMethod(Native.SSLv2_method(), false);

		public static SslMethod SSLv2_server_method = new SslMethod(Native.SSLv2_server_method(), false);

		public static SslMethod SSLv2_client_method = new SslMethod(Native.SSLv2_client_method(), false);

		public static SslMethod SSLv3_method = new SslMethod(Native.SSLv3_method(), false);

		public static SslMethod SSLv3_server_method = new SslMethod(Native.SSLv3_server_method(), false);

		public static SslMethod SSLv3_client_method = new SslMethod(Native.SSLv3_client_method(), false);

		public static SslMethod SSLv23_method = new SslMethod(Native.SSLv23_method(), false);

		public static SslMethod SSLv23_server_method = new SslMethod(Native.SSLv23_server_method(), false);

		public static SslMethod SSLv23_client_method = new SslMethod(Native.SSLv23_client_method(), false);

		public static SslMethod TLSv1_method = new SslMethod(Native.TLSv1_method(), false);

		public static SslMethod TLSv1_server_method = new SslMethod(Native.TLSv1_server_method(), false);

		public static SslMethod TLSv1_client_method = new SslMethod(Native.TLSv1_client_method(), false);

		public static SslMethod DTLSv1_method = new SslMethod(Native.DTLSv1_method(), false);

		public static SslMethod DTLSv1_server_method = new SslMethod(Native.DTLSv1_server_method(), false);

		public static SslMethod DTLSv1_client_method = new SslMethod(Native.DTLSv1_client_method(), false);

		private SslMethod(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
		}

		protected override void OnDispose()
		{
			throw new NotImplementedException();
		}
	}
}
