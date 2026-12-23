using System;
using OpensslLibrary.Core;

namespace OpensslLibrary.X509
{
	public class X509Chain : Stack<X509Certificate>
	{
		public X509Chain()
		{
		}

		public X509Chain(BIO bio)
		{
			IntPtr intPtr = Native.ExpectNonNull(Native.PEM_X509_INFO_read_bio(bio.Handle, IntPtr.Zero, null, IntPtr.Zero));
			using (Stack<X509CertificateInfo> stack = new Stack<X509CertificateInfo>(intPtr, true))
			{
				while (stack.Count > 0)
				{
					using (X509CertificateInfo x509CertificateInfo = stack.Shift())
					{
						X509Certificate certificate = x509CertificateInfo.Certificate;
						if (certificate != null)
						{
							Add(certificate);
						}
					}
				}
			}
		}

		public X509Chain(string pem)
			: this(new BIO(pem))
		{
		}

		public X509Certificate FindByIssuerAndSerial(X509Name issuer, int serial)
		{
			using (Asn1Integer asn1Integer = new Asn1Integer(serial))
			{
				IntPtr intPtr = Native.X509_find_by_issuer_and_serial(ptr, issuer.Handle, asn1Integer.Handle);
				if (intPtr == IntPtr.Zero)
				{
					return null;
				}
				X509Certificate x509Certificate = new X509Certificate(intPtr, true);
				x509Certificate.AddRef();
				return x509Certificate;
			}
		}

		public X509Certificate FindBySubject(X509Name subject)
		{
			IntPtr intPtr = Native.X509_find_by_subject(ptr, subject.Handle);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			X509Certificate x509Certificate = new X509Certificate(intPtr, true);
			x509Certificate.AddRef();
			return x509Certificate;
		}
	}
}
