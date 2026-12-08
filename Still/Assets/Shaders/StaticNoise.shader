// ゲームオーバー時の砂嵐（uGUIのRawImage / Image用）
// 白黒の粒に、1行おきの走査線と上から下へ流れる明るい帯を重ねる。乱数は座標とコマ番号から計算するのでテクスチャを使わない
Shader "Still/UI/StaticNoise"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _Resolution ("粒の数（横, 縦）", Vector) = (320, 180, 0, 0)
        _FrameRate ("粒が切り替わる回数／秒", Float) = 60
        _ScanlineDarkness ("走査線の暗さ", Range(0, 1)) = 0.65
        _BandHeight ("帯の高さ（画面比）", Range(0, 1)) = 0.1
        _BandSpeed ("帯が1秒に進む量（画面比）", Float) = 1
        _BandBrightness ("帯の明るさの倍率", Float) = 1.5

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            fixed4 _Color;
            float4 _Resolution;
            float _FrameRate;
            float _ScanlineDarkness;
            float _BandHeight;
            float _BandSpeed;
            float _BandBrightness;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.color = v.color * _Color;
                o.uv = v.uv;
                return o;
            }

            // sinを使うハッシュはGPUによって縞が出るので、整数演算のハッシュ（PCG）を使う
            uint Hash(uint3 v)
            {
                uint h = v.x * 747796405u + v.y * 2891336453u + v.z * 277803737u;
                h = ((h >> ((h >> 28u) + 4u)) ^ h) * 277803737u;
                return (h >> 22u) ^ h;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                uint2 cell = (uint2)floor(i.uv * _Resolution.xy);
                uint frame = (uint)floor(_Time.y * _FrameRate);
                float value = (Hash(uint3(cell, frame)) & 255u) / 255.0;

                float scale = (cell.y & 1u) == 0u ? 1.0 : _ScanlineDarkness;

                // UVのyは下が0なので、1から引いて上から下へ流す
                float band = frac(1.0 - i.uv.y - _Time.y * _BandSpeed);
                if (band < _BandHeight) scale *= _BandBrightness;

                value = saturate(value * scale);
                return fixed4(value, value, value, 1) * i.color;
            }
            ENDCG
        }
    }
}
