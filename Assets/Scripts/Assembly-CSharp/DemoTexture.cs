using UnityEngine;
public sealed class DemoTexture : MonoBehaviour {
    public Texture m_Texture;
    public Color m_Color=Color.white;
    public Rect m_PixelInset;
    public Color color {get{return m_Color;} set{m_Color=value;}}
    public Rect pixelInset {get{return m_PixelInset;} set{m_PixelInset=value;}}
    void OnGUI() {
        if(!m_Texture || Event.current.type!=EventType.Repaint) return;
        var pos=transform.position; var size=transform.lossyScale;
        float w=Screen.width*size.x, h=Screen.height*size.y;
        var r=new Rect(pos.x*Screen.width-w/2+pixelInset.x,(1-pos.y)*Screen.height-h/2-pixelInset.y-pixelInset.height,w+pixelInset.width,h+pixelInset.height);
        Color old=GUI.color; int depth=GUI.depth;
        GUI.depth= -Mathf.RoundToInt(pos.z*100); GUI.color=color;
        GUI.DrawTexture(r,m_Texture); GUI.color=old; GUI.depth=depth;
    }
}
