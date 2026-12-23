using GNET.Common;

namespace GNET.Rpcdata
{
	public class ChargeAwardInfo : MarshalData
	{
		public int tid;

		public int award_value;

		public int award_idx;

		public int award_mask;

		public int last_award_time;

		public long roleid;

		public int award_version;

		public int award_cur_finish_state;

		public int reserved2;

		public int reserved3;

		public int reserved4;

		public ChargeAwardInfo()
		{
			tid = 0;
			award_value = 0;
			award_idx = 0;
			award_mask = 0;
			last_award_time = 0;
			roleid = 0L;
			award_version = 0;
			award_cur_finish_state = 0;
			reserved2 = 0;
			reserved3 = 0;
			reserved4 = 0;
		}

		public override object Clone()
		{
			ChargeAwardInfo chargeAwardInfo = new ChargeAwardInfo();
			chargeAwardInfo.tid = tid;
			chargeAwardInfo.award_value = award_value;
			chargeAwardInfo.award_idx = award_idx;
			chargeAwardInfo.award_mask = award_mask;
			chargeAwardInfo.last_award_time = last_award_time;
			chargeAwardInfo.roleid = roleid;
			chargeAwardInfo.award_version = award_version;
			chargeAwardInfo.award_cur_finish_state = award_cur_finish_state;
			chargeAwardInfo.reserved2 = reserved2;
			chargeAwardInfo.reserved3 = reserved3;
			chargeAwardInfo.reserved4 = reserved4;
			return chargeAwardInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(tid);
			os.marshal(award_value);
			os.marshal(award_idx);
			os.marshal(award_mask);
			os.marshal(last_award_time);
			os.marshal(roleid);
			os.marshal(award_version);
			os.marshal(award_cur_finish_state);
			os.marshal(reserved2);
			os.marshal(reserved3);
			os.marshal(reserved4);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref tid);
			os.unmarshal(ref award_value);
			os.unmarshal(ref award_idx);
			os.unmarshal(ref award_mask);
			os.unmarshal(ref last_award_time);
			os.unmarshal(ref roleid);
			os.unmarshal(ref award_version);
			os.unmarshal(ref award_cur_finish_state);
			os.unmarshal(ref reserved2);
			os.unmarshal(ref reserved3);
			os.unmarshal(ref reserved4);
			return os;
		}
	}
}
