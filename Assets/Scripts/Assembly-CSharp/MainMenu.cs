using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
	[Serializable]
	public class language
	{
		public string name;

		public Sprite icon;
	}

	public FadeScreen fadeScreen;

	public AudioSource music;

	public GameObject MenuItems;

	public GameObject continueButton;

	public Image languageButton;

	public GameObject zeoworksMessage;

	public List<language> languages;

	public GUISkin guiSkin;

	public Transform antiCheat;

	public string startingChapter = "DEMOLEVEL";

    bool showLanguageOptions, loading, queued;
    int langIndex;
    float repeat;
    public static bool ChooseAgain;

    void Awake()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        // Don't expose the demo's purchase UI, even on a previously saved profile.
        if (MenuItems) MenuItems.SetActive(false);
        if (zeoworksMessage) zeoworksMessage.SetActive(false);
        if (languageButton) languageButton.gameObject.SetActive(false);
        var splash = GetComponent<Splashes>();
        if (splash) {
            splash.enabled = false;
            if (splash.splashesContent) splash.splashesContent.SetActive(false);
        }
        int saved = PlayerPrefs.GetInt("Language",-1);
        showLanguageOptions = ChooseAgain || saved < 0 || saved >= languages.Count;
        ChooseAgain = false;
        langIndex = showLanguageOptions ? 0 : saved;
        if (saved >= 0 && saved < languages.Count) langIndex = saved;
        if (languages.Count == 0) { showLanguageOptions=false; PlayerPrefs.SetInt("Language",0); }
        queued = !showLanguageOptions;
    }

    void Start()
    {
        if (antiCheat && !GameObject.FindWithTag("AntiCheat"))
            DontDestroyOnLoad(((Transform)Instantiate(antiCheat,transform.position,transform.rotation)).gameObject);
    }

    void Update()
    {
        if (loading || ApocalypseLAN.Duo.PanelActive || Input.GetKeyDown(KeyCode.Joystick1Button6)
            || Input.GetKeyDown(KeyCode.F8)) return;
        if (queued) {
            queued=false;
            if (MenuItems) MenuItems.SetActive(true);
            return;
        }
        // Triggers also submit the focused menu button when the virtual cursor is off.
        if (!PadPointer.Active && PadPointer.TriggerDown()) {
            var es=UnityEngine.EventSystems.EventSystem.current;
            if (es && es.currentSelectedGameObject)
                UnityEngine.EventSystems.ExecuteEvents.Execute(es.currentSelectedGameObject,
                    new UnityEngine.EventSystems.BaseEventData(es),UnityEngine.EventSystems.ExecuteEvents.submitHandler);
        }
        if (!showLanguageOptions) return;
        float axis = ApocalypseLAN.PartidaLAN.MenuAxis(false);
        if (Mathf.Abs(axis) < .5f) repeat = 0;
        else if (Time.unscaledTime >= repeat) {
            langIndex=(langIndex+languages.Count+(axis<0?1:-1))%languages.Count;
            repeat=Time.unscaledTime+.26f;
        }
        if (Input.GetButtonDown("Submit") || Input.GetKeyDown(KeyCode.Joystick1Button7))
            SetLanguage(langIndex);
        else if (Input.GetButtonDown("Cancel")) {
            if (PlayerPrefs.HasKey("Language")) SetLanguage(langIndex);
            else QuitGame();
        }
    }

    public void StartNewGame()
    {
        if (loading) return;
        loading = true;
        queued = showLanguageOptions = false;
        PlayerPrefs.SetString("Chapter","DEMOLEVEL");
        if (MenuItems) MenuItems.SetActive(false);
        ApocalypseTransition.Load("Loading");
    }
    // Existing serialized buttons may still refer to these entry points.
    public void ContinueGame(){ StartNewGame(); }
    public void LoadChapter(string chapter){ StartNewGame(); }
    public void LoadCredits(){ StartNewGame(); }
    public void LanguageOptions(){ if (!loading) {
        queued=false; showLanguageOptions=true;
        if (MenuItems) MenuItems.SetActive(false);
    } }
    public void SetLanguage(int id)
    {
        if (id < 0 || id >= languages.Count || loading) return;
        PlayerPrefs.SetInt("Language", id);
        langIndex=id;
        showLanguageOptions=false;
        queued=true; // Never launch the next scene from OnGUI.
    }
    public void QuitGame(){ Application.Quit(); }

    void OnGUI()
    {
        if (ApocalypseLAN.Duo.PanelActive) return;
        if (loading || queued) {
            GUI.Box(new Rect(Screen.width/2-110,Screen.height/2-19,220,38),
                    langIndex==1?"Cargando...":"Loading...");
            return;
        }
        if (!showLanguageOptions) return;
        if (guiSkin) GUI.skin=guiSkin;
        int height = Screen.height / 15;
        for (int i=0; i<languages.Count; i++) {
            if (PadPointer.Button(new Rect(0,Screen.height-height*(languages.Count-i+1),Screen.width,height),
                    "<size="+(int)(height/1.5f)+">"+(i==langIndex?">  ":"")+languages[i].name+"</size>")) {
                SetLanguage(i);
                return;
            }
        }
        DS3Hints.Row(new Rect(0,Screen.height-height,Screen.width,height),"Dpad:Language|Cross:Play",16);
    }
}
