using System;
using UnityEngine;

[Serializable]
public class XLockPickToolXAxis : MonoBehaviour
{
	public float objrotx;

	public float XunlockMax;

	public float XunlockMin;

	public bool XisUNLOCKED;

	public AudioClip unlockSound;

	public virtual void Start()
	{
		XunlockMax = UnityEngine.Random.Range(-6, 16);
		XunlockMin = XunlockMax - 4f;
	}

	public virtual void Update()
	{
		objrotx = transform.rotation.x * 100f;
		if (!(XunlockMin > objrotx) && !(objrotx > XunlockMax))
		{
			XisUNLOCKED = true;
			return;
		}
		XisUNLOCKED = false;
		GetComponent<AudioSource>().clip = unlockSound;
		GetComponent<AudioSource>().Play();
	}

	public virtual void Main()
	{
	}
}
