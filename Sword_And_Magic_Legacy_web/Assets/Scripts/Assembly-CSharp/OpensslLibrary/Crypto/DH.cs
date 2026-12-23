using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;

namespace OpensslLibrary.Crypto
{
	public class DH : Base
	{
		[Flags]
		public enum CheckCode
		{
			CheckP_NotPrime = 1,
			CheckP_NotSafePrime = 2,
			UnableToCheckGenerator = 4,
			NotSuitableGenerator = 8
		}

		private struct dh_st
		{
			public int pad;

			public int version;

			public IntPtr p;

			public IntPtr g;

			public int length;

			public IntPtr pub_key;

			public IntPtr priv_key;

			public int flags;

			public IntPtr method_mont_p;

			public IntPtr q;

			public IntPtr j;

			public IntPtr seed;

			public int seedlen;

			public IntPtr counter;

			public int references;

			public IntPtr ex_data_sk;

			public int ex_data_dummy;

			public IntPtr meth;

			public IntPtr engine;
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate IntPtr DH_new_delegate();

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate IntPtr d2i_DHparams_delegate(out IntPtr a, IntPtr pp, int length);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int i2d_DHparams_delegate(IntPtr a, IntPtr pp);

		public const int Generator2 = 2;

		public const int Generator5 = 5;

		private const int FlagCacheMont_P = 1;

		private const int FlagNoExpConstTime = 2;

		private BigNumber.GeneratorThunk thunk;

		private dh_st Raw
		{
			get
			{
				return (dh_st)Marshal.PtrToStructure(ptr, typeof(dh_st));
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
			set
			{
				dh_st raw = Raw;
				raw.p = Native.BN_dup(value.Handle);
				Raw = raw;
			}
		}

		public BigNumber G
		{
			get
			{
				return new BigNumber(Raw.g, false);
			}
			set
			{
				dh_st raw = Raw;
				raw.g = Native.BN_dup(value.Handle);
				Raw = raw;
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
				dh_st raw = Raw;
				raw.pub_key = Native.BN_dup(value.Handle);
				Raw = raw;
			}
		}

		public BigNumber PrivateKey
		{
			get
			{
				return new BigNumber(Raw.priv_key, false);
			}
			set
			{
				dh_st raw = Raw;
				raw.priv_key = Native.BN_dup(value.Handle);
				Raw = raw;
			}
		}

		public string PEM
		{
			get
			{
				using (BIO bIO = BIO.MemoryBuffer())
				{
					WriteParametersPEM(bIO);
					return bIO.ReadString();
				}
			}
		}

		public byte[] DER
		{
			get
			{
				using (BIO bIO = BIO.MemoryBuffer())
				{
					WriteParametersDER(bIO);
					return bIO.ReadBytes((int)bIO.NumberWritten).Array;
				}
			}
		}

		public bool NoExpConstantTime
		{
			get
			{
				return (Raw.flags & 2) != 0;
			}
			set
			{
				dh_st raw = Raw;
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

		internal DH(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
		}

		public DH(int primeLen, int generator)
			: base(Native.ExpectNonNull(Native.DH_generate_parameters(primeLen, generator, IntPtr.Zero, IntPtr.Zero)), true)
		{
		}

		public DH(int primeLen, int generator, BigNumber.GeneratorHandler callback, object arg)
			: base(Native.ExpectNonNull(Native.DH_new()), true)
		{
			thunk = new BigNumber.GeneratorThunk(callback, arg);
			Native.ExpectSuccess(Native.DH_generate_parameters_ex(ptr, primeLen, generator, thunk.CallbackStruct));
		}

		public DH()
			: base(Native.ExpectNonNull(Native.DH_new()), true)
		{
			dh_st raw = Raw;
			raw.p = Native.BN_dup(BigNumber.One.Handle);
			raw.g = Native.BN_dup(BigNumber.One.Handle);
			Raw = raw;
		}

		public DH(BigNumber p, BigNumber g)
			: base(Native.ExpectNonNull(Native.DH_new()), true)
		{
			dh_st raw = Raw;
			raw.p = Native.BN_dup(p.Handle);
			raw.g = Native.BN_dup(g.Handle);
			Raw = raw;
		}

		public DH(BigNumber p, BigNumber g, BigNumber pub_key, BigNumber priv_key)
			: base(Native.ExpectNonNull(Native.DH_new()), true)
		{
			dh_st raw = Raw;
			raw.p = Native.BN_dup(p.Handle);
			raw.g = Native.BN_dup(g.Handle);
			raw.pub_key = Native.BN_dup(pub_key.Handle);
			raw.priv_key = Native.BN_dup(priv_key.Handle);
			Raw = raw;
		}

		public static DH FromParameters(string pem)
		{
			return FromParametersPEM(new BIO(pem));
		}

		public static DH FromParametersPEM(BIO bio)
		{
			IntPtr intPtr = Native.ExpectNonNull(Native.PEM_read_bio_DHparams(bio.Handle, IntPtr.Zero, null, IntPtr.Zero));
			return new DH(intPtr, true);
		}

		private static IntPtr Managed_DH_new()
		{
			return Native.DH_new();
		}

		private static IntPtr Managed_d2i_DHparams(out IntPtr a, IntPtr pp, int length)
		{
			return Native.d2i_DHparams(out a, pp, length);
		}

		public static DH FromParametersDER(BIO bio)
		{
			DH_new_delegate d = Managed_DH_new;
			d2i_DHparams_delegate d2 = Managed_d2i_DHparams;
			IntPtr functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(d);
			IntPtr functionPointerForDelegate2 = Marshal.GetFunctionPointerForDelegate(d2);
			IntPtr intPtr = Native.ExpectNonNull(Native.ASN1_d2i_bio(functionPointerForDelegate, functionPointerForDelegate2, bio.Handle, IntPtr.Zero));
			return new DH(intPtr, true);
		}

		public void GenerateKeys()
		{
			Native.ExpectSuccess(Native.DH_generate_key(ptr));
		}

		public byte[] ComputeKey(BigNumber pubkey)
		{
			int num = Native.DH_size(ptr);
			byte[] array = new byte[num];
			Native.DH_compute_key(array, pubkey.Handle, ptr);
			return array;
		}

		public void WriteParametersPEM(BIO bio)
		{
			Native.ExpectSuccess(Native.PEM_write_bio_DHparams(bio.Handle, ptr));
		}

		private int Managed_i2d_DHparams(IntPtr a, IntPtr pp)
		{
			return Native.i2d_DHparams(a, pp);
		}

		public void WriteParametersDER(BIO bio)
		{
			i2d_DHparams_delegate d = Managed_i2d_DHparams;
			IntPtr functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(d);
			Native.ExpectSuccess(Native.ASN1_i2d_bio(functionPointerForDelegate, bio.Handle, ptr));
		}

		public override void Print(BIO bio)
		{
			Native.ExpectSuccess(Native.DHparams_print(bio.Handle, ptr));
		}

		public CheckCode Check()
		{
			int codes = 0;
			Native.ExpectSuccess(Native.DH_check(ptr, out codes));
			return (CheckCode)codes;
		}

		protected override void OnDispose()
		{
			Native.DH_free(ptr);
		}
	}
}
