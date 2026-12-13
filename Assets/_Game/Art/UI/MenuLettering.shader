Shader "UI/Menu Lettering"
{
    Properties { [PerRendererData] _MainTex ("Lettering", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;

            struct Vertex
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Vertex vert(appdata_full v)
            {
                Vertex o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.color = v.color;
                return o;
            }

            half4 frag(Vertex i) : SV_Target
            {
                half3 ink = tex2D(_MainTex, i.uv).rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    ink = LinearToGammaSpace(ink);
                #endif
                half coverage = smoothstep(0.19h, 0.77h, ink.g);
                return half4(i.color.rgb, i.color.a * coverage);
            }
            ENDCG
        }
    }
}
