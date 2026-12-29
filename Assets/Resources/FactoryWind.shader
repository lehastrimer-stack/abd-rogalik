Shader "Hidden/FactoryWind" {
    Properties { _MainTex ("Factory", 2D) = "white" {} }
    SubShader {
        Pass {
            Cull Off ZWrite Off ZTest Always
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Seconds;
            // Coordinates in the original artwork, measured from the top left.
            static const float2 size = float2(1672,941);
            float3 sampleField(float2 p) {
                return tex2D(_MainTex, float2(p.x/size.x, 1-p.y/size.y)).rgb;
            }

            // The narrow root of each plume rises faster than the trailing smoke.
            float plume(float2 p, float2 stack, float extent) {
                float2 d = p-stack;
                float x = max(0,d.x);
                float rise = 3.3*sqrt(x) + .11*x;
                float radius = 10 + min(80,.19*x);
                return smoothstep(0,16,-d.y) * smoothstep(-8,8,d.x)
                    * (1-smoothstep(extent*.75,extent,x))
                    * (1-smoothstep(radius,radius*1.65,abs(d.y+rise)));
            }

            float3 smoke(float2 p,float t) {
                float main = plume(p,float2(781,303),890);
                float mid = plume(p,float2(890,392),540);
                float low = plume(p,float2(933,415),215);
                float far = max(plume(p,float2(382,516),70),plume(p,float2(437,516),70));
                far = max(far,max(plume(p,float2(1268,506),90),plume(p,float2(1295,506),88)));
                float amount = max(max(main,mid),max(low,far*.52))*smoothstep(105,138,p.y);
                float phase = p.x*.036 - 2*t;
                float lift = 7+12*saturate(1-main+mid);
                float2 curl = float2(3*sin(phase+p.y*.08),5*sin(phase)+2*sin(p.x*.095-5*t));
                float2 travel = amount*float2(35,-lift);
                // Crossfade two staggered parcels so the smoke keeps travelling downwind.
                float a = frac(t/UNITY_PI + .13*sin(p.y*.03));
                float b = frac(a+.5);
                float2 q = p-amount*curl;
                float3 first = sampleField(q-travel*(a-.5));
                float3 second = sampleField(q-travel*(b-.5));
                return lerp(first,second,smoothstep(0,1,abs(2*a-1)));
            }

            float3 meadow(float2 p,float t) {
                float depth = smoothstep(601,865,p.y);
                float gust = sin(p.x*.016 + p.y*.025 - 2*t);
                float wind = .68*gust + .32*sin(p.x*.039 + p.y*.038 - 4*t);
                // Leave the two wheel tracks still. Nearby stalks bend more at the tips.
                float path = 236 + abs(p.y-674)*1.32;
                float grass = smoothstep(32+depth*94,74+depth*107,abs(p.x-path));
                float height = saturate((size.y-p.y)/207);
                float bend = (2+depth*18)*height*smoothstep(600,638,p.y)*grass;
                // The seed heads in the foreground catch the same gust as their stems.
                float wheat = (1-smoothstep(173,305,p.x))*smoothstep(675,757,p.y);
                wind = lerp(wind,.8*sin(p.x*.013-2*t)+.2*sin(p.x*.042-5*t),wheat);
                float sway = bend*(wind + .15*sin(.08*p.x + .042*p.y - 5*t));
                float3 c = sampleField(p-float2(sway,abs(sway)*.17));
                return c*(1+.11*wind*grass*smoothstep(604,641,p.y));
            }

            void beacon(inout float3 c,float2 p,float2 lamp,float phase) {
                float2 d = p-lamp;
                float flash = smoothstep(.08,.84,cos(phase));
                float core = exp2(-dot(d,d)*.032);
                float halo = exp2(-dot(d,d)*.004);
                c *= 1-.44*core*(1-flash);
                c += float3(1,.16,.08)*flash*(.5*core+.39*halo);
            }

            // Preserve the animated plume, wheat and station lights. Separate
            // the blue shadows from the warm bank of clouds along the horizon.
            float3 dusk(float3 c) {
                float warm = smoothstep(-.012,.23,c.r-.55*c.g-.23*c.b);
                float3 twilight = float3(.51*c.r+.10*c.g, .55*c.g+.46*c.b, .29*c.g+.55*c.b);
                float3 sunset = float3(1.08*c.r+.04*c.g, .47*c.g+.44*c.r+.065*c.b,
                    .19*c.r+.25*c.b+.26*c.g);
                float3 mapped = lerp(twilight,sunset,warm);
                return lerp(mapped,c,smoothstep(.57,.98,c.g)*.85);
            }

            float4 frag(v2f_img i) : SV_Target {
                float2 p = float2(i.uv.x,1-i.uv.y)*size;
                float t = _Seconds*(UNITY_PI/4);
                if(p.y>600) return float4(dusk(meadow(p,t)),1);
                float3 c = (p.y>95 && p.y<518 && p.x>370) ? smoke(p,t) : sampleField(p);
                if(p.y>260 && p.y<540) {
                    beacon(c,p,float2(781,306),4*t);
                    beacon(c,p,float2(890,395),4*t+2);
                    beacon(c,p,float2(933,418),4*t+4);
                    beacon(c,p,float2(643,411),5*t+.8);
                    beacon(c,p,float2(169,436),3*t+.4);
                    beacon(c,p,float2(1533,464),3*t+3);
                    beacon(c,p,float2(1234,492),5*t+1.9);
                }
                if(p.y>525 && p.y<589) {
                    float2 group = floor(p/float2(24,12));
                    float seed = dot(group,float2(5.37,7.83));
                    float light = smoothstep(.55,.95,c.r)*smoothstep(.32,.68,c.g);
                    c *= 1-.52*light*smoothstep(.72,.95,sin(seed))*smoothstep(.3,.9,sin(2*t+seed*3));
                }
                return float4(dusk(c),1);
            }
            ENDCG
        }
    }
}
