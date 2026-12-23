using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;
using OpensslLibrary.Crypto;
using OpensslLibrary.X509;

namespace OpensslLibrary.SSL
{
	public class SslContext : Base, IDisposable
	{
		public struct SSL_CTX
		{
			public IntPtr method;

			public IntPtr cipher_list;

			public IntPtr cipher_list_by_id;

			public IntPtr cert_store;

			public IntPtr sessions;

			public int session_cache_size;

			public IntPtr session_cache_head;

			public IntPtr session_cache_tail;

			public int session_cache_mode;

			public int session_timeout;

			public IntPtr new_session_cb;

			public IntPtr remove_session_cb;

			public IntPtr get_session_cb;

			public int stats_sess_connect;

			public int stats_sess_connect_renegotiate;

			public int stats_sess_connect_good;

			public int stats_sess_accept;

			public int stats_sess_accept_renegotiate;

			public int stats_sess_accept_good;

			public int stats_sess_miss;

			public int stats_sess_timeout;

			public int stats_sess_cache_full;

			public int stats_sess_hit;

			public int stats_sess_cb_hit;

			public int references;

			public IntPtr app_verify_callback;

			public IntPtr app_verify_arg;

			public IntPtr default_passwd_callback;

			public IntPtr default_passwd_callback_userdata;

			public IntPtr client_cert_cb;

			public IntPtr app_gen_cookie_cb;

			public IntPtr app_verify_cookie_cb;

			public IntPtr ex_data_sk;

			public int ex_data_dummy;

			public IntPtr rsa_md5;

			public IntPtr md5;

			public IntPtr sha1;

			public IntPtr extra_certs;

			public IntPtr comp_methods;

			public IntPtr info_callback;

			public IntPtr client_CA;

			public uint options;

			public uint mode;

			public int max_cert_list;

			public IntPtr cert;

			public int read_ahead;

			public IntPtr msg_callback;

			public IntPtr msg_callback_arg;

			public int verify_mode;

			public uint sid_ctx_length;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
			public byte[] sid_ctx;

			public IntPtr default_verify_callback;

			public IntPtr generate_session_id;

			public IntPtr x509_verify_param_name;

			public long x509_verify_param_check_time;

			public int x509_verify_param_inh_flags;

			public int x509_verify_param_flags;

			public int x509_verify_param_purpose;

			public int x509_verify_param_trust;

			public int x509_verify_param_depth;

			public IntPtr x509_verify_param_policies;

			public int quiet_shutdown;

			public IntPtr client_cert_engine;

			public IntPtr tlsext_servername_callback;

			public IntPtr tlsext_servername_arg;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
			public byte[] tlsext_tick_key_name;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
			public byte[] tlsext_tick_hmac_key;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
			public byte[] tlsext_tick_aes_key;

			public IntPtr tlsext_ticket_key_cb;

			public IntPtr tlsext_status_cb;

			public IntPtr tlsext_status_arg;
		}

		internal class ClientCertCallbackThunk
		{
			private ClientCertCallbackHandler OnClientCertCallback;

			private Native.client_cert_cb nativeCallback;

			public Native.client_cert_cb Callback
			{
				get
				{
					if (OnClientCertCallback == null)
					{
						return null;
					}
					if (nativeCallback != null)
					{
						return nativeCallback;
					}
					nativeCallback = OnClientCertThunk;
					return nativeCallback;
				}
			}

			public ClientCertCallbackThunk(ClientCertCallbackHandler callback)
			{
				OnClientCertCallback = callback;
			}

			internal int OnClientCertThunk(IntPtr ssl_ptr, out IntPtr cert_ptr, out IntPtr key_ptr)
			{
				X509Certificate cert = null;
				CryptoKey key = null;
				Ssl ssl = new Ssl(ssl_ptr, false);
				cert_ptr = IntPtr.Zero;
				key_ptr = IntPtr.Zero;
				int num = OnClientCertCallback(ssl, out cert, out key);
				if (num != 0)
				{
					if (cert != null)
					{
						cert_ptr = cert.Handle;
					}
					if (key != null)
					{
						key_ptr = key.Handle;
					}
				}
				return num;
			}
		}

		private ClientCertCallbackThunk _clientCertCallbackThunk;

		public SslOptions Options
		{
			get
			{
				return (SslOptions)Native.SSL_CTX_get_options(ptr);
			}
			set
			{
				Native.ExpectSuccess(Native.SSL_CTX_set_options(ptr, (int)value));
			}
		}

		public SslMode Mode
		{
			get
			{
				return (SslMode)Native.SSL_CTX_get_mode(ptr);
			}
			set
			{
				Native.ExpectSuccess(Native.SSL_CTX_set_mode(ptr, (int)value));
			}
		}

		public OpensslLibrary.Core.Stack<X509Name> CAList
		{
			get
			{
				IntPtr intPtr = Native.SSL_CTX_get_client_CA_list(ptr);
				return new OpensslLibrary.Core.Stack<X509Name>(intPtr, false);
			}
			set
			{
				value.IsOwner = false;
				Native.SSL_CTX_set_client_CA_list(ptr, value.Handle);
			}
		}

		public SslContext(SslMethod sslMethod)
			: base(Native.ExpectNonNull(Native.SSL_CTX_new(sslMethod.Handle)), true)
		{
		}

		public void SetCertificateStore(X509Store store)
		{
			store.IsOwner = false;
			Native.SSL_CTX_set_cert_store(ptr, store.Handle);
		}

		public void SetVerifyDepth(int depth)
		{
			Native.SSL_CTX_set_verify_depth(ptr, depth);
		}

		public OpensslLibrary.Core.Stack<X509Name> LoadClientCAFile(string filename)
		{
			IntPtr intPtr = Native.SSL_load_client_CA_file(filename);
			return new OpensslLibrary.Core.Stack<X509Name>(intPtr, true);
		}

		public int LoadVerifyLocations(string caFile, string caPath)
		{
			return Native.ExpectSuccess(Native.SSL_CTX_load_verify_locations(ptr, caFile, caPath));
		}

		public int SetDefaultVerifyPaths()
		{
			return Native.ExpectSuccess(Native.SSL_CTX_set_default_verify_paths(ptr));
		}

		public int SetCipherList(string cipherList)
		{
			return Native.ExpectSuccess(Native.SSL_CTX_set_cipher_list(ptr, cipherList));
		}

		public int UseCertificate(X509Certificate cert)
		{
			return Native.ExpectSuccess(Native.SSL_CTX_use_certificate(ptr, cert.Handle));
		}

		public int UseCertificateChainFile(string filename)
		{
			return Native.ExpectSuccess(Native.SSL_CTX_use_certificate_chain_file(ptr, filename));
		}

		public int UsePrivateKey(CryptoKey key)
		{
			return Native.ExpectSuccess(Native.SSL_CTX_use_PrivateKey(ptr, key.Handle));
		}

		public int UsePrivateKeyFile(string filename, SslFileType type)
		{
			return Native.ExpectSuccess(Native.SSL_CTX_use_PrivateKey_file(ptr, filename, (int)type));
		}

		public int CheckPrivateKey()
		{
			return Native.ExpectSuccess(Native.SSL_CTX_check_private_key(ptr));
		}

		public int SetSessionIdContext(byte[] sid_ctx)
		{
			return Native.ExpectSuccess(Native.SSL_CTX_set_session_id_context(ptr, sid_ctx, (uint)sid_ctx.Length));
		}

		public void SetClientCertCallback(ClientCertCallbackHandler callback)
		{
			_clientCertCallbackThunk = new ClientCertCallbackThunk(callback);
			Native.SSL_CTX_set_client_cert_cb(ptr, _clientCertCallbackThunk.Callback);
		}

		public List<string> GetCipherList()
		{
			List<string> list = new List<string>();
			OpensslLibrary.Core.Stack<SslCipher> stack = new OpensslLibrary.Core.Stack<SslCipher>(((SSL_CTX)Marshal.PtrToStructure(ptr, typeof(SSL_CTX))).cipher_list, false);
			foreach (SslCipher item2 in stack)
			{
				IntPtr intPtr = Native.SSL_CIPHER_description(item2.Handle, null, 0);
				if (intPtr != IntPtr.Zero)
				{
					string item = Marshal.PtrToStringAnsi(intPtr);
					list.Add(item);
					Native.OPENSSL_free(intPtr);
				}
			}
			return list;
		}

		protected override void OnDispose()
		{
			Native.SSL_CTX_free(ptr);
		}
	}
}
