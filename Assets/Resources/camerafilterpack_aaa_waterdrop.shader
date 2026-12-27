Shader "CameraFilterPack/AAA_WaterDrop" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_MainTex2 ("Base (RGB)", 2D) = "white" {}
		_TimeX ("Time", Range(0, 1)) = 1
		_SizeX ("SizeX", Range(0, 1)) = 1
		_SizeY ("SizeY", Range(0, 1)) = 1
		_Speed ("Speed", Range(0, 10)) = 1
		_Distortion ("_Distortion", Range(0, 1)) = 0.87
		_ScreenResolution ("_ScreenResolution", Vector) = (0,0,0,0)
	}
	// Adaptación de previsualización para Unity 5.4. Conserva las propiedades importadas.
    SubShader {
        Cull Off Blend SrcAlpha OneMinusSrcAlpha ZWrite Off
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
