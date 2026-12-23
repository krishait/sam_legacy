using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;

namespace OpensslLibrary.Crypto
{
	public class RSA : Base, IDisposable
	{
		private struct rsa_st
		{
			public int pad;

			public IntPtr version;

			public IntPtr meth;

			public IntPtr engine;

			public IntPtr n;

			public IntPtr e;

			public IntPtr d;

			public IntPtr p;

			public IntPtr q;

			public IntPtr dmp1;

			public IntPtr dmq1;

			public IntPtr iqmp;

			public IntPtr ex_data_sk;

			public int ex_data_dummy;

			public int references;

			public int flags;

			public IntPtr _method_mod_n;

			public IntPtr _method_mod_p;

			public IntPtr _method_mod_q;

			public IntPtr bignum_data;

			public IntPtr blinding;

			public IntPtr mt_blinding;
		}

		public enum Padding
		{
			PKCS1 = 1,
			SSLv23 = 2,
			None = 3,
			OAEP = 4,
			X931 = 5
		}

		private const int FlagCacheMont_P = 1;

		private const int FlagNoExpConstTime = 2;

		private const int FlagNoConstTime = 256;

		private BigNumber.GeneratorThunk thunk;

		private rsa_st Raw
		{
			get
			{
				return (rsa_st)Marshal.PtrToStructure(ptr, typeof(rsa_st));
			}
			set
			{
				Marshal.StructureToPtr(value, ptr, false);
			}
		}

		public int Size
		{
			get
			{
				return Native.ExpectSuccess(Native.RSA_size(ptr));
			}
		}

		public bool ConstantTime
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public BigNumber PublicExponent
		{
			get
			{
				return new BigNumber(Raw.e, false);
			}
			set
			{
				rsa_st raw = Raw;
				raw.e = Native.BN_dup(value.Handle);
				Raw = raw;
			}
		}

		public BigNumber PublicModulus
		{
			get
			{
				return new BigNumber(Raw.n, false);
			}
			set
			{
				rsa_st raw = Raw;
				raw.n = Native.BN_dup(value.Handle);
				Raw = raw;
			}
		}

		public BigNumber PrivateExponent
		{
			get
			{
				return new BigNumber(Raw.d, false);
			}
			set
			{
				rsa_st raw = Raw;
				raw.d = Native.BN_dup(value.Handle);
				Raw = raw;
			}
		}

		public BigNumber SecretPrimeFactorP
		{
			get
			{
				return new BigNumber(Raw.p, false);
			}
			set
			{
				rsa_st raw = Raw;
				raw.p = Native.BN_dup(value.Handle);
				Raw = raw;
			}
		}

		public BigNumber SecretPrimeFactorQ
		{
			get
			{
				return new BigNumber(Raw.q, false);
			}
			set
			{
				rsa_st raw = Raw;
				raw.q = Native.BN_dup(value.Handle);
				Raw = raw;
			}
		}

		public BigNumber DmodP1
		{
			get
			{
				return new BigNumber(Raw.dmp1, false);
			}
			set
			{
				rsa_st raw = Raw;
				raw.dmp1 = Native.BN_dup(value.Handle);
				Raw = raw;
			}
		}

		public BigNumber DmodQ1
		{
			get
			{
				return new BigNumber(Raw.dmq1, false);
			}
			set
			{
				rsa_st raw = Raw;
				raw.dmq1 = Native.BN_dup(value.Handle);
				Raw = raw;
			}
		}

		public BigNumber IQmodP
		{
			get
			{
				return new BigNumber(Raw.iqmp, false);
			}
			set
			{
				rsa_st raw = Raw;
				raw.iqmp = Native.BN_dup(value.Handle);
				Raw = raw;
			}
		}

		public string PublicKeyAsPEM
		{
			get
			{
				using (BIO bIO = BIO.MemoryBuffer())
				{
					WritePublicKey(bIO);
					return bIO.ReadString();
				}
			}
		}

		public string PrivateKeyAsPEM
		{
			get
			{
				using (BIO bIO = BIO.MemoryBuffer())
				{
					WritePrivateKey(bIO, null, null, null);
					return bIO.ReadString();
				}
			}
		}

		internal RSA(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
		}

		public RSA()
			: base(Native.ExpectNonNull(Native.RSA_new()), true)
		{
		}

		public static RSA FromPublicKey(BIO bio)
		{
			return FromPublicKey(bio, null, null);
		}

		public static RSA FromPrivateKey(BIO bio)
		{
			return FromPrivateKey(bio, null, null);
		}

		public static RSA FromPublicKey(BIO bio, PasswordHandler callback, object arg)
		{
			PasswordThunk passwordThunk = new PasswordThunk(callback, arg);
			IntPtr intPtr = Native.PEM_read_bio_RSA_PUBKEY(bio.Handle, IntPtr.Zero, passwordThunk.Callback, IntPtr.Zero);
			return new RSA(Native.ExpectNonNull(intPtr), true);
		}

		public static RSA FromPrivateKey(BIO bio, PasswordHandler callback, object arg)
		{
			PasswordThunk passwordThunk = new PasswordThunk(callback, arg);
			IntPtr intPtr = Native.PEM_read_bio_RSAPrivateKey(bio.Handle, IntPtr.Zero, passwordThunk.Callback, IntPtr.Zero);
			return new RSA(Native.ExpectNonNull(intPtr), true);
		}

		public void GenerateKeys(int bits, BigNumber e, BigNumber.GeneratorHandler callback, object arg)
		{
			thunk = new BigNumber.GeneratorThunk(callback, arg);
			Native.ExpectSuccess(Native.RSA_generate_key_ex(ptr, bits, e.Handle, thunk.CallbackStruct));
		}

		public byte[] PublicEncrypt(byte[] msg, Padding padding)
		{
			byte[] array = new byte[Size];
			int num = Native.ExpectSuccess(Native.RSA_public_encrypt(msg.Length, msg, array, ptr, (int)padding));
			if (num != array.Length)
			{
				byte[] array2 = new byte[num];
				Buffer.BlockCopy(array, 0, array2, 0, num);
				return array2;
			}
			return array;
		}

		public byte[] PrivateEncrypt(byte[] msg, Padding padding)
		{
			byte[] array = new byte[Size];
			int num = Native.ExpectSuccess(Native.RSA_private_encrypt(msg.Length, msg, array, ptr, (int)padding));
			if (num != array.Length)
			{
				byte[] array2 = new byte[num];
				Buffer.BlockCopy(array, 0, array2, 0, num);
				return array2;
			}
			return array;
		}

		public byte[] PublicDecrypt(byte[] msg, Padding padding)
		{
			byte[] array = new byte[Size];
			int num = Native.ExpectSuccess(Native.RSA_public_decrypt(msg.Length, msg, array, ptr, (int)padding));
			if (num != array.Length)
			{
				byte[] array2 = new byte[num];
				Buffer.BlockCopy(array, 0, array2, 0, num);
				return array2;
			}
			return array;
		}

		public byte[] PrivateDecrypt(byte[] msg, Padding padding)
		{
			byte[] array = new byte[Size];
			int num = Native.ExpectSuccess(Native.RSA_private_decrypt(msg.Length, msg, array, ptr, (int)padding));
			if (num != array.Length)
			{
				byte[] array2 = new byte[num];
				Buffer.BlockCopy(array, 0, array2, 0, num);
				return array2;
			}
			return array;
		}

		public void WritePublicKey(BIO bio)
		{
			Native.ExpectSuccess(Native.PEM_write_bio_RSA_PUBKEY(bio.Handle, ptr));
		}

		public void WritePrivateKey(BIO bio, Cipher enc, PasswordHandler passwd, object arg)
		{
			PasswordThunk passwordThunk = new PasswordThunk(passwd, arg);
			Native.ExpectSuccess(Native.PEM_write_bio_RSAPrivateKey(bio.Handle, ptr, (enc != null) ? enc.Handle : IntPtr.Zero, null, 0, passwordThunk.Callback, IntPtr.Zero));
		}

		public bool Check()
		{
			int num = Native.ExpectSuccess(Native.RSA_check_key(ptr));
			return num == 1;
		}

		public override void Print(BIO bio)
		{
			Native.ExpectSuccess(Native.RSA_print(bio.Handle, ptr, 0));
		}

		protected override void OnDispose()
		{
			Native.RSA_free(ptr);
		}
	}
}
