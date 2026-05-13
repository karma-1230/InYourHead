Shader "SLZ/Skybox/SLZ Cubemap" {
	Properties {
		_Tex ("Sky Texture", Cube) = "black" {}
		[HDR] _SkyColor ("Sky Color", Vector) = (1,1,1,1)
		_Rotation ("Rotation", Range(0, 360)) = 0
		[Toggle(USE_DIST_FOG)] _UseFog ("Apply Distance Fog", Float) = 0
		_FogDist ("Fog Max Distance (0 to camera far clip)", Range(0, 1)) = 1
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
}