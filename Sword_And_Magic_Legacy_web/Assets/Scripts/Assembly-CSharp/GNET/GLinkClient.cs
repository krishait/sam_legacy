using System;
using System.Collections.Generic;
using System.Threading;
using GNET.Common;
using GNET.Common.Security;
using GNET.IO;
using UEEngine;

namespace GNET
{
	public class GLinkClient : Manager
	{
		public enum LinkState
		{
			CLOSED = 0,
			CONNECTING = 1,
			KEEPING = 2
		}

		public delegate int IOCallback(Session session, int evt);

		private static readonly GLinkClient instance = new GLinkClient();

		private IOCallback _callback;

		private UEGame mGame;

		private uint _ping;

		private uint _lastSend;

		private uint _lastRecv;

		private object _locker = new object();

		private Octets _nonce = new Octets();

		private long _aliveCnt;

		private const long DISCONNECT_TIMEOUT_MS = 30000L;

		private List<Protocol> _delayedProtocolList = new List<Protocol>();

		public LinkState linkState { get; set; }

		public bool OutKeyUpdated { get; set; }

		public int idZone { get; set; }

		public Session session { get; private set; }

		public GLinkClient()
		{
			_ping = 100u;
			_callback = null;
			linkState = LinkState.CLOSED;
			OutKeyUpdated = false;
			WatchDog.Attach(this);
		}

		public static GLinkClient GetInstance()
		{
			return instance;
		}

		public void Attach(IOCallback callback)
		{
			_callback = callback;
		}

		public void Detach()
		{
			_callback = null;
		}

		protected internal override void OnAddSession(Session session)
		{
			lock (_locker)
			{
				UELogMan.LogMsg("GLinkClient::OnAddSession");
				this.session = session;
				if (_callback != null && linkState == LinkState.CONNECTING)
				{
					_callback(session, 1);
				}
			}
		}

		protected internal override void OnDelSession(Session session)
		{
			lock (_locker)
			{
				if (session != this.session)
				{
					UELogMan.LogMsg("OnDelSession session != this.session");
					return;
				}
				if (this.session != null)
				{
					UELogMan.LogMsg("GLinkClient::OnDelSession " + this.session.getPeerAddress().ToString());
				}
				this.session = null;
				linkState = LinkState.CLOSED;
				OutKeyUpdated = false;
				if (_callback != null && !session.isCloseManually)
				{
					_callback(session, 2);
				}
			}
		}

		protected internal override void OnAbortSession(Session session)
		{
			lock (_locker)
			{
				if (this.session != null)
				{
					UELogMan.LogMsg("GLinkClient::OnAbortSession " + this.session.getPeerAddress().ToString());
				}
				this.session = null;
				if (_callback != null && linkState == LinkState.KEEPING)
				{
					_callback(session, 3);
				}
			}
		}

		public override string Identification()
		{
			return "GLinkClient";
		}

		public override void Update()
		{
			lock (_locker)
			{
				if (OutKeyUpdated && (linkState == LinkState.KEEPING || linkState == LinkState.CONNECTING))
				{
					PingCounter pingCounter = new PingCounter();
					pingCounter.counter = UETimeUtil.GetMilliSecond();
					Send(session, pingCounter);
				}
				if (OutKeyUpdated && (linkState == LinkState.KEEPING || linkState == LinkState.CONNECTING) && _aliveCnt % 15 == 0)
				{
					_lastSend = UETimeUtil.GetMilliSecond();
					KeepAlive protocol = new KeepAlive();
					Send(session, protocol);
				}
				_aliveCnt++;
			}
		}

		public void Disconnect()
		{
			if (session != null)
			{
				CloseSession(session);
#if UNITY_WEBGL && !UNITY_EDITOR
				PollIO.TickWebGL();
				linkState = LinkState.CLOSED;
#else
				long num = (long)((float)UETimeUtil.GetMilliSecond() + 0.5f);
				long num2 = 0L;
				do
				{
					Thread.Sleep(100);
					num2 = (long)((float)UETimeUtil.GetMilliSecond() + 0.5f) - num;
				}
				while (num2 <= 5000 && linkState != LinkState.CLOSED);
				if (linkState != LinkState.CLOSED)
				{
					linkState = LinkState.CLOSED;
					UELogMan.LogError("ssssssssssssssssssssss Disconnect and linkState != LinkState.CLOSED");
				}
#endif
			}
		}

		public bool Connect(string host, ushort port)
		{
			lock (_locker)
			{
				session = null;
				linkState = LinkState.CONNECTING;
				return ConnectTo(host, port);
			}
		}

		public bool ConnectTo(string host, ushort port)
		{
			try
			{
				base.HostName = host;
				base.Port = port;
				ActiveIO activeIO = Protocol.Client(GetInstance());
				if (activeIO == null || !activeIO.IsNetSessionValid())
				{
					return false;
				}
				PollIO.Init();
			}
			catch (Exception ex)
			{
				UELogMan.LogMsg(ex.Message.ToString());
				return false;
			}
			return true;
		}

		public override bool ChangeState(Session session, State newState)
		{
			if ((newState == StateDef.State_SelectRoleClient || newState == StateDef.State_DataExchgClient) && linkState == LinkState.CONNECTING)
			{
				linkState = LinkState.KEEPING;
			}
			return base.ChangeState(session, newState);
		}

		public bool SendProtocol(Protocol protocol)
		{
			if (session == null)
			{
				return false;
			}
			if (!Send(session, protocol))
			{
				UELogMan.LogMsg("Protocol Send Error: " + protocol.getProtocolType());
				return false;
			}
			return true;
		}

		public override void OnRecvProtocol(Session session, Protocol protocol)
		{
			if (protocol == null || session != this.session)
			{
				return;
			}
			if (protocol.getProtocolType() == 97)
			{
				_lastRecv = UETimeUtil.GetMilliSecond();
				_ping = _lastRecv - _lastSend;
				return;
			}
			if (protocol.getProtocolType() == 116)
			{
				_lastRecv = UETimeUtil.GetMilliSecond();
				PingCounter pingCounter = protocol as PingCounter;
				UEGame game = UEGlobal.GetGame();
				if (pingCounter != null && game != null && pingCounter != null)
				{
					game.LocalInfo.AddPing((float)_lastRecv - pingCounter.counter);
				}
				return;
			}
			UESession uESession = null;
			UEGame uEGame = ((!object.ReferenceEquals(UEMainFrame.Get(), null)) ? UEMainFrame.Get().Game : null);
			if (uEGame != null)
			{
				uESession = uEGame.GameSession;
			}
			if (uESession != null)
			{
				if (_delayedProtocolList.Count > 0)
				{
					for (int i = 0; i < _delayedProtocolList.Count; i++)
					{
						uESession.AddNewProtocol(_delayedProtocolList[i]);
					}
					_delayedProtocolList.Clear();
				}
				uESession.AddNewProtocol(protocol);
			}
			else
			{
				_delayedProtocolList.Add(protocol);
			}
		}

		public void SetupResponse(ref Response res, Octets name, Octets pwd, Octets nonce)
		{
			nonce.dump();
			MD5Hash mD5Hash = new MD5Hash();
			HMAC_MD5Hash hMAC_MD5Hash = new HMAC_MD5Hash();
			Octets o = new Octets();
			mD5Hash.Update(name);
			mD5Hash.Update(pwd);
			o = mD5Hash.Final(o);
			hMAC_MD5Hash.SetParameter(o);
			hMAC_MD5Hash.Update(nonce);
			res.response = hMAC_MD5Hash.Final(res.response);
			res.accountname = new Octets(name);
			_nonce = res.response;
		}

		private Octets GenerateKey(Octets pwd, Octets nonce, Octets key)
		{
			HMAC_MD5Hash hMAC_MD5Hash = new HMAC_MD5Hash();
			hMAC_MD5Hash.SetParameter(pwd);
			hMAC_MD5Hash.Update(nonce);
			return hMAC_MD5Hash.Final(key);
		}

		public void SetupKeyExchange(ref KeyExchange kexg, ref Octets osKey, ref Octets isKey)
		{
			Octets key = new Octets();
			osKey = GenerateKey(_nonce, kexg.nonce, key);
			SetOSecurity(session, "ARCFOURSECURITY", osKey);
			GNET.Common.Security.Random random = new GNET.Common.Security.Random();
			random.Update(kexg.nonce.resize(16));
			key = new Octets();
			isKey = GenerateKey(_nonce, kexg.nonce, key);
			SetISecurity(session, "DECOMPRESSARCFOURSECURITY", isKey);
			OutKeyUpdated = true;
		}

		public void SetOutKeyExchange()
		{
			SetOSecurity(session, "ARCFOURSECURITY", UELogin.Get().osKey);
			OutKeyUpdated = true;
		}

		public void SetInKeyExchange()
		{
			SetISecurity(session, "DECOMPRESSARCFOURSECURITY", UELogin.Get().isKey);
		}
	}
}
