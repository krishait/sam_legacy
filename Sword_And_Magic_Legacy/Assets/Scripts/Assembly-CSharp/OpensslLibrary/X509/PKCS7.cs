using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;

namespace OpensslLibrary.X509
{
	public class PKCS7 : Base
	{
		private struct _PKCS7
		{
			public IntPtr asn1;

			public int length;

			public int state;

			public int detached;

			public IntPtr type;

			public IntPtr ptr;
		}

		private struct PKCS7_SIGNED
		{
			public IntPtr version;

			public IntPtr md_algs;

			public IntPtr cert;

			public IntPtr crl;

			public IntPtr signer_info;

			public IntPtr contents;
		}

		private struct PKCS7_SIGN_ENVELOPE
		{
			public IntPtr version;

			public IntPtr md_algs;

			public IntPtr cert;

			public IntPtr crl;

			public IntPtr signer_info;

			public IntPtr enc_data;

			public IntPtr recipientinfo;
		}

		private const int NID_pkcs7_signed = 22;

		private const int NID_pkcs7_signedAndEnveloped = 24;

		private const int PKCS7_S_HEADER = 0;

		private const int PKCS7_S_BODY = 1;

		private const int PKCS7_S_TAIL = 2;

		private _PKCS7 raw;

		private Stack<X509Certificate> stack;

		public X509Chain Certificates
		{
			get
			{
				if (stack == null)
				{
					switch (Native.OBJ_obj2nid(raw.type))
					{
					case 22:
						stack = GetStackFromSigned();
						break;
					case 24:
						stack = GetStackFromSignedAndEnveloped();
						break;
					default:
						throw new NotSupportedException();
					}
				}
				X509Chain x509Chain = null;
				if (stack != null)
				{
					x509Chain = new X509Chain();
					foreach (X509Certificate item in stack)
					{
						x509Chain.Add(item);
					}
				}
				return x509Chain;
			}
		}

		private PKCS7(IntPtr ptr)
			: base(ptr, true)
		{
		}

		public static PKCS7 FromDER(BIO bio)
		{
			return new PKCS7(Native.ExpectNonNull(Native.d2i_PKCS7_bio(bio.Handle, IntPtr.Zero)));
		}

		public static PKCS7 FromPEM(BIO bio)
		{
			return new PKCS7(Native.ExpectNonNull(Native.PEM_read_bio_PKCS7(bio.Handle, IntPtr.Zero, null, IntPtr.Zero)));
		}

		private Stack<X509Certificate> GetStackFromSigned()
		{
			return new Stack<X509Certificate>(((PKCS7_SIGNED)Marshal.PtrToStructure(raw.ptr, typeof(PKCS7_SIGNED))).cert, false);
		}

		private Stack<X509Certificate> GetStackFromSignedAndEnveloped()
		{
			return new Stack<X509Certificate>(((PKCS7_SIGN_ENVELOPE)Marshal.PtrToStructure(raw.ptr, typeof(PKCS7_SIGN_ENVELOPE))).cert, false);
		}

		protected override void OnDispose()
		{
			Native.PKCS7_free(ptr);
		}

		internal override void OnNewHandle(IntPtr ptr)
		{
			raw = (_PKCS7)Marshal.PtrToStructure(ptr, typeof(_PKCS7));
		}
	}
}
