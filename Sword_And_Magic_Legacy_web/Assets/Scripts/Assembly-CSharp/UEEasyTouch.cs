using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEEasyTouch : MonoBehaviour
{
	private List<UEEasyTouchEvent> _list = new List<UEEasyTouchEvent>();

	private static UEEasyTouch _instance;

	public static UEEasyTouch Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindAnyObjectByType(typeof(UEEasyTouch)) as UEEasyTouch;
				if (_instance == null)
				{
					UELogMan.LogMsg("UEEasyTouch Instance");
					GameObject gameObject = UEGameObjectUtil.NewGameObject("UEEasyTouch");
					_instance = gameObject.AddComponent<UEEasyTouch>();
				}
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		if (_instance == this)
		{
			_instance = null;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
