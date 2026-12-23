using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;

namespace OpensslLibrary.Crypto
{
	public class DSA : Base
	{
		private struct dsa_st
		{
			public int pad;

			public IntPtr version;

			public int write_params;

			public IntPtr p;

			public IntPtr q;

			public IntPtr g;

			public IntPtr pub_key;

			public IntPtr priv_key;

			public IntPtr kinv;

			public IntPtr r;

			public int flags;

			public IntPtr method_mont_p;

			public int references;

			public IntPtr ex_data_sk;

			public int ex_data_dummy;

			public IntPtr meth;

			public IntPtr engine;
		}

		private const int FlagCacheMont_P = 1;

		private const int FlagNoExpConstTime = 2;

		private int counter;

		private IntPtr h;

		private BigNumber.GeneratorThunk thunk;

		private dsa_st Raw
		{
			get
			{
				return (dsa_st)Marshal.PtrToStructure(ptr, typeof(dsa_st));
			}
			set
			{
				Marshal.StructureToPtr(value, ptr, false);
			}
		}

		public BigNumber P
		{
			get
			{
				return new BigNumber(Raw.p, false);
			}
		}

		public BigNumber Q
		{
			get
			{
				return new BigNumber(Raw.q, false);
			}
		}

		public BigNumber G
		{
			get
			{
				return new BigNumber(Raw.g, false);
			}
		}

		public int Size
		{
			get
			{
				return Native.ExpectSuccess(Native.DSA_size(ptr));
			}
		}

		public BigNumber PublicKey
		{
			get
			{
				return new BigNumber(Raw.pub_key, false);
			}
			set
			{
				dsa_st raw = Raw;
				raw.pub_key = Native.BN_dup(value.Handle);
				Raw = raw;
			}
		}

		public BigNumber PrivateKey
		{
			get
			{
				IntPtr priv_key = Raw.priv_key;
				if (priv_key == IntPtr.Zero)
				{
					return null;
				}
				return new BigNumber(priv_key, false);
			}
			set
			{
				dsa_st raw = Raw;
				raw.priv_key = Native.BN_dup(value.Handle);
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

		public int Counter
		{
			get
			{
				return counter;
			}
		}

		public IntPtr H
		{
			get
			{
				return h;
			}
		}

		public bool ConstantTime
		{
			get
			{
				return (Raw.flags & 2) != 0;
			}
			set
			{
				dsa_st raw = Raw;
				if (value)
				{
					raw.flags |= 2;
				}
				else
				{
					raw.flags &= -3;
				}
				Raw = raw;
			}
		}

		internal DSA(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
		}

		public DSA(bool generateKeys)
			: base(Native.ExpectNonNull(Native.DSA_new()), true)
		{
			Native.ExpectSuccess(Native.DSA_generate_parameters_ex(ptr, 512, null, 0, out counter, out h, null));
			if (generateKeys)
			{
				GenerateKeys();
			}
		}

		public DSA(int bits, BigNumber.GeneratorHandler callback, object arg)
			: base(Native.ExpectNonNull(Native.DSA_new()), true)
		{
			thunk = new BigNumber.GeneratorThunk(callback, arg);
			Native.ExpectSuccess(Native.DSA_generate_parameters_ex(ptr, bits, null, 0, out counter, out h, thunk.CallbackStruct));
		}

		public DSA(int bits, byte[] seed, int counter, BigNumber.GeneratorHandler callback, object arg)
			: base(Native.ExpectNonNull(Native.DSA_new()), true)
		{
			this.counter = counter;
			thunk = new BigNumber.GeneratorThunk(callback, arg);
			Native.ExpectSuccess(Native.DSA_generate_parameters_ex(ptr, bits, seed, seed.Length, out this.counter, out h, thunk.CallbackStruct));
		}

		public static DSA FromPublicKey(string pem)
		{
			return FromPublicKey(new BIO(pem));
		}

		public static DSA FromPublicKey(BIO bio)
		{
			return new DSA(Native.ExpectNonNull(Native.PEM_read_bio_DSA_PUBKEY(bio.Handle, IntPtr.Zero, null, IntPtr.Zero)), true);
		}

		public static DSA FromPrivateKey(string pem)
		{
			return FromPrivateKey(new BIO(pem));
		}

		public static DSA FromPrivateKey(BIO bio)
		{
			return new DSA(Native.ExpectNonNull(Native.PEM_read_bio_DSAPrivateKey(bio.Handle, IntPtr.Zero, null, IntPtr.Zero)), true);
		}

		public void GenerateKeys()
		{
			Native.ExpectSuccess(Native.DSA_generate_key(ptr));
		}

		public byte[] Sign(byte[] msg)
		{
			byte[] array = new byte[Size];
			uint siglen;
			Native.ExpectSuccess(Native.DSA_sign(0, msg, msg.Length, array, out siglen, ptr));
			if (array.Length != siglen)
			{
				byte[] array2 = new byte[siglen];
				Buffer.BlockCopy(array, 0, array2, 0, (int)siglen);
				return array2;
			}
			return array;
		}

		public bool Verify(byte[] msg, byte[] sig)
		{
			return Native.ExpectSuccess(Native.DSA_verify(0, msg, msg.Length, sig, sig.Length, ptr)) == 1;
		}

		public void WritePublicKey(BIO bio)
		{
			Native.ExpectSuccess(Native.PEM_write_bio_DSA_PUBKEY(bio.Handle, ptr));
		}

		public void WritePrivateKey(BIO bio, Cipher enc, PasswordHandler passwd, object arg)
		{
			PasswordThunk passwordThunk = new PasswordThunk(passwd, arg);
			Native.ExpectSuccess(Native.PEM_write_bio_DSAPrivateKey(bio.Handle, ptr, (enc != null) ? enc.Handle : IntPtr.Zero, null, 0, passwordThunk.Callback, IntPtr.Zero));
		}

		public override void Print(BIO bio)
		{
			Native.ExpectSuccess(Native.DSA_print(bio.Handle, ptr, 0));
		}

		protected override void OnDispose()
		{
			Native.DSA_free(ptr);
		}

		public override bool Equals(object obj)
		{
			DSA dSA = obj as DSA;
			if (dSA == null)
			{
				return false;
			}
			if (!(P == dSA.P) || !(Q == dSA.Q) || !(G == dSA.G))
			{
				return false;
			}
			if (PublicKey != dSA.PublicKey)
			{
				return false;
			}
			BigNumber privateKey = PrivateKey;
			BigNumber privateKey2 = dSA.PrivateKey;
			if (privateKey == null || privateKey2 == null)
			{
				return true;
			}
			return privateKey == privateKey2;
		}

		public override int GetHashCode()
		{
			int num = P.GetHashCode() ^ Q.GetHashCode() ^ G.GetHashCode() ^ PublicKey.GetHashCode();
			if (PrivateKey != null)
			{
				num ^= PrivateKey.GetHashCode();
			}
			return num;
		}
	}
}
