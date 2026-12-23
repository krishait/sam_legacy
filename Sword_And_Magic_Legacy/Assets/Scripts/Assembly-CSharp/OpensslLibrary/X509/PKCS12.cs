using System;
using OpensslLibrary.Core;
using OpensslLibrary.Crypto;

namespace OpensslLibrary.X509
{
	public class PKCS12 : Base
	{
		private struct _PKCS12
		{
			public IntPtr version;

			public IntPtr mac;

			public IntPtr authsafes;
		}

		public enum PBE
		{
			Default = 0,
			MD2_DES = 9,
			MD5_DES = 10,
			MD2_RC2_64 = 168,
			MD5_RC2_64 = 169,
			SHA1_DES = 170,
			SHA1_RC2_64 = 68,
			SHA1_RC4_128 = 144,
			SHA1_RC4_40 = 145,
			SHA1_3DES = 146,
			SHA1_2DES = 147,
			SHA1_RC2_128 = 148,
			SHA1_RC2_40 = 149
		}

		public enum KeyType
		{
			KEY_DEFAULT = 0,
			KEY_SIG = 128,
			KEY_EX = 16
		}

		private CryptoKey privateKey;

		private X509Certificate certificate;

		private Stack<X509Certificate> caCertificates;

		public X509Certificate Certificate
		{
			get
			{
				if (certificate != null)
				{
					X509Certificate x509Certificate = certificate.CopyRef();
					if (privateKey != null)
					{
						x509Certificate.PrivateKey = privateKey.CopyRef();
					}
					return x509Certificate;
				}
				return null;
			}
		}

		public CryptoKey PrivateKey
		{
			get
			{
				if (privateKey != null)
				{
					return privateKey.CopyRef();
				}
				return null;
			}
		}

		public Stack<X509Certificate> CACertificates
		{
			get
			{
				return caCertificates;
			}
		}

		public PKCS12(string password, CryptoKey key, X509Certificate cert, Stack<X509Certificate> ca)
			: base(Create(password, null, key, cert, ca, PBE.Default, PBE.Default, 0, KeyType.KEY_DEFAULT), true)
		{
			Init(password);
		}

		public PKCS12(string password, string name, CryptoKey key, X509Certificate cert, Stack<X509Certificate> ca, PBE keyPbe, PBE certPbe, int iterations, KeyType keyType)
			: base(Create(password, name, key, cert, ca, keyPbe, certPbe, iterations, keyType), true)
		{
			Init(password);
		}

		public PKCS12(BIO bio, string password)
			: base(Native.ExpectNonNull(Native.d2i_PKCS12_bio(bio.Handle, IntPtr.Zero)), true)
		{
			Init(password);
		}

		private static IntPtr Create(string password, string name, CryptoKey key, X509Certificate cert, Stack<X509Certificate> ca, PBE keyPbe, PBE certPbe, int iterations, KeyType keyType)
		{
			return Native.ExpectNonNull(Native.PKCS12_create(password, name, key.Handle, cert.Handle, ca.Handle, (int)keyPbe, (int)certPbe, iterations, 1, (int)keyType));
		}

		private void Init(string password)
		{
			IntPtr pkey;
			IntPtr cert;
			IntPtr ca;
			Native.ExpectSuccess(Native.PKCS12_parse(ptr, password, out pkey, out cert, out ca));
			if (cert != IntPtr.Zero)
			{
				certificate = new X509Certificate(cert, true);
				if (pkey != IntPtr.Zero)
				{
					privateKey = new CryptoKey(pkey, true);
					certificate.PrivateKey = privateKey.CopyRef();
				}
			}
			if (ca != IntPtr.Zero)
			{
				caCertificates = new Stack<X509Certificate>(ca, true);
			}
			else
			{
				caCertificates = new Stack<X509Certificate>();
			}
		}

		public void Write(BIO bio)
		{
			Native.ExpectSuccess(Native.i2d_PKCS12_bio(bio.Handle, Handle));
		}

		protected override void OnDispose()
		{
			if (certificate != null)
			{
				certificate.Dispose();
				certificate = null;
			}
			if (privateKey != null)
			{
				privateKey.Dispose();
				privateKey = null;
			}
			if (caCertificates != null)
			{
				caCertificates.Dispose();
				caCertificates = null;
			}
			Native.PKCS12_free(ptr);
		}
	}
}
