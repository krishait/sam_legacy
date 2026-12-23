using System.IO;
using ComponentAce.Compression.Libs.zlib;

namespace UEEngine
{
	public class UEZLib
	{
		public static UEZLibError zLibCompress(byte[] dest, byte[] source)
		{
			MemoryStream memoryStream = new MemoryStream(dest);
			ZOutputStream zOutputStream = new ZOutputStream(memoryStream);
			MemoryStream memoryStream2 = new MemoryStream(source);
			try
			{
				CopyStream(memoryStream2, zOutputStream);
			}
			finally
			{
				zOutputStream.Close();
				memoryStream.Close();
				memoryStream2.Close();
			}
			return UEZLibError.GZ_OK;
		}

		public static UEZLibError zLibCompress(byte[] dest, byte[] source, int level)
		{
			MemoryStream memoryStream = new MemoryStream(dest);
			ZOutputStream zOutputStream = new ZOutputStream(memoryStream, level);
			MemoryStream memoryStream2 = new MemoryStream(source);
			try
			{
				CopyStream(memoryStream2, zOutputStream);
			}
			finally
			{
				zOutputStream.Close();
				memoryStream.Close();
				memoryStream2.Close();
			}
			return UEZLibError.GZ_OK;
		}

		public static UEZLibError zLibUnCompress(byte[] dest, byte[] source)
		{
			MemoryStream memoryStream = new MemoryStream(dest);
			ZOutputStream zOutputStream = new ZOutputStream(memoryStream);
			MemoryStream memoryStream2 = new MemoryStream(source);
			try
			{
				CopyStream(memoryStream2, zOutputStream);
			}
			finally
			{
				zOutputStream.Close();
				memoryStream.Close();
				memoryStream2.Close();
			}
			return UEZLibError.GZ_OK;
		}

		public static void CopyStream(Stream input, Stream output)
		{
			byte[] buffer = new byte[2000];
			int count;
			while ((count = input.Read(buffer, 0, 2000)) > 0)
			{
				output.Write(buffer, 0, count);
			}
			output.Flush();
		}
	}
}
