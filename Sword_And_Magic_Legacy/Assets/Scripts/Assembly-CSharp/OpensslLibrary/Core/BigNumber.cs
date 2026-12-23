using System;
using System.Text;

namespace OpensslLibrary.Core
{
	public class BigNumber : Base, IComparable<BigNumber>
	{
		public delegate int GeneratorHandler(int p, int n, object arg);

		internal class GeneratorThunk
		{
			private Native.bn_gencb_st gencb = new Native.bn_gencb_st();

			private GeneratorHandler OnGenerator;

			private object arg;

			public Native.bn_gencb_st CallbackStruct
			{
				get
				{
					return gencb;
				}
			}

			public GeneratorThunk(GeneratorHandler client, object arg)
			{
				OnGenerator = client;
				this.arg = arg;
				gencb.ver = 2u;
				gencb.arg = IntPtr.Zero;
				gencb.cb = OnGeneratorThunk;
			}

			internal int OnGeneratorThunk(int p, int n, IntPtr arg)
			{
				if (OnGenerator != null)
				{
					try
					{
						return OnGenerator(p, n, this.arg);
					}
					catch (Exception)
					{
						return 0;
					}
				}
				return 1;
			}
		}

		public class Context : Base
		{
			public BigNumber BigNumber
			{
				get
				{
					return new BigNumber(Native.ExpectNonNull(Native.BN_CTX_get(ptr)), false);
				}
			}

			public Context()
				: base(Native.ExpectNonNull(Native.BN_CTX_new()), true)
			{
			}

			public void Start()
			{
				Native.BN_CTX_start(ptr);
			}

			public void End()
			{
				Native.BN_CTX_end(ptr);
			}

			protected override void OnDispose()
			{
				Native.BN_CTX_free(ptr);
			}
		}

		public static BigNumber One = new BigNumber(Native.BN_value_one(), false);

		public static string Options
		{
			get
			{
				return Native.BN_options();
			}
		}

		public int Bits
		{
			get
			{
				return Native.BN_num_bits(ptr);
			}
		}

		public int Bytes
		{
			get
			{
				return (Bits + 7) / 8;
			}
		}

		internal BigNumber(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
		}

		public BigNumber()
			: base(Native.ExpectNonNull(Native.BN_new()), true)
		{
		}

		public BigNumber(BigNumber rhs)
			: base(Native.BN_dup(rhs.ptr), true)
		{
		}

		public BigNumber(uint value)
			: this()
		{
			Native.ExpectSuccess(Native.BN_set_word(ptr, value));
		}

		public static BigNumber FromDecimalString(string str)
		{
			byte[] bytes = Encoding.ASCII.GetBytes(str);
			IntPtr a;
			int num = Native.BN_dec2bn(out a, bytes);
			if (num <= 0)
			{
				throw new OpenSslException();
			}
			return new BigNumber(a, true);
		}

		public static BigNumber FromHexString(string str)
		{
			byte[] bytes = Encoding.ASCII.GetBytes(str);
			IntPtr a;
			int num = Native.BN_hex2bn(out a, bytes);
			if (num <= 0)
			{
				throw new OpenSslException();
			}
			return new BigNumber(a, true);
		}

		public static BigNumber FromArray(byte[] buf)
		{
			IntPtr intPtr = Native.BN_bin2bn(buf, buf.Length, IntPtr.Zero);
			return new BigNumber(Native.ExpectNonNull(intPtr), true);
		}

		public string ToDecimalString()
		{
			return Native.PtrToStringAnsi(Native.BN_bn2dec(ptr), true);
		}

		public string ToHexString()
		{
			return Native.PtrToStringAnsi(Native.BN_bn2hex(ptr), true);
		}

		public static implicit operator uint(BigNumber rhs)
		{
			return Native.BN_get_word(rhs.ptr);
		}

		public static implicit operator BigNumber(uint value)
		{
			return new BigNumber(value);
		}

		public static implicit operator byte[](BigNumber rhs)
		{
			byte[] array = new byte[rhs.Bytes];
			Native.ExpectSuccess(Native.BN_bn2bin(rhs.ptr, array));
			return array;
		}

		public void ToBytes(byte[] bytes)
		{
			Native.ExpectSuccess(Native.BN_bn2bin(ptr, bytes));
		}

		public void Clear()
		{
			Native.BN_clear(ptr);
		}

		public static BigNumber NextRange(BigNumber range)
		{
			BigNumber bigNumber = new BigNumber();
			Native.ExpectSuccess(Native.BN_rand_range(bigNumber.Handle, range.Handle));
			return bigNumber;
		}

		public static BigNumber PseudoNext(int bits, int top, int bottom)
		{
			BigNumber bigNumber = new BigNumber();
			Native.ExpectSuccess(Native.BN_pseudo_rand(bigNumber.Handle, bits, top, bottom));
			return bigNumber;
		}

		public static BigNumber PseudoNextRange(BigNumber range)
		{
			BigNumber bigNumber = new BigNumber();
			Native.ExpectSuccess(Native.BN_pseudo_rand_range(bigNumber.Handle, range.Handle));
			return bigNumber;
		}

		public static BigNumber operator +(BigNumber lhs, BigNumber rhs)
		{
			BigNumber bigNumber = new BigNumber();
			Native.ExpectSuccess(Native.BN_add(bigNumber.Handle, lhs.Handle, rhs.Handle));
			return bigNumber;
		}

		public static BigNumber operator -(BigNumber lhs, BigNumber rhs)
		{
			BigNumber bigNumber = new BigNumber();
			Native.ExpectSuccess(Native.BN_sub(bigNumber.Handle, lhs.Handle, rhs.Handle));
			return bigNumber;
		}

		public static bool operator ==(BigNumber lhs, BigNumber rhs)
		{
			if (object.ReferenceEquals(lhs, rhs))
			{
				return true;
			}
			if ((object)lhs == null || (object)rhs == null)
			{
				return false;
			}
			return lhs.Equals(rhs);
		}

		public static bool operator !=(BigNumber lhs, BigNumber rhs)
		{
			return !(lhs == rhs);
		}

		public override bool Equals(object obj)
		{
			BigNumber bigNumber = obj as BigNumber;
			if ((object)bigNumber == null)
			{
				return false;
			}
			return Native.BN_cmp(ptr, bigNumber.ptr) == 0;
		}

		public override int GetHashCode()
		{
			return ToDecimalString().GetHashCode();
		}

		public override void Print(BIO bio)
		{
			Native.ExpectSuccess(Native.BN_print(bio.Handle, ptr));
		}

		protected override void OnDispose()
		{
			Native.BN_free(ptr);
		}

		public int CompareTo(BigNumber other)
		{
			return Native.BN_cmp(ptr, other.ptr);
		}
	}
}
