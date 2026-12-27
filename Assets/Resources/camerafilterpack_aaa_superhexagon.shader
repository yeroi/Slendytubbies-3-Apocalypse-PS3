Shader "CameraFilterPack/AAA_Super_Hexagon" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_TimeX ("Time", Range(0, 1)) = 1
		_Distortion ("_Distortion", Range(0, 1)) = 0.3
		_ScreenResolution ("_ScreenResolution", Vector) = (0,0,0,0)
		_Value ("_Value", Range(0.2, 10)) = 1
		_HexaColor ("_HexaColor", Vector) = (1,1,1,1)
		_BorderSize ("_BorderSize", Range(-0.5, 0.5)) = 0
		_BorderColor ("_BorderColor", Vector) = (1,1,1,1)
		_SpotSize ("_SpotSize", Range(0, 1)) = 0.5
		_AlphaHexa ("_AlphaHexa", Range(0.2, 10)) = 1
		_PositionX ("_PositionX", Range(-0.5, 0.5)) = 0
		_PositionY ("_PositionY", Range(-0.5, 0.5)) = 0
		_Radius ("_Radius", Range(0, 1)) = 0.5
	}
	// Adaptación de previsualización para Unity 5.4. Conserva las propiedades importadas.
    SubShader {
        Cull Off ZWrite Off ZTest Always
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
                o.uv=i.uv;
                return o;
            }
            fixed4 frag(O i):SV_Target {
                return tex2D(_MainTex,i.uv);
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
