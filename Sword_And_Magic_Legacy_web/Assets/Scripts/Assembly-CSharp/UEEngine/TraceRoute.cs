using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;

namespace UEEngine
{
	public class TraceRoute
	{
		private const string Data = "trypingaddress";

		private const int MAX_TRY = 5;

		private const int MAX_TIMEOUT_TIME = 5000;

		private Ping mPing;

		private PingOptions mOptions;

		private bool mIsDone;

		private string mHostName;

		private static List<TracertInfo> mLstInfo = new List<TracertInfo>();

		public bool IsDone
		{
			get
			{
				return mIsDone;
			}
			set
			{
				mIsDone = value;
			}
		}

		public static List<TracertInfo> LstTracert
		{
			get
			{
				return mLstInfo;
			}
		}

		public static List<TracertInfo> GetTraceRoute(string hostNameOrAddress)
		{
			mLstInfo.Clear();
			return GetTraceRoute(hostNameOrAddress, 1);
		}

		private static List<TracertInfo> GetTraceRoute(string hostNameOrAddress, int ttl)
		{
			Ping ping = new Ping();
			PingOptions options = new PingOptions(ttl, true);
			byte[] bytes = Encoding.ASCII.GetBytes("trypingaddress");
			PingReply pingReply = null;
			pingReply = ping.Send(hostNameOrAddress, 5000, bytes, options);
			List<IPAddress> list = new List<IPAddress>();
			if (pingReply.Status == IPStatus.Success)
			{
				TracertInfo item = new TracertInfo
				{
					IP = pingReply.Address,
					IPState = IPStatus.Success,
					RoundTripTime = pingReply.RoundtripTime
				};
				int count = mLstInfo.Count;
				UELogMan.LogMsg(string.Concat("tracertnode: 第", mLstInfo.Count, " 点 ip: ", item.IP, " stat: ", item.IPState, " roundtriptime: ", pingReply.RoundtripTime, " 是否到目的地：", true));
				mLstInfo.Add(item);
			}
			else if (pingReply.Status == IPStatus.TtlExpired || pingReply.Status == IPStatus.TimedOut)
			{
				if (mLstInfo.Count >= 5)
				{
					return mLstInfo;
				}
				TracertInfo item2 = new TracertInfo
				{
					IP = pingReply.Address,
					IPState = pingReply.Status,
					RoundTripTime = pingReply.RoundtripTime
				};
				int count2 = mLstInfo.Count;
				UELogMan.LogMsg(string.Concat("tracertnode: 第", mLstInfo.Count, " 点 ip: ", item2.IP, " stat: ", item2.IPState, " roundtriptime: ", pingReply.RoundtripTime, " 是否到目的地：", false));
				mLstInfo.Add(item2);
				List<TracertInfo> list2 = null;
				list2 = GetTraceRoute(hostNameOrAddress, ttl + 1);
				mLstInfo.AddRange(list2);
			}
			return mLstInfo;
		}

		public void Release()
		{
			if (mPing != null)
			{
				mPing.Dispose();
				mPing = null;
			}
			mIsDone = true;
			mLstInfo.Clear();
		}

		public void Tracert(string hostNameOrAddress, int ttl = 1)
		{
			Release();
			mIsDone = false;
			mPing = new Ping();
			mPing.PingCompleted += OnPingCompleted;
			mOptions = new PingOptions(ttl, true);
			mHostName = hostNameOrAddress;
			try
			{
				mPing.SendAsync(mHostName, 5000, Encoding.ASCII.GetBytes("trypingaddress"), mOptions, null);
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
			}
		}

		private void OnPingCompleted(object sender, PingCompletedEventArgs e)
		{
			ProcessNode(e.Reply.Address, e.Reply.Status, e.Reply.RoundtripTime, e.Cancelled, e.Error);
			if (mIsDone)
			{
				return;
			}
			lock (this)
			{
				if (mPing == null)
				{
					ProcessNode(e.Reply.Address, IPStatus.Unknown, 0L);
					return;
				}
				if (mLstInfo.Count >= 5)
				{
					Release();
					return;
				}
				mOptions.Ttl++;
				mPing.SendAsync(mHostName, 5000, Encoding.ASCII.GetBytes("trypingaddress"), mOptions, null);
			}
		}

		protected void ProcessNode(IPAddress address, IPStatus status, long roundTripTime = 0L, bool cancel = false, Exception error = null)
		{
			if (status == IPStatus.TtlExpired || status == IPStatus.Success)
			{
				Ping ping = new Ping();
				try
				{
					PingReply pingReply = ping.Send(address, 5000);
					roundTripTime = pingReply.RoundtripTime;
					status = pingReply.Status;
				}
				catch (PingException)
				{
				}
				finally
				{
					ping.Dispose();
				}
			}
			TracertInfo item = new TracertInfo
			{
				IP = address,
				IPState = status,
				RoundTripTime = roundTripTime,
				Cancel = cancel,
				Error = error
			};
			if (mIsDone)
			{
				return;
			}
			mIsDone = status == IPStatus.Success;
			lock (mLstInfo)
			{
				int count = mLstInfo.Count;
				UELogMan.LogMsg(string.Concat("tracertnode: 第", count, " 点 ip: ", address, " stat: ", status, " roundtriptime: ", roundTripTime, " 是否到目的地：", mIsDone, " 是否取消：", cancel, " 是否错误：", error));
				mLstInfo.Add(item);
			}
		}
	}
}
