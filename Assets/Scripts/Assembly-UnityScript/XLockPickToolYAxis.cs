using System;
using UnityEngine;

[Serializable]
public class XLockPickToolYAxis : MonoBehaviour
{
	public float objroty;

	public float YunlockMax;

	public float YunlockMin;

	public bool YisUNLOCKED;

	public AudioClip unlockSound;

	public virtual void Start()
	{
		YunlockMax = UnityEngine.Random.Range(85, 58);
		YunlockMin = YunlockMax - 4f;
	}

	public virtual void Update()
	{
		objroty = transform.rotation.y * 100f;
		if (!(YunlockMin > objroty) && !(objroty > YunlockMax))
		{
			YisUNLOCKED = true;
			return;
		}
		YisUNLOCKED = false;
		GetComponent<AudioSource>().clip = unlockSound;
		GetComponent<AudioSource>().Play();
	}

	public virtual void Main()
	{
	}
}
