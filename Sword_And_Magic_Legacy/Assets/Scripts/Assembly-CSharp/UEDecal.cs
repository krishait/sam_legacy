using UnityEngine;

public class UEDecal : MonoBehaviour
{
	public UILabel _label;

	public UILabel DeBuffLabel1;

	public UILabel DeBuffLabel2;

	public UI3DController _controller;

	public EventDelegate.Callback _onPlayFinish;

	public UIPlayTween _playTween;

	public TweenPosition _posTween;

	public int fromMinX;

	public int fromMaxX;

	public int fromMinY;

	public int fromMaxY;

	public int _minX;

	public int _maxX = 100;

	public int _minY = 30;

	public int _maxY = 50;

	public Vector3[] Offsets;

	public int debuff;

	public UEDecal()
	{
		debuff = -1;
	}

	private void Awake()
	{
		if (_label != null)
		{
			_label.gameObject.SetActive(false);
		}
		if (DeBuffLabel1 != null)
		{
			DeBuffLabel1.gameObject.SetActive(false);
		}
		if (DeBuffLabel2 != null)
		{
			DeBuffLabel2.gameObject.SetActive(false);
		}
		_playTween.resetOnPlay = true;
	}

	public void SetDeBuffContent(string content, int flag)
	{
		debuff = flag;
		if (flag == 0)
		{
			if (_label != null)
			{
				_label.gameObject.SetActive(true);
				_label.text = content;
			}
			if (DeBuffLabel1 != null)
			{
				DeBuffLabel1.gameObject.SetActive(false);
			}
			if (DeBuffLabel2 != null)
			{
				DeBuffLabel2.gameObject.SetActive(false);
			}
		}
		if (flag == 1)
		{
			if (_label != null)
			{
				_label.gameObject.SetActive(false);
			}
			if (DeBuffLabel1 != null)
			{
				DeBuffLabel1.gameObject.SetActive(true);
				DeBuffLabel1.text = content;
			}
			if (DeBuffLabel2 != null)
			{
				DeBuffLabel2.gameObject.SetActive(false);
			}
		}
		if (flag == 2)
		{
			if (_label != null)
			{
				_label.gameObject.SetActive(false);
			}
			if (DeBuffLabel1 != null)
			{
				DeBuffLabel1.gameObject.SetActive(false);
			}
			if (DeBuffLabel2 != null)
			{
				DeBuffLabel2.gameObject.SetActive(true);
				DeBuffLabel2.text = content;
			}
		}
	}

	public void SetContent(string content)
	{
		if (DeBuffLabel1 != null)
		{
			DeBuffLabel1.gameObject.SetActive(false);
		}
		if (DeBuffLabel2 != null)
		{
			DeBuffLabel2.gameObject.SetActive(false);
		}
		if (_label != null)
		{
			_label.gameObject.SetActive(true);
			_label.text = content;
		}
	}

	public void SetContent(string content, Color _color)
	{
		if (DeBuffLabel1 != null)
		{
			DeBuffLabel1.gameObject.SetActive(false);
		}
		if (DeBuffLabel2 != null)
		{
			DeBuffLabel2.gameObject.SetActive(false);
		}
		if (_label != null)
		{
			_label.gameObject.SetActive(true);
			_label.text = content;
			_label.color = _color;
		}
	}

	public void SetScale(float scale)
	{
		_controller._scale = scale;
	}

	public virtual void Play()
	{
		int num = Random.Range(fromMinX, fromMaxX);
		int num2 = Random.Range(fromMinY, fromMaxY);
		int num3 = Random.Range(_minX, _maxX);
		int num4 = Random.Range(_minY, _maxY);
		if (_posTween != null)
		{
			_posTween.from.x = num;
			_posTween.from.y = num2;
			if (debuff == 0)
			{
				_posTween.to.x = num - num3;
			}
			else
			{
				_posTween.to.x = num + num3;
			}
			_posTween.to.y = num2 + num4;
		}
		_playTween.onFinished.Clear();
		EventDelegate item = new EventDelegate(_onPlayFinish);
		_playTween.onFinished.Add(item);
		_playTween.Play(true);
		if (debuff == 0)
		{
			UEUITools.PlayTween(base.gameObject, 1);
		}
		else if (debuff == 1)
		{
			UEUITools.PlayTween(base.gameObject, 2);
		}
		else if (debuff == 2)
		{
			UEUITools.PlayTween(base.gameObject, 3);
		}
	}

	public void Destroy()
	{
		UEMonoTools.Destroy(base.gameObject);
	}

	public Vector3 GetLabelWorldPostion()
	{
		return UEGlobal.GetCamera().WorldToViewportPoint(_label.transform.position);
	}

	public float GetLabelWidth()
	{
		return _label.width;
	}

	public float GetLabelHeight()
	{
		return _label.height;
	}
}
