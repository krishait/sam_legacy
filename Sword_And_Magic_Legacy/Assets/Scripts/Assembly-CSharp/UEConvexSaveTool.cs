using System;
using System.IO;
using System.Text;
using UEEngine;
using UnityEngine;

public class UEConvexSaveTool
{
	public static bool SaveCollide(UECollide collide, string pathname)
	{
		FileInfo fileInfo = new FileInfo(pathname);
		if (fileInfo.Exists)
		{
			fileInfo.Attributes = FileAttributes.Normal;
		}
		UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
		if (!uEBinaryFile.OpenWrite(pathname, OPEN_MODE.OPEN_WRITE_CREATE))
		{
			uEBinaryFile.Close();
			return false;
		}
		uEBinaryFile.Writer.Write(2u);
		uEBinaryFile.Writer.Write((int)collide.DataFlag);
		bool result = collide.Save(uEBinaryFile);
		uEBinaryFile.Close();
		return result;
	}

	public static bool LoadCollide(string path, UECollide collide)
	{
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		bool flag = true;
		try
		{
			UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
			if (!uEBinaryFile.OpenWrite(path, OPEN_MODE.OPEN_READ))
			{
				uEBinaryFile.Close();
				return false;
			}
			uint version = uEBinaryFile.Reader.ReadUInt32();
			collide.DataFlag = (COLLIDE_DATA_FLAG)uEBinaryFile.Reader.ReadInt32();
			flag &= collide.Load(uEBinaryFile, version);
			uEBinaryFile.Close();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			flag = false;
		}
		return flag;
	}

	public static bool LoadCollide(byte[] data, UECollide collide)
	{
		if (data == null)
		{
			return false;
		}
		bool flag = true;
		try
		{
			UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
			if (!uEBinaryFile.OpenMem(data, OPEN_MODE.OPEN_READ))
			{
				uEBinaryFile.Close();
				return false;
			}
			uint version = uEBinaryFile.Reader.ReadUInt32();
			collide.DataFlag = (COLLIDE_DATA_FLAG)uEBinaryFile.Reader.ReadInt32();
			flag &= collide.Load(uEBinaryFile, version);
			uEBinaryFile.Close();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			flag = false;
		}
		return flag;
	}
}
