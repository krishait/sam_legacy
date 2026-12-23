using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;
using OpensslLibrary.Crypto;

namespace OpensslLibrary.X509
{
	public class X509Certificate : BaseCopyableRef<X509Certificate>, IComparable<X509Certificate>, IStackable
	{
		private struct X509_VAL
		{
			public IntPtr notBefore;

			public IntPtr notAfter;
		}

		private struct X509_CINF
		{
			public IntPtr version;

			public IntPtr serialNumber;

			public IntPtr signature;

			public IntPtr issuer;

			public IntPtr validity;

			public IntPtr subject;

			public IntPtr key;

			public IntPtr issuerUID;

			public IntPtr subjectUID;

			public IntPtr extensions;
		}

		private struct X509
		{
			public IntPtr cert_info;

			public IntPtr sig_alg;

			public IntPtr signature;

			public int valid;

			public int references;

			public IntPtr name;

			public IntPtr ex_data_sk;

			public int ex_data_dummy;

			public int ex_pathlen;

			public int ex_pcpathlen;

			public uint ex_flags;

			public uint ex_kusage;

			public uint ex_xkusage;

			public uint ex_nscert;

			public IntPtr skid;

			public IntPtr akid;

			public IntPtr policy_cache;

			public IntPtr rfc3779_addr;

			public IntPtr rfc3779_asid;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
			public byte[] sha1_hash;

			public IntPtr aux;
		}

		private CryptoKey privateKey;

		private X509 Raw
		{
			get
			{
				return (X509)Marshal.PtrToStructure(ptr, typeof(X509));
			}
		}

		private X509_CINF RawCertInfo
		{
			get
			{
				return (X509_CINF)Marshal.PtrToStructure(Raw.cert_info, typeof(X509_CINF));
			}
		}

		private X509_VAL RawValidity
		{
			get
			{
				return (X509_VAL)Marshal.PtrToStructure(RawCertInfo.validity, typeof(X509_VAL));
			}
		}

		public X509Name Subject
		{
			get
			{
				IntPtr intPtr = Native.ExpectNonNull(Native.X509_get_subject_name(ptr));
				X509Name x509Name = new X509Name(intPtr, true);
				x509Name.AddRef();
				return x509Name;
			}
			set
			{
				Native.ExpectSuccess(Native.X509_set_subject_name(ptr, value.Handle));
			}
		}

		public X509Name Issuer
		{
			get
			{
				IntPtr intPtr = Native.ExpectNonNull(Native.X509_get_issuer_name(ptr));
				X509Name x509Name = new X509Name(intPtr, true);
				x509Name.AddRef();
				return x509Name;
			}
			set
			{
				Native.ExpectSuccess(Native.X509_set_issuer_name(ptr, value.Handle));
			}
		}

		public int SerialNumber
		{
			get
			{
				return Asn1Integer.ToInt32(Native.X509_get_serialNumber(ptr));
			}
			set
			{
				using (Asn1Integer asn1Integer = new Asn1Integer(value))
				{
					Native.ExpectSuccess(Native.X509_set_serialNumber(ptr, asn1Integer.Handle));
				}
			}
		}

		public DateTime NotBefore
		{
			get
			{
				return Asn1DateTime.ToDateTime(RawValidity.notBefore);
			}
			set
			{
				using (Asn1DateTime asn1DateTime = new Asn1DateTime(value))
				{
					Native.ExpectSuccess(Native.X509_set_notBefore(ptr, asn1DateTime.Handle));
				}
			}
		}

		public DateTime NotAfter
		{
			get
			{
				return Asn1DateTime.ToDateTime(RawValidity.notAfter);
			}
			set
			{
				using (Asn1DateTime asn1DateTime = new Asn1DateTime(value))
				{
					Native.ExpectSuccess(Native.X509_set_notAfter(ptr, asn1DateTime.Handle));
				}
			}
		}

		public int Version
		{
			get
			{
				return Native.ASN1_INTEGER_get(RawCertInfo.version);
			}
			set
			{
				Native.ExpectSuccess(Native.X509_set_version(ptr, value));
			}
		}

		public CryptoKey PublicKey
		{
			get
			{
				IntPtr intPtr = Native.ExpectNonNull(Native.X509_get_pubkey(ptr));
				return new CryptoKey(intPtr, true);
			}
			set
			{
				Native.ExpectSuccess(Native.X509_set_pubkey(ptr, value.Handle));
			}
		}

		public bool HasPrivateKey
		{
			get
			{
				return privateKey != null;
			}
		}

		public CryptoKey PrivateKey
		{
			get
			{
				return privateKey.CopyRef();
			}
			set
			{
				if (CheckPrivateKey(value))
				{
					privateKey = value.CopyRef();
					return;
				}
				throw new ArgumentException("Private key doesn't correspond to the this certificate");
			}
		}

		public string PEM
		{
			get
			{
				using (BIO bIO = BIO.MemoryBuffer())
				{
					Write(bIO);
					return bIO.ReadString();
				}
			}
		}

		public byte[] DER
		{
			get
			{
				using (BIO bIO = BIO.MemoryBuffer())
				{
					Write_DER(bIO);
					return bIO.ReadBytes((int)bIO.NumberWritten).Array;
				}
			}
		}

		public Stack<X509Extension> Extensions
		{
			get
			{
				if (RawCertInfo.extensions != IntPtr.Zero)
				{
					return new Stack<X509Extension>(RawCertInfo.extensions, false);
				}
				return null;
			}
		}

		internal override CryptoLockTypes LockType
		{
			get
			{
				return CryptoLockTypes.CRYPTO_LOCK_X509;
			}
		}

		internal override Type RawReferenceType
		{
			get
			{
				return typeof(X509);
			}
		}

		internal X509Certificate(IStack stack, IntPtr ptr)
			: base(ptr, true)
		{
		}

		internal X509Certificate(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
		}

		public X509Certificate()
			: base(Native.ExpectNonNull(Native.X509_new()), true)
		{
		}

		public X509Certificate(BIO bio)
			: base(Native.ExpectNonNull(Native.PEM_read_bio_X509(bio.Handle, IntPtr.Zero, null, IntPtr.Zero)), true)
		{
		}

		public X509Certificate(int serial, X509Name subject, X509Name issuer, CryptoKey pubkey, DateTime start, DateTime end)
			: this()
		{
			Version = 2;
			SerialNumber = serial;
			Subject = subject;
			Issuer = issuer;
			PublicKey = pubkey;
			NotBefore = start;
			NotAfter = end;
		}

		public static X509Certificate FromDER(BIO bio)
		{
			IntPtr x = IntPtr.Zero;
			IntPtr intPtr = Native.ExpectNonNull(Native.d2i_X509_bio(bio.Handle, ref x));
			return new X509Certificate(intPtr, true);
		}

		public static X509Certificate FromPKCS7_PEM(BIO bio)
		{
			PKCS7 pKCS = PKCS7.FromPEM(bio);
			X509Chain certificates = pKCS.Certificates;
			if (certificates != null && certificates.Count > 0)
			{
				return new X509Certificate(certificates[0].Handle, false);
			}
			throw new OpenSslException();
		}

		public static X509Certificate FromPKCS7_DER(BIO bio)
		{
			PKCS7 pKCS = PKCS7.FromDER(bio);
			X509Chain certificates = pKCS.Certificates;
			if (certificates != null && certificates.Count > 0)
			{
				return new X509Certificate(certificates[0].Handle, false);
			}
			return null;
		}

		public static X509Certificate FromPKCS12(BIO bio, string password)
		{
			using (PKCS12 pKCS = new PKCS12(bio, password))
			{
				return pKCS.Certificate;
			}
		}

		public void Sign(CryptoKey pkey, MessageDigest digest)
		{
			if (Native.X509_sign(ptr, pkey.Handle, digest.Handle) == 0)
			{
				throw new OpenSslException();
			}
		}

		public bool CheckPrivateKey(CryptoKey pkey)
		{
			return Native.X509_check_private_key(ptr, pkey.Handle) == 1;
		}

		public bool CheckTrust(int id, int flags)
		{
			return Native.X509_check_trust(ptr, id, flags) == 1;
		}

		public bool Verify(CryptoKey pkey)
		{
			int num = Native.X509_verify(ptr, pkey.Handle);
			if (num < 0)
			{
				throw new OpenSslException();
			}
			return num == 1;
		}

		public ArraySegment<byte> Digest(IntPtr type, byte[] digest)
		{
			uint len = (uint)digest.Length;
			Native.ExpectSuccess(Native.X509_digest(ptr, type, digest, ref len));
			return new ArraySegment<byte>(digest, 0, (int)len);
		}

		public ArraySegment<byte> DigestPublicKey(IntPtr type, byte[] digest)
		{
			uint len = (uint)digest.Length;
			Native.ExpectSuccess(Native.X509_pubkey_digest(ptr, type, digest, ref len));
			return new ArraySegment<byte>(digest, 0, (int)len);
		}

		public void Write(BIO bio)
		{
			Native.ExpectSuccess(Native.PEM_write_bio_X509(bio.Handle, ptr));
		}

		public void Write_DER(BIO bio)
		{
			Native.ExpectSuccess(Native.i2d_X509_bio(bio.Handle, ptr));
		}

		public override void Print(BIO bio)
		{
			Native.ExpectSuccess(Native.X509_print(bio.Handle, ptr));
		}

		public X509Request CreateRequest(CryptoKey pkey, MessageDigest digest)
		{
			return new X509Request(Native.ExpectNonNull(Native.X509_to_X509_REQ(ptr, pkey.Handle, digest.Handle)), true);
		}

		public void AddExtension(X509Extension ext)
		{
			Native.ExpectSuccess(Native.X509_add_ext(ptr, ext.Handle, -1));
		}

		public void AddExtension(string name, byte[] value, int crit, uint flags)
		{
			Native.ExpectSuccess(Native.X509_add1_ext_i2d(ptr, Native.TextToNID(name), value, crit, flags));
		}

		public void AddExtensions(Stack<X509Extension> sk_ext)
		{
			foreach (X509Extension item in sk_ext)
			{
				AddExtension(item);
			}
		}

		protected override void OnDispose()
		{
			Native.X509_free(ptr);
			if (privateKey != null)
			{
				privateKey.Dispose();
				privateKey = null;
			}
		}

		public override bool Equals(object obj)
		{
			X509Certificate x509Certificate = obj as X509Certificate;
			if (x509Certificate == null)
			{
				return false;
			}
			return CompareTo(x509Certificate) == 0;
		}

		public override int GetHashCode()
		{
			return Issuer.OneLine.GetHashCode() ^ SerialNumber;
		}

		public int CompareTo(X509Certificate other)
		{
			return Native.X509_cmp(ptr, other.ptr);
		}
	}
}
