using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;

namespace OpensslLibrary.Crypto
{
	public class HMAC : Base
	{
		private struct HMAC_CTX
		{
			public IntPtr md;

			public EVP_MD_CTX md_ctx;

			public EVP_MD_CTX i_ctx;

			public EVP_MD_CTX o_ctx;

			public uint key_length;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
			public byte[] key;
		}

		private bool initialized;

		private int digest_size;

		public HMAC()
			: base(IntPtr.Zero, true)
		{
			ptr = Native.OPENSSL_malloc(Marshal.SizeOf(typeof(HMAC_CTX)));
			Native.HMAC_CTX_init(ptr);
		}

		public static byte[] Digest(MessageDigest digest, byte[] key, byte[] data)
		{
			byte[] array = new byte[digest.Size];
			uint md_len = 64u;
			Native.HMAC(digest.Handle, key, key.Length, data, data.Length, array, ref md_len);
			return array;
		}

		public void Init(byte[] key, MessageDigest digest)
		{
			Native.HMAC_Init_ex(ptr, key, key.Length, digest.Handle, IntPtr.Zero);
			digest_size = digest.Size;
			initialized = true;
		}

		public void Update(byte[] data)
		{
			if (!initialized)
			{
				throw new Exception("Failed to call Initialize before calling Update");
			}
			Native.HMAC_Update(ptr, data, data.Length);
		}

		public void Update(byte[] data, int offset, int count)
		{
			if (!initialized)
			{
				throw new Exception("Failed to call Initialize before calling Update");
			}
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (count <= 0)
			{
				throw new ArgumentException("count must be greater than 0");
			}
			if (offset < 0)
			{
				throw new ArgumentException("offset must be 0 or greater");
			}
			if (data.Length < count - offset)
			{
				throw new ArgumentException("invalid length specified.  Count is greater than buffer length.");
			}
			ArraySegment<byte> arraySegment = new ArraySegment<byte>(data, offset, count);
			Native.HMAC_Update(ptr, arraySegment.Array, arraySegment.Count);
		}

		public byte[] DigestFinal()
		{
			if (!initialized)
			{
				throw new Exception("Failed to call Initialize before calling DigestFinal");
			}
			byte[] array = new byte[digest_size];
			uint len = 64u;
			Native.HMAC_Final(ptr, array, ref len);
			return array;
		}

		protected override void OnDispose()
		{
			Native.HMAC_CTX_cleanup(ptr);
			Native.OPENSSL_free(ptr);
		}
	}
}
