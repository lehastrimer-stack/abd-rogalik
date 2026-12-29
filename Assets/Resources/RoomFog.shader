Shader "Hidden/RoomFog" {
    Properties { _MainTex ("Visibility", 2D) = "black" {} }
    SubShader {
        Cull Off ZWrite Off ZTest Always
        // A multiplicative colour grade before the fog. Keep cool shadows and
        // golden mids, with a neutral response around bright projectiles.
        // DstColor / SrcColor permits gains above 1 without a framebuffer copy.
        Pass {
            Blend DstColor SrcColor
            CGPROGRAM
            #include "UnityCG.cginc"
            #pragma vertex vert_img
            #pragma fragment grade
            sampler2D _LightField;
            float4 grade(v2f_img i) : SV_Target {
                float4 field=tex2D(_LightField,float2(i.uv.x,1-i.uv.y));
                float glow=max(field.r,max(field.g,field.b));
                float warm=saturate(.32*field.a+1.6*field.r-.7*field.b);
                float3 balance=lerp(float3(.955,1.025,1.01),float3(1.09,1.045,.953),warm);
                balance=lerp(balance,1,smoothstep(.35,.92,glow));
                float2 edge=i.uv*2-1;
                return float4(.5*balance*(1-.09*saturate(dot(edge,edge)-.48)),.5);
            }
            ENDCG
        }
        Pass {
            Blend One SrcAlpha
            CGPROGRAM
            #include "UnityCG.cginc"
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 3.0
            sampler2D _MainTex, _LightField;
            float4 _View, _Map, _Reveal, _Hero, _Travel;
            float _Seconds,_Ambient;
            // Integrate light through a shallow volume over the floor. Samples
            // along the tilted view ray are weighted by the local steam density.
            float3 scatterSteam(float2 p, float2 uv, float f) {
                float tau=0,transmit=1;
                float2 m=floor(p);
                float phase=dot(m,float2(.039,.032))-_Seconds*.77;
                float drift=sin(phase)+sin(.059*m.y+_Seconds*.61);
                [unroll] for(int j=0;j<6;j++) {
                    float z=(j-2.5)*2;
                    float2 offset=float2(z*.38,z)/_View.zw;
                    float a=tex2D(_LightField,saturate(uv+offset)).a;
                    float density=(.126+.019*drift+.024*sin(phase+.38*z));
                    tau+=transmit*a*density;
                    transmit*=1-.56*density*a;
                }
                // Sparse motes stay in world space while the camera pans.
                float2 q=m+float2(2*sin(_Seconds*.9+m.y*.03),floor(_Seconds*9));
                float2 tile=floor(q/18);
                float seed=frac(sin(dot(tile,float2(95.1,37.7)))*3871.25);
                float2 delta=abs(q-18*tile-floor(2+14*frac(seed*float2(4.79,11.35))));
                float fleck=step(max(delta.x,delta.y),.72)*step(.38,seed)*(.5+.5*sin(_Seconds*3+seed*25));
                return float3(1,.72,.36)*(.247*tau+fleck*f*.89);
            }
            float3 teleportLight(float2 p) {
                float t=_Travel.z;
                bool arrive=t>=_Travel.w;
                if(arrive) t-=_Travel.w;
                float2 d=floor(p-_Travel.xy)+.5;
                float r=length(d*float2(1,1.56));
                float3 color=0;
                if(arrive) {
                    float ring=abs(r-(8+43*t));
                    float pulse=(1-smoothstep(.15,.55,t));
                    color+=float3(.28,1,.42)*pulse*(exp2(-ring*ring*.18)+.58*exp2(-r*r*.002));
                }
                float phase=arrive?t-.32:t;
                float beam=smoothstep(.02,.26,phase)*(1-smoothstep(.29,.55,phase));
                float2 q=float2(abs(d.x),abs(d.y+32)-28);
                float dist=length(float2(q.x,max(0,q.y)));
                color+=float3(1,.52,.06)*beam*exp2(-dist*dist*.004);
                color+=float3(1,.96,.78)*(1-smoothstep(8*beam,8*beam+2,dist))*saturate(beam*6);
                float streak=frac(sin(floor(d.x*.5)*91.7)*4375.3);
                float y=frac(streak+phase*1.6);
                float sparks=step(.73,streak)*step(abs(d.x),22)*step(abs(d.y+70*y),2);
                return color+float3(1,.78,.28)*sparks*beam;
            }
            float4 frag(v2f_img i) : SV_Target {
                float2 p = _View.xy + float2(i.uv.x,1-i.uv.y)*_View.zw;
                float2 light = tex2D(_MainTex,(p+_Map.xy)*_Map.zw).rg;
                float radius = 24+_Reveal.z*640;
                float wave = 1-smoothstep(radius-76,radius,distance(p,_Reveal.xy));
                float amount = lerp(light.r,light.g,_Reveal.z>=1 ? 1 : wave);
                // Keep the hero legible at the dark end of a passage.
                float nearHero = 1-smoothstep(12,68,distance(p,_Hero.xy));
                amount = max(amount,.68*nearHero*saturate(light.g*5));
                float2 uv=float2(i.uv.x,1-i.uv.y);
                float4 field=tex2D(_LightField,uv);
                float3 glow = field.rgb;
                float peak = max(glow.r,max(glow.g,glow.b));
                float ambient = _Ambient + .22*nearHero;
                float3 emission=glow*.78+scatterSteam(p,uv,field.a);
                emission+=float3(.007,.012,.011)*(1-saturate(peak*2));
                if(_Travel.z>=0) emission+=teleportLight(p);
                // Continue the fog into the extra space on wide displays.
                // This background is independent of unexplored room geometry.
                float2 cell=floor(p*.25);
                float grain=frac(dot(cell,float2(.75487766,.56984029)));
                float mist=.5+.5*sin(cell.x*.097+sin(cell.y*.123))*cos(cell.y*.087);
                float3 dark=float3(.027,.043,.041)*(.68+.28*mist+.12*grain);
                return float4(lerp(dark,emission,amount),amount*min(1,ambient+peak*.65));
            }
            ENDCG
        }
    }
}
