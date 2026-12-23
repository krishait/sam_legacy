using System;
using System.Security.Cryptography;

namespace GNET.Common.Security
{
	public sealed class MD5Hash : Security
	{
		private readonly MD5 md5 = MD5.Create();

		private Octets context = new Octets();

		internal MD5Hash()
		{
			type = 3;
		}

		public override object Clone()
		{
			MD5Hash mD5Hash = new MD5Hash();
			mD5Hash.context.replace(context);
			return mD5Hash;
		}

		public override Octets Update(Octets o)
		{
			context.insert(context.size(), o);
			return o;
		}

		public override Octets Final(Octets digest)
		{
			digest.replace(md5.ComputeHash(context.getBytes()));
			context.clear();
			return digest;
		}

		public static Octets Digest(Octets o)
		{
			try
			{
				return new Octets(MD5.Create().ComputeHash(o.getBytes()));
			}
			catch (Exception)
			{
			}
			return new Octets();
		}
	}
}
