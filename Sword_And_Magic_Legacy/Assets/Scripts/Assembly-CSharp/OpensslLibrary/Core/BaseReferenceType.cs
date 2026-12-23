using System;
using System.Runtime.InteropServices;

namespace OpensslLibrary.Core
{
	public abstract class BaseReferenceType : Base
	{
		private IntPtr baseOffset;

		internal abstract CryptoLockTypes LockType { get; }

		internal abstract Type RawReferenceType { get; }

		internal BaseReferenceType(IntPtr ptr, bool takeOwnership)
			: base(ptr, takeOwnership)
		{
			baseOffset = Marshal.OffsetOf(RawReferenceType, "references");
		}

		internal override void AddRef()
		{
			IntPtr referencesOffset = GetReferencesOffset();
			Native.CRYPTO_add_lock(referencesOffset, 1, LockType, "Base.cs", 0);
		}

		public void PrintRefCount()
		{
			IntPtr referencesOffset = GetReferencesOffset();
			int num = Marshal.ReadInt32(referencesOffset);
			Console.WriteLine("{0} ptr: {1}, ref_count: {2}", GetType().Name, ptr, num);
		}

		private IntPtr GetReferencesOffset()
		{
			return new IntPtr((long)ptr + (long)baseOffset);
		}
	}
}
