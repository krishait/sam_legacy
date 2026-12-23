using System;
using OpensslLibrary.Crypto;

namespace OpensslLibrary.X509
{
	public class X509CertificateAuthority : IDisposable
	{
		private X509Certificate caCert;

		private CryptoKey caKey;

		private ISequenceNumber serial;

		private Configuration cfg;

		public X509Certificate Certificate
		{
			get
			{
				return caCert;
			}
		}

		public CryptoKey Key
		{
			get
			{
				return caKey;
			}
		}

		public X509CertificateAuthority(X509Certificate caCert, CryptoKey caKey, ISequenceNumber serial, Configuration cfg)
		{
			if (!caCert.CheckPrivateKey(caKey))
			{
				throw new Exception("The specified CA Private Key does match the specified CA Certificate");
			}
			this.caCert = caCert;
			this.caKey = caKey;
			this.serial = serial;
			this.cfg = cfg;
		}

		public static X509CertificateAuthority SelfSigned(Configuration cfg, ISequenceNumber seq, X509Name subject, DateTime start, TimeSpan validity)
		{
			CryptoKey cryptoKey;
			using (DSA dsa = new DSA(true))
			{
				cryptoKey = new CryptoKey(dsa);
			}
			X509Certificate x509Certificate = new X509Certificate(seq.Next(), subject, subject, cryptoKey, start, start + validity);
			if (cfg != null)
			{
				cfg.ApplyExtensions("v3_ca", x509Certificate, x509Certificate, null);
			}
			x509Certificate.Sign(cryptoKey, MessageDigest.DSS1);
			return new X509CertificateAuthority(x509Certificate, cryptoKey, seq, cfg);
		}

		public static X509CertificateAuthority SelfSigned(Configuration cfg, ISequenceNumber seq, CryptoKey key, MessageDigest digest, X509Name subject, DateTime start, TimeSpan validity)
		{
			X509Certificate x509Certificate = new X509Certificate(seq.Next(), subject, subject, key, start, start + validity);
			if (cfg != null)
			{
				cfg.ApplyExtensions("v3_ca", x509Certificate, x509Certificate, null);
			}
			x509Certificate.Sign(key, digest);
			return new X509CertificateAuthority(x509Certificate, key, seq, cfg);
		}

		public static X509CertificateAuthority SelfSigned(ISequenceNumber seq, CryptoKey key, MessageDigest digest, X509Name subject, DateTime start, TimeSpan validity, X509V3ExtensionList extensions)
		{
			X509Certificate x509Certificate = new X509Certificate(seq.Next(), subject, subject, key, start, start + validity);
			if (extensions != null)
			{
				foreach (X509V3ExtensionValue extension in extensions)
				{
					X509Extension ext = new X509Extension(x509Certificate, x509Certificate, extension.Name, extension.IsCritical, extension.Value);
					x509Certificate.AddExtension(ext);
				}
			}
			x509Certificate.Sign(key, digest);
			return new X509CertificateAuthority(x509Certificate, key, seq, null);
		}

		public X509Certificate ProcessRequest(X509Request request, DateTime startTime, DateTime endTime)
		{
			return ProcessRequest(request, startTime, endTime, MessageDigest.DSS1);
		}

		public X509Certificate ProcessRequest(X509Request request, DateTime startTime, DateTime endTime, MessageDigest digest)
		{
			X509Certificate x509Certificate = new X509Certificate(serial.Next(), request.Subject, caCert.Subject, request.PublicKey, startTime, endTime);
			if (cfg != null)
			{
				cfg.ApplyExtensions("v3_ca", caCert, x509Certificate, request);
			}
			x509Certificate.Sign(caKey, digest);
			return x509Certificate;
		}

		public void Dispose()
		{
			if (caKey != null)
			{
				caKey.Dispose();
				caKey = null;
			}
			if (caCert != null)
			{
				caCert.Dispose();
				caCert = null;
			}
			if (cfg != null)
			{
				cfg.Dispose();
				cfg = null;
			}
		}
	}
}
