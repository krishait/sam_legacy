using UnityEngine;

public struct UEScreenShotParam
{
	public string Content;

	public string Shotfilename;

	public Camera UICamera;

	public Camera MainCamera;

	public Rect ShotRect;

	public UEWaterMarkType WMType;

	public UEConfig.ScreenShotType ShotType;
}
