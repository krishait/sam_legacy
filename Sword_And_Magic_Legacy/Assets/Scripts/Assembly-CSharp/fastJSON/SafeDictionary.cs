using System.Collections.Generic;

namespace fastJSON
{
	public sealed class SafeDictionary<TKey, TValue>
	{
		private readonly Dictionary<TKey, TValue> _Dictionary;

		private readonly object _Padlock;

		public int Count
		{
			get
			{
				lock (_Padlock)
				{
					return _Dictionary.Count;
				}
			}
		}

		public TValue this[TKey key]
		{
			get
			{
				lock (_Padlock)
				{
					return _Dictionary[key];
				}
			}
			set
			{
				lock (_Padlock)
				{
					_Dictionary[key] = value;
				}
			}
		}

		public SafeDictionary()
		{
			_Padlock = new object();
			_Dictionary = new Dictionary<TKey, TValue>();
		}

		public SafeDictionary(int capacity)
		{
			_Padlock = new object();
			_Dictionary = new Dictionary<TKey, TValue>(capacity);
		}

		public void Add(TKey key, TValue value)
		{
			lock (_Padlock)
			{
				if (!_Dictionary.ContainsKey(key))
				{
					_Dictionary.Add(key, value);
				}
			}
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			lock (_Padlock)
			{
				return _Dictionary.TryGetValue(key, out value);
			}
		}
	}
}
