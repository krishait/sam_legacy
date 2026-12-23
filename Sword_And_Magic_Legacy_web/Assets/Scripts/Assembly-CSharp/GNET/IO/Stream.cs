using GNET.Common;

namespace GNET.IO
{
	public sealed class Stream : OctetsStream
	{
		internal Session session;

		internal bool check_policy = true;

		internal int checked_size;

		internal Stream(Session s)
		{
			session = s;
		}

		internal Stream(Session s, int size)
			: base(size)
		{
			session = s;
		}
	}
}
