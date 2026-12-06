Shader "Shattercore/Night Grade"
{
    Properties
    {
        _NightStrength ("Night Strength", Range(0, 1)) = 0.35
        _ShadowTint ("Blue Shadow Tint", Range(0, 1)) = 0.4
        _HighlightPreservation ("Highlight Preservation", Range(0, 1)) = 0.8
        _NightContrast ("Night Contrast", Range(0.8, 1.5)) = 1.06
        _AmbientLift ("Cyan Ambient Lift", Range(0, 0.15)) = 0.025
        _EdgeDarkening ("Edge Darkening", Range(0, 0.4)) = 0.10
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ShattercoreNightGrade"

            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _NightStrength;
            float _ShadowTint;
            float _HighlightPreservation;
            float _NightContrast;
            float _AmbientLift;
            float _EdgeDarkening;

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.texcoord;

                half3 color = SAMPLE_TEXTURE2D_X(
                    _BlitTexture,
                    sampler_LinearClamp,
                    uv
                ).rgb;

                float luminance = dot(color, float3(0.2126, 0.7152, 0.0722));

                float shadowMask = 1.0 - smoothstep(0.12, 0.65, luminance);
                float highlightMask = smoothstep(0.35, 0.85, luminance);

                half3 coolColor = color * half3(0.88, 0.98, 1.12);

                half3 shadowColor = lerp(
                    color,
                    coolColor + half3(0.003, 0.012, 0.025),
                    shadowMask * _ShadowTint
                );

                half3 gradedColor = lerp(
                    color,
                    shadowColor,
                    _NightStrength
                );

                gradedColor *= lerp(
                    1.0,
                    1.04,
                    _NightStrength
                );

                gradedColor = (gradedColor - 0.5) * _NightContrast + 0.5;

                gradedColor += half3(0.0, 0.012, 0.025)
                    * shadowMask * _AmbientLift * 10.0;

                gradedColor = lerp(
                    gradedColor,
                    color,
                    highlightMask * _HighlightPreservation * 0.15
                );

                float2 centeredUV = uv * 2.0 - 1.0;
                float edgeDistance = dot(centeredUV, centeredUV);

                float vignette = saturate(
                    1.0 - edgeDistance * _EdgeDarkening
                );

                gradedColor *= vignette;

                return half4(saturate(gradedColor), 1.0);
            }

            ENDHLSL
        }
    }
}
