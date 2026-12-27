Shader "Custom/VertexBlend_Water" {
	Properties {
		_Color ("Color", Vector) = (0.5,0.5,0.5,1)
		_MainTex ("MainTex", 2D) = "white" {}
		_Normalmap ("Normalmap", 2D) = "bump" {}
		_Spec ("Spec", Float) = 0.7
		_Gloss ("Gloss", Float) = 8
		_Tessellation ("Tessellation", Float) = 5
		_Displacement ("Displacement", Range(0, 0.1)) = 0.1
		_WaterColor ("Water Color", Vector) = (0.5,0.5,0.5,1)
		_Normalwater ("Normal water", 2D) = "bump" {}
		_Mask ("Mask", 2D) = "white" {}
		_WaterSpeed ("Water Speed", Float) = 1
		_Cube ("Cube", Cube) = "_Skybox" {}
		_CubeStrength ("Cube Strength", Float) = 0.6
		_Height ("Height", Range(0, 0.1)) = 0.02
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
