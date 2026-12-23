using System;
using System.Collections;

namespace GNET.Common
{
	public class RpcDataVector<T> : ArrayList, Marshal where T : MarshalData, new()
	{
		public override object Clone()
		{
			try
			{
				RpcDataVector<T> rpcDataVector = new RpcDataVector<T>();
				for (int i = 0; i < Count; i++)
				{
					T val = this[i] as T;
					rpcDataVector.Add(val.Clone());
				}
				return rpcDataVector;
			}
			catch (Exception)
			{
			}
			return null;
		}

		public OctetsStream marshal(OctetsStream os)
		{
			object[] array = ToArray();
			os.compact_uint32((uint)array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				os.marshal((T)array[i]);
			}
			return os;
		}

		public OctetsStream unmarshal(OctetsStream os)
		{
			uint num = os.uncompact_uint32();
			for (int i = 0; i < num; i++)
			{
				T val = new T();
				os.unmarshal(val);
				Add(val);
			}
			return os;
		}
	}
}
