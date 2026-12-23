using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UEEngine;
using UnityEngine;

[Obfuscation(Exclude = true)]
public class GSceneAllocation : MonoBehaviour
{
	private UEBundleInfoMap mMap;

	private List<UEAsset> mLstAsset = new List<UEAsset>();

	private string mError = string.Empty;

	private WWW mwww;

	private void Awake()
	{
	}

	private void Start()
	{
		base.enabled = true;
		mMap = new UEBundleInfoMap();
		TextAsset textAsset = Resources.Load("BundleInfo") as TextAsset;
		mError += "loaded map bundle!\n";
		UETextFile uETextFile = new UETextFile(Encoding.Unicode);
		if (!uETextFile.OpenRead(textAsset.bytes))
		{
			uETextFile.Close();
		}
		uETextFile.Close();
	}

	private IEnumerator LoadUI()
	{
		mError += "begin load bundle!\n";
		mwww = new WWW("file:///" + UEEngineRoot.PersistentDataPath + "/Interface.bundle");
		mError += "load interface bundle!\n";
		yield return mwww;
		if (!string.IsNullOrEmpty(mwww.error))
		{
			GSceneAllocation gSceneAllocation = this;
			gSceneAllocation.mError = gSceneAllocation.mError + "load www error!" + mwww.error + "\n";
		}
		if (!mwww.isDone)
		{
			mError += "load www not done!\n";
		}
		mError += "loaded interface bundle!\n";
		AssetBundle bundle = mwww.assetBundle;
		if (null == bundle)
		{
			mError += "bundle is error!\n";
		}
		bundle.Unload(false);
		mwww.Dispose();
		mwww = null;
	}

	private void OnGUI()
	{
		if (GUILayout.Button("load bundle", GUILayout.Width(200f), GUILayout.Height(100f)))
		{
			StartCoroutine(LoadUI());
		}
		string empty = string.Empty;
		string text = empty;
		empty = text + "map:" + mMap.GetCount() + "\n";
		text = empty;
		empty = text + "Total: " + mLstAsset.Count + "\n";
		int num = 0;
		foreach (UEAsset item in mLstAsset)
		{
			empty = empty + item.AssetName + "\n";
		}
		GUI.Label(new Rect(40f, 60f, 200f, 400f), empty);
		GUI.Label(new Rect(160f, 60f, 200f, 400f), mError);
	}

	private void Update()
	{
	}
}
