using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;

namespace OpensslLibrary.Crypto
{
	public class CryptoKey : BaseCopyableRef<CryptoKey>
	{
		public enum KeyType
		{
			RSA = 6,
			DSA = 116,
			DH = 28,
			EC = 408
		}

		private struct EVP_PKEY
		{
			public int type;

			public int save_type;

			public int references;

			public IntPtr ptr;

			public int save_parameters;

			public IntPtr attributes;
		}

		private const int EVP_PKEY_RSA = 6;

		private const int EVP_PKEY_DSA = 116;

		private const int EVP_PKEY_DH = 28;

		private const int EVP_PKEY_EC = 408;

		private EVP_PKEY Raw
		{
			get
			{
				return (EVP_PKEY)Marshal.PtrToStructure(ptr, typeof(EVP_PKEY));
			}
		}

		public KeyType Type
		{
			get
			{
				switch (Native.EVP_PKEY_type(Raw.type))
				{
				case 408:
					return KeyType.EC;
				case 28:
					return KeyType.DH;
				case 116:
					return KeyType.DSA;
				case 6:
					return KeyType.RSA;
				default:
					throw new NotSupportedException();
				}
			}
		}

		public int Bits
		{
			get
			{
				return Native.EVP_PKEY_bits(ptr);
			}
		}

		public int Size
		{
			get
			{
				return Native.EVP_PKEY_size(ptr);
			}
		}

		internal override CryptoLockTypes LockType
		{
			get
			{
				return CryptoLockTypes.CRYPTO_LOCK_X509_PKEY;
			}
		}

		internal override Type RawReferenceType
		{
			get
			{
				return typeof(EVP_PKEY);
			}
		}

		internal CryptoKey(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
		}

		public CryptoKey()
			: base(Native.ExpectNonNull(Native.EVP_PKEY_new()), true)
		{
		}

		public CryptoKey(DSA dsa)
			: this()
		{
			Native.ExpectSuccess(Native.EVP_PKEY_set1_DSA(ptr, dsa.Handle));
		}

		public CryptoKey(RSA rsa)
			: this()
		{
			Native.ExpectSuccess(Native.EVP_PKEY_set1_RSA(ptr, rsa.Handle));
		}

		public CryptoKey(DH dh)
			: this()
		{
			Native.ExpectSuccess(Native.EVP_PKEY_set1_DH(ptr, dh.Handle));
		}

		public static CryptoKey FromPublicKey(string pem, string password)
		{
			using (BIO bio = new BIO(pem))
			{
				return FromPublicKey(bio, password);
			}
		}

		public static CryptoKey FromPublicKey(BIO bio, string password)
		{
			PasswordCallback passwordCallback = new PasswordCallback(password);
			return FromPublicKey(bio, passwordCallback.OnPassword, null);
		}

		public static CryptoKey FromPublicKey(BIO bio, PasswordHandler handler, object arg)
		{
			PasswordThunk passwordThunk = new PasswordThunk(handler, arg);
			IntPtr intPtr = Native.ExpectNonNull(Native.PEM_read_bio_PUBKEY(bio.Handle, IntPtr.Zero, passwordThunk.Callback, IntPtr.Zero));
			return new CryptoKey(intPtr, true);
		}

		public static CryptoKey FromPrivateKey(string pem, string password)
		{
			using (BIO bio = new BIO(pem))
			{
				return FromPrivateKey(bio, password);
			}
		}

		public static CryptoKey FromPrivateKey(BIO bio, string passwd)
		{
			PasswordCallback passwordCallback = new PasswordCallback(passwd);
			return FromPrivateKey(bio, passwordCallback.OnPassword, null);
		}

		public static CryptoKey FromPrivateKey(BIO bio, PasswordHandler handler, object arg)
		{
			PasswordThunk passwordThunk = new PasswordThunk(handler, arg);
			IntPtr intPtr = Native.ExpectNonNull(Native.PEM_read_bio_PrivateKey(bio.Handle, IntPtr.Zero, passwordThunk.Callback, IntPtr.Zero));
			return new CryptoKey(intPtr, true);
		}

		public void Assign(int type, byte[] key)
		{
			Native.ExpectSuccess(Native.EVP_PKEY_assign(ptr, type, key));
		}

		public DSA GetDSA()
		{
			if (Type != KeyType.DSA)
			{
				throw new InvalidOperationException();
			}
			return new DSA(Native.ExpectNonNull(Native.EVP_PKEY_get1_DSA(ptr)), true);
		}

		public DH GetDH()
		{
			if (Type != KeyType.DH)
			{
				throw new InvalidOperationException();
			}
			return new DH(Native.ExpectNonNull(Native.EVP_PKEY_get1_DH(ptr)), false);
		}

		public RSA GetRSA()
		{
			if (Type != KeyType.RSA)
			{
				throw new InvalidOperationException();
			}
			return new RSA(Native.ExpectNonNull(Native.EVP_PKEY_get1_RSA(ptr)), false);
		}

		public void WritePrivateKey(BIO bp, Cipher cipher, string password)
		{
			PasswordCallback passwordCallback = new PasswordCallback(password);
			WritePrivateKey(bp, cipher, passwordCallback.OnPassword, null);
		}

		public void WritePrivateKey(BIO bp, Cipher cipher, PasswordHandler handler, object arg)
		{
			PasswordThunk passwordThunk = new PasswordThunk(handler, null);
			Native.ExpectSuccess(Native.PEM_write_bio_PKCS8PrivateKey(bp.Handle, ptr, cipher.Handle, IntPtr.Zero, 0, passwordThunk.Callback, IntPtr.Zero));
		}

		protected override void OnDispose()
		{
			Native.EVP_PKEY_free(ptr);
		}

		public override bool Equals(object obj)
		{
			CryptoKey cryptoKey = obj as CryptoKey;
			if (cryptoKey == null)
			{
				return false;
			}
			return Native.EVP_PKEY_cmp(ptr, cryptoKey.Handle) == 1;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public override void Print(BIO bio)
		{
			switch (Type)
			{
			case KeyType.RSA:
				GetRSA().Print(bio);
				break;
			case KeyType.DSA:
				GetDSA().Print(bio);
				break;
			case KeyType.DH:
				GetDH().Print(bio);
				break;
			}
		}
	}
}
