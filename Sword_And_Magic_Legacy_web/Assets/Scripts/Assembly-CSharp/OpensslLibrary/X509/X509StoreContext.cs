using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;

namespace OpensslLibrary.X509
{
	public class X509StoreContext : Base
	{
		private struct X509_STORE_CONTEXT
		{
			public IntPtr ctx;

			public int current_method;

			public IntPtr cert;

			public IntPtr untrusted;

			public int purpose;

			public int trust;

			public long check_time;

			public uint flags;

			public IntPtr other_ctx;

			public IntPtr verify;

			public IntPtr verify_cb;

			public IntPtr get_issuer;

			public IntPtr check_issued;

			public IntPtr check_revocation;

			public IntPtr get_crl;

			public IntPtr check_crl;

			public IntPtr cert_crl;

			public IntPtr cleanup;

			public int depth;

			public int valid;

			public int last_untrusted;

			public IntPtr chain;

			public int error_depth;

			public int error;

			public IntPtr current_cert;

			public IntPtr current_issuer;

			public IntPtr current_crl;

			public IntPtr ex_data_sk;

			public int ex_data_dummy;
		}

		public X509Certificate CurrentCert
		{
			get
			{
				IntPtr intPtr = Native.X509_STORE_CTX_get_current_cert(ptr);
				return new X509Certificate(intPtr, false);
			}
		}

		public int ErrorDepth
		{
			get
			{
				return Native.X509_STORE_CTX_get_error_depth(ptr);
			}
		}

		public int Error
		{
			get
			{
				return Native.X509_STORE_CTX_get_error(ptr);
			}
			set
			{
				Native.X509_STORE_CTX_set_error(ptr, value);
			}
		}

		public X509Store Store
		{
			get
			{
				return new X509Store(Raw.ctx, false);
			}
		}

		public string ErrorString
		{
			get
			{
				return Native.PtrToStringAnsi(Native.X509_verify_cert_error_string(Raw.error), false);
			}
		}

		private X509_STORE_CONTEXT Raw
		{
			get
			{
				return (X509_STORE_CONTEXT)Marshal.PtrToStructure(ptr, typeof(X509_STORE_CONTEXT));
			}
		}

		public X509StoreContext()
			: base(Native.ExpectNonNull(Native.X509_STORE_CTX_new()), true)
		{
		}

		internal X509StoreContext(IntPtr ptr, bool isOwner)
			: base(ptr, isOwner)
		{
		}

		public void Init(X509Store store, X509Certificate cert, X509Chain uchain)
		{
			Native.ExpectSuccess(Native.X509_STORE_CTX_init(ptr, store.Handle, (cert == null) ? IntPtr.Zero : cert.Handle, uchain.Handle));
		}

		public bool Verify()
		{
			int num = Native.X509_verify_cert(ptr);
			if (num < 0)
			{
				throw new OpenSslException();
			}
			return num == 1;
		}

		protected override void OnDispose()
		{
			Native.X509_STORE_CTX_free(ptr);
		}
	}
}
