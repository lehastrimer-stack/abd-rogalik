Shader "Hidden/Waystone" {
    Properties { _MainTex ("Plate", 2D) = "white" {} }
    SubShader {
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #include "UnityCG.cginc"
            #pragma vertex vert_img
            #pragma fragment frag
            sampler2D _MainTex;
            float _Charge;
            float4 frag(v2f_img i) : SV_Target {
                float4 c=tex2D(_MainTex,i.uv);
                float2 d=floor(i.uv*float2(40,26))+.5-float2(20,13);
                d.y*=1.6;
                float sector=floor(frac(atan2(-d.y,d.x)/6.2831853+.08333)*6);
                float lit=smoothstep(.04,.20,_Charge-sector*.12);
                if(c.g>c.r*1.1 && c.g>c.b*1.1)
                    c.rgb=lerp(float3(.13,.16,.19)+.13*c.g,c.rgb,lit);
                float ring=abs(length(d)-_Charge*26);
                c.rgb+=float3(.43,1,.6)*(1-smoothstep(0,4,ring))*sin(3.14159*_Charge);
                return c;
            }
            ENDCG
        }
    }
}
