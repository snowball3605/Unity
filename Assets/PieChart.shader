Shader "Custom/PieChart"
{
    Properties
    {
        _Color0 ("Color 0", Color) = (1,0,0,1)
        _Color1 ("Color 1", Color) = (0,1,0,1)
        _Color2 ("Color 2", Color) = (0,0,1,1)
        _Color3 ("Color 3", Color) = (1,1,0,1)

        // 每個扇形的結束角度（0~1，代表 0~360度）
        _End0 ("End 0", Float) = 0.25
        _End1 ("End 1", Float) = 0.50
        _End2 ("End 2", Float) = 0.75
        _End3 ("End 3", Float) = 1.00

        _MainTex ("Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };
            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            fixed4 _Color0, _Color1, _Color2, _Color3;
            float _End0, _End1, _End2, _End3;
            sampler2D _MainTex;

            v2f vert(appdata v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // 將 uv 轉換為圓形座標
                float2 uv = i.uv - 0.5; // 中心為原點
                float dist = length(uv);

                // 超出圓形範圍則透明
                if (dist > 0.5) return fixed4(0,0,0,0);

                // 計算角度（0~1）
                float angle = atan2(uv.y, uv.x) / (2.0 * 3.14159265);
                if (angle < 0) angle += 1.0;

                // 根據角度決定顏色
                fixed4 col;
                if      (angle < _End0) col = _Color0;
                else if (angle < _End1) col = _Color1;
                else if (angle < _End2) col = _Color2;
                else                    col = _Color3;

                return col;
            }
            ENDCG
        }
    }
}