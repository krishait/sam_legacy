using UnityEngine;

namespace UEEngine
{
	public class UEAnimTemp
	{
		public int ID;

		public GameObject Obj;

		public string PathName;

		public string ClipName;

		public bool PlayAnim(AnimationClip clip)
		{
			if (null == Obj || null == clip)
			{
				UELogMan.LogError("ObjectAnimation PlayAnim error no obj! " + PathName);
				return false;
			}
			Animation component = Obj.GetComponent<Animation>();
			if (null == component)
			{
				return false;
			}
			clip.legacy = true;
			component.AddClip(clip, ClipName);
			return component.Play(ClipName);
		}

		public void StopAnim()
		{
			if (!(null == Obj))
			{
				Animation component = Obj.GetComponent<Animation>();
				if (!(null == component))
				{
					component.Stop(ClipName);
				}
			}
		}
	}
}
