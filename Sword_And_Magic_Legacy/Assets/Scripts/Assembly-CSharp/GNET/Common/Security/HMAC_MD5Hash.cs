namespace GNET.Common.Security
{
	public sealed class HMAC_MD5Hash : Security
	{
		private Octets k_opad = new Octets(64);

		private MD5Hash md5hash = new MD5Hash();

		internal HMAC_MD5Hash()
		{
			type = 4;
		}

		public override object Clone()
		{
			HMAC_MD5Hash hMAC_MD5Hash = new HMAC_MD5Hash();
			hMAC_MD5Hash.k_opad.replace(k_opad).reserve(64);
			hMAC_MD5Hash.md5hash = (MD5Hash)md5hash.Clone();
			return hMAC_MD5Hash;
		}

		public override void SetParameter(Octets param)
		{
			Octets octets = new Octets(64);
			int num = param.size();
			if (num > 64)
			{
				Octets octets2 = MD5Hash.Digest(param);
				octets.replace(octets2);
				k_opad.replace(octets2);
				num = octets2.size();
			}
			else
			{
				octets.replace(param);
				k_opad.replace(param);
			}
			int i;
			for (i = 0; i < num; i++)
			{
				octets.setByte(i, (byte)(octets.getByte(i) ^ 0x36));
				k_opad.setByte(i, (byte)(k_opad.getByte(i) ^ 0x5C));
			}
			for (; i < 64; i++)
			{
				octets.setByte(i, 54);
				k_opad.setByte(i, 92);
			}
			octets.resize(64);
			k_opad.resize(64);
			md5hash.Update(octets);
		}

		public override Octets Update(Octets o)
		{
			md5hash.Update(o);
			return o;
		}

		public override Octets Final(Octets digest)
		{
			md5hash.Final(digest);
			MD5Hash mD5Hash = new MD5Hash();
			mD5Hash.Update(k_opad);
			mD5Hash.Update(digest);
			return mD5Hash.Final(digest);
		}
	}
}
