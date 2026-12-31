using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;

[InitializeOnLoad]
public static class ApocalypsePlayTest {
    static double phaseTime,started;
    static int phase;
    static bool saved;
    static int oldLanguage;
    static ApocalypsePlayTest(){
        if(System.Environment.GetEnvironmentVariable("SL_TRANSITION_TEST")=="1")
            EditorApplication.update+=Tick;
    }
    public static void Run(){
        EditorSceneManager.OpenScene("Assets/CHAPTER 4/Scenes/Chap4Menu.unity");
        EditorApplication.isPlaying=true;
    }
    static void Finish(bool ok,string detail){
        if(saved){
            if(oldLanguage<0)PlayerPrefs.DeleteKey("Language");
            else PlayerPrefs.SetInt("Language",oldLanguage);
        }
        Debug.Log("[TransitionTest] "+(ok?"PASS ":"FAIL ")+detail);
        EditorApplication.Exit(ok?0:1);
    }
    static void Tick(){
        if(!EditorApplication.isPlaying)return;
        double now=EditorApplication.timeSinceStartup;
        if(started==0){started=phaseTime=now;return;}
        if(now-started>180){Finish(false,"timeout in "+SceneManager.GetActiveScene().name);return;}
        if(phase==0&&now-phaseTime>2){
            var menu=Object.FindObjectOfType<MainMenu>();
            if(!menu){Finish(false,"menu missing");return;}
            oldLanguage=PlayerPrefs.GetInt("Language",-1);saved=true;
            menu.SetLanguage(0);phase=1;phaseTime=now;
        }else if(phase==1&&now-phaseTime>1){
            Button chosen=null;
            foreach(var button in Object.FindObjectsOfType<Button>()){
                if(!button.IsActive()||!button.IsInteractable())continue;
                for(int i=0;i<button.onClick.GetPersistentEventCount();i++){
                    string method=button.onClick.GetPersistentMethodName(i);
                    if(method=="StartNewGame"||method=="LoadChapter"){chosen=button;break;}
                }
                if(chosen)break;
            }
            if(!chosen){Finish(false,"play button missing");return;}
            var rect=chosen.GetComponent<RectTransform>();
            var canvas=chosen.GetComponentInParent<Canvas>();
            Canvas.ForceUpdateCanvases();
            var point=RectTransformUtility.WorldToScreenPoint(canvas?canvas.worldCamera:null,rect.TransformPoint(rect.rect.center));
            if(!PadPointer.TestClick(point)){Finish(false,"raycast did not click "+chosen.name);return;}
            Debug.Log("[TransitionTest] clicked "+chosen.name);
            phase=2;phaseTime=now;
        }else if(phase==2&&SceneManager.GetActiveScene().name=="DEMOLEVEL"&&now-phaseTime>2){
            int cameras=0;
            foreach(var camera in Object.FindObjectsOfType<Camera>())if(camera.enabled&&camera.gameObject.activeInHierarchy)cameras++;
            Finish(cameras>0,"scene=DEMOLEVEL cameras="+cameras);
        }
    }
}
