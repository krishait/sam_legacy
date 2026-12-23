using System.IO;

namespace UEEngine
{
	public class DebugScnDataMd5
	{
		public byte[] BezierData;

		public byte[] RegionData;

		public byte[] DynData;

		public byte[] HeightMapData;

		public byte[] ConvexData;

		public byte[] NavMeshData;

		public string BezierName;

		public string RegionName;

		public string DynName;

		public string HeightMapName;

		public string ConvexName;

		public string NavMeshName;

		public bool IsInit;

		internal string GetScnDataMd5()
		{
			string text = BezierName + GetMd5(BezierData);
			text = text + RegionName + GetMd5(RegionData);
			text = text + DynName + GetMd5(DynData);
			text = text + HeightMapName + GetMd5(HeightMapData);
			text = text + ConvexName + GetMd5(ConvexData);
			return text + NavMeshName + GetMd5(NavMeshData);
		}

		private string GetMd5(byte[] data)
		{
			string text = string.Empty;
			if (data == null)
			{
				return text;
			}
			MemoryStream memoryStream = new MemoryStream(data);
			if (memoryStream != null)
			{
				string mD5Str = UESysUtil.GetMD5Str(memoryStream);
				text = text + " md5: \n" + mD5Str;
				memoryStream.Close();
				memoryStream = null;
			}
			return text + "\n";
		}
	}
}
