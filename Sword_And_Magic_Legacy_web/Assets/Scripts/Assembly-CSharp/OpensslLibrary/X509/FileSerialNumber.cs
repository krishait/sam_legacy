using System;
using System.IO;
using System.Threading;

namespace OpensslLibrary.X509
{
	public class FileSerialNumber : ISequenceNumber
	{
		private string path;

		public FileSerialNumber(string path)
		{
			this.path = path;
		}

		public int Next()
		{
			FileInfo fileInfo = new FileInfo(path);
			string name = fileInfo.FullName.Replace('\\', '/');
			using (Mutex mutex = new Mutex(true, name))
			{
				mutex.WaitOne();
				int num = 1;
				if (fileInfo.Exists)
				{
					using (StreamReader streamReader = new StreamReader(fileInfo.FullName))
					{
						string value = streamReader.ReadToEnd();
						num = Convert.ToInt32(value);
						num++;
					}
				}
				using (StreamWriter streamWriter = new StreamWriter(fileInfo.FullName))
				{
					streamWriter.Write(num.ToString());
				}
				return num;
			}
		}
	}
}
