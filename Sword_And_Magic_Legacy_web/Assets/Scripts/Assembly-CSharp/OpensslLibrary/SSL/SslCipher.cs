using System;
using System.Runtime.InteropServices;
using System.Text;
using OpensslLibrary.Core;

namespace OpensslLibrary.SSL
{
	public class SslCipher : Base, IStackable
	{
		private struct SSL_CIPHER
		{
			public int valid;

			public IntPtr name;

			public uint id;

			public uint algorithms;

			public uint algo_strength;

			public uint algorithm2;

			public int strength_bits;

			public int alg_bits;

			public uint mask;

			public uint mask_strength;
		}

		private bool isInitialized;

		private SSL_CIPHER raw;

		private CipherAlgorithmType cipherAlgorithm;

		private int cipherStrength;

		private HashAlgorithmType hashAlgorithm;

		private ExchangeAlgorithmType keyExchangeAlgorithm;

		private AuthenticationMethod authMethod;

		private int keyExchangeStrength;

		private SslProtocols sslProtocol;

		public const int SSL_EXPORT = 2;

		public const int SSL_EXP40 = 8;

		public const int SSL_EXP56 = 16;

		public const int SSL_MKEY_MASK = 255;

		public const int SSL_kRSA = 1;

		public const int SSL_kDHr = 2;

		public const int SSL_kDHd = 4;

		public const int SSL_kFZA = 8;

		public const int SSL_kEDH = 16;

		public const int SSL_kKRB5 = 32;

		public const int SSL_kECDH = 64;

		public const int SSL_kECDHE = 128;

		public const int SSL_EDH = 30480;

		public const int SSL_AUTH_MASK = 32512;

		public const int SSL_aRSA = 256;

		public const int SSL_aDSS = 512;

		public const int SSL_DSS = 512;

		public const int SSL_aFZA = 1024;

		public const int SSL_aNULL = 2048;

		public const int SSL_aDH = 4096;

		public const int SSL_aKRB5 = 8192;

		public const int SSL_aECDSA = 16384;

		public const int SSL_NULL = 2097152;

		public const int SSL_ADH = 2064;

		public const int SSL_RSA = 257;

		public const int SSL_DH = 22;

		public const int SSL_ECDH = 192;

		public const int SSL_FZA = 1049608;

		public const int SSL_KRB5 = 8224;

		public const int SSL_ENC_MASK = 473923584;

		public const int SSL_DES = 32768;

		public const int SSL_3DES = 65536;

		public const int SSL_RC4 = 131072;

		public const int SSL_RC2 = 262144;

		public const int SSL_IDEA = 524288;

		public const int SSL_eFZA = 1048576;

		public const int SSL_eNULL = 2097152;

		public const int SSL_AES = 67108864;

		public const int SSL_CAMELLIA = 134217728;

		public const int SSL_SEED = 268435456;

		public const int SSL_MAC_MASK = 12582912;

		public const int SSL_MD5 = 4194304;

		public const int SSL_SHA1 = 8388608;

		public const int SSL_SHA = 8388608;

		public const int SSL_SSL_MASK = 50331648;

		public const int SSL_SSLV2 = 16777216;

		public const int SSL_SSLV3 = 33554432;

		public const int SSL_TLSV1 = 33554432;

		public const int SSL2_CF_5_BYTE_ENC = 1;

		public const int SSL2_CF_8_BYTE_ENC = 2;

		public string Name
		{
			get
			{
				return Native.SSL_CIPHER_name(ptr);
			}
		}

		public string Description
		{
			get
			{
				byte[] array = new byte[512];
				Native.SSL_CIPHER_description(ptr, array, array.Length);
				return Encoding.ASCII.GetString(array);
			}
		}

		public int Strength
		{
			get
			{
				Initialize();
				if (cipherStrength == 0)
				{
					int alg_bits = 0;
					return Native.SSL_CIPHER_get_bits(Handle, out alg_bits);
				}
				return cipherStrength;
			}
		}

		public CipherAlgorithmType CipherAlgorithm
		{
			get
			{
				Initialize();
				return cipherAlgorithm;
			}
		}

		public HashAlgorithmType HashAlgorithm
		{
			get
			{
				Initialize();
				return hashAlgorithm;
			}
		}

		public ExchangeAlgorithmType KeyExchangeAlgorithm
		{
			get
			{
				Initialize();
				return keyExchangeAlgorithm;
			}
		}

		public int KeyExchangeStrength
		{
			get
			{
				Initialize();
				return keyExchangeStrength;
			}
		}

		public SslProtocols SslProtocol
		{
			get
			{
				Initialize();
				return sslProtocol;
			}
		}

		public AuthenticationMethod AuthenticateionMethod
		{
			get
			{
				Initialize();
				return authMethod;
			}
		}

		public SslCipher()
			: this(IntPtr.Zero, false)
		{
		}

		public SslCipher(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
			Initialize();
		}

		internal SslCipher(IStack stack, IntPtr ptr)
			: base(ptr, true)
		{
			Initialize();
		}

		private bool IsExport(uint algo_strength)
		{
			return (algo_strength & 2) != 0;
		}

		private int ExportPrivateKeyLength(uint algo_strength)
		{
			if ((algo_strength & 8) != 0)
			{
				return 512;
			}
			return 1024;
		}

		private int ExportKeyLength(uint algorithms, uint algo_strength)
		{
			if ((algo_strength & 8) != 0)
			{
				return 5;
			}
			if ((algorithms & 0x1C3F8000) == 32768)
			{
				return 8;
			}
			return 7;
		}

		private void Initialize()
		{
			if (ptr == IntPtr.Zero || isInitialized)
			{
				return;
			}
			isInitialized = true;
			raw = (SSL_CIPHER)Marshal.PtrToStructure(ptr, typeof(SSL_CIPHER));
			bool flag = IsExport(raw.algo_strength);
			int num = ExportPrivateKeyLength(raw.algo_strength);
			int num2 = ExportKeyLength(raw.algorithms, raw.algo_strength);
			if ((raw.algorithms & 0x1000000) == 16777216)
			{
				sslProtocol = SslProtocols.Ssl2;
			}
			else if ((raw.algorithms & 0x2000000) == 33554432)
			{
				sslProtocol = SslProtocols.Tls;
			}
			keyExchangeStrength = num;
			switch (raw.algorithms & 0xFF)
			{
			case 1u:
				keyExchangeAlgorithm = ExchangeAlgorithmType.RsaKeyX;
				break;
			case 2u:
			case 4u:
			case 16u:
				keyExchangeAlgorithm = ExchangeAlgorithmType.DiffieHellman;
				break;
			case 32u:
			case 8224u:
				keyExchangeAlgorithm = ExchangeAlgorithmType.Kerberos;
				break;
			case 8u:
				keyExchangeAlgorithm = ExchangeAlgorithmType.Fortezza;
				break;
			case 64u:
			case 128u:
				keyExchangeAlgorithm = ExchangeAlgorithmType.ECDiffieHellman;
				break;
			}
			switch (raw.algorithms & 0x7F00)
			{
			case 256u:
				authMethod = AuthenticationMethod.Rsa;
				break;
			case 512u:
				authMethod = AuthenticationMethod.Dss;
				break;
			case 4096u:
				authMethod = AuthenticationMethod.DiffieHellman;
				break;
			case 8192u:
			case 8224u:
				authMethod = AuthenticationMethod.Kerberos;
				break;
			case 1024u:
			case 2048u:
				authMethod = AuthenticationMethod.None;
				break;
			case 16384u:
				authMethod = AuthenticationMethod.ECDsa;
				break;
			}
			switch (raw.algorithms & 0x1C3F8000)
			{
			case 32768u:
				cipherAlgorithm = CipherAlgorithmType.Des;
				if (flag && num2 == 5)
				{
					cipherStrength = 40;
				}
				else
				{
					cipherStrength = 56;
				}
				break;
			case 65536u:
				cipherAlgorithm = CipherAlgorithmType.TripleDes;
				cipherStrength = 168;
				break;
			case 131072u:
				cipherAlgorithm = CipherAlgorithmType.Rc4;
				if (flag)
				{
					if (num2 == 5)
					{
						cipherStrength = 40;
					}
					else
					{
						cipherStrength = 56;
					}
				}
				else if ((raw.algorithm2 & 2) == 2)
				{
					cipherStrength = 64;
				}
				else
				{
					cipherStrength = 128;
				}
				break;
			case 262144u:
				cipherAlgorithm = CipherAlgorithmType.Rc2;
				if (flag)
				{
					if (num2 == 5)
					{
						cipherStrength = 40;
					}
					else
					{
						cipherStrength = 56;
					}
				}
				else
				{
					cipherStrength = 128;
				}
				break;
			case 524288u:
				cipherAlgorithm = CipherAlgorithmType.Idea;
				cipherStrength = 128;
				break;
			case 1048576u:
				cipherAlgorithm = CipherAlgorithmType.Fortezza;
				break;
			case 2097152u:
				cipherAlgorithm = CipherAlgorithmType.None;
				break;
			case 67108864u:
				switch (raw.strength_bits)
				{
				case 128:
					cipherAlgorithm = CipherAlgorithmType.Aes128;
					break;
				case 192:
					cipherAlgorithm = CipherAlgorithmType.Aes192;
					break;
				case 256:
					cipherAlgorithm = CipherAlgorithmType.Aes256;
					break;
				}
				break;
			case 134217728u:
				switch (raw.strength_bits)
				{
				case 128:
					cipherAlgorithm = CipherAlgorithmType.Camellia128;
					break;
				case 256:
					cipherAlgorithm = CipherAlgorithmType.Camellia256;
					break;
				}
				break;
			case 268435456u:
				cipherAlgorithm = CipherAlgorithmType.Seed;
				cipherStrength = 128;
				break;
			}
			switch (raw.algorithms & 0xC00000)
			{
			case 4194304u:
				hashAlgorithm = HashAlgorithmType.Md5;
				break;
			case 8388608u:
				hashAlgorithm = HashAlgorithmType.Sha1;
				break;
			default:
				hashAlgorithm = HashAlgorithmType.None;
				break;
			}
		}

		protected override void OnDispose()
		{
			Native.OPENSSL_free(ptr);
		}

		internal override void AddRef()
		{
		}
	}
}
