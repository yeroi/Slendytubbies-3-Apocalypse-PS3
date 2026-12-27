using System;
using UnityEngine;

[Serializable]
public class XLock : MonoBehaviour
{
	public GameObject XLockPickToolX;

	public GameObject XLockPickToolY;

	public GameObject XLOCKSYSTEM;

	public GameObject Xlight;

	public GameObject Ylight;

	public GameObject XUnlockEffect;

	public GUIStyle customGuiStyle;

	public GameObject openDoorCutscene;

	public bool ShowInstructions;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		XLockPickToolXAxis xLockPickToolXAxis = null;
		xLockPickToolXAxis = (XLockPickToolXAxis)XLockPickToolX.GetComponent("XLockPickToolXAxis");
		bool flag = default(bool);
		flag = xLockPickToolXAxis.XisUNLOCKED;
		XLockPickToolYAxis xLockPickToolYAxis = null;
		xLockPickToolYAxis = (XLockPickToolYAxis)XLockPickToolY.GetComponent("XLockPickToolYAxis");
		bool flag2 = default(bool);
		flag2 = xLockPickToolYAxis.YisUNLOCKED;
		if (flag)
		{
			Debug.Log("X UNLOCKED");
			Xlight.SetActive(true);
		}
		else
		{
			Xlight.SetActive(false);
		}
		if (flag2)
		{
			Debug.Log("Y UNLOCKED");
			Ylight.SetActive(true);
		}
		else
		{
			Ylight.SetActive(false);
		}
		if (!flag || !flag2)
		{
			return;
		}
		Debug.Log("BOTH X AND Y UNLOCKED!!!");
		Xlight.SetActive(true);
		Xlight.SetActive(true);
		if (Input.GetMouseButtonDown(0))
		{
			if ((bool)XUnlockEffect)
			{
				XUnlockEffect.SetActive(true);
			}
			openDoorCutscene.SendMessage("Interact", SendMessageOptions.DontRequireReceiver);
		}
	}

	public virtual void Main()
	{
	}
}
