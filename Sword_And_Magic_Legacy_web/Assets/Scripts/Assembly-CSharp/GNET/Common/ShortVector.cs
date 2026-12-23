using System;
using System.Collections;

namespace GNET.Common
{
	public class ShortVector : ArrayList, Marshal
	{
		public override object Clone()
		{
			try
			{
				ShortVector shortVector = new ShortVector();
				for (int i = 0; i < Count; i++)
				{
					short num = (short)this[i];
					shortVector.Add(num);
				}
				return shortVector;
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
				os.marshal((short)array[i]);
			}
			return os;
		}

		public OctetsStream unmarshal(OctetsStream os)
		{
			uint num = os.uncompact_uint32();
			for (int i = 0; i < num; i++)
			{
				Add(os.unmarshal_short());
			}
			return os;
		}
	}
}
