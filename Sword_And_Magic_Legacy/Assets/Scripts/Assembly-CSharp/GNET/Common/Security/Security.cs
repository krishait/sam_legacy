using System;
using System.Collections.Generic;

namespace GNET.Common.Security
{
	public abstract class Security : ICloneable
	{
		private static readonly Dictionary<string, Security> map;

		protected int type;

		static Security()
		{
			map = new Dictionary<string, Security>();
			Security value = new Random();
			map.Add("RANDOM", value);
			map.Add("0", value);
			value = new NullSecurity();
			map.Add("NULLSECURITY", value);
			map.Add("1", value);
			value = new ARCFourSecurity();
			map.Add("ARCFOURSECURITY", value);
			map.Add("2", value);
			value = new MD5Hash();
			map.Add("MD5HASH", value);
			map.Add("3", value);
			value = new HMAC_MD5Hash();
			map.Add("HMAC_MD5HASH", value);
			map.Add("4", value);
			value = new CompressARCFourSecurity();
			map.Add("COMPRESSARCFOURSECURITY", value);
			map.Add("5", value);
			value = new DecompressARCFourSecurity();
			map.Add("DECOMPRESSARCFOURSECURITY", value);
			map.Add("6", value);
		}

		public virtual void SetParameter(Octets o)
		{
		}

		public virtual void GetParameter(Octets o)
		{
		}

		public virtual Octets Update(Octets o)
		{
			return o;
		}

		public virtual Octets Final(Octets o)
		{
			return o;
		}

		public abstract object Clone();

		public static Security Create(string name)
		{
			Security value;
			if (map.TryGetValue(name.ToUpper(), out value))
			{
				return (Security)value.Clone();
			}
			return new NullSecurity();
		}

		public static Security Create(int type)
		{
			return Create(type.ToString());
		}
	}
}
