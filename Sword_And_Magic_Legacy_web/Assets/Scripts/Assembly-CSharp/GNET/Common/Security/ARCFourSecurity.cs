using System;

namespace GNET.Common.Security
{
	public sealed class ARCFourSecurity : Security
	{
		private byte[] perm = new byte[256];

		private byte index1;

		private byte index2;

		internal ARCFourSecurity()
		{
			type = 2;
		}

		public override object Clone()
		{
			ARCFourSecurity aRCFourSecurity = new ARCFourSecurity();
			Array.Copy(perm, 0, aRCFourSecurity.perm, 0, 256);
			return aRCFourSecurity;
		}

		public override void SetParameter(Octets o)
		{
			int num = o.size();
			byte b = 0;
			for (int i = 0; i < 256; i++)
			{
				perm[i] = (byte)i;
			}
			for (int j = 0; j < 256; j++)
			{
				b += perm[j];
				b += o.getByte(j % num);
				byte b2 = perm[j];
				perm[j] = perm[b & 0xFF];
				perm[b & 0xFF] = b2;
			}
			index1 = (index2 = 0);
		}

		public override Octets Update(Octets o)
		{
			int num = o.size();
			for (int i = 0; i < num; i++)
			{
				index2 += perm[++index1 & 0xFF];
				byte b = perm[index1 & 0xFF];
				perm[index1 & 0xFF] = perm[index2 & 0xFF];
				perm[index2 & 0xFF] = b;
				byte b2 = (byte)(perm[index1 & 0xFF] + perm[index2 & 0xFF]);
				o.setByte(i, (byte)(o.getByte(i) ^ perm[b2 & 0xFF]));
			}
			return o;
		}
	}
}
