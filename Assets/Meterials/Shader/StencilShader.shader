Shader "Custom/Outline/Stencil"
{
    Properties
    {
        _OutlineColor ("Outline Color", Color) = (1,1,1,1) // 描边颜色
        _OutlineWidth ("Outline Width", Float) = 0.02 // 描边宽度
        _OutlineBrightness ("Outline Brightness", Float) = 1.0 // 描边亮度
    }
    SubShader
    {
        Tags { "Queue" = "Overlay" "RenderType" = "Opaque" }
        Cull Front
        ZWrite On
        ColorMask RGB
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "OutlineOnly"
            Cull Front
            ZWrite On

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            float _OutlineWidth;
            float4 _OutlineColor;
            float _OutlineBrightness;

            v2f vert (appdata v)
            {
                v2f o;
                // 根据法线扩展顶点，创建边框
                float3 norm = normalize(v.normal) * _OutlineWidth;
                v.vertex.xyz += norm;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 通过亮度属性调整描边颜色
                fixed4 color = _OutlineColor * _OutlineBrightness;
                return color;
            }
            ENDCG
        }
    }
    FallBack Off
}