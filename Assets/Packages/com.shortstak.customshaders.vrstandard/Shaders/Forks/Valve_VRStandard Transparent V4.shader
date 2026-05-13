Shader "Valve/VRStandard Transparent" {
	Properties {
		[HideInInspector] _AlphaCutoff ("Alpha Cutoff ", Range(0, 1)) = 0.5
		[ASEBegin] _MainTex ("Main Tex", 2D) = "white" {}
		_Color ("Main Color", Vector) = (1,1,1,0)
		[SingleLineTexture] [NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		_BumpScale ("Normal Scale", Range(0, 1)) = 1
		_NormalToOcclusion ("Normal To Occlusion", Range(0, 1)) = 0
		[KeywordEnum(MAS,MetallicSmoothness,RMA,MASK,Alloy,ORM,MAES,MRA)] _MetallicType ("Metallic Type", Float) = 0
		[SingleLineTexture] [NoScaleOffset] _MetallicGlossMap ("Metallic Map", 2D) = "white" {}
		[HideInInspector] _Glossiness ("Smoothnes", Range(0, 1.5)) = 1
		_Metallic ("Metallic", Range(0, 2)) = 1
		_Specmod ("Smoothness Scale", Range(0, 2)) = 0
		[Header(Parallax)] [SingleLineTexture] [NoScaleOffset] _ParallaxMap ("Height Map", 2D) = "white" {}
		_Parallax ("Height Scale", Float) = 0
		[Header(Emission)] [SingleLineTexture] [NoScaleOffset] _EmissionMap ("Emission Map", 2D) = "white" {}
		_EmissionFalloff ("Emission Falloff", Float) = 0
		[HDR] _EmissionColor ("Emission Color", Vector) = (0,0,0,0)
		_BakedMutiplier ("Emission Baked Multiplier", Float) = 0
		[Toggle(_EMITALBEDO_ON)] _EmitAlbedo ("Emit Albedo", Float) = 0
		[Header(Occlusion)] [SingleLineTexture] [NoScaleOffset] _OcclusionMap ("Occlusion Map", 2D) = "white" {}
		[Toggle(_USEOCCLUSION_ON)] _UseOcclusion ("Use Occlusion", Float) = 0
		[Toggle(_USEDETAIL_ON)] _UseDetail ("Use Detail", Float) = 1
		[Header(Detail)] [SingleLineTexture] [NoScaleOffset] _DetailMask ("Detail Mask", 2D) = "white" {}
		_DetailAlbedoMap ("Detail Albedo X2", 2D) = "white" {}
		[SingleLineTexture] [NoScaleOffset] _DetailNormalMap ("Detail Normal", 2D) = "bump" {}
		_DetailNormalMapScale ("Detail Normal Scale", Float) = 1
		_OcclusionStrength ("_OcclusionStrength", Range(0, 1)) = 1
		[Space(20)] [Header(BRDF Lut)] [Space(10)] [Toggle(_BRDFMAP)] BRDFMAP ("Enable BRDF map", Float) = 0
		[SingleLineTexture] [NoScaleOffset] g_tBRDFMap ("BRDF map", 2D) = "white" {}
		[Header(Color Mask)] [SingleLineTexture] [NoScaleOffset] _ColorMask ("Color Tint", 2D) = "white" {}
		_ColorShift1 ("_ColorShift1", Vector) = (1,1,1,1)
		_ColorShift2 ("_ColorShift2", Vector) = (1,1,1,1)
		_ColorShift3 ("_ColorShift3", Vector) = (1,1,1,1)
		[Toggle(_VERTEXTINT_ON)] _VertexTint ("Vertex Tint", Float) = 0
		[Toggle(VERTEXILLUMINATION_ON)] VertexIllumination ("VertexIllumination", Float) = 0
		[Toggle(_VERTEXOCCLUSION_ON)] _VertexOcclusion ("Vertex Occlusion", Float) = 0
		[ASEEnd] [Toggle(_COLORSHIFT)] _UseColorMask ("Use ColorMask", Float) = 0
		[HideInInspector] _Cull ("cull", Float) = 2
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