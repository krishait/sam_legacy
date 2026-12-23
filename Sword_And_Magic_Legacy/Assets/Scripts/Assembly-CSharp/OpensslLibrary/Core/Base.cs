using System;

namespace OpensslLibrary.Core
{
	public abstract class Base : IDisposable
	{
		protected IntPtr ptr;

		protected bool owner;

		protected bool isDisposed;

		public virtual bool IsOwner
		{
			get
			{
				return owner;
			}
			internal set
			{
				owner = value;
			}
		}

		public virtual IntPtr Handle
		{
			get
			{
				return ptr;
			}
		}

		protected Base(IntPtr ptr, bool takeOwnership)
		{
			this.ptr = ptr;
			owner = takeOwnership;
			if (this.ptr != IntPtr.Zero)
			{
				OnNewHandle(this.ptr);
			}
		}

		~Base()
		{
			Dispose();
		}

		public virtual void Print(BIO bio)
		{
		}

		public override string ToString()
		{
			try
			{
				if (ptr == IntPtr.Zero)
				{
					return "(null)";
				}
				using (BIO bIO = BIO.MemoryBuffer())
				{
					Print(bIO);
					return bIO.ReadString();
				}
			}
			catch (Exception)
			{
				return "<exception>";
			}
		}

		protected abstract void OnDispose();

		internal virtual void OnNewHandle(IntPtr ptr)
		{
		}

		public void Dispose()
		{
			if (!isDisposed && owner && ptr != IntPtr.Zero)
			{
				OnDispose();
				DoAfterDispose();
			}
			isDisposed = true;
		}

		internal virtual void AddRef()
		{
			throw new NotImplementedException();
		}

		private void DoAfterDispose()
		{
			ptr = IntPtr.Zero;
			GC.SuppressFinalize(this);
		}
	}
}
