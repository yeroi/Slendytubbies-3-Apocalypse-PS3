Shader "Transparent/Bumped Diffuse Cull Off" {
	Properties {
		_Color ("Main Color", Vector) = (1,1,1,1)
		_MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
		_BumpMap ("Normalmap", 2D) = "bump" {}
	}
	// Adaptación de previsualización para Unity 5.4. Conserva las propiedades importadas.
    SubShader {
        Cull Back Blend SrcAlpha OneMinusSrcAlpha ZWrite Off
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            struct V { float4 v:POSITION; float2 uv:TEXCOORD0; };
            struct O { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            O vert(V i) {
                O o;
                o.pos=mul(UNITY_MATRIX_MVP,i.v);
                o.uv=TRANSFORM_TEX(i.uv,_MainTex);
                return o;
            }
            fixed4 frag(O i):SV_Target {
                return tex2D(_MainTex,i.uv) * _Color;
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
