using System;
using System.Runtime.InteropServices;

namespace OpensslLibrary.Crypto
{
	public struct EVP_CIPHER_CTX
	{
		public IntPtr cipher;

		public IntPtr engine;

		public int encrypt;

		public int buf_len;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] oiv;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] iv;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public byte[] buf;

		public int num;

		public IntPtr app_data;

		public int key_len;

		public uint flags;

		public IntPtr cipher_data;

		public int final_used;

		public int block_mask;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public byte[] final;
	}
}
