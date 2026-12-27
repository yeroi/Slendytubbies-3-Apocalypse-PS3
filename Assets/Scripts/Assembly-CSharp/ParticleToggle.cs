using UnityEngine;
public class ParticleToggle : MonoBehaviour {
    public ParticleSystem[] epeList;
    void OnEnable() { Set(true); }
    void OnDisable() { Set(false); }
    void Set(bool active) {
        if(epeList == null || epeList.Length == 0) epeList = GetComponentsInChildren<ParticleSystem>(true);
        foreach(var ps in epeList) if(ps) { var emission=ps.emission; emission.enabled=active; }
    }
}
