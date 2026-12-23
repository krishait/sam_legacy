using System;
using System.IO;
using System.Text;

namespace UEEngine
{
	public abstract class UEFile
	{
		protected bool mOpened;

		protected Stream mStream;

		public FILE_TYPE FileType { get; set; }

		public string FilePath { get; set; }

		public string FileName { get; set; }

		public Encoding CurEncoding { get; set; }

		public UEFile(FILE_TYPE ftype)
		{
			CurEncoding = Encoding.Default;
		}

		public UEFile(FILE_TYPE ftype, Encoding encode)
		{
			CurEncoding = encode;
		}

		public virtual bool Open(string path, OPEN_MODE mode)
		{
			if (mOpened)
			{
				Close();
			}
			FileMode fileMode = FileMode.Open;
			switch (mode)
			{
			case OPEN_MODE.OPEN_WRITE:
				fileMode = FileMode.OpenOrCreate;
				break;
			case OPEN_MODE.OPEN_WRITE_CREATE:
				fileMode = FileMode.Create;
				break;
			case OPEN_MODE.OPEN_APPEND:
				fileMode = FileMode.Append;
				break;
			}
			FileAccess fileAccess = ((mode == OPEN_MODE.OPEN_READ) ? FileAccess.Read : FileAccess.ReadWrite);
			if (fileMode == FileMode.Append)
			{
				fileAccess = FileAccess.Write;
			}
			if (fileAccess == FileAccess.Read)
			{
				if (!File.Exists(path))
				{
					return false;
				}
			}
			else if (File.Exists(path))
			{
				File.SetAttributes(path, FileAttributes.Normal);
			}
			try
			{
				mStream = new FileStream(path, fileMode, fileAccess, FileShare.ReadWrite);
				if (mStream == null)
				{
					return false;
				}
				FilePath = path;
				FileName = UEEngineFileUtil.GetFileNameByPathName(path);
				mOpened = true;
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
			}
			return true;
		}

		public virtual bool OpenMem(byte[] buf, OPEN_MODE mode)
		{
			if (mOpened)
			{
				Close();
			}
			if (buf == null)
			{
				return false;
			}
			mStream = new MemoryStream(buf, (mode != OPEN_MODE.OPEN_READ) ? true : false);
			if (mStream == null)
			{
				return false;
			}
			mOpened = true;
			return true;
		}

		public virtual bool OpenRead(string path)
		{
			return Open(path, OPEN_MODE.OPEN_READ);
		}

		public virtual bool OpenWrite(string path, OPEN_MODE mode = OPEN_MODE.OPEN_WRITE)
		{
			return Open(path, mode);
		}

		public virtual bool OpenRead(byte[] mem)
		{
			return OpenMem(mem, OPEN_MODE.OPEN_READ);
		}

		public virtual bool OpenWriter(byte[] mem)
		{
			return OpenMem(mem, OPEN_MODE.OPEN_WRITE);
		}

		public virtual void Close()
		{
			if (mOpened)
			{
				if (mStream != null)
				{
					mStream.Close();
					mStream = null;
				}
				mOpened = false;
				FileName = null;
				FilePath = null;
			}
		}
	}
}
