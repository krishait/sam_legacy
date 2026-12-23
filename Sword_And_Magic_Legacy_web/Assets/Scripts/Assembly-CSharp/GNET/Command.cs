using System.Collections.Generic;
using GNET.Common;
using UEEngine;

namespace GNET
{
	public abstract class Command : Marshal
	{
		private static readonly Dictionary<int, Command> map = new Dictionary<int, Command>();

		public int type;

		public Command(int t)
		{
			type = t;
		}

		public static void Register(int t, Command p)
		{
			map.Add(t, p);
		}

		public static Command GetStub(int type)
		{
			Command value;
			if (map.TryGetValue(type, out value))
			{
				return value;
			}
			return null;
		}

		public static Command Create(int type)
		{
			Command stub = GetStub(type);
			return (stub != null) ? ((Command)stub.Clone()) : null;
		}

		public virtual int getCommandType()
		{
			return type;
		}

		public abstract object Clone();

		public abstract OctetsStream marshal(OctetsStream os);

		public abstract OctetsStream unmarshal(OctetsStream os);

		internal void Encode(OctetsStream os)
		{
			os.compact_uint32((uint)type).marshal(new OctetsStream().marshal(this));
		}

		public Octets Encode()
		{
			OctetsStream octetsStream = new OctetsStream();
			Encode(octetsStream);
			return octetsStream;
		}

		public static Command Decode(Octets content)
		{
			Command command = null;
			int num = 0;
			OctetsStream octetsStream = new OctetsStream(content);
			OctetsStream os = new OctetsStream();
			try
			{
				octetsStream.Begin();
				num = (int)octetsStream.uncompact_uint32();
				octetsStream.unmarshal(os);
				octetsStream.Commit();
				if ((command = Create(num)) != null)
				{
					command.unmarshal(os);
				}
				else
				{
					UELogMan.LogError(string.Format("Command type {0} not found", num));
				}
			}
			catch (MarshalException)
			{
				octetsStream.Rollback();
				UELogMan.LogError(string.Format("Command decode error, type {0}", num));
				command = null;
			}
			return command;
		}
	}
}
