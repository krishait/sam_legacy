using System;

namespace OpensslLibrary.Crypto
{
	public struct EVP_CIPHER
	{
		public int nid;

		public int block_size;

		public int key_len;

		public int iv_len;

		public uint flags;

		public IntPtr init;

		public IntPtr do_cipher;

		public IntPtr cleanup;

		public int ctx_size;

		public IntPtr set_asn1_parameters;

		public IntPtr get_asn1_parameters;

		public IntPtr ctrl;

		public IntPtr app_data;
	}
}
