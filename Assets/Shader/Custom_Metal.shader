Shader "Custom/Metal" {
	Properties {
		_MainTex ("MainTex", 2D) = "white" {}
		_Cubemap ("Cubemap", Cube) = "_Skybox" {}
		_BumpMap ("BumpMap", 2D) = "bump" {}
		_Specular ("Specular", Float) = 0.8
		_Gloss ("Gloss", Float) = 8
		_Fresnel ("Fresnel", Range(0.1, 5)) = 0.1
		_CubeBlur ("Cube Blur", Range(0, 7)) = 0
		_CubeStrength ("Cube Strength", Float) = 1.5
	}
	// Adaptación de previsualización para Unity 5.4. Conserva las propiedades importadas.
    SubShader {
        Cull Back 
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
                return tex2D(_MainTex,i.uv);
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
