using System.Collections;
using UnityEngine;

// gs rejects a mount crest absorb (C2S 142) with too many entries (ERR_EMPOWER_MAX_COUNT);
// one entry = one crest, so a stack of 9550 never fit. Stock gs: 1..499, gsext patch
// 'mount crest absorb: max 2000 per packet' raises it to 2000 (keep both in sync).
// Splits the slot list into packets of <= MaxPerPacket and sends them one by one.
public class SamEmpowerBatcher : MonoBehaviour
{
	public const int MaxPerPacket = 2000;

	public const float Delay = 0.2f;

	private static SamEmpowerBatcher sInstance;

	public static void Send(ushort[] slots)
	{
		if (slots == null || slots.Length == 0)
		{
			return;
		}
		if (slots.Length <= MaxPerPacket)
		{
			UEC2SCmd.MountEquipEmpower(0, slots.Length, slots);
			return;
		}
		if (sInstance == null)
		{
			GameObject go = new GameObject("SamEmpowerBatcher");
			Object.DontDestroyOnLoad(go);
			sInstance = go.AddComponent<SamEmpowerBatcher>();
		}
		sInstance.StartCoroutine(sInstance.SendBatches((ushort[])slots.Clone()));
	}

	private IEnumerator SendBatches(ushort[] slots)
	{
		int offset = 0;
		while (offset < slots.Length)
		{
			int count = Mathf.Min(MaxPerPacket, slots.Length - offset);
			ushort[] part = new ushort[count];
			System.Array.Copy(slots, offset, part, 0, count);
			UEC2SCmd.MountEquipEmpower(0, count, part);
			offset += count;
			if (offset < slots.Length)
			{
				yield return new WaitForSeconds(Delay);
			}
		}
	}
}
