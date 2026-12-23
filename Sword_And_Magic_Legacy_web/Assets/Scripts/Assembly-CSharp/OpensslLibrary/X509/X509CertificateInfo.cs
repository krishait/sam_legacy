using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;
using OpensslLibrary.Crypto;

namespace OpensslLibrary.X509
{
	internal class X509CertificateInfo : BaseReferenceType, IStackable
	{
		private struct X509_INFO
		{
			public IntPtr x509;

			public IntPtr crl;

			public IntPtr x_pkey;

			public IntPtr cipher;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
			public byte[] iv;

			public int enc_len;

			public IntPtr enc_data;

			public int references;
		}

		private X509_INFO raw;

		public X509Certificate Certificate
		{
			get
			{
				X509Certificate x509Certificate = new X509Certificate(raw.x509, true);
				x509Certificate.AddRef();
				return x509Certificate;
			}
		}

		public CryptoKey Key
		{
			get
			{
				CryptoKey cryptoKey = new CryptoKey(raw.x_pkey, true);
				cryptoKey.AddRef();
				return cryptoKey;
			}
		}

		internal override CryptoLockTypes LockType
		{
			get
			{
				return CryptoLockTypes.CRYPTO_LOCK_X509_INFO;
			}
		}

		internal override Type RawReferenceType
		{
			get
			{
				return typeof(X509_INFO);
			}
		}

		internal X509CertificateInfo(IStack stack, IntPtr ptr)
			: base(ptr, true)
		{
		}

		internal override void OnNewHandle(IntPtr ptr)
		{
			raw = (X509_INFO)Marshal.PtrToStructure(base.ptr, typeof(X509_INFO));
		}

		protected override void OnDispose()
		{
			Native.X509_INFO_free(ptr);
		}
	}
}
