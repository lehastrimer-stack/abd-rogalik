Shader "Hidden/YardNight" {
    Properties { _MainTex ("Yard", 2D) = "white" {} }
    SubShader {
        Cull Off ZWrite Off ZTest Always
        CGINCLUDE
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float2 _ActorCenter;
            float _Seconds;
            float _DoorOpen;

            float pool(float2 p, float2 center, float2 radius) {
                float2 d = (p-center)/radius;
                return exp2(-dot(d,d)*2);
            }

            float firelight() {
                return 1+.08*sin(4*_Seconds)+.05*sin(11*_Seconds);
            }

            float3 yardLight(float2 p, out float warm) {
                float porch = pool(p,float2(110,91),float2(35,51));
                float kitchen = pool(p,float2(279,53),float2(49,39));
                float sauna = pool(p,float2(311,131),float2(43,38));
                float coal = pool(p,float2(104,169),float2(41,32))*firelight()*.72;
                float windows = pool(p,float2(69,78),19)+pool(p,float2(150,78),19)
                              + pool(p,float2(371,139),21);
                warm = porch+kitchen+sauna+coal+windows*.7;
                float edge = pool(p,float2(238,131),float2(247,141));
                return float3(.125,.14,.245)+edge*float3(.32,.33,.38)+warm*float3(.71,.34,.09);
            }
        ENDCG

        Pass {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 3.0
            float4 frag(v2f_img i) : SV_Target {
                // Sample the courtyard on the same 480 x 270 grid as the character.
                float2 grid = float2(480,270);
                float2 uv = (floor(i.uv*grid)+.5)/grid;
                float2 p = float2(uv.x,1-uv.y)*grid;
                float3 src = tex2D(_MainTex,uv).rgb;
                float value = dot(src,float3(.3,.55,.15));
                float3 paint = floor(lerp(value.xxx,src,.72)*10+.5)/10;
                float warm;
                float3 light = yardLight(p,warm);
                float3 color = paint*light + float3(.018,.014,.032);
                color += warm*float3(.13,.043,.005)*(.4+value);

                float lamp = pool(p,float2(110,69),8)+pool(p,float2(280,41),9)
                           + pool(p,float2(314,118),8)+pool(p,float2(104,172),float2(16,6))*firelight()*.36;
                float ember = smoothstep(.82,1,src.r)*smoothstep(.24,.68,src.g);
                color += float3(1,.51,.12)*(lamp*.48+ember*saturate(warm)*.54);
                float doorX = p.x-318;
                if (doorX>=0 && doorX<5*_DoorOpen && p.y>114+doorX*.8 && p.y<133+doorX*1.8)
                    color = float3(.045,.024,.021);
                return float4(color,1);
            }
            ENDCG
        }
        Pass {
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment actor
            float4 actor(v2f_img i) : SV_Target {
                float4 sprite = tex2D(_MainTex,i.uv);
                float warm;
                sprite.rgb *= saturate(yardLight(_ActorCenter,warm));
                return sprite;
            }
            ENDCG
        }
    }
}
