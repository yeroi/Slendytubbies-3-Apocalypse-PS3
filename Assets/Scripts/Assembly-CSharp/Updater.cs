using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Updater : MonoBehaviour
{
	public string currentVersion = "1.0";

	public int versionID;

	public string[] versions;

	public bool isUpdated;

	public bool checking;

	public Text versionText;

	public GameObject updateNowObj;

    // This build always includes the playable demo. No remote purchase prompt.
    public void Awake()
    {
        checking=false;
        if (updateNowObj) updateNowObj.SetActive(false);
        if (versionText) versionText.text=currentVersion;
    }

    public void UpdateNow()
    {
        if (updateNowObj) updateNowObj.SetActive(false);
    }
}
