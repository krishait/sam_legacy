using System;
using System.Collections;

namespace GNET.Common
{
	public class SByteVector : ArrayList, Marshal
	{
		public override object Clone()
		{
			try
			{
				SByteVector sByteVector = new SByteVector();
				for (int i = 0; i < Count; i++)
				{
					sbyte b = (sbyte)this[i];
					sByteVector.Add(b);
				}
				return sByteVector;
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
				os.marshal((sbyte)array[i]);
			}
			return os;
		}

		public OctetsStream unmarshal(OctetsStream os)
		{
			uint num = os.uncompact_uint32();
			for (int i = 0; i < num; i++)
			{
				Add(os.unmarshal_sbyte());
			}
			return os;
		}
	}
}
