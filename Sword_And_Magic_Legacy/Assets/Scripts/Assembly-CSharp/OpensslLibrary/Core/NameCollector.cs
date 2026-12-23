using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace OpensslLibrary.Core
{
	internal class NameCollector
	{
		private struct OBJ_NAME
		{
			public int type;

			public int alias;

			public IntPtr name;

			public IntPtr data;
		}

		private List<string> list = new List<string>();

		public List<string> Result
		{
			get
			{
				return list;
			}
		}

		public NameCollector(int type, bool isSorted)
		{
			if (isSorted)
			{
				Native.OBJ_NAME_do_all_sorted(type, OnObjectName, IntPtr.Zero);
			}
			else
			{
				Native.OBJ_NAME_do_all(type, OnObjectName, IntPtr.Zero);
			}
		}

		private void OnObjectName(IntPtr ptr, IntPtr arg)
		{
			string item = Native.PtrToStringAnsi(((OBJ_NAME)Marshal.PtrToStructure(ptr, typeof(OBJ_NAME))).name, false);
			list.Add(item);
		}
	}
}
