using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace UnityEditor.XCodeEditor
{
	public class XCPlist : IDisposable
	{
		private string filePath;

		private List<string> contents = new List<string>();

		public XCPlist(string fPath)
		{
			filePath = Path.Combine(fPath, "info.plist");
			if (!File.Exists(filePath))
			{
				Debug.LogError(filePath + "路径下文件不存在");
				return;
			}
			FileInfo fileInfo = new FileInfo(filePath);
			StreamReader streamReader = fileInfo.OpenText();
			while (streamReader.Peek() >= 0)
			{
				contents.Add(streamReader.ReadLine());
			}
			streamReader.Close();
		}

		public void AddKey(string key)
		{
			if (contents.Count >= 2)
			{
				contents.Insert(contents.Count - 2, key);
			}
		}

		public void ReplaceKey(string key, string replace)
		{
			for (int i = 0; i < contents.Count; i++)
			{
				if (contents[i].IndexOf(key) != -1)
				{
					contents[i + 1] = replace;
				}
			}
		}

		public void Save()
		{
			StreamWriter streamWriter = File.CreateText(filePath);
			foreach (string content in contents)
			{
				streamWriter.WriteLine(content);
			}
			streamWriter.Close();
		}

		public void Dispose()
		{
		}
	}
}
