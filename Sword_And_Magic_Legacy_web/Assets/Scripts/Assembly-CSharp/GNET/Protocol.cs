using System;
using System.Collections.Generic;
using GNET.Common;
using GNET.IO;
using UEEngine;

namespace GNET
{
	public abstract class Protocol : ICloneable, Marshal
	{
		private static readonly Dictionary<int, Protocol> map = new Dictionary<int, Protocol>();

		internal int type;

		internal long time_wait;

		protected Protocol()
		{
		}

		protected Protocol(int t)
		{
			type = t;
		}

		public static void Register(int t, Protocol p)
		{
			Protocol value;
			map.TryGetValue(t, out value);
			if (value == null)
			{
				map.Add(t, p);
			}
		}

		public static Protocol GetStub(int type)
		{
			Protocol value;
			if (map.TryGetValue(type, out value))
			{
				return value;
			}
			return null;
		}

		public static Protocol Create(int type)
		{
			try
			{
				Protocol stub = GetStub(type);
				return (stub != null) ? ((Protocol)stub.Clone()) : null;
			}
			catch (Exception ex)
			{
				UELogMan.LogError("Create protocal error ! type = " + type + "\n" + ex.ToString());
				return null;
			}
		}

		public virtual int getProtocolType()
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

		public static Protocol Decode(Octets content)
		{
			Protocol protocol = null;
			int num = 0;
			OctetsStream octetsStream = new OctetsStream(content);
			OctetsStream os = new OctetsStream();
			try
			{
				octetsStream.Begin();
				num = (int)octetsStream.uncompact_uint32();
				octetsStream.unmarshal(os);
				octetsStream.Commit();
				if ((protocol = Create(num)) != null)
				{
					protocol.unmarshal(os);
				}
				else
				{
					UELogMan.LogError("Protocol type " + num + "not found");
				}
			}
			catch (MarshalException)
			{
				octetsStream.Rollback();
				UELogMan.LogError("Protocol decode error, type " + num);
				protocol = null;
			}
			return protocol;
		}

		internal static Protocol Decode(Stream ism)
		{
			if (ism.eos())
			{
				return null;
			}
			Protocol protocol = null;
			int num = 0;
			int num2 = 0;
			try
			{
				if (ism.check_policy)
				{
					ism.Begin();
					num = (int)ism.uncompact_uint32();
					num2 = (int)ism.uncompact_uint32();
					ism.Rollback();
					if (!ism.session.StatePolicy(num) || !ism.session.manager.InputPolicy(num, num2))
					{
						UELogMan.LogError("Protocol Decode CheckPolicy Error:type=" + num + ",size=" + num2);
						throw new ProtocolException();
					}
					ism.check_policy = false;
					ism.checked_size = num2;
				}
				Stream os = new Stream(ism.session, ism.checked_size);
				ism.Begin();
				num = (int)ism.uncompact_uint32();
				ism.unmarshal(os);
				ism.Commit();
				if ((protocol = Create(num)) != null)
				{
					protocol.unmarshal(os);
				}
				else
				{
					UELogMan.LogError("type=" + num + " Not Found");
				}
				ism.check_policy = true;
			}
			catch (MarshalException)
			{
				ism.Rollback();
				if (protocol != null)
				{
					UELogMan.LogError("Protocol Decode Unmarshal Error:type=" + num + ",size=" + num2);
					throw new ProtocolException();
				}
			}
			return protocol;
		}

		public static PassiveIO Server(Manager manager)
		{
			return PassiveIO.Open(new Session(manager));
		}

		public static ActiveIO Client(Manager manager)
		{
			UELogMan.LogMsg("ActiveIO::Client");
			return ActiveIO.Open(new Session(manager), manager);
		}

		internal virtual int PriorPolicy()
		{
			return 0;
		}

		internal virtual bool SizePolicy(int x)
		{
			return true;
		}

		public virtual void Process(Manager manager, Session session)
		{
			manager.OnRecvProtocol(session, this);
		}
	}
}
