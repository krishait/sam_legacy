using System;
using System.Collections.Generic;
using OpensslLibrary.Core;

namespace OpensslLibrary.X509
{
	public class X509List : List<X509Certificate>
	{
		public X509List()
		{
		}

		public X509List(BIO bio)
		{
			IntPtr ptr = Native.ExpectNonNull(Native.PEM_X509_INFO_read_bio(bio.Handle, IntPtr.Zero, null, IntPtr.Zero));
			using (OpensslLibrary.Core.Stack<X509CertificateInfo> stack = new OpensslLibrary.Core.Stack<X509CertificateInfo>(ptr, true))
			{
				while (stack.Count > 0)
				{
					using (X509CertificateInfo x509CertificateInfo = stack.Shift())
					{
						if (x509CertificateInfo.Certificate != null)
						{
							Add(x509CertificateInfo.Certificate);
						}
					}
				}
			}
		}

		public X509List(string pem)
			: this(new BIO(pem))
		{
		}

		public X509List(byte[] der)
		{
			BIO bIO = new BIO(der);
			while (bIO.NumberRead < der.Length)
			{
				X509Certificate item = X509Certificate.FromDER(bIO);
				Add(item);
			}
		}
	}
}
