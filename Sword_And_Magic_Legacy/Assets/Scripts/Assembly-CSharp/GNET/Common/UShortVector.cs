using System;
using System.Collections;

namespace GNET.Common
{
	public class UShortVector : ArrayList, Marshal
	{
		public override object Clone()
		{
			try
			{
				UShortVector uShortVector = new UShortVector();
				for (int i = 0; i < Count; i++)
				{
					ushort num = (ushort)this[i];
					uShortVector.Add(num);
				}
				return uShortVector;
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
				os.marshal((ushort)array[i]);
			}
			return os;
		}

		public OctetsStream unmarshal(OctetsStream os)
		{
			uint num = os.uncompact_uint32();
			for (int i = 0; i < num; i++)
			{
				Add(os.unmarshal_ushort());
			}
			return os;
		}
	}
}
