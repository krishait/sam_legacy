using GNET.Common;

namespace GNET
{
	public class CommonResponse : Protocol
	{
		public int channel_id;

		public Octets uid;

		public Octets token;

		public Octets device;

		public Octets os_info;

		public Octets mac;

		public Octets device_token;

		public Octets app_id;

		public Octets provider_type;

		public Octets provider_key;

		public Octets time_stamp;

		public const int PROTOCOL_TYPE = 37;

		public CommonResponse()
			: base(37)
		{
			channel_id = 0;
			uid = new Octets();
			token = new Octets();
			device = new Octets();
			os_info = new Octets();
			mac = new Octets();
			device_token = new Octets();
			app_id = new Octets();
			provider_type = new Octets();
			provider_key = new Octets();
			time_stamp = new Octets();
		}

		public override object Clone()
		{
			CommonResponse commonResponse = new CommonResponse();
			commonResponse.channel_id = channel_id;
			commonResponse.uid = (Octets)uid.Clone();
			commonResponse.token = (Octets)token.Clone();
			commonResponse.device = (Octets)device.Clone();
			commonResponse.os_info = (Octets)os_info.Clone();
			commonResponse.mac = (Octets)mac.Clone();
			commonResponse.device_token = (Octets)device_token.Clone();
			commonResponse.app_id = (Octets)app_id.Clone();
			commonResponse.provider_type = (Octets)provider_type.Clone();
			commonResponse.provider_key = (Octets)provider_key.Clone();
			commonResponse.time_stamp = (Octets)time_stamp.Clone();
			return commonResponse;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(channel_id);
			os.marshal(uid);
			os.marshal(token);
			os.marshal(device);
			os.marshal(os_info);
			os.marshal(mac);
			os.marshal(device_token);
			os.marshal(app_id);
			os.marshal(provider_type);
			os.marshal(provider_key);
			os.marshal(time_stamp);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref channel_id);
			os.unmarshal(uid);
			os.unmarshal(token);
			os.unmarshal(device);
			os.unmarshal(os_info);
			os.unmarshal(mac);
			os.unmarshal(device_token);
			os.unmarshal(app_id);
			os.unmarshal(provider_type);
			os.unmarshal(provider_key);
			os.unmarshal(time_stamp);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
