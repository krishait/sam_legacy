using System;
using System.Collections;

namespace GNET.Common
{
	public class UIntVector : ArrayList, Marshal
	{
		public override object Clone()
		{
			try
			{
				UIntVector uIntVector = new UIntVector();
				for (int i = 0; i < Count; i++)
				{
					uint num = (uint)this[i];
					uIntVector.Add(num);
				}
				return uIntVector;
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
				os.marshal((uint)array[i]);
			}
			return os;
		}

		public OctetsStream unmarshal(OctetsStream os)
		{
			uint num = os.uncompact_uint32();
			for (int i = 0; i < num; i++)
			{
				Add(os.unmarshal_uint());
			}
			return os;
		}
	}
}
