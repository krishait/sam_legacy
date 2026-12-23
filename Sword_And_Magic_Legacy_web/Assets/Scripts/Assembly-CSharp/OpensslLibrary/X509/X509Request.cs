using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;
using OpensslLibrary.Crypto;

namespace OpensslLibrary.X509
{
	public class X509Request : Base
	{
		private struct X509_REQ_INFO
		{
			public IntPtr enc_enc;

			public int enc_len;

			public int enc_modified;

			public IntPtr version;

			public IntPtr subject;

			public IntPtr pubkey;

			public IntPtr attributes;
		}

		private struct X509_REQ
		{
			public IntPtr req_info;

			public IntPtr sig_alg;

			public IntPtr signature;

			public int references;
		}

		private X509_REQ Raw
		{
			get
			{
				return (X509_REQ)Marshal.PtrToStructure(ptr, typeof(X509_REQ));
			}
		}

		private X509_REQ_INFO RawInfo
		{
			get
			{
				return (X509_REQ_INFO)Marshal.PtrToStructure(Raw.req_info, typeof(X509_REQ_INFO));
			}
		}

		public int Version
		{
			get
			{
				return Native.ASN1_INTEGER_get(RawInfo.version);
			}
			set
			{
				Native.ExpectSuccess(Native.X509_REQ_set_version(ptr, value));
			}
		}

		public CryptoKey PublicKey
		{
			get
			{
				return new CryptoKey(Native.ExpectNonNull(Native.X509_REQ_get_pubkey(ptr)), true);
			}
			set
			{
				Native.ExpectSuccess(Native.X509_REQ_set_pubkey(ptr, value.Handle));
			}
		}

		public X509Name Subject
		{
			get
			{
				return new X509Name(Native.X509_NAME_dup(RawInfo.subject), true);
			}
			set
			{
				Native.ExpectSuccess(Native.X509_REQ_set_subject_name(ptr, value.Handle));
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

		public X509Request()
			: base(Native.ExpectNonNull(Native.X509_REQ_new()), true)
		{
		}

		internal X509Request(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
		}

		public X509Request(int version, X509Name subject, CryptoKey key)
			: this()
		{
			Version = version;
			Subject = subject;
			PublicKey = key;
		}

		public X509Request(BIO bio)
			: base(Native.ExpectNonNull(Native.PEM_read_bio_X509_REQ(bio.Handle, IntPtr.Zero, null, IntPtr.Zero)), true)
		{
		}

		public X509Request(string pem)
			: this(new BIO(pem))
		{
		}

		public void Sign(CryptoKey pkey, MessageDigest digest)
		{
			if (Native.X509_REQ_sign(ptr, pkey.Handle, digest.Handle) == 0)
			{
				throw new OpenSslException();
			}
		}

		public bool Verify(CryptoKey pkey)
		{
			int num = Native.X509_REQ_verify(ptr, pkey.Handle);
			if (num < 0)
			{
				throw new OpenSslException();
			}
			return num == 1;
		}

		public override void Print(BIO bio)
		{
			Native.ExpectSuccess(Native.X509_REQ_print(bio.Handle, ptr));
		}

		public void Write(BIO bio)
		{
			Native.ExpectSuccess(Native.PEM_write_bio_X509_REQ(bio.Handle, ptr));
		}

		public X509Certificate CreateCertificate(int days, CryptoKey pkey)
		{
			return new X509Certificate(Native.ExpectNonNull(Native.X509_REQ_to_X509(ptr, days, pkey.Handle)), true);
		}

		protected override void OnDispose()
		{
			Native.X509_REQ_free(ptr);
		}
	}
}
