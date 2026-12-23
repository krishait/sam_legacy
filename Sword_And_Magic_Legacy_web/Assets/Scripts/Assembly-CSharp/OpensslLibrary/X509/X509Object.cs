using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;
using OpensslLibrary.Crypto;

namespace OpensslLibrary.X509
{
	public class X509Object : Base, IStackable
	{
		private struct X509_OBJECT
		{
			public int type;

			public IntPtr ptr;
		}

		private const int X509_LU_RETRY = -1;

		private const int X509_LU_FAIL = 0;

		private const int X509_LU_X509 = 1;

		private const int X509_LU_CRL = 2;

		private const int X509_LU_PKEY = 3;

		private X509_OBJECT raw;

		public X509Certificate Certificate
		{
			get
			{
				if (raw.type == 1)
				{
					return new X509Certificate(raw.ptr, false);
				}
				return null;
			}
		}

		public CryptoKey PrivateKey
		{
			get
			{
				if (raw.type == 3)
				{
					return new CryptoKey(raw.ptr, false);
				}
				return null;
			}
		}

		internal X509Object(IStack stack, IntPtr ptr)
			: base(ptr, true)
		{
		}

		internal override void AddRef()
		{
			Native.X509_OBJECT_up_ref_count(ptr);
		}

		protected override void OnDispose()
		{
			Native.X509_OBJECT_free_contents(ptr);
		}

		internal override void OnNewHandle(IntPtr ptr)
		{
			raw = (X509_OBJECT)Marshal.PtrToStructure(base.ptr, typeof(X509_OBJECT));
		}
	}
}
