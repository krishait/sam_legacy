using System;

namespace OpensslLibrary.Crypto
{
	public struct Envelope
	{
		public ArraySegment<byte>[] Keys;

		public byte[] IV;

		public byte[] Data;
	}
}
