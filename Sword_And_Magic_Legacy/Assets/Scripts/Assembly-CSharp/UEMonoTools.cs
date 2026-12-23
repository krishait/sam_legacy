using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEMonoTools
{
	public static T GetOrAddComponent<T>(GameObject target) where T : Component
	{
		if (target == null)
		{
			return (T)null;
		}
		T val = target.GetComponent<T>();
		if (val == null)
		{
			val = target.AddComponent<T>();
			if (val == null)
			{
				UELogMan.LogError("Failed to add component on \"" + target.name + "\" : " + typeof(T));
			}
		}
		return val;
	}

	public static void DestroyAllChildren(GameObject parent, bool includeParent)
	{
		if (!(parent == null))
		{
			List<GameObject> list = new List<GameObject>();
			for (int i = 0; i < parent.transform.childCount; i++)
			{
				list.Add(parent.transform.GetChild(i).gameObject);
			}
			for (int j = 0; j < list.Count; j++)
			{
				NGUITools.Destroy(list[j]);
			}
			list.Clear();
			if (includeParent)
			{
				NGUITools.Destroy(parent);
			}
		}
	}

	public static GameObject CreateChild(GameObject parent, GameObject childPrefab)
	{
		GameObject gameObject = Instantiate(childPrefab) as GameObject;
		SetChildIdentity(parent, gameObject);
		return gameObject;
	}

	public static void SetChildIdentity(GameObject parent, GameObject child, bool changeLayer = true)
	{
		if (child == null)
		{
			return;
		}
		if (parent != null)
		{
			child.transform.parent = parent.transform;
			child.transform.localPosition = Vector3.zero;
			child.transform.localRotation = Quaternion.identity;
			child.transform.localScale = Vector3.one;
			if (changeLayer)
			{
				NGUITools.SetLayer(child, parent.layer);
			}
		}
		else
		{
			child.transform.parent = null;
			child.transform.position = Vector3.zero;
			child.transform.rotation = Quaternion.identity;
			child.transform.localScale = Vector3.one;
		}
	}

	public static void ExchangePosition(GameObject a, GameObject b)
	{
		Vector3 position = a.transform.position;
		a.transform.position = b.transform.position;
		b.transform.position = position;
	}

	public static T[] GetComponentsInChildren<T>(GameObject parent, bool includeInactive = false, bool includeParent = true) where T : Component
	{
		T[] result = null;
		T[] componentsInChildren = parent.GetComponentsInChildren<T>(includeInactive);
		if (includeParent)
		{
			result = componentsInChildren;
		}
		else if (componentsInChildren != null)
		{
			if (componentsInChildren.Length == 1 && componentsInChildren[0].gameObject != parent)
			{
				result = componentsInChildren;
			}
			else if (componentsInChildren.Length > 1)
			{
				List<T> list = new List<T>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if (!(componentsInChildren[i].gameObject == parent))
					{
						list.Add(componentsInChildren[i]);
					}
				}
				result = list.ToArray();
			}
		}
		return result;
	}

	public static T GetComponent<T>(GameObject parent, bool includeInactive = false) where T : Component
	{
		T[] componentsInChildren = GetComponentsInChildren<T>(parent, includeInactive);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null && componentsInChildren[i].gameObject == parent)
			{
				return componentsInChildren[i];
			}
		}
		return (T)null;
	}

	public static T GetComponentInChildren<T>(GameObject parent, bool includeInactive = false, bool includeParent = true) where T : Component
	{
		T[] componentsInChildren = GetComponentsInChildren<T>(parent, includeInactive, includeParent);
		if (componentsInChildren != null && componentsInChildren.Length > 0)
		{
			return componentsInChildren[0];
		}
		return (T)null;
	}

	public static T GetComponentInChildrenByName<T>(GameObject parent, string name, bool includeInactive = false, bool showLog = false) where T : Component
	{
		if (parent == null)
		{
			if (showLog)
			{
				UELogMan.LogError("parent == null");
			}
			return (T)null;
		}
		if (string.IsNullOrEmpty(name))
		{
			if (showLog)
			{
				UELogMan.LogError("string.IsNullOrEmpty(name)");
			}
			return (T)null;
		}
		Transform transform = parent.transform.Find(name);
		if (transform == null)
		{
			T[] componentsInChildren = GetComponentsInChildren<T>(parent, includeInactive, false);
			if (componentsInChildren != null)
			{
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if (componentsInChildren[i] != null && componentsInChildren[i].gameObject.name.Equals(name))
					{
						return componentsInChildren[i];
					}
				}
			}
			if (showLog)
			{
				UELogMan.LogError("UI: " + parent.name + " does not have the element called " + name + " !");
			}
			return (T)null;
		}
		T component = transform.GetComponent<T>();
		if (component == null && showLog)
		{
			UELogMan.LogError("UI: " + name + " does not have the component!");
		}
		return component;
	}

	public static void RemoveComponents<T>(GameObject target) where T : Component
	{
		if (target == null)
		{
			return;
		}
		T[] components = target.GetComponents<T>();
		if (components == null || components.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < components.Length; i++)
		{
			if (!(components[i] is Transform))
			{
				Destroy(components[i]);
			}
		}
	}

	public static UnityEngine.Object Instantiate(UnityEngine.Object original)
	{
		return UEGameObjectUtil.Instantiate(original);
	}

	public static GameObject NewGameObject()
	{
		return UEGameObjectUtil.NewGameObject();
	}

	public static GameObject NewGameObject(string name)
	{
		return UEGameObjectUtil.NewGameObject(name);
	}

	public static GameObject NewGameObject(string name, params Type[] components)
	{
		return UEGameObjectUtil.NewGameObject(name, components);
	}

	public static void Destroy(UnityEngine.Object obj, bool immediate = false)
	{
		UEGameObjectUtil.Destroy(obj, immediate);
	}

	public static void RemoveComponentsInChildren<T>(GameObject parent, bool includeInactive = false, bool includeParent = true) where T : Component
	{
		T[] componentsInChildren = GetComponentsInChildren<T>(parent, includeInactive, includeParent);
		if (componentsInChildren != null && componentsInChildren.Length > 0)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Destroy(componentsInChildren[i]);
			}
		}
	}

	public static T FindInParents<T>(GameObject go, bool includeInactive = false) where T : Component
	{
		if (go == null)
		{
			return (T)null;
		}
		T component = GetComponent<T>(go, includeInactive);
		if (component == null)
		{
			Transform parent = go.transform.parent;
			while (parent != null && component == null)
			{
				component = GetComponent<T>(parent.gameObject, includeInactive);
				parent = parent.parent;
			}
		}
		return component;
	}

	public static bool IsChild(Transform parent, Transform child)
	{
		if (parent == null || child == null)
		{
			return false;
		}
		while (child != null)
		{
			if (child == parent)
			{
				return true;
			}
			child = child.parent;
		}
		return false;
	}
}
