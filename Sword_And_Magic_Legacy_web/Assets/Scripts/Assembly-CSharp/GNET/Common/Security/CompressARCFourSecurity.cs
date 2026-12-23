using System;
using System.Net;

namespace GNET.Common.Security
{
	public sealed class CompressARCFourSecurity : Security
	{
		private class Compress : ICloneable
		{
			private enum MPPC
			{
				CTRL_OFF_EOB = 0,
				MPPC_HIST_LEN = 0x2000
			}

			private byte[] history = new byte[8192];

			private uint histptr;

			private uint[] hash = new uint[256];

			private uint legacy_in;

			internal Compress()
			{
			}

			private void putbits(byte[] buf, ref uint pos, uint val, uint n, ref uint l)
			{
				l += n;
				int value = IPAddress.HostToNetworkOrder((int)(val << (int)(32 - l))) | buf[pos];
				Array.Copy(BitConverter.GetBytes(value), 0L, buf, pos, 4L);
				pos += l >> 3;
				l &= 7u;
			}

			private void putlit(byte[] buf, ref uint pos, uint c, ref uint l)
			{
				if (c < 128)
				{
					putbits(buf, ref pos, c, 8u, ref l);
				}
				else
				{
					putbits(buf, ref pos, (c & 0x7F) | 0x100, 9u, ref l);
				}
			}

			private void putoff(byte[] buf, ref uint pos, uint off, ref uint l)
			{
				if (off < 64)
				{
					putbits(buf, ref pos, 0x3C0 | off, 10u, ref l);
				}
				else if (off < 320)
				{
					putbits(buf, ref pos, 0xE00 | (off - 64), 12u, ref l);
				}
				else
				{
					putbits(buf, ref pos, 0xC000 | (off - 320), 16u, ref l);
				}
			}

			private bool compare_short(uint p, uint s)
			{
				return history[p] == history[s] && history[p + 1] == history[s + 1];
			}

			private void compress_block(byte[] obuf, ref uint pos, uint isize)
			{
				uint num = histptr + isize;
				uint num2 = histptr;
				uint l = 0u;
				obuf[pos] = 0;
				while (num - num2 > 2)
				{
					uint num3 = hash[history[num2]];
					hash[history[num2]] = num2;
					if (num3 >= num2)
					{
						putlit(obuf, ref pos, history[histptr++], ref l);
						num2 = histptr;
						continue;
					}
					if (!compare_short(num3, num2++))
					{
						putlit(obuf, ref pos, history[histptr++], ref l);
						continue;
					}
					if (history[num3 + 1] != history[++num2])
					{
						putlit(obuf, ref pos, history[histptr++], ref l);
						num2 = histptr;
						continue;
					}
					num3++;
					for (num2++; num2 < num && history[num3] == history[num2]; num2++)
					{
						num3++;
					}
					uint num4 = num2 - histptr;
					histptr = num2;
					putoff(obuf, ref pos, num2 - num3, ref l);
					if (num4 < 4)
					{
						putbits(obuf, ref pos, 0u, 1u, ref l);
					}
					else if (num4 < 8)
					{
						putbits(obuf, ref pos, 8 | (num4 & 3), 4u, ref l);
					}
					else if (num4 < 16)
					{
						putbits(obuf, ref pos, 0x30 | (num4 & 7), 6u, ref l);
					}
					else if (num4 < 32)
					{
						putbits(obuf, ref pos, 0xE0 | (num4 & 0xF), 8u, ref l);
					}
					else if (num4 < 64)
					{
						putbits(obuf, ref pos, 0x3C0 | (num4 & 0x1F), 10u, ref l);
					}
					else if (num4 < 128)
					{
						putbits(obuf, ref pos, 0xF80 | (num4 & 0x3F), 12u, ref l);
					}
					else if (num4 < 256)
					{
						putbits(obuf, ref pos, 0x3F00 | (num4 & 0x7F), 14u, ref l);
					}
					else if (num4 < 512)
					{
						putbits(obuf, ref pos, 0xFE00 | (num4 & 0xFF), 16u, ref l);
					}
					else if (num4 < 1024)
					{
						putbits(obuf, ref pos, 0x3FC00 | (num4 & 0x1FF), 18u, ref l);
					}
					else if (num4 < 2048)
					{
						putbits(obuf, ref pos, 0xFF800 | (num4 & 0x3FF), 20u, ref l);
					}
					else if (num4 < 4096)
					{
						putbits(obuf, ref pos, 0x3FF000 | (num4 & 0x7FF), 22u, ref l);
					}
					else if (num4 < 8192)
					{
						putbits(obuf, ref pos, 0xFFE000 | (num4 & 0xFFF), 24u, ref l);
					}
				}
				switch (num - num2)
				{
				case 2u:
					putlit(obuf, ref pos, history[histptr++], ref l);
					putlit(obuf, ref pos, history[histptr++], ref l);
					break;
				case 1u:
					putlit(obuf, ref pos, history[histptr++], ref l);
					break;
				}
				putoff(obuf, ref pos, 0u, ref l);
				if (l != 0)
				{
					putbits(obuf, ref pos, 0u, 8 - l, ref l);
				}
				legacy_in = 0u;
			}

			public object Clone()
			{
				Compress compress = new Compress();
				compress.histptr = histptr;
				compress.legacy_in = legacy_in;
				Array.Copy(history, compress.history, history.Length);
				Array.Copy(hash, compress.hash, hash.Length);
				return compress;
			}

			internal Octets Update(Octets oin)
			{
				Octets octets = new Octets();
				uint num = 0u;
				uint pos = 0u;
				byte[] sourceArray = oin.array();
				uint num2 = (uint)oin.size();
				uint num3 = 8192 - histptr - legacy_in;
				if (num2 >= num3)
				{
					octets.resize((int)((num2 + legacy_in) * 9) / 8 + 6);
					byte[] obuf = octets.array();
					Array.Copy(sourceArray, num, history, histptr + legacy_in, num3);
					num2 -= num3;
					num += num3;
					compress_block(obuf, ref pos, num3 + legacy_in);
					histptr = 0u;
					while (num2 >= 8192)
					{
						Array.Copy(sourceArray, num, history, histptr, 8192L);
						compress_block(obuf, ref pos, 8192u);
						histptr = 0u;
						num2 -= 8192;
						num += 8192;
					}
					octets.resize((int)pos);
				}
				Array.Copy(sourceArray, num, history, histptr + legacy_in, num2);
				legacy_in += num2;
				return oin.swap(octets);
			}

			internal Octets Final(Octets oin)
			{
				if (oin.size() == 0 && legacy_in == 0)
				{
					return oin;
				}
				Octets octets = Update(oin);
				int num = octets.size();
				octets.reserve(num + (int)(legacy_in * 9) / 8 + 6);
				byte[] obuf = octets.array();
				uint pos = (uint)num;
				compress_block(obuf, ref pos, legacy_in);
				octets.resize((int)pos);
				return oin.swap(octets);
			}
		}

		private ARCFourSecurity arc4 = new ARCFourSecurity();

		private Compress compress = new Compress();

		internal CompressARCFourSecurity()
		{
			type = 5;
		}

		public override object Clone()
		{
			CompressARCFourSecurity compressARCFourSecurity = new CompressARCFourSecurity();
			compressARCFourSecurity.arc4 = (ARCFourSecurity)arc4.Clone();
			compressARCFourSecurity.compress = (Compress)compress.Clone();
			return compressARCFourSecurity;
		}

		public override void SetParameter(Octets o)
		{
			arc4.SetParameter(o);
		}

		public override Octets Update(Octets o)
		{
			arc4.Update(compress.Final(o));
			return o;
		}
	}
}
