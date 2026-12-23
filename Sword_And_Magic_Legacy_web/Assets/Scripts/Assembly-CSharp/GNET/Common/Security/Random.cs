using System;

namespace GNET.Common.Security
{
	public sealed class Random : Security
	{
		private static System.Random r = new System.Random();

		internal Random()
		{
			type = 0;
		}

		public override Octets Update(Octets o)
		{
			r.NextBytes(o.array());
			return o;
		}

		public override object Clone()
		{
			return this;
		}
	}
}
