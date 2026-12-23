using System;
using System.Runtime.InteropServices;
using OpensslLibrary.Core;
using OpensslLibrary.X509;

namespace OpensslLibrary.SSL
{
	public class Ssl : Base, IDisposable
	{
		private struct ssl_st
		{
			public int version;

			public int type;

			public IntPtr method;

			public IntPtr rbio;

			public IntPtr wbio;

			public IntPtr bbio;

			public int rwstate;

			public int in_handshake;

			public IntPtr handshake_func;

			public int server;

			public int new_session;

			public int quiet_shutdown;

			public int shutdown;

			public int state;

			public int rstate;

			public IntPtr init_buf;

			public IntPtr init_msg;

			public int init_num;

			public int init_off;

			public IntPtr packet;

			public uint packet_length;

			public IntPtr s2;

			public IntPtr s3;

			public IntPtr d1;

			public int read_ahead;

			public IntPtr msg_callback;

			public IntPtr msg_callback_arg;

			public int hit;

			public IntPtr param;

			public IntPtr cipher_list;

			public IntPtr cipher_list_by_id;

			public IntPtr enc_read_ctx;

			public IntPtr read_hash;

			public IntPtr expand;

			public IntPtr enc_write_ctx;

			public IntPtr write_hash;

			public IntPtr compress;

			public IntPtr cert;

			public uint sid_ctx_length;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
			public byte[] sid_ctx;

			public IntPtr session;

			public IntPtr generate_session_id;

			public int verify_mode;

			public IntPtr verify_callback;

			public IntPtr info_callback;

			public int error;

			public int error_code;

			public IntPtr kssl_ctx;

			public IntPtr ctx;

			public int debug;

			public int verify_result;

			public IntPtr ex_data_sk;

			public int ex_data_dummy;

			public IntPtr client_CA;

			public int references;

			public uint options;

			public uint mode;

			public int max_cert_list;

			public int first_packet;

			public int client_version;

			public IntPtr tlsext_debug_cb;

			public IntPtr tlsext_debug_arg;

			public IntPtr tlsext_hostname;

			public int servername_done;

			public int tlsext_status_type;

			public int tlsext_status_expected;

			public IntPtr tlsext_ocsp_ids;

			public IntPtr tlsext_ocsp_exts;

			public IntPtr tlsext_ocsp_resp;

			public int tlsext_ocsp_resplen;

			public int tlsext_ticket_expected;

			public IntPtr initial_ctx;
		}

		internal const int SSL_ST_CONNECT = 4096;

		internal const int SSL_ST_ACCEPT = 8192;

		public int State
		{
			get
			{
				int num = (int)Marshal.OffsetOf(typeof(ssl_st), "state");
				IntPtr intPtr = new IntPtr((int)ptr + num);
				return Marshal.ReadInt32(intPtr);
			}
			set
			{
				int num = (int)Marshal.OffsetOf(typeof(ssl_st), "state");
				IntPtr intPtr = new IntPtr((int)ptr + num);
				Marshal.WriteInt32(intPtr, value);
			}
		}

		public SslCipher CurrentCipher
		{
			get
			{
				return new SslCipher(Native.SSL_get_current_cipher(Handle), false);
			}
		}

		public Stack<X509Name> CAList
		{
			get
			{
				IntPtr intPtr = Native.SSL_get_client_CA_list(ptr);
				return new Stack<X509Name>(intPtr, false);
			}
			set
			{
				Native.SSL_set_client_CA_list(ptr, value.Handle);
			}
		}

		public X509Certificate LocalCertificate
		{
			get
			{
				IntPtr intPtr = Native.ExpectNonNull(Native.SSL_get_certificate(ptr));
				return new X509Certificate(intPtr, false);
			}
			set
			{
				Native.ExpectSuccess(Native.SSL_use_certificate(ptr, value.Handle));
			}
		}

		public X509Certificate RemoteCertificate
		{
			get
			{
				return GetPeerCertificate();
			}
		}

		public Ssl(SslContext ctx)
			: base(Native.ExpectNonNull(Native.SSL_new(ctx.Handle)), true)
		{
		}

		internal Ssl(IntPtr ptr, bool takeOwnership)
			: base(ptr, takeOwnership)
		{
		}

		public int Accept()
		{
			return Native.SSL_accept(ptr);
		}

		public int Connect()
		{
			return Native.SSL_connect(ptr);
		}

		public SslError GetError(int ret_code)
		{
			return (SslError)Native.SSL_get_error(ptr, ret_code);
		}

		public X509Certificate GetPeerCertificate()
		{
			IntPtr intPtr = Native.ExpectNonNull(Native.SSL_get_peer_certificate(ptr));
			return new X509Certificate(intPtr, true);
		}

		public VerifyResult GetVerifyResult()
		{
			return (VerifyResult)Native.SSL_get_verify_result(ptr);
		}

		public void SetVerifyResult(VerifyResult result)
		{
			Native.SSL_set_verify_result(ptr, (int)result);
		}

		public int Shutdown()
		{
			return Native.SSL_shutdown(ptr);
		}

		public int Write(byte[] buf, int len)
		{
			return Native.SSL_write(ptr, buf, len);
		}

		public int Read(byte[] buf, int len)
		{
			return Native.SSL_read(ptr, buf, len);
		}

		public int SetSessionIdContext(byte[] sid_ctx, uint sid_ctx_len)
		{
			return Native.ExpectSuccess(Native.SSL_set_session_id_context(ptr, sid_ctx, sid_ctx_len));
		}

		public int Renegotiate()
		{
			return Native.ExpectSuccess(Native.SSL_renegotiate(ptr));
		}

		public int DoHandshake()
		{
			return Native.SSL_do_handshake(ptr);
		}

		public void SetAcceptState()
		{
			Native.SSL_set_accept_state(ptr);
		}

		public void SetConnectState()
		{
			Native.SSL_set_connect_state(ptr);
		}

		public void SetBIO(BIO read, BIO write)
		{
			Native.SSL_set_bio(ptr, read.Handle, write.Handle);
		}

		public int UseCertificateFile(string filename, SslFileType type)
		{
			return Native.ExpectSuccess(Native.SSL_use_certificate_file(ptr, filename, (int)type));
		}

		public int UsePrivateKeyFile(string filename, SslFileType type)
		{
			return Native.ExpectSuccess(Native.SSL_use_PrivateKey_file(ptr, filename, (int)type));
		}

		public int Clear()
		{
			return Native.ExpectSuccess(Native.SSL_clear(ptr));
		}

		protected override void OnDispose()
		{
			Native.SSL_free(Handle);
		}
	}
}
