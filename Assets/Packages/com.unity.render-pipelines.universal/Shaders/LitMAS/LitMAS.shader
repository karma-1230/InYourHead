Shader "SLZ/LitMAS/LitMAS Standard" {
	Properties {
		_BaseMap ("Base Map", 2D) = "white" {}
		_BaseColor ("BaseColor", Vector) = (1,1,1,1)
		[ToggleUI] _Normals ("Normal Map enabled", Float) = 0
		[NoScaleOffset] [Normal] _BumpMap ("Normal map", 2D) = "bump" {}
		[NoScaleOffset] _MetallicGlossMap ("MAS", 2D) = "white" {}
		[Space(30)] [Header(Emissions)] [Space(10)] [ToggleUI] _Emission ("Emission Enable", Float) = 0
		[NoScaleOffset] _EmissionMap ("Emission Map", 2D) = "white" {}
		[HDR] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		_EmissionFalloff ("Emission Falloff", Float) = 1
		_BakedMutiplier ("Emission Baked Mutiplier", Float) = 1
		[Space(30)] [Header(Details)] [Space(10)] [Toggle(_DETAILS_ON)] _Details ("Details enabled", Float) = 0
		_DetailMap ("Detail Map", 2D) = "gray" {}
		[Space(30)] [Header(Screen Space Reflections)] [Space(10)] [Toggle(_NO_SSR)] _SSROff ("Disable SSR", Float) = 0
		[Header(This should be 0 for skinned meshes)] _SSRTemporalMul ("Temporal Accumulation Factor", Range(0, 2)) = 1
		[HideInInspector] _Surface ("Surface Type", Float) = 0
		[HideInInspector] _BlendSrc ("Blend Source", Float) = 1
		[HideInInspector] _BlendDst ("Blend Destination", Float) = 0
		[ToggleUI] [HideInInspector] _ZWrite ("ZWrite", Float) = 1
		[HideInInspector] _Cull ("Cull Side", Float) = 2
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
	//CustomEditor "UnityEditor.LitMASIMGUI"
}