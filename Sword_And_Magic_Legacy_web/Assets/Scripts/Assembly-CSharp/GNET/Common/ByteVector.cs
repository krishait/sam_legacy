using System;
using System.Collections;

namespace GNET.Common
{
	public class ByteVector : ArrayList, Marshal
	{
		public override object Clone()
		{
			try
			{
				ByteVector byteVector = new ByteVector();
				for (int i = 0; i < Count; i++)
				{
					byte b = (byte)this[i];
					byteVector.Add(b);
				}
				return byteVector;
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
				os.marshal((byte)array[i]);
			}
			return os;
		}

		public OctetsStream unmarshal(OctetsStream os)
		{
			uint num = os.uncompact_uint32();
			for (int i = 0; i < num; i++)
			{
				Add(os.unmarshal_byte());
			}
			return os;
		}
	}
}
