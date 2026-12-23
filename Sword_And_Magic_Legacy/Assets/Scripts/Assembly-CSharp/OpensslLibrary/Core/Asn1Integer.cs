using System;

namespace OpensslLibrary.Core
{
	internal class Asn1Integer : Base
	{
		public int Value
		{
			get
			{
				return Native.ASN1_INTEGER_get(ptr);
			}
			set
			{
				Native.ExpectSuccess(Native.ASN1_INTEGER_set(ptr, value));
			}
		}

		internal Asn1Integer(IntPtr ptr, bool takeOwnership)
			: base(ptr, takeOwnership)
		{
		}

		public Asn1Integer()
			: base(Native.ASN1_INTEGER_new(), true)
		{
		}

		public Asn1Integer(int value)
			: this()
		{
			Value = value;
		}

		protected override void OnDispose()
		{
			Native.ASN1_TIME_free(ptr);
		}

		public static int ToInt32(IntPtr ptr)
		{
			return Native.ASN1_INTEGER_get(ptr);
		}
	}
}
