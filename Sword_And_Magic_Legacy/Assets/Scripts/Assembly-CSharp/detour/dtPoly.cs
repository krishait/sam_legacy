using System.IO;

namespace detour
{
	public class dtPoly
	{
		public uint firstLink;

		public ushort[] verts = new ushort[Globals.DT_VERTS_PER_POLYGON];

		public ushort[] neis = new ushort[Globals.DT_VERTS_PER_POLYGON];

		public ushort flags;

		public byte vertCount;

		public byte areaAndtype;

		public void setArea(byte a)
		{
			areaAndtype = (byte)((areaAndtype & 0xC0) | (a & 0x3F));
		}

		public void setType(byte t)
		{
			areaAndtype = (byte)((areaAndtype & 0x3F) | (t << 6));
		}

		public byte getArea()
		{
			return (byte)(areaAndtype & 0x3F);
		}

		public byte getType()
		{
			return (byte)(areaAndtype >> 6);
		}

		public void load(Stream stream)
		{
			Globals.read_uint32(stream, ref firstLink);
			Globals.read_uint16s(stream, verts, Globals.DT_VERTS_PER_POLYGON);
			Globals.read_uint16s(stream, neis, Globals.DT_VERTS_PER_POLYGON);
			Globals.read_uint16(stream, ref flags);
			vertCount = (byte)stream.ReadByte();
			areaAndtype = (byte)stream.ReadByte();
		}
	}
}
