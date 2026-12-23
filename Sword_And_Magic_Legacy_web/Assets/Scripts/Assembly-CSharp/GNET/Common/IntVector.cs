using System;
using System.Collections;

namespace GNET.Common
{
	public class IntVector : ArrayList, Marshal
	{
		public override object Clone()
		{
			try
			{
				IntVector intVector = new IntVector();
				for (int i = 0; i < Count; i++)
				{
					int num = (int)this[i];
					intVector.Add(num);
				}
				return intVector;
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
				os.marshal((int)array[i]);
			}
			return os;
		}

		public OctetsStream unmarshal(OctetsStream os)
		{
			uint num = os.uncompact_uint32();
			for (int i = 0; i < num; i++)
			{
				Add(os.unmarshal_int());
			}
			return os;
		}
	}
}
