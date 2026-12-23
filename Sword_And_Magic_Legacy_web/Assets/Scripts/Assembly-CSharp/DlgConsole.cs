using System;
using System.Collections;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgConsole : DlgPanel
{
	public UITextList textList;

	public UIInput input;

	public DlgButton enterBtn;

	public DlgButton previousBtn;

	public DlgButton nextBtn;

	public DlgButton clearBtn;

	private List<string> mTexts;

	private int mCurrentTextIndex;

	public void ApplyCommand(string testMsg)
	{
		string[] array = testMsg.Split(' ');
		if (array.Length <= 0)
		{
			return;
		}
		string text = array[0];
		ConsoleCommand consoleCmdInfo = UEDebugCmd.instance.GetConsoleCmdInfo(text);
		if (consoleCmdInfo != null && consoleCmdInfo.handler != null)
		{
			string[] array2 = new string[array.Length - 1];
			for (int i = 1; i < array.Length; i++)
			{
				array2[i - 1] = array[i];
			}
			bool flag = false;
			try
			{
				flag = consoleCmdInfo.handler(array2);
			}
			catch (Exception ex)
			{
				UELogMan.LogError(ex.ToString());
			}
			if (!flag)
			{
				UELogMan.LogError("Invalid arguments for command: " + text);
			}
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		mTexts = new List<string>();
		mCurrentTextIndex = -1;
		enterBtn.SetOnClickCallback(OnSubmit);
		previousBtn.SetOnClickCallback(ChangePrevious);
		nextBtn.SetOnClickCallback(ChangeNext);
		clearBtn.SetOnClickCallback(Clear);
		LoadData();
	}

	public void OnSubmit()
	{
		if (textList != null)
		{
			string text = UEUITools.StripSymbols(input.value);
			if (!string.IsNullOrEmpty(text))
			{
				if (mTexts.Contains(text))
				{
					mTexts.Remove(text);
				}
				mTexts.Add(text);
				textList.Clear();
				for (int i = 0; i < mTexts.Count; i++)
				{
					textList.Add(mTexts[i]);
				}
				input.value = string.Empty;
				input.isSelected = true;
				mCurrentTextIndex = mTexts.Count;
				SaveData();
				ApplyCommand(text);
			}
		}
		input.isSelected = true;
	}

	public void ChangePrevious()
	{
		if (mCurrentTextIndex - 1 >= 0)
		{
			mCurrentTextIndex--;
			input.value = mTexts[mCurrentTextIndex];
		}
		input.isSelected = true;
	}

	public void ChangeNext()
	{
		if (mCurrentTextIndex + 1 < mTexts.Count)
		{
			mCurrentTextIndex++;
			input.value = mTexts[mCurrentTextIndex];
		}
		input.isSelected = true;
	}

	public void Clear()
	{
		mCurrentTextIndex = -1;
		mTexts.Clear();
		textList.Clear();
		input.isSelected = true;
	}

	public override void Hide()
	{
		base.Hide();
		input.value = string.Empty;
	}

	public override bool Show()
	{
		if (!base.Show())
		{
			return false;
		}
		if (base.gameObject.activeInHierarchy)
		{
			StartCoroutine(InnerShow());
		}
		return true;
	}

	private IEnumerator InnerShow()
	{
		yield return null;
		input.value = string.Empty;
		input.isSelected = true;
	}

	private void OnApplicationQuit()
	{
		SaveData();
	}

	private void SaveData()
	{
		if (mTexts != null)
		{
			string text = string.Empty;
			for (int i = 0; i < mTexts.Count; i++)
			{
				text = text + mTexts[i] + "`";
			}
			PlayerPrefs.SetString("UIConsoleTexts", text);
		}
	}

	private void LoadData()
	{
		string text = PlayerPrefs.GetString("UIConsoleTexts");
		string[] array = text.Split('`');
		mTexts.Clear();
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				mTexts.Add(array[i]);
				textList.Add(array[i]);
			}
		}
		mCurrentTextIndex = mTexts.Count;
	}

	protected override void Tick()
	{
		if (Input.GetKeyDown(KeyCode.UpArrow))
		{
			ChangePrevious();
		}
		if (Input.GetKeyDown(KeyCode.DownArrow))
		{
			ChangeNext();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mTexts = null;
	}
}
