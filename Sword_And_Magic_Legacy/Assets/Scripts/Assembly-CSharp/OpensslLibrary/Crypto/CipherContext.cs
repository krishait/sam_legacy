using System;
using System.IO;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;

namespace OpensslLibrary.Crypto
{
	public class CipherContext : Base, IDisposable
	{
		private Cipher cipher;

		public Cipher Cipher
		{
			get
			{
				return cipher;
			}
		}

		private EVP_CIPHER_CTX Raw
		{
			get
			{
				return (EVP_CIPHER_CTX)Marshal.PtrToStructure(ptr, typeof(EVP_CIPHER_CTX));
			}
			set
			{
				Marshal.StructureToPtr(value, ptr, false);
			}
		}

		public CipherContext(Cipher cipher)
			: base(Native.OPENSSL_malloc(Marshal.SizeOf(typeof(EVP_CIPHER_CTX))), true)
		{
			Native.EVP_CIPHER_CTX_init(ptr);
			this.cipher = cipher;
		}

		public override void Print(BIO bio)
		{
			bio.Write("CipherContext: " + cipher.LongName);
		}

		public byte[] Open(byte[] input, byte[] iv, CryptoKey pkey)
		{
			Native.ExpectSuccess(Native.EVP_OpenInit(ptr, cipher.Handle, input, input.Length, iv, pkey.Handle));
			int outl;
			Native.ExpectSuccess(Native.EVP_OpenFinal(ptr, null, out outl));
			byte[] array = new byte[outl];
			Native.ExpectSuccess(Native.EVP_OpenFinal(ptr, array, out outl));
			return array;
		}

		public Envelope Seal(CryptoKey[] pkeys, bool needsIV)
		{
			Envelope result = default(Envelope);
			byte[][] array = new byte[pkeys.Length][];
			int[] array2 = new int[pkeys.Length];
			IntPtr[] array3 = new IntPtr[pkeys.Length];
			result.Keys = new ArraySegment<byte>[pkeys.Length];
			for (int i = 0; i < pkeys.Length; i++)
			{
				array[i] = new byte[pkeys[i].Size];
				array2[i] = pkeys[i].Size;
				array3[i] = pkeys[i].Handle;
			}
			if (needsIV)
			{
				result.IV = new byte[cipher.IVLength];
			}
			Native.ExpectSuccess(Native.EVP_SealInit(ptr, cipher.Handle, array, array2, result.IV, array3, array3.Length));
			for (int j = 0; j < pkeys.Length; j++)
			{
				result.Keys[j] = new ArraySegment<byte>(array[j], 0, array2[j]);
			}
			int outl;
			Native.ExpectSuccess(Native.EVP_SealFinal(ptr, null, out outl));
			result.Data = new byte[outl];
			Native.ExpectSuccess(Native.EVP_SealFinal(ptr, result.Data, out outl));
			return result;
		}

		public byte[] Crypt(byte[] input, byte[] key, byte[] iv, bool doEncrypt)
		{
			return Crypt(input, key, iv, doEncrypt, -1);
		}

		private byte[] SetupKey(byte[] key)
		{
			byte[] array;
			if ((cipher.Flags & 7) == 0)
			{
				array = new byte[Cipher.KeyLength];
				if (key == null)
				{
					array.Initialize();
				}
				else
				{
					Buffer.BlockCopy(key, 0, array, 0, Math.Min(key.Length, array.Length));
				}
			}
			else if (key == null)
			{
				array = new byte[Cipher.KeyLength];
				array.Initialize();
			}
			else if (Cipher.KeyLength != key.Length)
			{
				array = new byte[Cipher.KeyLength];
				array.Initialize();
				Buffer.BlockCopy(key, 0, array, 0, Math.Min(key.Length, array.Length));
			}
			else
			{
				array = key;
			}
			return array;
		}

		private byte[] SetupIV(byte[] iv)
		{
			if (cipher.IVLength > iv.Length)
			{
				byte[] array = new byte[cipher.IVLength];
				array.Initialize();
				Buffer.BlockCopy(iv, 0, array, 0, iv.Length);
				return array;
			}
			return iv;
		}

		public byte[] Crypt(byte[] input, byte[] key, byte[] iv, bool doEncrypt, int padding)
		{
			int enc = (doEncrypt ? 1 : 0);
			int num = Math.Max(input.Length, cipher.BlockSize);
			byte[] array = SetupKey(key);
			byte[] iv2 = SetupIV(iv);
			byte[] array2 = new byte[num];
			MemoryStream memoryStream = new MemoryStream(num);
			Native.ExpectSuccess(Native.EVP_CipherInit_ex(ptr, cipher.Handle, IntPtr.Zero, null, null, enc));
			Native.ExpectSuccess(Native.EVP_CIPHER_CTX_set_key_length(ptr, array.Length));
			if (padding >= 0)
			{
				Native.ExpectSuccess(Native.EVP_CIPHER_CTX_set_padding(ptr, padding));
			}
			if ((cipher.Flags & 7) == 0)
			{
				for (int i = 0; i < Math.Min(array.Length, iv.Length); i++)
				{
					array[i] ^= iv[i];
				}
				Native.ExpectSuccess(Native.EVP_CipherInit_ex(ptr, cipher.Handle, IntPtr.Zero, array, null, enc));
			}
			else
			{
				Native.ExpectSuccess(Native.EVP_CipherInit_ex(ptr, cipher.Handle, IntPtr.Zero, array, iv2, enc));
			}
			int outl = array2.Length;
			Native.ExpectSuccess(Native.EVP_CipherUpdate(ptr, array2, out outl, input, input.Length));
			memoryStream.Write(array2, 0, outl);
			outl = array2.Length;
			Native.EVP_CipherFinal_ex(ptr, array2, ref outl);
			memoryStream.Write(array2, 0, outl);
			return memoryStream.ToArray();
		}

		public byte[] Encrypt(byte[] input, byte[] key, byte[] iv)
		{
			return Crypt(input, key, iv, true);
		}

		public byte[] Decrypt(byte[] input, byte[] key, byte[] iv)
		{
			return Crypt(input, key, iv, false);
		}

		public byte[] Encrypt(byte[] input, byte[] key, byte[] iv, int padding)
		{
			return Crypt(input, key, iv, true, padding);
		}

		public byte[] Decrypt(byte[] input, byte[] key, byte[] iv, int padding)
		{
			return Crypt(input, key, iv, false, padding);
		}

		public byte[] BytesToKey(MessageDigest md, byte[] salt, byte[] data, int count, out byte[] iv)
		{
			byte[] array = new byte[cipher.KeyLength];
			iv = new byte[cipher.IVLength];
			Native.ExpectSuccess(Native.EVP_BytesToKey(cipher.Handle, md.Handle, salt, data, data.Length, count, array, iv));
			return array;
		}

		protected override void OnDispose()
		{
			Native.EVP_CIPHER_CTX_cleanup(ptr);
			Native.OPENSSL_free(ptr);
		}
	}
}
