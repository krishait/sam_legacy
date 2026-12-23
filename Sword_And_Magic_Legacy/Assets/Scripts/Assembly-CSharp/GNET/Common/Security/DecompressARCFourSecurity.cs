using System;
using System.Net;

namespace GNET.Common.Security
{
	public sealed class DecompressARCFourSecurity : Security
	{
		private class Decompress : ICloneable
		{
			private enum MPPC
			{
				CTRL_OFF_EOB = 0,
				MPPC_HIST_LEN = 0x2000
			}

			private byte[] history = new byte[8192];

			private uint histptr;

			private uint l;

			private uint adjust_l;

			private uint blen;

			private uint blen_totol;

			private uint rptr;

			private uint adjust_rptr;

			private Octets legacy_in = new Octets();

			private byte[] lbuf;

			internal Decompress()
			{
				lbuf = legacy_in.array();
			}

			private bool passbits(uint n)
			{
				l += n;
				blen += n;
				if (blen < blen_totol)
				{
					return true;
				}
				l = adjust_l;
				rptr = adjust_rptr;
				return false;
			}

			private uint fetch()
			{
				rptr += l >> 3;
				l &= 7u;
				return (uint)(IPAddress.HostToNetworkOrder(BitConverter.ToInt32(lbuf, (int)rptr)) << (int)l);
			}

			public object Clone()
			{
				Decompress decompress = new Decompress();
				decompress.histptr = histptr;
				decompress.l = l;
				decompress.adjust_l = adjust_l;
				decompress.blen = blen;
				decompress.blen_totol = blen_totol;
				decompress.rptr = rptr;
				decompress.adjust_rptr = adjust_rptr;
				decompress.legacy_in.replace(legacy_in);
				decompress.lbuf = decompress.legacy_in.array();
				Array.Copy(history, decompress.history, history.Length);
				return decompress;
			}

			internal void LameCopy(byte[] arry, int dst, int src, int len)
			{
				if (dst - src > 3)
				{
					while (len > 3)
					{
						byte b = arry[src++];
						byte b2 = arry[src++];
						byte b3 = arry[src++];
						byte b4 = arry[src++];
						arry[dst++] = b;
						arry[dst++] = b2;
						arry[dst++] = b3;
						arry[dst++] = b4;
						len -= 4;
					}
				}
				while (len > 0)
				{
					arry[dst++] = arry[src++];
					len--;
				}
			}

			internal Octets Update(Octets oin)
			{
				legacy_in.insert(legacy_in.size(), oin);
				blen_totol = (uint)(legacy_in.size() * 8 - l);
				legacy_in.reserve(legacy_in.size() + 3);
				lbuf = legacy_in.array();
				rptr = 0u;
				blen = 7u;
				oin.clear();
				uint num = histptr;
				while (blen_totol > blen)
				{
					adjust_l = l;
					adjust_rptr = rptr;
					uint num2 = fetch();
					if (num2 < 2147483648u)
					{
						if (!passbits(8u))
						{
							break;
						}
						history[histptr++] = (byte)(num2 >> 24);
						continue;
					}
					if (num2 < 3221225472u)
					{
						if (!passbits(9u))
						{
							break;
						}
						history[histptr++] = (byte)(((num2 >> 23) | 0x80) & 0xFF);
						continue;
					}
					uint num3 = 0u;
					uint num4 = 0u;
					if (num2 >= 4026531840u)
					{
						if (!passbits(10u))
						{
							break;
						}
						num4 = (num2 >> 22) & 0x3F;
						if (num4 == 0)
						{
							uint num5 = 8 - (l & 7);
							if (num5 < 8 && !passbits(num5))
							{
								break;
							}
							oin.insert(oin.size(), history, (int)num, (int)(histptr - num));
							if (histptr == 8192)
							{
								histptr = 0u;
							}
							num = histptr;
							continue;
						}
					}
					else if (num2 >= 3758096384u)
					{
						if (!passbits(12u))
						{
							break;
						}
						num4 = ((num2 >> 20) & 0xFF) + 64;
					}
					else if (num2 >= 3221225472u)
					{
						if (!passbits(16u))
						{
							break;
						}
						num4 = ((num2 >> 16) & 0x1FFF) + 320;
					}
					num2 = fetch();
					if (num2 < 2147483648u)
					{
						if (!passbits(1u))
						{
							break;
						}
						num3 = 3u;
					}
					else if (num2 < 3221225472u)
					{
						if (!passbits(4u))
						{
							break;
						}
						num3 = 4 | ((num2 >> 28) & 3);
					}
					else if (num2 < 3758096384u)
					{
						if (!passbits(6u))
						{
							break;
						}
						num3 = 8 | ((num2 >> 26) & 7);
					}
					else if (num2 < 4026531840u)
					{
						if (!passbits(8u))
						{
							break;
						}
						num3 = 0x10 | ((num2 >> 24) & 0xF);
					}
					else if (num2 < 4160749568u)
					{
						if (!passbits(10u))
						{
							break;
						}
						num3 = 0x20 | ((num2 >> 22) & 0x1F);
					}
					else if (num2 < 4227858432u)
					{
						if (!passbits(12u))
						{
							break;
						}
						num3 = 0x40 | ((num2 >> 20) & 0x3F);
					}
					else if (num2 < 4261412864u)
					{
						if (!passbits(14u))
						{
							break;
						}
						num3 = 0x80 | ((num2 >> 18) & 0x7F);
					}
					else if (num2 < 4278190080u)
					{
						if (!passbits(16u))
						{
							break;
						}
						num3 = 0x100 | ((num2 >> 16) & 0xFF);
					}
					else if (num2 < 4286578688u)
					{
						if (!passbits(18u))
						{
							break;
						}
						num3 = 0x200 | ((num2 >> 14) & 0x1FF);
					}
					else if (num2 < 4290772992u)
					{
						if (!passbits(20u))
						{
							break;
						}
						num3 = 0x400 | ((num2 >> 12) & 0x3FF);
					}
					else if (num2 < 4292870144u)
					{
						if (!passbits(22u))
						{
							break;
						}
						num3 = 0x800 | ((num2 >> 10) & 0x7FF);
					}
					else
					{
						if (num2 >= 4293918720u)
						{
							l = adjust_l;
							rptr = adjust_rptr;
							break;
						}
						if (!passbits(24u))
						{
							break;
						}
						num3 = 0x1000 | ((num2 >> 8) & 0xFFF);
					}
					if (histptr < num4 || histptr + num3 > 8192)
					{
						break;
					}
					LameCopy(history, (int)histptr, (int)(histptr - num4), (int)num3);
					histptr += num3;
				}
				oin.insert(oin.size(), history, (int)num, (int)(histptr - num));
				legacy_in.erase(0, (int)rptr);
				return oin;
			}
		}

		private ARCFourSecurity arc4 = new ARCFourSecurity();

		private Decompress decompress = new Decompress();

		internal DecompressARCFourSecurity()
		{
			type = 6;
		}

		public override object Clone()
		{
			DecompressARCFourSecurity decompressARCFourSecurity = new DecompressARCFourSecurity();
			decompressARCFourSecurity.arc4 = (ARCFourSecurity)arc4.Clone();
			decompressARCFourSecurity.decompress = (Decompress)decompress.Clone();
			return decompressARCFourSecurity;
		}

		public override void SetParameter(Octets o)
		{
			arc4.SetParameter(o);
		}

		public override Octets Update(Octets o)
		{
			decompress.Update(arc4.Update(o));
			return o;
		}
	}
}
