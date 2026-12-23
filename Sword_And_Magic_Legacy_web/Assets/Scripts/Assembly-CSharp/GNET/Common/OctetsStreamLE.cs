using System;
using System.Text;

namespace GNET.Common
{
	public class OctetsStreamLE : Octets
	{
		private static readonly int MAXSPARE = 16384;

		private int pos;

		private int tranpos;

		public OctetsStreamLE()
		{
		}

		public OctetsStreamLE(int size)
			: base(size)
		{
		}

		public OctetsStreamLE(Octets o)
			: base(o)
		{
		}

		public static OctetsStreamLE wrap(Octets o)
		{
			OctetsStreamLE octetsStreamLE = new OctetsStreamLE();
			octetsStreamLE.swap(o);
			return octetsStreamLE;
		}

		public new object Clone()
		{
			OctetsStreamLE octetsStreamLE = wrap(this);
			octetsStreamLE.pos = pos;
			octetsStreamLE.tranpos = pos;
			return octetsStreamLE;
		}

		public bool eos()
		{
			return pos == size();
		}

		public int position(int pos)
		{
			this.pos = pos;
			return this.pos;
		}

		public int position()
		{
			return pos;
		}

		public int remain()
		{
			return size() - pos;
		}

		public OctetsStreamLE marshal(sbyte x)
		{
			push_back((byte)x);
			return this;
		}

		public OctetsStreamLE marshal(byte x)
		{
			push_back(x);
			return this;
		}

		public OctetsStreamLE marshal(bool b)
		{
			push_back((byte)(b ? 1u : 0u));
			return this;
		}

		public OctetsStreamLE marshal(short x)
		{
			return marshal((ushort)x);
		}

		public OctetsStreamLE marshal(ushort x)
		{
			return marshal((byte)x).marshal((byte)(x >> 8));
		}

		public OctetsStreamLE marshal(int x)
		{
			return marshal((uint)x);
		}

		public OctetsStreamLE marshal(uint x)
		{
			return marshal((byte)x).marshal((byte)(x >> 8)).marshal((byte)(x >> 16)).marshal((byte)(x >> 24));
		}

		public OctetsStreamLE marshal(byte[] x)
		{
			if (x != null)
			{
				for (int i = 0; i < x.Length; i++)
				{
					push_back(x[i]);
				}
			}
			return this;
		}

		public OctetsStreamLE marshal(long x)
		{
			return marshal((ulong)x);
		}

		public OctetsStreamLE marshal(ulong x)
		{
			return marshal((byte)x).marshal((byte)(x >> 8)).marshal((byte)(x >> 16)).marshal((byte)(x >> 24))
				.marshal((byte)(x >> 32))
				.marshal((byte)(x >> 40))
				.marshal((byte)(x >> 48))
				.marshal((byte)(x >> 56));
		}

		public OctetsStreamLE marshal(float x)
		{
			return marshal(BitConverter.ToInt32(BitConverter.GetBytes(x), 0));
		}

		public OctetsStreamLE marshal(double x)
		{
			return marshal(BitConverter.ToInt64(BitConverter.GetBytes(x), 0));
		}

		public OctetsStreamLE marshal(string str)
		{
			return marshal(str, null);
		}

		public OctetsStreamLE marshal(string str, string charset)
		{
			try
			{
				marshal((charset != null) ? Encoding.GetEncoding(charset).GetBytes(str) : Encoding.Default.GetBytes(str));
				return this;
			}
			catch (Exception ex)
			{
				throw new SystemException(ex.Message);
			}
		}

		public OctetsStreamLE Begin()
		{
			tranpos = pos;
			return this;
		}

		public OctetsStreamLE Rollback()
		{
			pos = tranpos;
			return this;
		}

		public OctetsStreamLE Commit()
		{
			if (pos >= MAXSPARE)
			{
				erase(0, pos);
				pos = 0;
			}
			return this;
		}

		public byte unmarshal_byte()
		{
			if (pos + 1 > size())
			{
				throw new MarshalException();
			}
			return getByte(pos++);
		}

		public sbyte unmarshal_sbyte()
		{
			if (pos + 1 > size())
			{
				throw new MarshalException();
			}
			return (sbyte)getByte(pos++);
		}

		public bool unmarshal_boolean()
		{
			return unmarshal_byte() != 0;
		}

		public short unmarshal_short()
		{
			return (short)unmarshal_ushort();
		}

		public ushort unmarshal_ushort()
		{
			if (pos + 2 > size())
			{
				throw new MarshalException();
			}
			byte b = getByte(pos++);
			byte b2 = getByte(pos++);
			return (ushort)(((b2 & 0xFF) << 8) | (b & 0xFF));
		}

		public int unmarshal_int()
		{
			if (pos + 4 > size())
			{
				throw new MarshalException();
			}
			byte b = getByte(pos++);
			byte b2 = getByte(pos++);
			byte b3 = getByte(pos++);
			byte b4 = getByte(pos++);
			return ((b4 & 0xFF) << 24) | ((b3 & 0xFF) << 16) | ((b2 & 0xFF) << 8) | ((b & 0xFF) << 0);
		}

		public uint unmarshal_uint()
		{
			if (pos + 4 > size())
			{
				throw new MarshalException();
			}
			byte b = getByte(pos++);
			byte b2 = getByte(pos++);
			byte b3 = getByte(pos++);
			byte b4 = getByte(pos++);
			return (uint)(((b4 & 0xFF) << 24) | ((b3 & 0xFF) << 16) | ((b2 & 0xFF) << 8) | ((b & 0xFF) << 0));
		}

		public long unmarshal_long()
		{
			return (long)unmarshal_ulong();
		}

		public ulong unmarshal_ulong()
		{
			if (pos + 8 > size())
			{
				throw new MarshalException();
			}
			byte b = getByte(pos++);
			byte b2 = getByte(pos++);
			byte b3 = getByte(pos++);
			byte b4 = getByte(pos++);
			byte b5 = getByte(pos++);
			byte b6 = getByte(pos++);
			byte b7 = getByte(pos++);
			byte b8 = getByte(pos++);
			return (((ulong)(int)b8 & 0xFFuL) << 56) | (((ulong)(int)b7 & 0xFFuL) << 48) | (((ulong)(int)b6 & 0xFFuL) << 40) | (((ulong)(int)b5 & 0xFFuL) << 32) | (((ulong)(int)b4 & 0xFFuL) << 24) | (((ulong)(int)b3 & 0xFFuL) << 16) | (((ulong)(int)b2 & 0xFFuL) << 8) | (((ulong)(int)b & 0xFFuL) << 0);
		}

		public float unmarshal_float()
		{
			return BitConverter.ToSingle(BitConverter.GetBytes(unmarshal_int()), 0);
		}

		public double unmarshal_double()
		{
			return BitConverter.ToDouble(BitConverter.GetBytes(unmarshal_long()), 0);
		}

		public Octets unmarshal_Octets()
		{
			int num = (int)unmarshal_uint();
			if (pos + num > size())
			{
				throw new MarshalException();
			}
			Octets result = new Octets(this, pos, num);
			pos += num;
			return result;
		}

		public byte[] unmarshal_bytes()
		{
			int num = (int)unmarshal_uint();
			if (pos + num > size())
			{
				throw new MarshalException();
			}
			byte[] array = new byte[num];
			Array.Copy(base.array(), pos, array, 0, num);
			pos += num;
			return array;
		}

		public OctetsStreamLE unmarshal(ref byte v)
		{
			v = unmarshal_byte();
			return this;
		}

		public OctetsStreamLE unmarshal(ref sbyte v)
		{
			v = unmarshal_sbyte();
			return this;
		}

		public OctetsStreamLE unmarshal(Octets os)
		{
			int num = (int)unmarshal_uint();
			if (pos + num > size())
			{
				throw new MarshalException();
			}
			os.replace(this, pos, num);
			pos += num;
			return this;
		}

		public OctetsStreamLE unmarshal(ref bool v)
		{
			v = unmarshal_boolean();
			return this;
		}

		public OctetsStreamLE unmarshal(ref short v)
		{
			v = unmarshal_short();
			return this;
		}

		public OctetsStreamLE unmarshal(ref ushort v)
		{
			v = unmarshal_ushort();
			return this;
		}

		public OctetsStreamLE unmarshal(ref int v)
		{
			v = unmarshal_int();
			return this;
		}

		public OctetsStreamLE unmarshal(ref uint v)
		{
			v = unmarshal_uint();
			return this;
		}

		public OctetsStreamLE unmarshal(ref long v)
		{
			v = unmarshal_long();
			return this;
		}

		public OctetsStreamLE unmarshal(ref ulong v)
		{
			v = unmarshal_ulong();
			return this;
		}

		public OctetsStreamLE unmarshal(ref float v)
		{
			v = unmarshal_float();
			return this;
		}

		public OctetsStreamLE unmarshal(ref double v)
		{
			v = unmarshal_double();
			return this;
		}

		public string unmarshal_String(string charset)
		{
			try
			{
				int num = (int)unmarshal_uint();
				if (pos + num > size())
				{
					throw new MarshalException();
				}
				int num2 = pos;
				pos += num;
				return (charset != null) ? string.Copy(getString(num2, num, charset)) : string.Copy(getString(num2, num));
			}
			catch (Exception ex)
			{
				throw new SystemException(ex.Message);
			}
		}
	}
}
