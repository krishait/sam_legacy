using System;
using System.Net;
using System.Net.NetworkInformation;

namespace UEEngine
{
	public struct TracertInfo
	{
		public IPAddress IP;

		public IPStatus IPState;

		public bool IsOver;

		public bool IsSave;

		public long RoundTripTime;

		public bool Cancel;

		public Exception Error;
	}
}
