Shader "Shattercore/CRT"
{
    Properties
    {
        _Curvature ("Curvature", Range(0, 0.1)) = 0.025
        _ScanlineIntensity ("Scanline Intensity", Range(0, 0.5)) = 0.12
        _RGBSeparation ("RGB Separation", Range(0, 3)) = 0.5
        _Vignette ("Vignette", Range(0, 0.5)) = 0.12
        _Flicker ("Flicker", Range(0, 0.1)) = 0.01
        _Noise ("Noise", Range(0, 0.1)) = 0.015
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ShattercoreCRT"

            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _Curvature;
            float _ScanlineIntensity;
            float _RGBSeparation;
            float _Vignette;
            float _Flicker;
            float _Noise;

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.texcoord;
                float2 centered = uv - 0.5;

                float distanceFromCenter = dot(centered, centered);
                uv = centered * (1.0 + _Curvature * distanceFromCenter) + 0.5;

                if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0)
                {
                    return half4(0, 0, 0, 1);
                }

                float2 rgbOffset = float2(_RGBSeparation / _ScreenParams.x, 0);

                half red = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + rgbOffset).r;
                half green = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).g;
                half blue = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv - rgbOffset).b;

                half3 color = half3(red, green, blue);

                float scanline = sin(uv.y * _ScreenParams.y * 3.14159265);
                color *= 1.0 - scanline * _ScanlineIntensity;

                float2 vignetteUV = uv * (1.0 - uv);
                float vignette = vignetteUV.x * vignetteUV.y * 16.0;
                color *= lerp(1.0, saturate(vignette), _Vignette);

                float flicker = 1.0 - _Flicker * (0.5 + 0.5 * sin(_Time.y * 60.0));
                color *= flicker;

                float noise = Hash(floor(uv * _ScreenParams.xy) + floor(_Time.y * 30.0)) - 0.5;
                color += noise * _Noise;

                return half4(saturate(color), 1);
            }

            ENDHLSL
        }
    }
}
