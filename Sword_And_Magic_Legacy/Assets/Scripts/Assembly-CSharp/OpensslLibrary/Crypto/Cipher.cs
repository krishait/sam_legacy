using System;
using System.Runtime.InteropServices;
using System.Text;
using OpensslLibrary.Core;

namespace OpensslLibrary.Crypto
{
	public class Cipher : Base
	{
		private EVP_CIPHER raw;

		public static Cipher Null = new Cipher(Native.EVP_enc_null(), false);

		public static Cipher DES_ECB = new Cipher(Native.EVP_des_ecb(), false);

		public static Cipher DES_EDE = new Cipher(Native.EVP_des_ede(), false);

		public static Cipher DES_EDE3 = new Cipher(Native.EVP_des_ede3(), false);

		public static Cipher DES_EDE_ECB = new Cipher(Native.EVP_des_ede_ecb(), false);

		public static Cipher DES_EDE3_ECB = new Cipher(Native.EVP_des_ede3_ecb(), false);

		public static Cipher DES_CFB64 = new Cipher(Native.EVP_des_cfb64(), false);

		public static Cipher DES_CFB1 = new Cipher(Native.EVP_des_cfb1(), false);

		public static Cipher DES_CFB8 = new Cipher(Native.EVP_des_cfb8(), false);

		public static Cipher DES_EDE_CFB64 = new Cipher(Native.EVP_des_ede_cfb64(), false);

		public static Cipher DES_EDE3_CFB64 = new Cipher(Native.EVP_des_ede3_cfb64(), false);

		public static Cipher DES_EDE3_CFB1 = new Cipher(Native.EVP_des_ede3_cfb1(), false);

		public static Cipher DES_EDE3_CFB8 = new Cipher(Native.EVP_des_ede3_cfb8(), false);

		public static Cipher DES_OFB = new Cipher(Native.EVP_des_ofb(), false);

		public static Cipher DES_EDE_OFB = new Cipher(Native.EVP_des_ede_ofb(), false);

		public static Cipher DES_EDE3_OFB = new Cipher(Native.EVP_des_ede3_ofb(), false);

		public static Cipher DES_CBC = new Cipher(Native.EVP_des_cbc(), false);

		public static Cipher DES_EDE_CBC = new Cipher(Native.EVP_des_ede_cbc(), false);

		public static Cipher DES_EDE3_CBC = new Cipher(Native.EVP_des_ede3_cbc(), false);

		public static Cipher DESX_CBC = new Cipher(Native.EVP_desx_cbc(), false);

		public static Cipher RC4 = new Cipher(Native.EVP_rc4(), false);

		public static Cipher RC4_40 = new Cipher(Native.EVP_rc4_40(), false);

		public static Cipher Idea_ECB = new Cipher(Native.EVP_idea_ecb(), false);

		public static Cipher Idea_CFB64 = new Cipher(Native.EVP_idea_cfb64(), false);

		public static Cipher Idea_OFB = new Cipher(Native.EVP_idea_ofb(), false);

		public static Cipher Idea_CBC = new Cipher(Native.EVP_idea_cbc(), false);

		public static Cipher RC2_ECB = new Cipher(Native.EVP_rc2_ecb(), false);

		public static Cipher RC2_CBC = new Cipher(Native.EVP_rc2_cbc(), false);

		public static Cipher RC2_40_CBC = new Cipher(Native.EVP_rc2_40_cbc(), false);

		public static Cipher RC2_64_CBC = new Cipher(Native.EVP_rc2_64_cbc(), false);

		public static Cipher RC2_CFB64 = new Cipher(Native.EVP_rc2_cfb64(), false);

		public static Cipher RC2_OFB = new Cipher(Native.EVP_rc2_ofb(), false);

		public static Cipher Blowfish_ECB = new Cipher(Native.EVP_bf_ecb(), false);

		public static Cipher Blowfish_CBC = new Cipher(Native.EVP_bf_cbc(), false);

		public static Cipher Blowfish_CFB64 = new Cipher(Native.EVP_bf_cfb64(), false);

		public static Cipher Blowfish_OFB = new Cipher(Native.EVP_bf_ofb(), false);

		public static Cipher Cast5_ECB = new Cipher(Native.EVP_cast5_ecb(), false);

		public static Cipher Cast5_CBC = new Cipher(Native.EVP_cast5_cbc(), false);

		public static Cipher Cast5_OFB64 = new Cipher(Native.EVP_cast5_cfb64(), false);

		public static Cipher Cast5_OFB = new Cipher(Native.EVP_cast5_ofb(), false);

		public static Cipher AES_128_ECB = new Cipher(Native.EVP_aes_128_ecb(), false);

		public static Cipher AES_128_CBC = new Cipher(Native.EVP_aes_128_cbc(), false);

		public static Cipher AES_128_CFB1 = new Cipher(Native.EVP_aes_128_cfb1(), false);

		public static Cipher AES_128_CFB8 = new Cipher(Native.EVP_aes_128_cfb8(), false);

		public static Cipher AES_128_CFB128 = new Cipher(Native.EVP_aes_128_cfb128(), false);

		public static Cipher AES_128_OFB = new Cipher(Native.EVP_aes_128_ofb(), false);

		public static Cipher AES_192_ECB = new Cipher(Native.EVP_aes_192_ecb(), false);

		public static Cipher AES_192_CBC = new Cipher(Native.EVP_aes_192_cbc(), false);

		public static Cipher AES_192_CFB1 = new Cipher(Native.EVP_aes_192_cfb1(), false);

		public static Cipher AES_192_CFB8 = new Cipher(Native.EVP_aes_192_cfb8(), false);

		public static Cipher AES_192_CFB128 = new Cipher(Native.EVP_aes_192_cfb128(), false);

		public static Cipher AES_192_OFB = new Cipher(Native.EVP_aes_192_ofb(), false);

		public static Cipher AES_256_ECB = new Cipher(Native.EVP_aes_256_ecb(), false);

		public static Cipher AES_256_CBC = new Cipher(Native.EVP_aes_256_cbc(), false);

		public static Cipher AES_256_CFB1 = new Cipher(Native.EVP_aes_256_cfb1(), false);

		public static Cipher AES_256_CFB8 = new Cipher(Native.EVP_aes_256_cfb8(), false);

		public static Cipher AES_256_CFB128 = new Cipher(Native.EVP_aes_256_cfb128(), false);

		public static Cipher AES_256_OFB = new Cipher(Native.EVP_aes_256_ofb(), false);

		public static string[] AllNamesSorted
		{
			get
			{
				return new NameCollector(2, true).Result.ToArray();
			}
		}

		public static string[] AllNames
		{
			get
			{
				return new NameCollector(2, false).Result.ToArray();
			}
		}

		public int KeyLength
		{
			get
			{
				return raw.key_len;
			}
		}

		public int IVLength
		{
			get
			{
				return raw.iv_len;
			}
		}

		public int BlockSize
		{
			get
			{
				return raw.block_size;
			}
		}

		public uint Flags
		{
			get
			{
				return raw.flags;
			}
		}

		public string LongName
		{
			get
			{
				return Native.OBJ_nid2ln(raw.nid);
			}
		}

		public string Name
		{
			get
			{
				return Native.OBJ_nid2sn(raw.nid);
			}
		}

		public int Type
		{
			get
			{
				return Native.EVP_CIPHER_type(ptr);
			}
		}

		public string TypeName
		{
			get
			{
				return Native.OBJ_nid2ln(Type);
			}
		}

		internal Cipher(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
			raw = (EVP_CIPHER)Marshal.PtrToStructure(base.ptr, typeof(EVP_CIPHER));
		}

		public override void Print(BIO bio)
		{
			bio.Write(LongName);
		}

		protected override void OnDispose()
		{
			throw new NotImplementedException();
		}

		public static Cipher CreateByName(string name)
		{
			byte[] bytes = Encoding.ASCII.GetBytes(name);
			IntPtr intPtr = Native.EVP_get_cipherbyname(bytes);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			return new Cipher(intPtr, false);
		}
	}
}
