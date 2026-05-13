Shader "Valve/VR Holographic Wall" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff ("Alpha Cutoff ", Range(0, 1)) = 0.5
		[ASEBegin] [Header(Holographic Wall)] _Pos ("Pos", Vector) = (0,0,0,0)
		_Pos2 ("Pos2", Vector) = (0,0,0,0)
		_Boxscale ("Box scale", Vector) = (0,0,0,0)
		_FresnelBlur ("FresnelBlur", Range(0, 10)) = 0
		[HDR] _ScreenColor ("ScreenColor", Vector) = (0.6509434,0.6509434,0.6509434,0)
		_CubeBG ("CubeBG", Cube) = "black" {}
		_BakedMultiplier ("Baked Emission Multiplier", Float) = 0
		_Cutoff ("Alpha Clipping", Range(0, 1)) = 0.5
		_MainTex ("Main Tex", 2D) = "white" {}
		_Color ("Main Color", Vector) = (1,1,1,0)
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_EmissionMask ("Emission Mask", 2D) = "white" {}
		_BumpScale ("Normal Scale", Range(0, 1)) = 1
		[KeywordEnum(MAS,MetallicSmoothness,RMA,MASK)] _MetallicType ("Metallic Type", Float) = 0
		_MetallicGlossMap ("Metallic Map", 2D) = "white" {}
		_Metallic ("Metallic", Range(0, 1)) = 1
		_Glossiness ("Smoothnes", Range(0, 1.5)) = 1
		[Header(Parallax)] _ParallaxMap ("Height Map", 2D) = "white" {}
		_Parallax ("Height Scale", Float) = 0
		[Header(Occlusion)] _OcclusionMap ("Occlusion Map", 2D) = "white" {}
		[Toggle(_USEOCCLUSION_ON)] _UseOcclusion ("Use Occlusion", Float) = 0
		[Toggle(_HMMMDETAIL_ON)] _hmmmdetail ("hmmm detail?", Float) = 1
		[Header(Detail)] [NoScaleOffset] _DetailMask ("Detail Mask", 2D) = "white" {}
		_DetailAlbedoMap ("Detail Albedo X2", 2D) = "white" {}
		[NoScaleOffset] _DetailNormalMap ("Detail Normal", 2D) = "bump" {}
		_DetailNormalMapScale ("Detail Normal Scale", Float) = 1
		_OcclusionStrength ("_OcclusionStrength", Range(0, 1)) = 1
		[Space(20)] [Header(BRDF Lut)] [Space(10)] [Toggle(_BRDFMAP)] BRDFMAP ("Enable BRDF map", Float) = 0
		[SingleLineTexture] [NoScaleOffset] g_tBRDFMap ("BRDF map", 2D) = "white" {}
		[Header(Color Mask)] [NoScaleOffset] _ColorMask ("Color Tint", 2D) = "white" {}
		_ColorShift1 ("_ColorShift1", Vector) = (1,1,1,1)
		_ColorShift2 ("_ColorShift2", Vector) = (1,1,1,1)
		_ColorShift3 ("_ColorShift3", Vector) = (1,1,1,1)
		_ColorShift4 ("_ColorShift4", Vector) = (1,1,1,1)
		[Toggle(_VERTEXTINT_ON)] _VertexTint ("Vertex Tint", Float) = 0
		[Toggle(VERTEXILLUMINATION_ON)] VertexIllumination ("VertexIllumination", Float) = 0
		[Toggle(_VERTEXOCCLUSION_ON)] _VertexOcclusion ("Vertex Occlusion", Float) = 0
		[ASEEnd] [Toggle(_USECOLORMASK_ON)] _UseColorMask ("Use ColorMask", Float) = 0
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[Space(30)] [Header(Screen Space Reflections)] [Space(10)] [Toggle(_NO_SSR)] _SSROff ("Disable SSR", Float) = 0
		[Header(This should be 0 for skinned meshes)] _SSRTemporalMul ("Temporal Accumulation Factor", Range(0, 2)) = 1
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;
			float4 _MainTex_ST;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct Vertex_Stage_Output
			{
				float2 uv : TEXCOORD0;
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.uv = (input.uv.xy * _MainTex_ST.xy) + _MainTex_ST.zw;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			float4 _Color;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				return _MainTex.Sample(sampler_MainTex, input.uv.xy) * _Color;
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/InternalErrorShader"
	//CustomEditor "UnityEditor.ShaderGraphLitGUI"
}