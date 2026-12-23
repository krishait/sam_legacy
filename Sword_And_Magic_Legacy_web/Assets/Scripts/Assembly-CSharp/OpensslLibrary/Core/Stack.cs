using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace OpensslLibrary.Core
{
	public class Stack<T> : BaseValueType, IStack, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable where T : Base, IStackable
	{
		private class Enumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			private Stack<T> parent;

			private int index = -1;

			object IEnumerator.Current
			{
				get
				{
					return Current;
				}
			}

			public T Current
			{
				get
				{
					if (index < 0 || index >= parent.Count)
					{
						throw new InvalidOperationException();
					}
					IntPtr ptr = Native.ExpectNonNull(Native.sk_value(parent.Handle, index));
					T result = parent.CreateInstance(ptr);
					result.AddRef();
					return result;
				}
			}

			public Enumerator(Stack<T> parent)
			{
				this.parent = parent;
			}

			public void Dispose()
			{
			}

			public bool MoveNext()
			{
				index++;
				if (index < parent.Count)
				{
					return true;
				}
				return false;
			}

			public void Reset()
			{
				index = -1;
			}
		}

		public T this[int index]
		{
			get
			{
				IntPtr intPtr = Native.ExpectNonNull(Native.sk_value(ptr, index));
				T result = CreateInstance(intPtr);
				result.AddRef();
				return result;
			}
			set
			{
				int num = Native.sk_insert(ptr, value.Handle, index);
				if (num < 0)
				{
					throw new OpenSslException();
				}
				value.AddRef();
			}
		}

		public int Count
		{
			get
			{
				int num = Native.sk_num(ptr);
				if (num < 0)
				{
					throw new OpenSslException();
				}
				return num;
			}
		}

		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		internal Stack(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
		}

		public Stack()
			: base(Native.ExpectNonNull(Native.sk_new_null()), true)
		{
		}

		public T Shift()
		{
			IntPtr intPtr = Native.sk_shift(ptr);
			return CreateInstance(intPtr);
		}

		protected override void OnDispose()
		{
			Clear();
			Native.sk_free(ptr);
		}

		internal override IntPtr DuplicateHandle()
		{
			return Native.sk_dup(ptr);
		}

		public int IndexOf(T item)
		{
			return Native.sk_find(ptr, item.Handle);
		}

		public void Insert(int index, T item)
		{
			Native.ExpectSuccess(Native.sk_insert(ptr, item.Handle, index));
			item.AddRef();
		}

		public void RemoveAt(int index)
		{
			Native.ExpectNonNull(Native.sk_delete(ptr, index));
		}

		public void Add(T item)
		{
			if (Native.sk_push(ptr, item.Handle) <= 0)
			{
				throw new OpenSslException();
			}
			item.AddRef();
		}

		public void Clear()
		{
			IntPtr intPtr = Native.sk_shift(ptr);
			while (intPtr != IntPtr.Zero)
			{
				T val = CreateInstance(intPtr);
				val.Dispose();
				intPtr = Native.sk_shift(ptr);
			}
		}

		public bool Contains(T item)
		{
			using (IEnumerator<T> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					T current = enumerator.Current;
					if (current.Equals(item))
					{
						return true;
					}
				}
			}
			return false;
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			throw new Exception("The method or operation is not implemented.");
		}

		public bool Remove(T item)
		{
			IntPtr intPtr = Native.sk_delete_ptr(ptr, item.Handle);
			if (intPtr != IntPtr.Zero)
			{
				return true;
			}
			return false;
		}

		public IEnumerator<T> GetEnumerator()
		{
			return new Enumerator(this);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return new Enumerator(this);
		}

		private T CreateInstance(IntPtr ptr)
		{
			object[] args = new object[2] { this, ptr };
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			return (T)Activator.CreateInstance(typeof(T), bindingAttr, null, args, null);
		}
	}
}
