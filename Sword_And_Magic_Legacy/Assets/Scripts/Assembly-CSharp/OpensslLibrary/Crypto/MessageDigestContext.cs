using System;
using OpensslLibrary.Core;

namespace OpensslLibrary.Crypto
{
	public class MessageDigestContext : Base
	{
		private MessageDigest md;

		public MessageDigestContext(BIO bio)
			: base(Native.ExpectNonNull(Native.BIO_get_md_ctx(bio.Handle)), false)
		{
			md = new MessageDigest(Native.ExpectNonNull(Native.BIO_get_md(bio.Handle)), false);
		}

		public MessageDigestContext(MessageDigest md)
			: base(Native.EVP_MD_CTX_create(), true)
		{
			Native.EVP_MD_CTX_init(ptr);
			this.md = md;
		}

		public override void Print(BIO bio)
		{
			bio.Write("MessageDigestContext: " + md.LongName);
		}

		public byte[] Digest(byte[] msg)
		{
			byte[] array = new byte[md.Size];
			uint s = (uint)array.Length;
			Native.ExpectSuccess(Native.EVP_DigestInit_ex(ptr, md.Handle, IntPtr.Zero));
			Native.ExpectSuccess(Native.EVP_DigestUpdate(ptr, msg, (uint)msg.Length));
			Native.ExpectSuccess(Native.EVP_DigestFinal_ex(ptr, array, ref s));
			return array;
		}

		public void Init()
		{
			Native.ExpectSuccess(Native.EVP_DigestInit_ex(ptr, md.Handle, IntPtr.Zero));
		}

		public void Update(byte[] msg)
		{
			Native.ExpectSuccess(Native.EVP_DigestUpdate(ptr, msg, (uint)msg.Length));
		}

		public byte[] DigestFinal()
		{
			byte[] array = new byte[md.Size];
			uint s = (uint)array.Length;
			Native.ExpectSuccess(Native.EVP_DigestFinal_ex(ptr, array, ref s));
			return array;
		}

		public byte[] SignFinal(CryptoKey pkey)
		{
			byte[] array = new byte[pkey.Size];
			uint s = (uint)array.Length;
			Native.ExpectSuccess(Native.EVP_SignFinal(ptr, array, ref s, pkey.Handle));
			return array;
		}

		public bool VerifyFinal(byte[] sig, CryptoKey pkey)
		{
			int num = Native.ExpectSuccess(Native.EVP_VerifyFinal(ptr, sig, (uint)sig.Length, pkey.Handle));
			return num == 1;
		}

		public byte[] Sign(byte[] msg, CryptoKey pkey)
		{
			byte[] array = new byte[pkey.Size];
			uint s = (uint)array.Length;
			Native.ExpectSuccess(Native.EVP_DigestInit_ex(ptr, md.Handle, IntPtr.Zero));
			Native.ExpectSuccess(Native.EVP_DigestUpdate(ptr, msg, (uint)msg.Length));
			Native.ExpectSuccess(Native.EVP_SignFinal(ptr, array, ref s, pkey.Handle));
			byte[] array2 = new byte[s];
			Buffer.BlockCopy(array, 0, array2, 0, (int)s);
			return array2;
		}

		public static byte[] Sign(MessageDigest md, BIO bio, CryptoKey pkey)
		{
			BIO bIO = BIO.MessageDigest(md);
			bIO.Push(bio);
			while (bIO.ReadBytes(4096).Count != 0)
			{
			}
			MessageDigestContext messageDigestContext = new MessageDigestContext(bIO);
			byte[] array = new byte[pkey.Size];
			uint s = (uint)array.Length;
			Native.ExpectSuccess(Native.EVP_SignFinal(messageDigestContext.Handle, array, ref s, pkey.Handle));
			byte[] array2 = new byte[s];
			Buffer.BlockCopy(array, 0, array2, 0, (int)s);
			return array2;
		}

		public bool Verify(byte[] msg, byte[] sig, CryptoKey pkey)
		{
			Native.ExpectSuccess(Native.EVP_DigestInit_ex(ptr, md.Handle, IntPtr.Zero));
			Native.ExpectSuccess(Native.EVP_DigestUpdate(ptr, msg, (uint)msg.Length));
			int num = Native.ExpectSuccess(Native.EVP_VerifyFinal(ptr, sig, (uint)sig.Length, pkey.Handle));
			return num == 1;
		}

		public static bool Verify(MessageDigest md, BIO bio, byte[] sig, CryptoKey pkey)
		{
			BIO bIO = BIO.MessageDigest(md);
			bIO.Push(bio);
			while (bIO.ReadBytes(4096).Count != 0)
			{
			}
			MessageDigestContext messageDigestContext = new MessageDigestContext(bIO);
			int num = Native.ExpectSuccess(Native.EVP_VerifyFinal(messageDigestContext.Handle, sig, (uint)sig.Length, pkey.Handle));
			return num == 1;
		}

		protected override void OnDispose()
		{
			Native.EVP_MD_CTX_cleanup(ptr);
			Native.EVP_MD_CTX_destroy(ptr);
		}
	}
}
