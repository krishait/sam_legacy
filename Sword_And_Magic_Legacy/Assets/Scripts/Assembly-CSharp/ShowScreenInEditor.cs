using UnityEngine;

public class ShowScreenInEditor : MonoBehaviour
{
	private Vector3 _minPointScreen;

	private Vector3 _maxPointScreen;

	private Camera _uiCamera;

	public Color _screenColor = Color.black;

	public Vector2 _ScreenSize = new Vector2(1024f, 768f);
}
