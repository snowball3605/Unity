Shader "Custom/UIBlur"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BlurSize ("Blur Size", Range(0, 10)) = 1.0
        
        // ✅ 這幾行是 UI Shader 必須加的
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }

        // ✅ UI 必要的 Stencil 設定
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
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"  // ✅ 加這行

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;  // ✅ 加這行
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;  // ✅ 加這行
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _BlurSize;

            v2f vert (appdata v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;  // ✅ 加這行
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 texel = _MainTex_TexelSize.xy * _BlurSize;
                fixed4 col = fixed4(0,0,0,0);

                col += tex2D(_MainTex, i.uv + float2(-texel.x, -texel.y)) * 0.0625;
                col += tex2D(_MainTex, i.uv + float2(0,        -texel.y)) * 0.125;
                col += tex2D(_MainTex, i.uv + float2( texel.x, -texel.y)) * 0.0625;
                col += tex2D(_MainTex, i.uv + float2(-texel.x,  0      )) * 0.125;
                col += tex2D(_MainTex, i.uv + float2(0,         0      )) * 0.25;
                col += tex2D(_MainTex, i.uv + float2( texel.x,  0      )) * 0.125;
                col += tex2D(_MainTex, i.uv + float2(-texel.x,  texel.y)) * 0.0625;
                col += tex2D(_MainTex, i.uv + float2(0,         texel.y)) * 0.125;
                col += tex2D(_MainTex, i.uv + float2( texel.x,  texel.y)) * 0.0625;

                col *= i.color;  // ✅ 乘上 UI vertex color
                return col;
            }
            ENDCG
        }
    }
}
