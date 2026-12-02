Shader "Squishy/Vertex Bounce"
{
    Properties
    {
        [MainTexture] _BaseMap ("Texture", 2D) = "white" {}
        [MainColor] _BaseColor ("Color", Color) = (1, 1, 1, 1)
        _MaxDisplacement ("Maximum Bounce Displacement", Float) = 2.5
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        ZTest LEqual

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            float4 _BaseColor;
            float _MaxDisplacement;
        CBUFFER_END

        float4 _ImpactPoints[4];
        float4 _ImpactParams[4];
        float4 _ImpactNormals[4];

        struct Attributes
        {
            float4 positionOS : POSITION;
            float2 uv : TEXCOORD0;
            float4 deformationData : COLOR;
        };

        struct Varyings
        {
            float4 positionHCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            float4 color : COLOR;
        };

        Varyings Vertex(Attributes input)
        {
            Varyings output;
            float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
            float3 inwardNormalWS = TransformObjectToWorldNormal(
                float3(input.deformationData.rg * 2.0 - 1.0, 0.0));
            float displacement = 0.0;

            [unroll]
            for (int i = 0; i < 4; i++)
            {
                float4 impact = _ImpactPoints[i];
                float4 parameters = _ImpactParams[i];
                float4 impactNormal = _ImpactNormals[i];
                if (parameters.w < 0.5 || impact.w <= 0.0 || impactNormal.w < 0.5 ||
                    parameters.y >= parameters.z)
                    continue;

                float3 difference = positionWS - impact.xyz;
                float distanceSquared = dot(difference, difference);
                float radiusSquared = impact.w * impact.w;
                float orientationWeight = saturate(dot(inwardNormalWS, impactNormal.xyz));
                float weight = orientationWeight *
                    exp(-distanceSquared / max(2.0 * radiusSquared, 0.0001));
                float time = saturate(parameters.y / max(parameters.z, 0.0001));
                float envelope = exp(-4.5 * time) * cos(7.5 * time);
                displacement += parameters.x * weight * envelope;
            }

            displacement = clamp(displacement, -_MaxDisplacement, _MaxDisplacement);
            positionWS += inwardNormalWS * displacement * input.deformationData.b;
            output.positionHCS = TransformWorldToHClip(positionWS);
            output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
            output.color = _BaseColor;
            return output;
        }

        half4 Fragment(Varyings input) : SV_Target
        {
            return SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv) * input.color;
        }
        ENDHLSL

        Pass
        {
            Name "Universal2D"
            Tags { "LightMode" = "Universal2D" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            ENDHLSL
        }

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            ENDHLSL
        }
    }
}
