using System;
using System.Collections;

namespace GNET.Common
{
	public class LongVector : ArrayList, Marshal
	{
		public override object Clone()
		{
			try
			{
				LongVector longVector = new LongVector();
				for (int i = 0; i < Count; i++)
				{
					long num = (long)this[i];
					longVector.Add(num);
				}
				return longVector;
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
				os.marshal((long)array[i]);
			}
			return os;
		}

		public OctetsStream unmarshal(OctetsStream os)
		{
			uint num = os.uncompact_uint32();
			for (int i = 0; i < num; i++)
			{
				Add(os.unmarshal_long());
			}
			return os;
		}
	}
}
