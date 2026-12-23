using System;
using System.Runtime.InteropServices;

namespace OpensslLibrary.Core
{
	public class CryptoUtil
	{
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void MemoryLeakHandler(uint order, IntPtr file, int line, int num_bytes, IntPtr addr);

		public static string MD2_Options
		{
			get
			{
				return Native.MD2_options();
			}
		}

		public static string RC4_Options
		{
			get
			{
				return Native.RC4_options();
			}
		}

		public static string DES_Options
		{
			get
			{
				return Native.DES_options();
			}
		}

		public static string Idea_Options
		{
			get
			{
				return Native.idea_options();
			}
		}

		public static string Blowfish_Options
		{
			get
			{
				return Native.BF_options();
			}
		}

		public static void MallocDebugInit()
		{
			Native.CRYPTO_malloc_debug_init();
		}

		public static void SetDebugOptions(DebugOptions options)
		{
			Native.CRYPTO_dbg_set_options((int)options);
		}

		public static void SetMemoryCheck(MemoryCheck options)
		{
			Native.CRYPTO_mem_ctrl((int)options);
		}

		public static void Cleanup()
		{
			Native.CRYPTO_cleanup_all_ex_data();
		}

		public static void RemoveState(uint value)
		{
			Native.ERR_remove_state(value);
		}

		public static void CheckMemoryLeaks(MemoryLeakHandler callback)
		{
			Native.CRYPTO_mem_leaks_cb(callback);
		}
	}
}
