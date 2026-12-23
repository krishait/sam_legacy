using System;

namespace GNET.Common
{
	public abstract class MarshalData : ICloneable, Marshal
	{
		public abstract object Clone();

		public abstract OctetsStream marshal(OctetsStream os);

		public abstract OctetsStream unmarshal(OctetsStream os);
	}
}
