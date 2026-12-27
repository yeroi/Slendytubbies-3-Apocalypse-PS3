Shader "FurFX/3.0/FurFX 20 Layer" {
	Properties {
		_Color ("Color (RGB)", Vector) = (1,1,1,1)
		_SpecColor ("Specular Material Color (RGB)", Vector) = (1,1,1,1)
		_BonusAmbient ("Bonus Ambient", Vector) = (0,0,0,1)
		_Shininess ("Shininess", Range(0.01, 10)) = 8
		_Gloss ("Gloss", Range(0, 3)) = 1
		_RimColor ("Rim Color", Vector) = (0,0,0,0)
		_RimPower ("Rim Power", Range(0.5, 8)) = 4
		_FurLength ("Fur Length", Range(0.0002, 0.2)) = 0.05
		_MainTex ("Base (RGB) Mask(A)", 2D) = "white" {}
		_BumpMap ("Normalmap", 2D) = "bump" {}
		_NoiseTex ("Noise (RGB)", 2D) = "white" {}
		_Cube ("Reflection Map", Cube) = "" {}
		_ReflColor ("Reflection Color (RGB)", Vector) = (1,1,1,1)
		_Reflection ("Reflection Power", Range(0, 1)) = 0
		_ReflMinLevel ("Reflection Minimal Length", Range(0, 1)) = 0
		_Cutoff ("Alpha Cutoff", Range(0, 0.5)) = 0.2
		_HairHardness ("Fur Hardness", Range(0.1, 1)) = 1
		_HairThinness ("Fur Thinness", Range(0.01, 5)) = 2
		_HairShading ("Fur Shading", Range(0, 0.5)) = 0.25
		_HairColoring ("Fur Coloring", Range(0, 1)) = 0.1
		_SkinAlpha ("Mask Alpha Factor", Range(0, 1)) = 0.5
		_ForceGlobal ("Force Global", Vector) = (0,0,0,0)
		_ForceLocal ("Force Local", Vector) = (0,0,0,0)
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
