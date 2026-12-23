using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;

namespace OpensslLibrary.X509
{
	public class X509Store : BaseReferenceType
	{
		private struct X509_STORE
		{
			public int cache;

			public IntPtr objs;

			public IntPtr get_cert_methods;

			public IntPtr param;

			public IntPtr verify;

			public IntPtr verify_cb;

			public IntPtr get_issuer;

			public IntPtr check_issued;

			public IntPtr check_revocation;

			public IntPtr get_crl;

			public IntPtr check_crl;

			public IntPtr cert_crl;

			public IntPtr cleanup;

			public IntPtr ex_data_sk;

			public int ex_data_dummy;

			public int references;
		}

		private X509Chain untrusted = new X509Chain();

		public Stack<X509Object> Objects
		{
			get
			{
				return new Stack<X509Object>(((X509_STORE)Marshal.PtrToStructure(ptr, typeof(X509_STORE))).objs, false);
			}
		}

		public X509Chain Untrusted
		{
			get
			{
				return untrusted;
			}
			set
			{
				untrusted = value;
			}
		}

		internal override CryptoLockTypes LockType
		{
			get
			{
				return CryptoLockTypes.CRYPTO_LOCK_X509_STORE;
			}
		}

		internal override Type RawReferenceType
		{
			get
			{
				return typeof(X509_STORE);
			}
		}

		public X509Store()
			: base(Native.ExpectNonNull(Native.X509_STORE_new()), true)
		{
		}

		internal X509Store(IntPtr ptr, bool takeOwnership)
			: base(ptr, takeOwnership)
		{
		}

		public X509Store(X509Chain chain)
			: this(chain, true)
		{
		}

		public X509Store(X509Chain chain, bool takeOwnership)
			: base(Native.ExpectNonNull(Native.X509_STORE_new()), takeOwnership)
		{
			foreach (X509Certificate item in chain)
			{
				AddTrusted(item);
			}
		}

		public bool Verify(X509Certificate cert, out string error)
		{
			using (X509StoreContext x509StoreContext = new X509StoreContext())
			{
				x509StoreContext.Init(this, cert, untrusted);
				if (x509StoreContext.Verify())
				{
					error = string.Empty;
					return true;
				}
				error = x509StoreContext.ErrorString;
			}
			return false;
		}

		public void AddTrusted(X509Chain chain)
		{
			foreach (X509Certificate item in chain)
			{
				AddTrusted(item);
			}
		}

		public void AddTrusted(X509Certificate cert)
		{
			Native.ExpectSuccess(Native.X509_STORE_add_cert(ptr, cert.Handle));
		}

		public void AddUntrusted(X509Certificate cert)
		{
			untrusted.Add(cert);
		}

		protected override void OnDispose()
		{
			Native.X509_STORE_free(ptr);
			if (untrusted != null)
			{
				untrusted.Dispose();
				untrusted = null;
			}
		}
	}
}
