using System;
using System.Collections.Generic;
using System.Net;
using GNET.Common;
using UEEngine;

namespace GNET.IO
{
	public abstract class Manager : WatchDog.Observer
	{
		private readonly HashSet<Session> set = new HashSet<Session>();

		private object ilock = new object();

		public string HostName { get; set; }

		public int Port { get; set; }

		internal void AddSession(Session session)
		{
			lock (ilock)
			{
				set.Add(session);
			}
			try
			{
				OnAddSession(session);
			}
			catch (Exception ex)
			{
				UELogMan.LogError(ex.Message);
				UELogMan.LogError(ex.StackTrace);
			}
		}

		internal void DelSession(Session session)
		{
			try
			{
				OnDelSession(session);
			}
			catch (Exception ex)
			{
				UELogMan.LogError(ex.Message);
				UELogMan.LogError(ex.StackTrace);
			}
			lock (ilock)
			{
				set.Remove(session);
			}
		}

		internal void AbortSession(Session session)
		{
			try
			{
				OnAbortSession(session);
			}
			catch (Exception ex)
			{
				UELogMan.LogError(ex.Message);
				UELogMan.LogError(ex.StackTrace);
			}
		}

		internal bool SetISecurity(Session session, string type, Octets key)
		{
			if (!set.Contains(session))
			{
				return false;
			}
			session.SetISecurity(type, key);
			return true;
		}

		internal bool SetOSecurity(Session session, string type, Octets key)
		{
			if (!set.Contains(session))
			{
				return false;
			}
			session.SetOSecurity(type, key);
			return true;
		}

		protected internal abstract void OnAddSession(Session session);

		protected internal abstract void OnDelSession(Session session);

		protected internal virtual void OnAbortSession(Session session)
		{
		}

		public bool Send(Session session, Protocol protocol)
		{
			if (!set.Contains(session))
			{
				return false;
			}
			return session.Send(protocol);
		}

		public bool CloseSession(Session session)
		{
			if (!set.Contains(session))
			{
				return false;
			}
			session.CloseManually();
			return true;
		}

		public State GetInitState()
		{
			return StateDef.State_LoginClient;
		}

		public virtual bool ChangeState(Session session, State newState)
		{
			if (!set.Contains(session))
			{
				return false;
			}
			session.ChangeState(newState);
			return true;
		}

		internal int PriorPolicy(int type)
		{
			Protocol stub = Protocol.GetStub(type);
			if (stub == null)
			{
				return 1;
			}
			return stub.PriorPolicy();
		}

		internal bool InputPolicy(int type, int size)
		{
			Protocol stub = Protocol.GetStub(type);
			return stub != null;
		}

		public abstract string Identification();

		protected internal virtual IPEndPoint OnCheckAddress(IPEndPoint sa)
		{
			return sa;
		}

		public virtual void OnRecvProtocol(Session session, Protocol protocol)
		{
		}
	}
}
