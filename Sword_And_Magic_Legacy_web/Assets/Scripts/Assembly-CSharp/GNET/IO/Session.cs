using System;
using System.Collections.Generic;
using System.Net;
using GNET.Common;
using GNET.Common.Security;
using UEEngine;

namespace GNET.IO
{
	public sealed class Session : NetSession
	{
		internal Manager manager;

		internal static bool need_wakeup;

		private State state;

		private Stream ism;

		private LinkedList<OctetsStream> os;

		private WatchDog timer;

		private long timestamp;

		public Session(Manager m)
		{
			manager = m;
			state = m.GetInitState();
			timer = new WatchDog();
		}

		private Session(int isize, int osize, int ssize, Security ise, Security ose)
			: base(isize, osize, ssize, ise, ose)
		{
		}

		public override object Clone()
		{
			try
			{
				Session session = new Session(ibuffer.capacity(), obuffer.capacity(), isecbuf.capacity(), isec, osec);
				session.state = new State(state);
				session.ism = new Stream(session);
				session.os = new LinkedList<OctetsStream>();
				session.timer = new WatchDog();
				session.manager = manager;
				return session;
			}
			catch (Exception ex)
			{
				UELogMan.LogError(ex.Message);
			}
			return null;
		}

		public override string Identification()
		{
			return manager.Identification();
		}

		public override IPEndPoint OnCheckAddress(IPEndPoint sa)
		{
			return manager.OnCheckAddress(sa);
		}

		internal override void OnOpen()
		{
			timer.Reset();
			manager.AddSession(this);
		}

		internal override void OnClose()
		{
			manager.DelSession(this);
		}

		public override void OnAbort()
		{
			manager.AbortSession(this);
		}

		public long getTimestamp()
		{
			return timestamp;
		}

		internal override void OnRecv()
		{
			timestamp = WatchDog.GetTime();
			timer.Reset();
			Octets octets = Input();
			ism.insert(ism.size(), octets);
			octets.clear();
			try
			{
				Protocol protocol;
				while ((protocol = Protocol.Decode(ism)) != null)
				{
					Task.Dispatch(manager, this, protocol);
				}
			}
			catch (ProtocolException)
			{
				UELogMan.LogError("Session OnRecv Exception!");
				Close();
			}
		}

		internal override void OnSend()
		{
			long elapsSeconds = timer.Elapse();
			if (state.TimePolicy(elapsSeconds))
			{
				lock (ilock)
				{
					if (os.Count != 0)
					{
						do
						{
							OctetsStream value = os.First.Value;
							if (!Output(value))
							{
								break;
							}
							os.RemoveFirst();
						}
						while (os.Count != 0);
						timer.Reset();
					}
					return;
				}
			}
			UELogMan.LogError("Session OnSend Error, elapse_sec:" + elapsSeconds);
			Close();
		}

		internal override bool NoMoreData()
		{
			return obuffer.size() == 0 && os.Count == 0;
		}

		internal bool Send(Protocol protocol)
		{
			bool flag = os.Count == 0;
			lock (ilock)
			{
				OctetsStream octetsStream = new OctetsStream();
				protocol.Encode(octetsStream);
				if (protocol.SizePolicy(octetsStream.size()))
				{
					os.AddLast(octetsStream);
					if (flag)
					{
						flag = false;
					}
					need_wakeup = true;
					return true;
				}
			}
			return false;
		}

		internal bool StatePolicy(int type)
		{
			return state.TypePolicy(type);
		}

		internal void ChangeState(State newState)
		{
			lock (ilock)
			{
				state = newState;
			}
		}

		public string GetHostName()
		{
			return manager.HostName;
		}

		public int GetPort()
		{
			return manager.Port;
		}

		public State GetCurState()
		{
			return state;
		}
	}
}
