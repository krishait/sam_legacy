using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;

namespace OpensslLibrary.X509
{
	internal class X509V3Context : Base
	{
		private struct X509V3_CTX
		{
			public int flags;

			public IntPtr issuer_cert;

			public IntPtr subject_cert;

			public IntPtr subject_req;

			public IntPtr crl;

			public IntPtr db_meth;

			public IntPtr db;
		}

		private X509V3Context()
			: base(Native.OPENSSL_malloc(Marshal.SizeOf(typeof(X509V3_CTX))), true)
		{
		}

		public X509V3Context(X509Certificate issuer, X509Certificate subject, X509Request request)
			: this()
		{
			Native.X509V3_set_ctx(ptr, (issuer == null) ? IntPtr.Zero : issuer.Handle, (subject == null) ? IntPtr.Zero : subject.Handle, (request == null) ? IntPtr.Zero : request.Handle, IntPtr.Zero, 0);
		}

		public void SetNoDB()
		{
			int num = (int)Marshal.OffsetOf(typeof(X509V3_CTX), "db");
			IntPtr intPtr = new IntPtr((int)ptr + num);
			Marshal.WriteIntPtr(intPtr, IntPtr.Zero);
		}

		public void SetConfiguration(Configuration cfg)
		{
			Native.X509V3_set_nconf(ptr, cfg.Handle);
		}

		protected override void OnDispose()
		{
			Native.OPENSSL_free(ptr);
		}
	}
}
