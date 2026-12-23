using System.Collections.Generic;

public class FindPathSimple
{
	public class SimplePath
	{
		public List<InstanceInfo.PathMovePoint> NodeList = new List<InstanceInfo.PathMovePoint>();

		public InstanceInfo.PathMovePoint CurNode;

		public SimplePath Clone()
		{
			SimplePath simplePath = new SimplePath();
			for (int i = 0; i < NodeList.Count; i++)
			{
				simplePath.NodeList.Add(NodeList[i]);
			}
			simplePath.CurNode = CurNode;
			return simplePath;
		}
	}

	private List<InstanceInfo.PathMovePoint> AllNode = new List<InstanceInfo.PathMovePoint>();

	public List<InstanceInfo.PathMovePoint> realPath;

	public bool FindPath(List<InstanceInfo.PathMovePoint> beginList, List<InstanceInfo.PathMovePoint> endList)
	{
		if (beginList == null || beginList.Count == 0)
		{
			return false;
		}
		if (endList == null || endList.Count == 0)
		{
			return false;
		}
		int num = 0;
		Dictionary<int, SimplePath> dictionary = new Dictionary<int, SimplePath>();
		for (int i = 0; i < beginList.Count; i++)
		{
			SimplePath simplePath = new SimplePath();
			simplePath.NodeList.Add(beginList[i]);
			simplePath.CurNode = beginList[i];
			dictionary[num] = simplePath;
			num++;
		}
		do
		{
			Dictionary<int, SimplePath>.Enumerator enumerator = dictionary.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SimplePath value = enumerator.Current.Value;
				for (int j = 0; j < endList.Count; j++)
				{
					if (endList[j].id == value.CurNode.id)
					{
						realPath = value.NodeList;
						return true;
					}
				}
			}
			Dictionary<int, SimplePath> dictionary2 = new Dictionary<int, SimplePath>();
			num = 0;
			enumerator = dictionary.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SimplePath value = enumerator.Current.Value;
				InstanceInfo.PathMovePoint curNode = value.CurNode;
				for (int k = 0; k < curNode.targetId.Count; k++)
				{
					InstanceInfo.PathMovePoint pathMovePoint = FindNode(curNode.targetId[k]);
					if (pathMovePoint != null)
					{
						SimplePath simplePath2 = value.Clone();
						simplePath2.NodeList.Add(pathMovePoint);
						simplePath2.CurNode = pathMovePoint;
						dictionary2[num] = simplePath2;
						num++;
					}
				}
			}
			dictionary = dictionary2;
		}
		while (num != 0);
		return false;
	}

	private InstanceInfo.PathMovePoint FindNode(int id)
	{
		for (int i = 0; i < AllNode.Count; i++)
		{
			if (AllNode[i].id == id)
			{
				return AllNode[i];
			}
		}
		return null;
	}

	public void AddNode(InstanceInfo.PathMovePoint node)
	{
		AllNode.Add(node);
	}
}
