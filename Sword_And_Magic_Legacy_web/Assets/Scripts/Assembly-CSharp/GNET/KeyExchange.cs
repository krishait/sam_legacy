using GNET.Common;

namespace GNET
{
	public class KeyExchange : Protocol
	{
		public Octets nonce;

		public const int PROTOCOL_TYPE = 3;

		public KeyExchange()
			: base(3)
		{
			nonce = new Octets();
		}

		public override object Clone()
		{
			KeyExchange keyExchange = new KeyExchange();
			keyExchange.nonce = (Octets)nonce.Clone();
			return keyExchange;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(nonce);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(nonce);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
