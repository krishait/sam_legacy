using System;
using System.Net;
using GNET.Common;
using GNET.Common.Security;

namespace GNET.IO
{
	public abstract class NetSession : ICloneable
	{
		private static readonly int DEFAULTIOBUF = 8192;

		private static readonly int INPUT_BUFFER_MAX = 65535;

		private static readonly int OUTPUT_BUFFER_MAX = 65535;

		internal Octets ibuffer;

		internal Octets obuffer;

		internal Octets isecbuf;

		internal Security isec;

		internal Security osec;

		internal bool closing;

		internal bool closed;

		internal IPEndPoint peeraddress;

		internal PollIO assoc_io;

		internal object ilock = new object();

		public bool isCloseManually;

		public NetSession()
		{
			ibuffer = new Octets(DEFAULTIOBUF);
			obuffer = new Octets(DEFAULTIOBUF);
			isecbuf = new Octets(DEFAULTIOBUF);
			isec = Security.Create("NULLSECURITY");
			osec = Security.Create("NULLSECURITY");
		}

		protected NetSession(int isize, int osize, int ssize, Security ise, Security ose)
		{
			ibuffer = new Octets(isize);
			obuffer = new Octets(osize);
			isecbuf = new Octets(ssize);
			isec = (Security)ise.Clone();
			osec = (Security)ose.Clone();
		}

		public void setPeerAddress(IPEndPoint peer)
		{
			lock (ilock)
			{
				peeraddress = peer;
			}
		}

		public IPEndPoint getPeerAddress()
		{
			lock (ilock)
			{
				return peeraddress;
			}
		}

		internal bool Output(Octets data)
		{
			if (data.size() + obuffer.size() > obuffer.capacity())
			{
				return false;
			}
			osec.Update(data);
			obuffer.insert(obuffer.size(), data);
			return true;
		}

		internal Octets Input()
		{
			isec.Update(ibuffer);
			isecbuf.insert(isecbuf.size(), ibuffer);
			ibuffer.clear();
			return isecbuf;
		}

		internal void SetISecurity(string type, Octets key)
		{
			lock (ilock)
			{
				isec = Security.Create(type);
				isec.SetParameter(key);
			}
		}

		internal void SetOSecurity(string type, Octets key)
		{
			lock (ilock)
			{
				osec = Security.Create(type);
				osec.SetParameter(key);
			}
		}

		public void InitSession()
		{
			ibuffer.reserve(INPUT_BUFFER_MAX);
			obuffer.reserve(OUTPUT_BUFFER_MAX);
			SetISecurity(string.Empty, new Octets());
			SetOSecurity(string.Empty, new Octets());
		}

		internal void Close()
		{
			closing = true;
		}

		internal void CloseManually()
		{
			closing = true;
			isCloseManually = true;
		}

		internal abstract void OnRecv();

		internal abstract void OnSend();

		internal abstract void OnOpen();

		internal abstract void OnClose();

		public virtual void OnAbort()
		{
		}

		public abstract string Identification();

		public virtual IPEndPoint OnCheckAddress(IPEndPoint sa)
		{
			return sa;
		}

		internal abstract bool NoMoreData();

		public abstract object Clone();
	}
}
