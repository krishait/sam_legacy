using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace OpensslLibrary.Core
{
	public class Native
	{
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate int pem_password_cb(IntPtr buf, int size, int rwflag, IntPtr userdata);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate int GeneratorHandler(int p, int n, IntPtr arg);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void ObjectNameHandler(IntPtr name, IntPtr arg);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void CRYPTO_locking_callback(int mode, int type, string file, int line);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate uint CRYPTO_id_callback();

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate int VerifyCertCallback(int ok, IntPtr x509_store_ctx);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate int client_cert_cb(IntPtr ssl, out IntPtr x509, out IntPtr pkey);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void MallocFunctionPtr(IntPtr addr, int num, IntPtr file, int line, int before_p);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void ReallocFunctionPtr(IntPtr addr1, IntPtr addr2, int num, IntPtr file, int line, int before_p);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void FreeFunctionPtr(IntPtr addr, int before_p);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void SetOptionsFunctionPtr(int bits);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate int GetOptionsFunctionPtr();

		[StructLayout(LayoutKind.Sequential)]
		public class bn_gencb_st
		{
			public uint ver;

			public IntPtr arg;

			public GeneratorHandler cb;
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate IntPtr EC_KEY_dup_func(IntPtr x);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void EC_KEY_free_func(IntPtr x);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate IntPtr ECDH_KDF([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pin, int inlen, IntPtr pout, ref int outlen);

		private const string DLLNAME = "libeay32";

		private const string SSLDLLNAME = "ssleay32";

		public const uint Wrapper = 268435456u;

		private static List<object> lock_objects;

		private static CRYPTO_locking_callback CRYPTO_locking_callback_delegate;

		private static CRYPTO_id_callback CRYPTO_id_callback_delegate;

		public const int CRYPTO_LOCK = 1;

		private static System.Collections.Generic.Stack<uint> threadIDs;

		private static MallocFunctionPtr ptr_CRYPTO_dbg_malloc;

		private static ReallocFunctionPtr ptr_CRYPTO_dbg_realloc;

		private static FreeFunctionPtr ptr_CRYPTO_dbg_free;

		private static SetOptionsFunctionPtr ptr_CRYPTO_dbg_set_options;

		private static GetOptionsFunctionPtr ptr_CRYPTO_dbg_get_options;

		public const int NID_undef = 0;

		public const int OBJ_undef = 0;

		public const int OBJ_NAME_TYPE_UNDEF = 0;

		public const int OBJ_NAME_TYPE_MD_METH = 1;

		public const int OBJ_NAME_TYPE_CIPHER_METH = 2;

		public const int OBJ_NAME_TYPE_PKEY_METH = 3;

		public const int OBJ_NAME_TYPE_COMP_METH = 4;

		public const int OBJ_NAME_TYPE_NUM = 5;

		public const int SHA_DIGEST_LENGTH = 20;

		public const int V_ASN1_OCTET_STRING = 4;

		public const int MBSTRING_FLAG = 4096;

		public const int MBSTRING_ASC = 4097;

		public const int ASN1_STRFLGS_RFC2253 = 791;

		public const int ASN1_STRFLGS_ESC_2253 = 1;

		public const int ASN1_STRFLGS_ESC_CTRL = 2;

		public const int ASN1_STRFLGS_ESC_MSB = 4;

		public const int ASN1_STRFLGS_ESC_QUOTE = 8;

		public const int ASN1_STRFLGS_UTF8_CONVERT = 16;

		public const int ASN1_STRFLGS_DUMP_UNKNOWN = 256;

		public const int ASN1_STRFLGS_DUMP_DER = 512;

		public const int XN_FLAG_SEP_COMMA_PLUS = 65536;

		public const int XN_FLAG_FN_SN = 0;

		public const int EVP_MAX_MD_SIZE = 64;

		public const int EVP_MAX_KEY_LENGTH = 32;

		public const int EVP_MAX_IV_LENGTH = 16;

		public const int EVP_MAX_BLOCK_LENGTH = 32;

		public const int EVP_CIPH_STREAM_CIPHER = 0;

		public const int EVP_CIPH_ECB_MODE = 1;

		public const int EVP_CIPH_CBC_MODE = 2;

		public const int EVP_CIPH_CFB_MODE = 3;

		public const int EVP_CIPH_OFB_MODE = 4;

		public const int EVP_CIPH_MODE = 7;

		public const int EVP_CIPH_VARIABLE_LENGTH = 8;

		public const int EVP_CIPH_CUSTOM_IV = 16;

		public const int EVP_CIPH_ALWAYS_CALL_INIT = 32;

		public const int EVP_CIPH_CTRL_INIT = 64;

		public const int EVP_CIPH_CUSTOM_KEY_LENGTH = 128;

		public const int EVP_CIPH_NO_PADDING = 256;

		public const int EVP_CIPH_FLAG_FIPS = 1024;

		public const int EVP_CIPH_FLAG_NON_FIPS_ALLOW = 2048;

		public const int HMAC_MAX_MD_CBLOCK = 128;

		private const int BIO_C_SET_FD = 104;

		private const int BIO_C_SET_MD = 111;

		private const int BIO_C_GET_MD = 112;

		private const int BIO_C_GET_MD_CTX = 120;

		private const int BIO_C_SET_MD_CTX = 148;

		public const int BIO_NOCLOSE = 0;

		public const int BIO_CLOSE = 1;

		private const int BIO_CTRL_SET_CLOSE = 9;

		public const int SSL_CTRL_OPTIONS = 32;

		public const int SSL_CTRL_MODE = 33;

		public const int SSL_OP_MICROSOFT_SESS_ID_BUG = 1;

		public const int SSL_OP_NETSCAPE_CHALLENGE_BUG = 2;

		public const int SSL_OP_NETSCAPE_REUSE_CIPHER_CHANGE_BUG = 8;

		public const int SSL_OP_SSLREF2_REUSE_CERT_TYPE_BUG = 16;

		public const int SSL_OP_MICROSOFT_BIG_SSLV3_BUFFER = 32;

		public const int SSL_OP_MSIE_SSLV2_RSA_PADDING = 64;

		public const int SSL_OP_SSLEAY_080_CLIENT_DH_BUG = 128;

		public const int SSL_OP_TLS_D5_BUG = 256;

		public const int SSL_OP_TLS_BLOCK_PADDING_BUG = 512;

		public const int SSL_OP_DONT_INSERT_EMPTY_FRAGMENTS = 2048;

		public const int SSL_OP_ALL = 4087;

		public const int SSL_OP_NO_SESSION_RESUMPTION_ON_RENEGOTIATION = 65536;

		public const int SSL_OP_SINGLE_DH_USE = 1048576;

		public const int SSL_OP_EPHEMERAL_RSA = 2097152;

		public const int SSL_OP_CIPHER_SERVER_PREFERENCE = 4194304;

		public const int SSL_OP_TLS_ROLLBACK_BUG = 8388608;

		public const int SSL_OP_NO_SSLv2 = 16777216;

		public const int SSL_OP_NO_SSLv3 = 33554432;

		public const int SSL_OP_NO_TLSv1 = 67108864;

		public const int SSL_OP_PKCS1_CHECK_1 = 134217728;

		public const int SSL_OP_PKCS1_CHECK_2 = 268435456;

		public const int SSL_OP_NETSCAPE_CA_DN_BUG = 536870912;

		public const int SSL_OP_NETSCAPE_DEMO_CIPHER_CHANGE_BUG = 1073741824;

		public const int SSL_MODE_ENABLE_PARTIAL_WRITE = 1;

		public const int SSL_MODE_ACCEPT_MOVING_WRITE_BUFFER = 2;

		public const int SSL_MODE_AUTO_RETRY = 4;

		public const int SSL_MODE_NO_AUTO_CHAIN = 8;

		public const int SSL_VERIFY_NONE = 0;

		public const int SSL_VERIFY_PEER = 1;

		public const int SSL_VERIFY_FAIL_IF_NO_PEER_CERT = 2;

		public const int SSL_VERIFY_CLIENT_ONCE = 4;

		public const int SSL_MAX_SID_CTX_LENGTH = 32;

		static Native()
		{
			ptr_CRYPTO_dbg_malloc = CRYPTO_dbg_malloc;
			ptr_CRYPTO_dbg_realloc = CRYPTO_dbg_realloc;
			ptr_CRYPTO_dbg_free = CRYPTO_dbg_free;
			ptr_CRYPTO_dbg_set_options = CRYPTO_dbg_set_options;
			ptr_CRYPTO_dbg_get_options = CRYPTO_dbg_get_options;
			Version library = Version.Library;
			Version wrapper = Version.Wrapper;
			uint num = library.Raw & 0xFFFFF000u;
			if (FIPS.Enabled && FIPS_mode_set(1) == 0)
			{
				throw new Exception("Failed to initialize FIPS mode");
			}
			ERR_load_crypto_strings();
			SSL_load_error_strings();
			OPENSSL_add_all_algorithms_noconf();
			ExpectSuccess(SSL_library_init());
			byte[] array = new byte[128];
			RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
			randomNumberGenerator.GetBytes(array);
			RAND_seed(array, array.Length);
		}

		public static void InitializeThreads()
		{
			int num = CRYPTO_num_locks();
			lock_objects = new List<object>(num);
			for (int i = 0; i < num; i++)
			{
				object item = new object();
				lock_objects.Add(item);
			}
			threadIDs = new System.Collections.Generic.Stack<uint>();
			CRYPTO_locking_callback_delegate = LockingCallback;
			CRYPTO_set_locking_callback(CRYPTO_locking_callback_delegate);
			CRYPTO_id_callback_delegate = ThreadIDCallback;
			CRYPTO_set_id_callback(CRYPTO_id_callback_delegate);
		}

		public static void UninitializeThreads()
		{
			CRYPTO_set_locking_callback(null);
			lock_objects.Clear();
			CRYPTO_set_id_callback(null);
			if (threadIDs == null)
			{
				return;
			}
			foreach (uint threadID in threadIDs)
			{
				ERR_remove_state(threadID);
			}
		}

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern string SSLeay_version(int type);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern uint SSLeay();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern string BN_options();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern string MD2_options();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern string RC4_options();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern string DES_options();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern string idea_options();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern string BF_options();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void CRYPTO_set_id_callback(CRYPTO_id_callback cb);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void CRYPTO_set_locking_callback(CRYPTO_locking_callback cb);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int CRYPTO_num_locks();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int CRYPTO_add_lock(IntPtr ptr, int amount, CryptoLockTypes type, string file, int line);

		public static void LockingCallback(int mode, int type, string file, int line)
		{
			if ((mode & 1) == 1)
			{
				Monitor.Enter(lock_objects[type]);
			}
			else
			{
				Monitor.Exit(lock_objects[type]);
			}
		}

		public static uint ThreadIDCallback()
		{
			uint managedThreadId = (uint)Thread.CurrentThread.ManagedThreadId;
			if (!threadIDs.Contains(managedThreadId))
			{
				threadIDs.Push(managedThreadId);
			}
			return managedThreadId;
		}

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void OPENSSL_add_all_algorithms_noconf();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void OPENSSL_add_all_algorithms_conf();

		public static void OPENSSL_free(IntPtr p)
		{
			CRYPTO_free(p);
		}

		public static IntPtr OPENSSL_malloc(int cbSize)
		{
			return CRYPTO_malloc(cbSize, Assembly.GetExecutingAssembly().FullName, 0);
		}

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void CRYPTO_free(IntPtr p);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr CRYPTO_malloc(int num, string file, int line);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr CRYPTO_realloc(IntPtr ptr, int num, string file, int line);

		public static void CRYPTO_malloc_debug_init()
		{
			CRYPTO_set_mem_debug_functions(ptr_CRYPTO_dbg_malloc, ptr_CRYPTO_dbg_realloc, ptr_CRYPTO_dbg_free, ptr_CRYPTO_dbg_set_options, ptr_CRYPTO_dbg_get_options);
		}

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void CRYPTO_dbg_malloc(IntPtr addr, int num, IntPtr file, int line, int before_p);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void CRYPTO_dbg_realloc(IntPtr addr1, IntPtr addr2, int num, IntPtr file, int line, int before_p);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void CRYPTO_dbg_free(IntPtr addr, int before_p);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void CRYPTO_dbg_set_options(int bits);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int CRYPTO_dbg_get_options();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int CRYPTO_set_mem_debug_functions(MallocFunctionPtr m, ReallocFunctionPtr r, FreeFunctionPtr f, SetOptionsFunctionPtr so, GetOptionsFunctionPtr go);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int CRYPTO_mem_ctrl(int mode);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void CRYPTO_cleanup_all_ex_data();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void CRYPTO_mem_leaks(IntPtr bio);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void CRYPTO_mem_leaks_cb(CryptoUtil.MemoryLeakHandler cb);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void OBJ_NAME_do_all(int type, ObjectNameHandler fn, IntPtr arg);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void OBJ_NAME_do_all_sorted(int type, ObjectNameHandler fn, IntPtr arg);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int OBJ_txt2nid(string s);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr OBJ_nid2obj(int n);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern string OBJ_nid2ln(int n);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern string OBJ_nid2sn(int n);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int OBJ_obj2nid(IntPtr o);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr OBJ_txt2obj(string s, int no_name);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int OBJ_ln2nid(string s);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int OBJ_sn2nid(string s);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr sk_new_null();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int sk_num(IntPtr stack);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int sk_find(IntPtr stack, IntPtr data);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int sk_insert(IntPtr stack, IntPtr data, int where);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr sk_shift(IntPtr stack);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int sk_unshift(IntPtr stack, IntPtr data);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int sk_push(IntPtr stack, IntPtr data);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr sk_pop(IntPtr stack);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr sk_delete(IntPtr stack, int loc);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr sk_delete_ptr(IntPtr stack, IntPtr p);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr sk_value(IntPtr stack, int index);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr sk_set(IntPtr stack, int index, IntPtr data);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr sk_dup(IntPtr stack);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void sk_zero(IntPtr stack);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void sk_free(IntPtr stack);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ASN1_INTEGER_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ASN1_INTEGER_free(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ASN1_INTEGER_set(IntPtr a, int v);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ASN1_INTEGER_get(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ASN1_TIME_set(IntPtr s, long t);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ASN1_UTCTIME_print(IntPtr bp, IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ASN1_TIME_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ASN1_TIME_free(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ASN1_STRING_type_new(int type);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ASN1_STRING_dup(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ASN1_STRING_free(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ASN1_STRING_cmp(IntPtr a, IntPtr b);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ASN1_STRING_set(IntPtr str, byte[] data, int len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ASN1_STRING_data(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ASN1_STRING_length(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ASN1_OBJECT_free(IntPtr obj);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_REQ_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_REQ_set_version(IntPtr x, int version);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_REQ_set_pubkey(IntPtr x, IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_REQ_get_pubkey(IntPtr req);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_REQ_set_subject_name(IntPtr x, IntPtr name);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_REQ_sign(IntPtr x, IntPtr pkey, IntPtr md);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_REQ_verify(IntPtr x, IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_REQ_digest(IntPtr data, IntPtr type, byte[] md, ref uint len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void X509_REQ_free(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_REQ_to_X509(IntPtr r, int days, IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_REQ_print_ex(IntPtr bp, IntPtr x, uint nmflag, uint cflag);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_REQ_print(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_dup(IntPtr x509);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_cmp(IntPtr a, IntPtr b);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_sign(IntPtr x, IntPtr pkey, IntPtr md);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_check_private_key(IntPtr x509, IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_verify(IntPtr x, IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_pubkey_digest(IntPtr data, IntPtr type, byte[] md, ref uint len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_digest(IntPtr data, IntPtr type, byte[] md, ref uint len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_set_version(IntPtr x, int version);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_set_serialNumber(IntPtr x, IntPtr serial);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_get_serialNumber(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_set_issuer_name(IntPtr x, IntPtr name);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_get_issuer_name(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_set_subject_name(IntPtr x, IntPtr name);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_get_subject_name(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_set_notBefore(IntPtr x, IntPtr tm);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_set_notAfter(IntPtr x, IntPtr tm);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_set_pubkey(IntPtr x, IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_get_pubkey(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void X509_free(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_verify_cert(IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_verify_cert_error_string(int n);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_to_X509_REQ(IntPtr x, IntPtr pkey, IntPtr md);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_print_ex(IntPtr bp, IntPtr x, uint nmflag, uint cflag);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_print(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_find_by_issuer_and_serial(IntPtr sk, IntPtr name, IntPtr serial);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_find_by_subject(IntPtr sk, IntPtr name);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_check_trust(IntPtr x, int id, int flags);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_time_adj(IntPtr s, int adj, ref long t);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_gmtime_adj(IntPtr s, int adj);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr d2i_X509_bio(IntPtr bp, ref IntPtr x509);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int i2d_X509_bio(IntPtr bp, IntPtr x509);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void X509_PUBKEY_free(IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void X509_OBJECT_up_ref_count(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void X509_OBJECT_free_contents(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_EXTENSION_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void X509_EXTENSION_free(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_EXTENSION_dup(IntPtr ex);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509V3_EXT_print(IntPtr bio, IntPtr ext, uint flag, int indent);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509V3_EXT_get_nid(int nid);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_add_ext(IntPtr x, IntPtr ex, int loc);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_add1_ext_i2d(IntPtr x, int nid, byte[] value, int crit, uint flags);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509V3_EXT_conf_nid(IntPtr conf, IntPtr ctx, int ext_nid, string value);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_EXTENSION_create_by_NID(IntPtr ex, int nid, int crit, IntPtr data);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_EXTENSION_set_critical(IntPtr ex, int crit);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_EXTENSION_set_data(IntPtr ex, IntPtr data);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_EXTENSION_get_object(IntPtr ex);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_EXTENSION_get_data(IntPtr ne);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_EXTENSION_get_critical(IntPtr ex);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_STORE_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_STORE_add_cert(IntPtr ctx, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void X509_STORE_free(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_STORE_CTX_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_STORE_CTX_init(IntPtr ctx, IntPtr store, IntPtr x509, IntPtr chain);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void X509_STORE_CTX_free(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_STORE_CTX_get_current_cert(IntPtr x509_store_ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_STORE_CTX_get_error_depth(IntPtr x509_store_ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_STORE_CTX_get_error(IntPtr x509_store_ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void X509_STORE_CTX_set_error(IntPtr x509_store_ctx, int error);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void X509_INFO_free(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_NAME_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void X509_NAME_free(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_NAME_dup(IntPtr xn);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_NAME_cmp(IntPtr a, IntPtr b);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_NAME_entry_count(IntPtr name);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_NAME_add_entry_by_NID(IntPtr name, int nid, int type, byte[] bytes, int len, int loc, int set);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_NAME_add_entry_by_txt(IntPtr name, byte[] field, int type, byte[] bytes, int len, int loc, int set);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_NAME_get_text_by_NID(IntPtr name, int nid, byte[] buf, int len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_NAME_get_entry(IntPtr name, int loc);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_NAME_delete_entry(IntPtr name, int loc);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_NAME_get_index_by_NID(IntPtr name, int nid, int lastpos);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_NAME_digest(IntPtr data, IntPtr type, byte[] md, ref uint len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr X509_NAME_oneline(IntPtr a, byte[] buf, int size);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_NAME_print(IntPtr bp, IntPtr name, int obase);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509_NAME_print_ex(IntPtr bp, IntPtr nm, int indent, uint flags);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RAND_set_rand_method(IntPtr meth);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr RAND_get_rand_method();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void RAND_cleanup();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void RAND_seed(byte[] buf, int len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RAND_pseudo_bytes(byte[] buf, int len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RAND_bytes(byte[] buf, int num);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void RAND_add(byte[] buf, int num, double entropy);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RAND_load_file(string file, int max_bytes);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RAND_write_file(string file);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern string RAND_file_name(byte[] buf, uint num);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RAND_status();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RAND_query_egd_bytes(string path, byte[] buf, int bytes);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RAND_egd(string path);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RAND_egd_bytes(string path, int bytes);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RAND_poll();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_rand(IntPtr rnd, int bits, int top, int bottom);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_pseudo_rand(IntPtr rnd, int bits, int top, int bottom);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_rand_range(IntPtr rnd, IntPtr range);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_pseudo_rand_range(IntPtr rnd, IntPtr range);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int DSA_generate_parameters_ex(IntPtr dsa, int bits, byte[] seed, int seed_len, out int counter_ret, out IntPtr h_ret, bn_gencb_st callback);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int DSA_generate_key(IntPtr dsa);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr DSA_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void DSA_free(IntPtr dsa);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int DSA_size(IntPtr dsa);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int DSAparams_print(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int DSA_print(IntPtr bp, IntPtr x, int off);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int DSA_sign(int type, byte[] dgst, int dlen, byte[] sig, out uint siglen, IntPtr dsa);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int DSA_verify(int type, byte[] dgst, int dgst_len, byte[] sigbuf, int siglen, IntPtr dsa);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr RSA_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void RSA_free(IntPtr rsa);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RSA_size(IntPtr rsa);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RSA_generate_key_ex(IntPtr rsa, int bits, IntPtr e, bn_gencb_st cb);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RSA_check_key(IntPtr rsa);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RSA_public_encrypt(int flen, byte[] from, byte[] to, IntPtr rsa, int padding);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RSA_private_encrypt(int flen, byte[] from, byte[] to, IntPtr rsa, int padding);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RSA_public_decrypt(int flen, byte[] from, byte[] to, IntPtr rsa, int padding);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RSA_private_decrypt(int flen, byte[] from, byte[] to, IntPtr rsa, int padding);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RSA_sign(int type, byte[] m, uint m_length, byte[] sigret, out uint siglen, IntPtr rsa);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RSA_verify(int type, byte[] m, uint m_length, byte[] sigbuf, uint siglen, IntPtr rsa);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int RSA_print(IntPtr bp, IntPtr r, int offset);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr DH_generate_parameters(int prime_len, int generator, IntPtr callback, IntPtr cb_arg);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int DH_generate_parameters_ex(IntPtr dh, int prime_len, int generator, bn_gencb_st cb);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int DH_generate_key(IntPtr dh);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int DH_compute_key(byte[] key, IntPtr pub_key, IntPtr dh);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr DH_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void DH_free(IntPtr dh);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int DH_check(IntPtr dh, out int codes);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int DHparams_print(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int DH_size(IntPtr dh);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BN_value_one();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BN_CTX_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void BN_CTX_init(IntPtr c);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void BN_CTX_free(IntPtr c);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void BN_CTX_start(IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BN_CTX_get(IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void BN_CTX_end(IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BN_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void BN_free(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void BN_init(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BN_bin2bn(byte[] s, int len, IntPtr ret);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_bn2bin(IntPtr a, byte[] to);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void BN_clear_free(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void BN_clear(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BN_dup(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BN_copy(IntPtr a, IntPtr b);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void BN_swap(IntPtr a, IntPtr b);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_cmp(IntPtr a, IntPtr b);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_sub(IntPtr r, IntPtr a, IntPtr b);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_add(IntPtr r, IntPtr a, IntPtr b);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_mul(IntPtr r, IntPtr a, IntPtr b, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_num_bits(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_sqr(IntPtr r, IntPtr a, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_div(IntPtr dv, IntPtr rem, IntPtr m, IntPtr d, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_print(IntPtr fp, IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BN_bn2hex(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BN_bn2dec(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_hex2bn(out IntPtr a, byte[] str);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_dec2bn(out IntPtr a, byte[] str);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern uint BN_mod_word(IntPtr a, uint w);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern uint BN_div_word(IntPtr a, uint w);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_mul_word(IntPtr a, uint w);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_add_word(IntPtr a, uint w);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_sub_word(IntPtr a, uint w);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BN_set_word(IntPtr a, uint w);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern uint BN_get_word(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr d2i_DHparams(out IntPtr a, IntPtr pp, int length);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int i2d_DHparams(IntPtr a, IntPtr pp);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ASN1_d2i_bio(IntPtr xnew, IntPtr d2i, IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ASN1_i2d_bio(IntPtr i2d, IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_X509(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_X509(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_PKCS7(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr d2i_PKCS7_bio(IntPtr bp, IntPtr p7);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void PKCS7_free(IntPtr p7);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr d2i_PKCS12_bio(IntPtr bp, IntPtr p12);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int i2d_PKCS12_bio(IntPtr bp, IntPtr p12);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PKCS12_create(string pass, string name, IntPtr pkey, IntPtr cert, IntPtr ca, int nid_key, int nid_cert, int iter, int mac_iter, int keytype);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PKCS12_parse(IntPtr p12, string pass, out IntPtr pkey, out IntPtr cert, out IntPtr ca);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void PKCS12_free(IntPtr p12);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_PKCS8PrivateKey(IntPtr bp, IntPtr evp_pkey, IntPtr evp_cipher, IntPtr kstr, int klen, pem_password_cb cb, IntPtr user_data);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_X509_INFO(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_X509_INFO(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_X509_AUX(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_X509_AUX(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_X509_REQ(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_X509_REQ(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_X509_REQ_NEW(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_X509_REQ_NEW(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_X509_CRL(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_X509_CRL(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_X509_INFO_read_bio(IntPtr bp, IntPtr sk, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_X509_INFO_write_bio(IntPtr bp, IntPtr xi, IntPtr enc, byte[] kstr, int klen, IntPtr cd, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_DSAPrivateKey(IntPtr bp, IntPtr x, IntPtr enc, byte[] kstr, int klen, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_DSAPrivateKey(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_DSA_PUBKEY(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_DSA_PUBKEY(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_DSAparams(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_DSAparams(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_RSA_PUBKEY(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_RSA_PUBKEY(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_RSAPrivateKey(IntPtr bp, IntPtr x, IntPtr enc, byte[] kstr, int klen, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_RSAPrivateKey(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_DHparams(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_DHparams(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_PrivateKey(IntPtr bp, IntPtr x, IntPtr enc, byte[] kstr, int klen, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_PrivateKey(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int PEM_write_bio_PUBKEY(IntPtr bp, IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr PEM_read_bio_PUBKEY(IntPtr bp, IntPtr x, pem_password_cb cb, IntPtr u);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_md_null();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_md2();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_md4();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_md5();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_sha();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_sha1();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_sha224();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_sha256();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_sha384();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_sha512();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_dss();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_dss1();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_mdc2();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_ripemd160();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_ecdsa();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void HMAC_CTX_init(IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void HMAC_CTX_set_flags(IntPtr ctx, uint flags);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void HMAC_CTX_cleanup(IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void HMAC_Init(IntPtr ctx, byte[] key, int len, IntPtr md);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void HMAC_Init_ex(IntPtr ctx, byte[] key, int len, IntPtr md, IntPtr engine_impl);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void HMAC_Update(IntPtr ctx, byte[] data, int len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void HMAC_Final(IntPtr ctx, byte[] md, ref uint len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr HMAC(IntPtr evp_md, byte[] key, int key_len, byte[] d, int n, byte[] md, ref uint md_len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_get_cipherbyname(byte[] name);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_enc_null();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ecb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ede();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ede3();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ede_ecb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ede3_ecb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_cfb64();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_cfb1();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_cfb8();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ede_cfb64();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ede3_cfb64();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ede3_cfb1();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ede3_cfb8();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ofb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ede_ofb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ede3_ofb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ede_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_des_ede3_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_desx_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_rc4();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_rc4_40();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_idea_ecb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_idea_cfb64();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_idea_ofb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_idea_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_rc2_ecb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_rc2_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_rc2_40_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_rc2_64_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_rc2_cfb64();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_rc2_ofb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_bf_ecb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_bf_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_bf_cfb64();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_bf_ofb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_cast5_ecb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_cast5_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_cast5_cfb64();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_cast5_ofb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_rc5_32_12_16_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_rc5_32_12_16_ecb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_rc5_32_12_16_cfb64();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_rc5_32_12_16_ofb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_128_ecb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_128_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_128_cfb1();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_128_cfb8();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_128_cfb128();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_128_ofb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_192_ecb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_192_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_192_cfb1();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_192_cfb8();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_192_cfb128();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_192_ofb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_256_ecb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_256_cbc();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_256_cfb1();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_256_cfb8();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_256_cfb128();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_aes_256_ofb();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_PKEY_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EVP_PKEY_free(IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_cmp(IntPtr a, IntPtr b);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_decrypt(byte[] dec_key, byte[] enc_key, int enc_key_len, IntPtr private_key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_encrypt(byte[] enc_key, byte[] key, int key_len, IntPtr pub_key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_type(int type);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_bits(IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_size(IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_assign(IntPtr pkey, int type, byte[] key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_set1_DSA(IntPtr pkey, IntPtr key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_PKEY_get1_DSA(IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_set1_RSA(IntPtr pkey, IntPtr key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_PKEY_get1_RSA(IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_set1_DH(IntPtr pkey, IntPtr key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_PKEY_get1_DH(IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_copy_parameters(IntPtr to, IntPtr from);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_missing_parameters(IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_save_parameters(IntPtr pkey, int mode);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_PKEY_cmp_parameters(IntPtr a, IntPtr b);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EVP_CIPHER_CTX_init(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_CIPHER_CTX_set_padding(IntPtr x, int padding);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_CIPHER_CTX_set_key_length(IntPtr x, int keylen);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_CIPHER_CTX_ctrl(IntPtr ctx, int type, int arg, IntPtr ptr);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_CIPHER_CTX_cleanup(IntPtr a);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_CIPHER_type(IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_CipherInit_ex(IntPtr ctx, IntPtr type, IntPtr impl, byte[] key, byte[] iv, int enc);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_CipherUpdate(IntPtr ctx, byte[] outb, out int outl, byte[] inb, int inl);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_CipherFinal_ex(IntPtr ctx, byte[] outm, ref int outl);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_OpenInit(IntPtr ctx, IntPtr type, byte[] ek, int ekl, byte[] iv, IntPtr priv);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_OpenFinal(IntPtr ctx, byte[] outb, out int outl);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_SealInit(IntPtr ctx, IntPtr type, byte[][] ek, int[] ekl, byte[] iv, IntPtr[] pubk, int npubk);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_SealFinal(IntPtr ctx, byte[] outb, out int outl);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_DecryptUpdate(IntPtr ctx, byte[] output, out int outl, byte[] input, int inl);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_EncryptUpdate(IntPtr ctx, byte[] output, out int outl, byte[] input, int inl);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_BytesToKey(IntPtr type, IntPtr md, byte[] salt, byte[] data, int datal, int count, byte[] key, byte[] iv);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_get_digestbyname(byte[] name);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EVP_MD_CTX_init(IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_MD_CTX_cleanup(IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EVP_MD_CTX_create();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EVP_MD_CTX_destroy(IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_DigestInit_ex(IntPtr ctx, IntPtr type, IntPtr impl);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_DigestUpdate(IntPtr ctx, byte[] d, uint cnt);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_DigestFinal_ex(IntPtr ctx, byte[] md, ref uint s);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_Digest(byte[] data, uint count, byte[] md, ref uint size, IntPtr type, IntPtr impl);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_SignFinal(IntPtr ctx, byte[] md, ref uint s, IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EVP_VerifyFinal(IntPtr ctx, byte[] sigbuf, uint siglen, IntPtr pkey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_get_builtin_curves(IntPtr r, int nitems);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_GFp_simple_method();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_GFp_mont_method();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_GFp_nist_method();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_GF2m_simple_method();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_METHOD_get_field_type(IntPtr meth);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_GROUP_new(IntPtr meth);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EC_GROUP_free(IntPtr group);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EC_GROUP_clear_free(IntPtr group);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_copy(IntPtr dst, IntPtr src);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_GROUP_dup(IntPtr src);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_GROUP_method_of(IntPtr group);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_set_generator(IntPtr group, IntPtr generator, IntPtr order, IntPtr cofactor);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_GROUP_get0_generator(IntPtr group);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_get_order(IntPtr group, IntPtr order, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_get_cofactor(IntPtr group, IntPtr cofactor, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EC_GROUP_set_curve_name(IntPtr group, int nid);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_get_curve_name(IntPtr group);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EC_GROUP_set_asn1_flag(IntPtr group, int flag);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_get_asn1_flag(IntPtr group);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EC_GROUP_set_point_conversion_form(IntPtr x, int y);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_get_point_conversion_form(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern byte[] EC_GROUP_get0_seed(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_get_seed_len(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_set_seed(IntPtr x, byte[] buf, int len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_set_curve_GFp(IntPtr group, IntPtr p, IntPtr a, IntPtr b, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_get_curve_GFp(IntPtr group, IntPtr p, IntPtr a, IntPtr b, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_set_curve_GF2m(IntPtr group, IntPtr p, IntPtr a, IntPtr b, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_get_curve_GF2m(IntPtr group, IntPtr p, IntPtr a, IntPtr b, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_get_degree(IntPtr group);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_check(IntPtr group, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_check_discriminant(IntPtr group, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_cmp(IntPtr a, IntPtr b, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_GROUP_new_curve_GFp(IntPtr p, IntPtr a, IntPtr b, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_GROUP_new_curve_GF2m(IntPtr p, IntPtr a, IntPtr b, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_GROUP_new_by_curve_name(int nid);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_precompute_mult(IntPtr group, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_GROUP_have_precompute_mult(IntPtr group);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_POINT_new(IntPtr group);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EC_POINT_free(IntPtr point);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EC_POINT_clear_free(IntPtr point);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_copy(IntPtr dst, IntPtr src);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_POINT_dup(IntPtr src, IntPtr group);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_POINT_method_of(IntPtr point);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_set_to_infinity(IntPtr group, IntPtr point);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_set_Jprojective_coordinates_GFp(IntPtr group, IntPtr p, IntPtr x, IntPtr y, IntPtr z, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_get_Jprojective_coordinates_GFp(IntPtr group, IntPtr p, IntPtr x, IntPtr y, IntPtr z, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_set_affine_coordinates_GFp(IntPtr group, IntPtr p, IntPtr x, IntPtr y, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_get_affine_coordinates_GFp(IntPtr group, IntPtr p, IntPtr x, IntPtr y, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_set_compressed_coordinates_GFp(IntPtr group, IntPtr p, IntPtr x, int y_bit, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_set_affine_coordinates_GF2m(IntPtr group, IntPtr p, IntPtr x, IntPtr y, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_get_affine_coordinates_GF2m(IntPtr group, IntPtr p, IntPtr x, IntPtr y, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_set_compressed_coordinates_GF2m(IntPtr group, IntPtr p, IntPtr x, int y_bit, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_point2oct(IntPtr group, IntPtr p, int form, byte[] buf, int len, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_oct2point(IntPtr group, IntPtr p, byte[] buf, int len, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_POINT_point2bn(IntPtr a, IntPtr b, int form, IntPtr c, IntPtr d);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_POINT_bn2point(IntPtr a, IntPtr b, IntPtr c, IntPtr d);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern string EC_POINT_point2hex(IntPtr a, IntPtr b, int form, IntPtr c);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_POINT_hex2point(IntPtr a, string s, IntPtr b, IntPtr c);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_add(IntPtr group, IntPtr r, IntPtr a, IntPtr b, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_dbl(IntPtr group, IntPtr r, IntPtr a, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_invert(IntPtr group, IntPtr a, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_is_at_infinity(IntPtr group, IntPtr p);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_is_on_curve(IntPtr group, IntPtr point, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_cmp(IntPtr group, IntPtr a, IntPtr b, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_make_affine(IntPtr a, IntPtr b, IntPtr c);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINTs_make_affine(IntPtr a, int num, IntPtr[] b, IntPtr c);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINTs_mul(IntPtr group, IntPtr r, IntPtr n, int num, IntPtr[] p, IntPtr[] m, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_POINT_mul(IntPtr group, IntPtr r, IntPtr n, IntPtr q, IntPtr m, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_KEY_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_KEY_new_by_curve_name(int nid);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EC_KEY_free(IntPtr key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_KEY_copy(IntPtr dst, IntPtr src);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_KEY_dup(IntPtr src);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_KEY_up_ref(IntPtr key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_KEY_get0_group(IntPtr key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_KEY_set_group(IntPtr key, IntPtr group);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_KEY_get0_private_key(IntPtr key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_KEY_set_private_key(IntPtr key, IntPtr prv);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_KEY_get0_public_key(IntPtr key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_KEY_set_public_key(IntPtr key, IntPtr pub);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern uint EC_KEY_get_enc_flags(IntPtr key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EC_KEY_set_enc_flags(IntPtr x, uint y);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_KEY_get_conv_form(IntPtr x);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EC_KEY_set_conv_form(IntPtr x, int y);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr EC_KEY_get_key_method_data(IntPtr x, EC_KEY_dup_func dup_func, EC_KEY_free_func free_func, EC_KEY_free_func clear_free_func);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EC_KEY_insert_key_method_data(IntPtr x, IntPtr data, EC_KEY_dup_func dup_func, EC_KEY_free_func free_func, EC_KEY_free_func clear_free_func);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void EC_KEY_set_asn1_flag(IntPtr x, int y);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_KEY_precompute_mult(IntPtr key, IntPtr ctx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_KEY_generate_key(IntPtr key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int EC_KEY_check_key(IntPtr key);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ECDSA_SIG_new();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ECDSA_SIG_free(IntPtr sig);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int i2d_ECDSA_SIG(IntPtr sig, byte[] pp);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr d2i_ECDSA_SIG(IntPtr sig, byte[] pp, long len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ECDSA_do_sign(byte[] dgst, int dgst_len, IntPtr eckey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ECDSA_do_sign_ex(byte[] dgst, int dgstlen, IntPtr kinv, IntPtr rp, IntPtr eckey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ECDSA_do_verify(byte[] dgst, int dgst_len, IntPtr sig, IntPtr eckey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ECDSA_OpenSSL();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ECDSA_set_default_method(IntPtr meth);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ECDSA_get_default_method();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ECDSA_set_method(IntPtr eckey, IntPtr meth);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ECDSA_size(IntPtr eckey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ECDSA_sign_setup(IntPtr eckey, IntPtr ctx, IntPtr kinv, IntPtr rp);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ECDSA_sign(int type, byte[] dgst, int dgstlen, byte[] sig, ref uint siglen, IntPtr eckey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ECDSA_sign_ex(int type, byte[] dgst, int dgstlen, byte[] sig, ref uint siglen, IntPtr kinv, IntPtr rp, IntPtr eckey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ECDSA_verify(int type, byte[] dgst, int dgstlen, byte[] sig, int siglen, IntPtr eckey);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ECDSA_get_ex_new_index(IntPtr argl, IntPtr argp, IntPtr new_func, IntPtr dup_func, IntPtr free_func);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ECDSA_set_ex_data(IntPtr d, int idx, IntPtr arg);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ECDSA_get_ex_data(IntPtr d, int idx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ERR_load_ECDSA_strings();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ECDH_OpenSSL();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ECDH_set_default_method(IntPtr method);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ECDH_get_default_method();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ECDH_set_method(IntPtr key, IntPtr method);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ECDH_compute_key(byte[] pout, int outlen, IntPtr pub_key, IntPtr ecdh, ECDH_KDF kdf);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ECDH_get_ex_new_index(IntPtr argl, IntPtr argp, IntPtr new_func, IntPtr dup_func, IntPtr free_func);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ECDH_set_ex_data(IntPtr d, int idx, IntPtr arg);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ECDH_get_ex_data(IntPtr d, int idx);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ERR_load_ECDH_strings();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BIO_new_file(string filename, string mode);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BIO_new_mem_buf(byte[] buf, int len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BIO_s_mem();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BIO_f_md();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BIO_f_null();

		public static void BIO_set_md(IntPtr bp, IntPtr md)
		{
			ExpectSuccess(BIO_ctrl(bp, 111, 0, md));
		}

		public static IntPtr BIO_get_md(IntPtr bp)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(4);
			try
			{
				ExpectSuccess(BIO_ctrl(bp, 112, 0, intPtr));
				return Marshal.ReadIntPtr(intPtr);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}

		public static IntPtr BIO_get_md_ctx(IntPtr bp)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(4);
			try
			{
				ExpectSuccess(BIO_ctrl(bp, 120, 0, intPtr));
				return Marshal.ReadIntPtr(intPtr);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}

		public static void BIO_set_md_ctx(IntPtr bp, IntPtr mdcp)
		{
			ExpectSuccess(BIO_ctrl(bp, 148, 0, mdcp));
		}

		public static int BIO_set_close(IntPtr bp, int arg)
		{
			return BIO_ctrl(bp, 9, arg, IntPtr.Zero);
		}

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BIO_push(IntPtr bp, IntPtr append);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BIO_ctrl(IntPtr bp, int cmd, int larg, IntPtr parg);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BIO_int_ctrl(IntPtr bp, int cmd, int larg, int parg);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr BIO_new(IntPtr type);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BIO_read(IntPtr b, byte[] buf, int len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BIO_write(IntPtr b, byte[] buf, int len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BIO_puts(IntPtr b, byte[] buf);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int BIO_gets(IntPtr b, byte[] buf, int len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void BIO_free(IntPtr bio);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern uint BIO_number_read(IntPtr bio);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern uint BIO_number_written(IntPtr bio);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern uint BIO_ctrl_pending(IntPtr bio);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ERR_load_crypto_strings();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern uint ERR_get_error();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ERR_error_string_n(uint e, byte[] buf, int len);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ERR_lib_error_string(uint e);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ERR_func_error_string(uint e);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr ERR_reason_error_string(uint e);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ERR_remove_state(uint pid);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ERR_clear_error();

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr NCONF_new(IntPtr meth);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void NCONF_free(IntPtr conf);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int NCONF_load(IntPtr conf, string file, ref int eline);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr NCONF_get_string(IntPtr conf, byte[] group, byte[] name);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void X509V3_set_ctx(IntPtr ctx, IntPtr issuer, IntPtr subject, IntPtr req, IntPtr crl, int flags);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void X509V3_set_nconf(IntPtr ctx, IntPtr conf);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int X509V3_EXT_add_nconf(IntPtr conf, IntPtr ctx, byte[] section, IntPtr cert);

		[DllImport("libeay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int FIPS_mode_set(int onoff);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_load_error_strings();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_library_init();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void ERR_free_strings();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSLv2_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSLv2_server_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSLv2_client_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSLv3_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSLv3_server_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSLv3_client_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSLv23_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSLv23_server_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSLv23_client_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr TLSv1_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr TLSv1_client_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr TLSv1_server_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr DTLSv1_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr DTLSv1_client_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr DTLSv1_server_method();

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSL_CTX_new(IntPtr sslMethod);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_CTX_free(IntPtr ctx);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_CTX_ctrl(IntPtr ctx, int cmd, int arg, IntPtr parg);

		public static int SSL_CTX_set_mode(IntPtr ctx, int op)
		{
			return SSL_CTX_ctrl(ctx, 33, op, IntPtr.Zero);
		}

		public static int SSL_CTX_set_options(IntPtr ctx, int op)
		{
			return SSL_CTX_ctrl(ctx, 32, op, IntPtr.Zero);
		}

		public static int SSL_CTX_get_mode(IntPtr ctx)
		{
			return SSL_CTX_ctrl(ctx, 32, 0, IntPtr.Zero);
		}

		public static int SSL_CTX_get_options(IntPtr ctx)
		{
			return SSL_CTX_ctrl(ctx, 32, 0, IntPtr.Zero);
		}

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_CTX_set_cert_store(IntPtr ctx, IntPtr cert_store);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_CTX_set_verify(IntPtr ctx, int mode, VerifyCertCallback callback);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_CTX_set_verify_depth(IntPtr ctx, int depth);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_CTX_set_client_CA_list(IntPtr ctx, IntPtr name_list);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSL_CTX_get_client_CA_list(IntPtr ctx);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_CTX_load_verify_locations(IntPtr ctx, string file, string path);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_CTX_set_default_verify_paths(IntPtr ctx);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_CTX_set_cipher_list(IntPtr ctx, string cipher_string);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_CTX_use_certificate_chain_file(IntPtr ctx, string file);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_CTX_use_certificate(IntPtr ctx, IntPtr cert);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_CTX_use_PrivateKey(IntPtr ctx, IntPtr pkey);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_CTX_use_PrivateKey_file(IntPtr ctx, string file, int type);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_CTX_check_private_key(IntPtr ctx);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_CTX_set_session_id_context(IntPtr ctx, byte[] sid_ctx, uint sid_ctx_len);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_CTX_set_default_passwd_cb_userdata(IntPtr ssl, IntPtr data);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_CTX_set_default_passwd_cb(IntPtr ssl, pem_password_cb callback);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_CTX_set_client_cert_cb(IntPtr ssl_ctx, client_cert_cb callback);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSL_CIPHER_description(IntPtr ssl_cipher, byte[] buf, int buf_len);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern string SSL_CIPHER_name(IntPtr ssl_cipher);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_CIPHER_get_bits(IntPtr ssl_cipher, out int alg_bits);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSL_get_current_cipher(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_get_verify_result(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_set_verify_result(IntPtr ssl, int v);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSL_get_peer_certificate(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_get_error(IntPtr ssl, int ret_code);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_set_fd(IntPtr ssl, int fd);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_accept(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_shutdown(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_write(IntPtr ssl, byte[] buf, int len);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_read(IntPtr ssl, byte[] buf, int len);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_renegotiate(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_set_session_id_context(IntPtr ssl, byte[] sid_ctx, uint sid_ctx_len);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_do_handshake(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_set_connect_state(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_set_accept_state(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_connect(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSL_new(IntPtr ctx);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_free(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_set_bio(IntPtr ssl, IntPtr read_bio, IntPtr write_bio);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_use_certificate_file(IntPtr ssl, string file, int type);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_use_PrivateKey_file(IntPtr ssl, string file, int type);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_clear(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSL_load_client_CA_file(string file);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSL_get_client_CA_list(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SSL_set_client_CA_list(IntPtr ssl, IntPtr name_list);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SSL_get_certificate(IntPtr ssl);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_use_certificate(IntPtr ssl, IntPtr x509);

		[DllImport("ssleay32", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SSL_use_PrivateKey(IntPtr ssl, IntPtr evp_pkey);

		public static string PtrToStringAnsi(IntPtr ptr, bool hasOwnership)
		{
			int num = 0;
			int num2 = 0;
			while (num2 < 1024 && Marshal.ReadByte(ptr, num2) != 0)
			{
				num2++;
				num++;
			}
			if (num == 1024)
			{
				return "Invalid string";
			}
			byte[] array = new byte[num];
			Marshal.Copy(ptr, array, 0, num);
			if (hasOwnership)
			{
				OPENSSL_free(ptr);
			}
			return Encoding.ASCII.GetString(array, 0, num);
		}

		public static IntPtr ExpectNonNull(IntPtr ptr)
		{
			if (ptr == IntPtr.Zero)
			{
				throw new OpenSslException();
			}
			return ptr;
		}

		public static int ExpectSuccess(int ret)
		{
			if (ret <= 0)
			{
				throw new OpenSslException();
			}
			return ret;
		}

		public static int TextToNID(string text)
		{
			int num = OBJ_txt2nid(text);
			if (num == 0)
			{
				throw new OpenSslException();
			}
			return num;
		}
	}
}
