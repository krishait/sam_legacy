using System;
using System.Runtime.InteropServices;

namespace OpensslLibrary.Core
{
	public class Asn1String : BaseValueType, IComparable<Asn1String>
	{
		public int Length
		{
			get
			{
				return Native.ASN1_STRING_length(ptr);
			}
		}

		public byte[] Data
		{
			get
			{
				IntPtr source = Native.ASN1_STRING_data(ptr);
				byte[] array = new byte[Length];
				Marshal.Copy(source, array, 0, array.Length);
				return array;
			}
		}

		public Asn1String()
			: base(Native.ASN1_STRING_type_new(4), true)
		{
		}

		internal Asn1String(IntPtr ptr, bool takeOwnership)
			: base(ptr, takeOwnership)
		{
		}

		public Asn1String(byte[] data)
			: this()
		{
			Native.ExpectSuccess(Native.ASN1_STRING_set(ptr, data, data.Length));
		}

		internal override IntPtr DuplicateHandle()
		{
			return Native.ASN1_STRING_dup(ptr);
		}

		protected override void OnDispose()
		{
			Native.ASN1_STRING_free(ptr);
		}

		public int CompareTo(Asn1String other)
		{
			return Native.ASN1_STRING_cmp(ptr, other.Handle);
		}
	}
}
