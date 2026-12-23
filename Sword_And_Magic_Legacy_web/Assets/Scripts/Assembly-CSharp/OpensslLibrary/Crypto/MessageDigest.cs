using System;
using System.Runtime.InteropServices;
using System.Text;
using OpensslLibrary.Core;

namespace OpensslLibrary.Crypto
{
	public class MessageDigest : Base
	{
		private struct EVP_MD
		{
			public int type;

			public int pkey_type;

			public int md_size;

			public uint flags;

			public IntPtr init;

			public IntPtr update;

			public IntPtr final;

			public IntPtr copy;

			public IntPtr cleanup;

			public IntPtr sign;

			public IntPtr verify;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
			public int[] required_pkey_type;

			public int block_size;

			public int ctx_size;
		}

		private EVP_MD raw;

		public static MessageDigest Null = new MessageDigest(Native.EVP_md_null(), false);

		public static MessageDigest MD4 = new MessageDigest(Native.EVP_md4(), false);

		public static MessageDigest MD5 = new MessageDigest(Native.EVP_md5(), false);

		public static MessageDigest SHA = new MessageDigest(Native.EVP_sha(), false);

		public static MessageDigest SHA1 = new MessageDigest(Native.EVP_sha1(), false);

		public static MessageDigest SHA224 = new MessageDigest(Native.EVP_sha224(), false);

		public static MessageDigest SHA256 = new MessageDigest(Native.EVP_sha256(), false);

		public static MessageDigest SHA384 = new MessageDigest(Native.EVP_sha384(), false);

		public static MessageDigest SHA512 = new MessageDigest(Native.EVP_sha512(), false);

		public static MessageDigest DSS = new MessageDigest(Native.EVP_dss(), false);

		public static MessageDigest DSS1 = new MessageDigest(Native.EVP_dss1(), false);

		public static MessageDigest RipeMD160 = new MessageDigest(Native.EVP_ripemd160(), false);

		public static MessageDigest ECDSA = new MessageDigest(Native.EVP_ecdsa(), false);

		public static string[] AllNamesSorted
		{
			get
			{
				return new NameCollector(1, true).Result.ToArray();
			}
		}

		public static string[] AllNames
		{
			get
			{
				return new NameCollector(1, false).Result.ToArray();
			}
		}

		public int BlockSize
		{
			get
			{
				return raw.block_size;
			}
		}

		public int Size
		{
			get
			{
				return raw.md_size;
			}
		}

		public string LongName
		{
			get
			{
				return Native.OBJ_nid2ln(raw.type);
			}
		}

		public string Name
		{
			get
			{
				return Native.OBJ_nid2sn(raw.type);
			}
		}

		internal MessageDigest(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
			raw = (EVP_MD)Marshal.PtrToStructure(base.ptr, typeof(EVP_MD));
		}

		public override void Print(BIO bio)
		{
			bio.Write("MessageDigest");
		}

		protected override void OnDispose()
		{
			throw new NotImplementedException();
		}

		public static MessageDigest CreateByName(string name)
		{
			byte[] bytes = Encoding.ASCII.GetBytes(name);
			IntPtr intPtr = Native.EVP_get_digestbyname(bytes);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			return new MessageDigest(intPtr, false);
		}
	}
}
