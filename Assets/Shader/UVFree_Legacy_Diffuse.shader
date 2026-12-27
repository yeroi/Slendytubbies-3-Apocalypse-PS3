Shader "UVFree/Legacy/Diffuse" {
	Properties {
		[Toggle(_UVFREE_LOCAL)] _UVFreeLocal ("Use Local Space (instead of Global)", Float) = 0
		[Toggle(_UVFREE_VERTEX_COLOR)] _UVFreeVertexColor ("Use Vertex Color", Float) = 0
		[Toggle(_UVFREE_BUMPED)] _UVFreeBumped ("Use Normal Mapping", Float) = 1
		[Toggle(_UVFREE_RIM)] _UVFreeRim ("Use Rim Lighting", Float) = 0
		[Toggle(_EMISSION)] _Emission ("Use Emission", Float) = 0
		_TexPower ("Texture Power", Range(0, 20)) = 10
		_Color ("Tint", Vector) = (1,1,1,1)
		_MainTex ("Base Color (RGB) Gloss (A)", 2D) = "white" {}
		_VertexColorStrength ("Vertex Color Strength", Range(0, 1)) = 0
		_BumpScale ("Bump Scale", Range(-2, 2)) = 1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_RimMultiplier ("Rim Multiplier", Range(0, 8)) = 0
		_RimColor ("Rim Color (RGB) Strength (A)", Vector) = (1,1,1,1)
		_RimPower ("Rim Power", Range(0, 16)) = 5
		_EmissionMultiplier ("Emission Multiplier", Float) = 0
		_EmissionColor ("Emission Color", Vector) = (0,0,0,1)
		_EmissionMap ("Emission", 2D) = "white" {}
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
                return tex2D(_MainTex,i.uv) * _Color;
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
