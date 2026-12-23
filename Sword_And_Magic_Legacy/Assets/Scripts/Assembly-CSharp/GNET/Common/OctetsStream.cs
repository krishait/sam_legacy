using System;
using System.Text;

namespace GNET.Common
{
	public class OctetsStream : Octets
	{
		private static readonly int MAXSPARE = 16384;

		private int pos;

		private int tranpos;

		public OctetsStream()
		{
		}

		public OctetsStream(int size)
			: base(size)
		{
		}

		public OctetsStream(Octets o)
			: base(o)
		{
		}

		public static OctetsStream wrap(Octets o)
		{
			OctetsStream octetsStream = new OctetsStream();
			octetsStream.swap(o);
			return octetsStream;
		}

		public new object Clone()
		{
			OctetsStream octetsStream = (OctetsStream)base.Clone();
			octetsStream.pos = pos;
			octetsStream.tranpos = pos;
			return octetsStream;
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

		public OctetsStream marshal(sbyte x)
		{
			push_back((byte)x);
			return this;
		}

		public OctetsStream marshal(byte x)
		{
			push_back(x);
			return this;
		}

		public OctetsStream marshal(bool b)
		{
			push_back((byte)(b ? 1u : 0u));
			return this;
		}

		public OctetsStream marshal(short x)
		{
			return marshal((ushort)x);
		}

		public OctetsStream marshal(ushort x)
		{
			return marshal((byte)(x >> 8)).marshal((byte)x);
		}

		public OctetsStream marshal(int x)
		{
			return marshal((uint)x);
		}

		public OctetsStream marshal(uint x)
		{
			return marshal((byte)(x >> 24)).marshal((byte)(x >> 16)).marshal((byte)(x >> 8)).marshal((byte)x);
		}

		public OctetsStream marshal(object x)
		{
			return this;
		}

		public OctetsStream marshal(long x)
		{
			return marshal((ulong)x);
		}

		public OctetsStream marshal(ulong x)
		{
			return marshal((byte)(x >> 56)).marshal((byte)(x >> 48)).marshal((byte)(x >> 40)).marshal((byte)(x >> 32))
				.marshal((byte)(x >> 24))
				.marshal((byte)(x >> 16))
				.marshal((byte)(x >> 8))
				.marshal((byte)x);
		}

		public OctetsStream marshal(float x)
		{
			return marshal(BitConverter.ToInt32(BitConverter.GetBytes(x), 0));
		}

		public OctetsStream marshal(double x)
		{
			return marshal(BitConverter.ToInt64(BitConverter.GetBytes(x), 0));
		}

		public OctetsStream compact_uint32(uint x)
		{
			if (x < 64)
			{
				return marshal((sbyte)x);
			}
			if (x < 16384)
			{
				return marshal((ushort)(x | 0x8000));
			}
			if (x < 536870912)
			{
				return marshal(x | 0xC0000000u);
			}
			marshal((sbyte)(-32));
			return marshal(x);
		}

		public OctetsStream compact_sint32(int x)
		{
			if (x >= 0)
			{
				if (x < 64)
				{
					return marshal((byte)x);
				}
				if (x < 8192)
				{
					return marshal((short)(x | 0x8000));
				}
				if (x < 268435456)
				{
					return marshal(x | -1073741824);
				}
				marshal((byte)224);
				return marshal(x);
			}
			if (-x > 0)
			{
				x = -x;
				if (x < 64)
				{
					return marshal((byte)(x | 0x40));
				}
				if (x < 8192)
				{
					return marshal((short)(x | 0xA000));
				}
				if (x < 268435456)
				{
					return marshal(x | -805306368);
				}
				marshal((byte)240);
				return marshal(x);
			}
			marshal((byte)240);
			return marshal(x);
		}

		public OctetsStream marshal(Marshal m)
		{
			return m.marshal(this);
		}

		public OctetsStream marshal(Octets o)
		{
			compact_sint32(o.size());
			insert(size(), o);
			return this;
		}

		public OctetsStream marshal(string str)
		{
			return marshal(str, null);
		}

		public OctetsStream marshal(string str, string charset)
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

		public OctetsStream Begin()
		{
			tranpos = pos;
			return this;
		}

		public OctetsStream Rollback()
		{
			pos = tranpos;
			return this;
		}

		public OctetsStream Commit()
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
			return unmarshal_byte() == 1;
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
			return (ushort)(((b & 0xFF) << 8) | (b2 & 0xFF));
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
			return ((b & 0xFF) << 24) | ((b2 & 0xFF) << 16) | ((b3 & 0xFF) << 8) | ((b4 & 0xFF) << 0);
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
			return (uint)(((b & 0xFF) << 24) | ((b2 & 0xFF) << 16) | ((b3 & 0xFF) << 8) | ((b4 & 0xFF) << 0));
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
			return (((ulong)(int)b & 0xFFuL) << 56) | (((ulong)(int)b2 & 0xFFuL) << 48) | (((ulong)(int)b3 & 0xFFuL) << 40) | (((ulong)(int)b4 & 0xFFuL) << 32) | (((ulong)(int)b5 & 0xFFuL) << 24) | (((ulong)(int)b6 & 0xFFuL) << 16) | (((ulong)(int)b7 & 0xFFuL) << 8) | (((ulong)(int)b8 & 0xFFuL) << 0);
		}

		public float unmarshal_float()
		{
			return BitConverter.ToSingle(BitConverter.GetBytes(unmarshal_int()), 0);
		}

		public double unmarshal_double()
		{
			return BitConverter.ToDouble(BitConverter.GetBytes(unmarshal_long()), 0);
		}

		public uint uncompact_uint32()
		{
			if (pos == size())
			{
				throw new MarshalException();
			}
			switch (getByte(pos) & 0xE0)
			{
			case 224:
				unmarshal_byte();
				return unmarshal_uint();
			case 192:
				return unmarshal_uint() & 0x3FFFFFFF;
			case 128:
			case 160:
				return (uint)(unmarshal_ushort() & -32769);
			default:
				return unmarshal_byte();
			}
		}

		public int uncompact_sint32()
		{
			if (pos == size())
			{
				throw new MarshalException();
			}
			switch (getByte(pos) & 0xF0)
			{
			case 240:
				unmarshal_sbyte();
				return -unmarshal_int();
			case 224:
				unmarshal_sbyte();
				return unmarshal_int();
			case 208:
				return (int)(0L - ((ulong)unmarshal_int() & 0x2FFFFFFFuL));
			case 192:
				return (int)((long)unmarshal_int() & 0x3FFFFFFFL);
			case 160:
			case 176:
				return -((ushort)unmarshal_short() & -40961);
			case 128:
			case 144:
				return (ushort)unmarshal_short() & -32769;
			case 64:
			case 80:
			case 96:
			case 112:
				return -(unmarshal_sbyte() & -65);
			default:
				return unmarshal_sbyte();
			}
		}

		public Octets unmarshal_Octets()
		{
			int num = (int)uncompact_uint32();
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
			int num = (int)uncompact_uint32();
			if (pos + num > size())
			{
				throw new MarshalException();
			}
			byte[] array = new byte[num];
			Array.Copy(base.array(), pos, array, 0, num);
			pos += num;
			return array;
		}

		public OctetsStream marshal(byte[] bytes)
		{
			compact_sint32(bytes.Length);
			insert(size(), bytes);
			return this;
		}

		public OctetsStream unmarshal(ref byte v)
		{
			v = unmarshal_byte();
			return this;
		}

		public OctetsStream unmarshal(ref sbyte v)
		{
			v = unmarshal_sbyte();
			return this;
		}

		public OctetsStream unmarshal(Octets os)
		{
			int num = (int)uncompact_uint32();
			if (pos + num > size())
			{
				throw new MarshalException();
			}
			os.replace(this, pos, num);
			pos += num;
			return this;
		}

		public OctetsStream unmarshal(ref bool v)
		{
			v = unmarshal_boolean();
			return this;
		}

		public OctetsStream unmarshal(ref short v)
		{
			v = unmarshal_short();
			return this;
		}

		public OctetsStream unmarshal(ref ushort v)
		{
			v = unmarshal_ushort();
			return this;
		}

		public OctetsStream unmarshal(ref int v)
		{
			v = unmarshal_int();
			return this;
		}

		public OctetsStream unmarshal(ref uint v)
		{
			v = unmarshal_uint();
			return this;
		}

		public OctetsStream unmarshal(ref long v)
		{
			v = unmarshal_long();
			return this;
		}

		public OctetsStream unmarshal(ref ulong v)
		{
			v = unmarshal_ulong();
			return this;
		}

		public OctetsStream unmarshal(ref float v)
		{
			v = unmarshal_float();
			return this;
		}

		public OctetsStream unmarshal(ref double v)
		{
			v = unmarshal_double();
			return this;
		}

		public string unmarshal_String()
		{
			return unmarshal_String(null);
		}

		public string unmarshal_String(string charset)
		{
			try
			{
				int num = (int)uncompact_uint32();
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

		public OctetsStream unmarshal(Marshal m)
		{
			return m.unmarshal(this);
		}
	}
}
