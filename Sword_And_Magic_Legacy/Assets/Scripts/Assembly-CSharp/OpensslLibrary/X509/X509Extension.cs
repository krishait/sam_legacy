using System;
using OpensslLibrary.Core;

namespace OpensslLibrary.X509
{
	public class X509Extension : BaseValueType, IStackable
	{
		public string Name
		{
			get
			{
				return Native.OBJ_nid2ln(NID);
			}
		}

		public int NID
		{
			get
			{
				IntPtr intPtr = Native.X509_EXTENSION_get_object(ptr);
				if (intPtr != IntPtr.Zero)
				{
					return Native.OBJ_obj2nid(intPtr);
				}
				return 0;
			}
		}

		public bool IsCritical
		{
			get
			{
				int num = Native.X509_EXTENSION_get_critical(ptr);
				return num == 1;
			}
		}

		public byte[] Data
		{
			get
			{
				using (Asn1String asn1String = new Asn1String(Native.X509_EXTENSION_get_data(ptr), false))
				{
					return asn1String.Data;
				}
			}
		}

		public X509Extension()
			: base(Native.ExpectNonNull(Native.X509_EXTENSION_new()), true)
		{
		}

		internal X509Extension(IStack stack, IntPtr ptr)
			: base(ptr, true)
		{
		}

		public X509Extension(X509Certificate issuer, X509Certificate subject, string name, bool critical, string value)
			: base(IntPtr.Zero, true)
		{
			using (X509V3Context x509V3Context = new X509V3Context(issuer, subject, null))
			{
				ptr = Native.ExpectNonNull(Native.X509V3_EXT_conf_nid(IntPtr.Zero, x509V3Context.Handle, Native.TextToNID(name), value));
			}
		}

		protected override void OnDispose()
		{
			Native.X509_EXTENSION_free(ptr);
		}

		public override void Print(BIO bio)
		{
			Native.X509V3_EXT_print(bio.Handle, ptr, 0u, 0);
		}

		internal override IntPtr DuplicateHandle()
		{
			return Native.X509_EXTENSION_dup(ptr);
		}
	}
}
