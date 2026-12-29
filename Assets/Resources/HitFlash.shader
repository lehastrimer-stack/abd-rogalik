Shader "Hidden/HitFlash" {
    Properties { _MainTex ("Sprite", 2D) = "white" {} }
    SubShader {
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #include "UnityCG.cginc"
            #pragma vertex vert_img
            #pragma fragment flash
            sampler2D _MainTex;
            float _Impact;
            float4 flash(v2f_img i):SV_Target {
                float4 col=tex2D(_MainTex,i.uv);
                float3 hot=lerp(float3(1,.32,.13),float3(1,.98,.84),smoothstep(.44,.9,_Impact));
                return float4(lerp(col.rgb,hot,_Impact),col.a);
            }
            ENDCG
        }
    }
}
