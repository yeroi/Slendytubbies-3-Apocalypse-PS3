Shader "RIOT/Grass/GrassShader (Low)" {
	Properties {
		[Header(Textures)] _MainTex ("Fur Texture (RGB)", 2D) = "white" {}
		[NoScaleOffset] _DirtTex ("Dirt Texture (RGB)", 2D) = "white" {}
		[NoScaleOffset] _HeightMap ("Height Map (Gray) ", 2D) = "white" {}
		[Header(Grass Color Properties)] _GrassColor ("Grass Color", Vector) = (0.27,0.949,0.121,1)
		_GrassBrightness ("Grass Brightness", Range(0, 1)) = 0.15
		_HeightMapBrightness ("Height Map Brightness", Range(0, 1)) = 1
		_GrassTransparency ("Grass Transparency", Range(0, 1)) = 1
		[Header(Dirt Color Properties)] [Toggle] _EnableDirt ("Enable Dirt Layer", Float) = 0
		_DirtColor ("Dirt Color", Vector) = (1,1,1,1)
		_DirtBrightness ("Dirt Brightness", Range(0, 1)) = 0.25
		_DirtTransparency ("Dirt Transparency", Range(0, 1)) = 1
		[Header(Grass Properties)] _GrassLength ("Grass Length", Range(0, 1)) = 0.075
		_GrassStiff ("Grass Stiffness", Range(0, 1)) = 0.1
		_Gravity ("Gravity Direction", Vector) = (0,0.25,0,0)
		[Header(Depth Shadow Properties)] [Toggle] _Shadows ("Depth Shadows", Float) = 0
		_ShadowStrength ("Depth Shadow Strength", Range(0, 1)) = 0.5
		[Header(Randomized Wind Properties)] _WindSpeed ("Wind Speed", Range(0, 1)) = 0.245
		_WindStrength ("Wind Strength", Range(0, 1)) = 0.15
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
