using System;
using System.Reflection;

namespace OpensslLibrary.Core
{
	public abstract class BaseCopyableRef<T> : BaseReferenceType where T : BaseCopyableRef<T>
	{
		internal BaseCopyableRef(IntPtr ptr, bool takeOwnership)
			: base(ptr, takeOwnership)
		{
		}

		internal T CopyRef()
		{
			object[] args = new object[2] { ptr, true };
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			T result = (T)Activator.CreateInstance(typeof(T), bindingAttr, null, args, null);
			result.AddRef();
			return result;
		}
	}
}
