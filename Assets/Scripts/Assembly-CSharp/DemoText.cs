using UnityEngine;
public sealed class DemoText : MonoBehaviour {
    public string m_Text;
    public Font m_Font;
    public int m_FontSize;
    public FontStyle m_FontStyle;
    public Color32 m_Color=new Color32(255,255,255,255);
    public TextAnchor m_Anchor;
    public Vector2 m_PixelOffset;
    public string text {get{return m_Text;}set{m_Text=value;}}
    void OnGUI(){
        if(Event.current.type!=EventType.Repaint) return;
        var pos=transform.position;
        var style=new GUIStyle(GUI.skin.label);
        if(m_Font) style.font=m_Font;
        style.fontSize=m_FontSize; style.fontStyle=m_FontStyle; style.normal.textColor=m_Color;
        style.alignment=m_Anchor;
        var size=style.CalcSize(new GUIContent(text))+Vector2.one*4;
        GUI.Label(new Rect(Screen.width*pos.x+m_PixelOffset.x-(int)m_Anchor%3*size.x/2,
            Screen.height*(1-pos.y)-m_PixelOffset.y-((int)m_Anchor/3)*size.y/2,size.x,size.y),text,style);
    }
}
