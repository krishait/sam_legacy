using System;

namespace OpensslLibrary.Core
{
	public abstract class BaseValueType : Base
	{
		internal BaseValueType(IntPtr ptr, bool takeOwnership)
			: base(ptr, takeOwnership)
		{
		}

		internal override void AddRef()
		{
			ptr = DuplicateHandle();
			owner = true;
			if (ptr != IntPtr.Zero)
			{
				OnNewHandle(ptr);
			}
		}

		internal abstract IntPtr DuplicateHandle();
	}
}
