using System;

namespace OpensslLibrary.Crypto
{
	public struct EVP_MD_CTX
	{
		public IntPtr digest;

		public IntPtr engine;

		public uint flags;

		public IntPtr md_data;

		public IntPtr pctx;

		public IntPtr update;
	}
}
