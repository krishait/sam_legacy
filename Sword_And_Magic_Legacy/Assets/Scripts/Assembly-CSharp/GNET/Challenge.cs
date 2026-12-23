using GNET.Common;

namespace GNET
{
	public class Challenge : Protocol
	{
		public Octets nonce;

		public int server_time;

		public int timezone_bias;

		public int version;

		public int data_data_version;

		public int data_struct_version;

		public int task_data_version;

		public int task_struct_version;

		public long func_mask;

		public const int PROTOCOL_TYPE = 1;

		public Challenge()
			: base(1)
		{
			nonce = new Octets();
			server_time = 0;
			timezone_bias = 0;
			version = 0;
			data_data_version = 0;
			data_struct_version = 0;
			task_data_version = 0;
			task_struct_version = 0;
			func_mask = 0L;
		}

		public override object Clone()
		{
			Challenge challenge = new Challenge();
			challenge.nonce = (Octets)nonce.Clone();
			challenge.server_time = server_time;
			challenge.timezone_bias = timezone_bias;
			challenge.version = version;
			challenge.data_data_version = data_data_version;
			challenge.data_struct_version = data_struct_version;
			challenge.task_data_version = task_data_version;
			challenge.task_struct_version = task_struct_version;
			challenge.func_mask = func_mask;
			return challenge;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(nonce);
			os.marshal(server_time);
			os.marshal(timezone_bias);
			os.marshal(version);
			os.marshal(data_data_version);
			os.marshal(data_struct_version);
			os.marshal(task_data_version);
			os.marshal(task_struct_version);
			os.marshal(func_mask);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(nonce);
			os.unmarshal(ref server_time);
			os.unmarshal(ref timezone_bias);
			os.unmarshal(ref version);
			os.unmarshal(ref data_data_version);
			os.unmarshal(ref data_struct_version);
			os.unmarshal(ref task_data_version);
			os.unmarshal(ref task_struct_version);
			os.unmarshal(ref func_mask);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 4096;
		}
	}
}
