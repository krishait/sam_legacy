using System;
using System.Globalization;

namespace OpensslLibrary.Core
{
	internal class Asn1DateTime : Base
	{
		public DateTime DateTime
		{
			get
			{
				return ToDateTime(ptr);
			}
			set
			{
				long t = DateTimeToTimeT(value.ToUniversalTime());
				Native.ASN1_TIME_set(ptr, t);
			}
		}

		internal Asn1DateTime(IntPtr ptr, bool takeOwnership)
			: base(ptr, takeOwnership)
		{
		}

		public Asn1DateTime()
			: base(Native.ASN1_TIME_new(), true)
		{
		}

		public Asn1DateTime(DateTime dateTime)
			: this()
		{
			DateTime = dateTime;
		}

		protected override void OnDispose()
		{
			Native.ASN1_TIME_free(ptr);
		}

		public static DateTime ToDateTime(IntPtr ptr)
		{
			return AsnTimeToDateTime(ptr).ToLocalTime();
		}

		private long DateTimeToTimeT(DateTime value)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
			return (value.Ticks - dateTime.Ticks) / 10000000;
		}

		private static DateTime AsnTimeToDateTime(IntPtr ptr)
		{
			string s;
			using (BIO bIO = BIO.MemoryBuffer())
			{
				Native.ExpectSuccess(Native.ASN1_UTCTIME_print(bIO.Handle, ptr));
				s = bIO.ReadString();
			}
			string[] formats = new string[2] { "MMM  d HH:mm:ss yyyy G\\MT", "MMM dd HH:mm:ss yyyy G\\MT" };
			return DateTime.ParseExact(s, formats, new DateTimeFormatInfo(), DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
		}
	}
}
