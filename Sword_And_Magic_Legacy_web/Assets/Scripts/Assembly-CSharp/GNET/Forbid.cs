namespace GNET
{
	public class Forbid
	{
		public enum FORBID_TYPE
		{
			FBD_FORBID_LOGIN = 100,
			FBD_FORBID_TALK = 101,
			FBD_FORBID_TRADE = 102,
			FBD_FORBID_SELL = 103,
			FBD_FORBID_SELLPTS = 104,
			FBD_FORBID_CHEATER_LOGIN = 105,
			FBD_FORBID_SPECIAL_CHEATER_LOGIN = 115
		}

		public const int FORBID_NUM = 256;

		private byte[] forbids = new byte[256];

		public Forbid()
		{
			Reset();
		}

		public void Reset()
		{
			for (int i = 0; i < forbids.Length; i++)
			{
				forbids[i] = 0;
			}
		}

		public void SetForbid(int fbd_type)
		{
			if (fbd_type >= 0 && fbd_type < 256)
			{
				forbids[fbd_type] = 1;
			}
		}

		public bool Has_Forbid_Login()
		{
			return forbids[100] == 1;
		}

		public bool Has_Forbid_Talk()
		{
			return forbids[101] == 1;
		}

		public bool Has_Forbid_Trade()
		{
			return forbids[102] == 1;
		}

		public bool Has_Forbid_Sell()
		{
			return forbids[103] == 1;
		}
	}
}
