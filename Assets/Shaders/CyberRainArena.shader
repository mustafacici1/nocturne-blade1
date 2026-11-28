Shader "Nocturne/CyberRainArena"
{
    Properties
    {
        _ArenaHalfW ("Arena Half Width", Float) = 21.5
        _ArenaHalfH ("Arena Half Height", Float) = 12.5
        _DragonMode ("Dragon Silhouette Mode", Float) = 0.0
        _BossDarkness ("Boss 1v1 Arena Darkness", Float) = 0.0
        _Atmosphere ("Kill Escalation Atmosphere", Float) = 0.0
        _Lightning ("Storm Lightning", Float) = 0.0
        _PlayerPos ("Player Pos", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Opaque" }
        Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _ArenaHalfW;
            float _ArenaHalfH;
            float _DragonMode;
            float _BossDarkness;
            float _Atmosphere;
            float _Lightning;
            float4 _PlayerPos;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float2 world : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.world = mul(unity_ObjectToWorld, v.vertex).xy;
                return o;
            }

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float vnoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = hash21(i);
                float b = hash21(i + float2(1.0, 0.0));
                float c = hash21(i + float2(0.0, 1.0));
                float d = hash21(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 w = floor(i.world * 24.0) / 24.0;
                float t = _Time.y;

                if (_DragonMode > 0.01)
                {
                    float grad = saturate((w.y + 13.0) / 26.0);
                    float3 crimson = lerp(float3(0.05, 0.01, 0.08), float3(0.58, 0.06, 0.32), grad);
                    return fixed4(crimson * (0.90 + 0.10 * sin(w.y * 18.0)), 1.0);
                }

                float hw = _ArenaHalfW;
                float hh = _ArenaHalfH;
                float ax = abs(w.x);
                float ay = abs(w.y);

                bool inNorthSouthRoad = (ax < 3.9);
                bool inWestEastRoad = (ay < 3.2);
                bool insidePlaza = (ax <= hw && ay <= hh);
                bool isOpenStreet = insidePlaza || inNorthSouthRoad || inWestEastRoad;

                bool northWallFace = (!inNorthSouthRoad && ax <= hw + 1.8 && w.y > hh && w.y <= hh + 2.45);
                bool cornerSidewalk = (!isOpenStreet && !northWallFace && ax <= hw + 3.0 && ay <= hh + 3.0);

                // Rain-soaked Paris 2121 Cyber-Cobblestones
                float2 cobbleUv = float2(w.x * 1.15, w.y * 1.75);
                float rowId = floor(cobbleUv.y);
                cobbleUv.x += fmod(abs(rowId), 2.0) * 0.5;
                float2 tc = frac(cobbleUv);
                float grout = (tc.x < 0.075 || tc.y < 0.095) ? 0.0 : 1.0;
                float stoneVar = hash21(floor(cobbleUv)) * 0.020;

                float3 duskBase = lerp(float3(0.012, 0.010, 0.024), float3(0.032, 0.009, 0.026), _Atmosphere);
                float3 roadDark = lerp(float3(0.008, 0.008, 0.018), float3(0.024, 0.007, 0.020), _Atmosphere) + stoneVar * 0.45;
                float3 cobbleCol = (duskBase + stoneVar * 0.7) * (0.82 + 0.18 * grout);
                float3 roadCol = (inNorthSouthRoad || inWestEastRoad) ? lerp(roadDark, cobbleCol, 0.45) : cobbleCol;

                // Subtle Midnight Glowing Cyber-Circuit Lines along the boulevard (low-key, ZERO white blowout!)
                float railOuter = smoothstep(0.07, 0.015, abs(abs(w.y) - 1.55));
                float pulseWave = 0.55 + 0.45 * sin(w.x * 0.65 - t * 2.8);
                float3 circuitCol = lerp(float3(0.46, 0.10, 0.82), float3(0.03, 0.68, 0.34), saturate(0.5 + sin(w.x * 0.18) * 0.5));
                roadCol += circuitCol * railOuter * 0.24 * pulseWave;

                // Subtle dashed boulevard center lane divider
                float laneH = (abs(w.y) < 0.08 && frac(w.x * 0.28) < 0.48 && ax > 4.6) ? 1.0 : 0.0;
                roadCol += float3(0.18, 0.12, 0.32) * laneH * 0.32;

                // Subtle Midnight Holographic Crosswalks
                float cwNorthSouth = (ax < 3.4 && abs(ay - (hh - 0.65)) < 0.72 && frac(w.x * 1.15) < 0.48) ? 1.0 : 0.0;
                float cwWestEast = (ay < 2.7 && abs(ax - (hw - 0.65)) < 0.72 && frac(w.y * 1.15) < 0.48) ? 1.0 : 0.0;
                roadCol = lerp(roadCol, float3(0.08, 0.07, 0.15) + float3(0.02, 0.20, 0.14) * 0.35, max(cwNorthSouth, cwWestEast) * 0.45);

                // Midnight Place de l'Etoile Hex-Cyber Ring in the center intersection
                float2 mp = float2(w.x, w.y * 1.28);
                float mr = length(mp);
                float hexD = max(abs(mp.x) * 0.866 + abs(mp.y) * 0.5, abs(mp.y));
                float ringOuter = smoothstep(0.10, 0.0, abs(mr - 4.0));
                float hexEdge = smoothstep(0.10, 0.0, abs(hexD - 2.55));
                float spokes = smoothstep(0.06, 0.0, abs(sin(atan2(mp.y, mp.x) * 3.0))) * step(1.2, mr) * step(mr, 3.9);
                float3 ringCol = lerp(float3(0.52, 0.14, 0.88), float3(0.04, 0.72, 0.38), saturate(0.5 + sin(t * 1.4 + mr) * 0.5));
                ringCol = lerp(ringCol, float3(0.75, 0.08, 0.22), _BossDarkness);
                roadCol += ringCol * (ringOuter * 0.30 + hexEdge * 0.28 + spokes * 0.12);

                // Dark Midnight Wet Rain Puddles reflecting rich deep purple & emerald
                float pNoise = vnoise(w * 0.21 + float2(1.7, 3.1));
                float puddle = smoothstep(0.54, 0.67, pNoise);
                float pRim = smoothstep(0.50, 0.56, pNoise) * (1.0 - puddle);
                float ripple = sin(length(frac(w * 0.45) - 0.5) * 30.0 - t * 6.0) * 0.5 + 0.5;
                float3 neonRefl = lerp(float3(0.48, 0.10, 0.82), float3(0.03, 0.66, 0.34), saturate(0.5 + sin(w.x * 0.22 + w.y * 0.18) * 0.5));
                neonRefl = lerp(neonRefl, float3(0.68, 0.10, 0.28), _Atmosphere * 0.45);
                roadCol = lerp(roadCol, float3(0.006, 0.006, 0.015) + neonRefl * (0.20 + ripple * 0.05), puddle * 0.82);
                roadCol += float3(0.06, 0.22, 0.18) * pRim * 0.18;

                // MOODY MIDNIGHT PURPLE & NEON GREEN STREET POOLS (Deep night feel — ZERO harsh white!)
                float3 neonPools = float3(0, 0, 0);
                float fA = 0.90 + 0.10 * sin(t * 2.4 + w.x * 0.3);
                float fB = 0.90 + 0.10 * sin(t * 3.0 + w.y * 0.35);

                float3 cyberPurple = lerp(float3(0.52, 0.12, 0.86), float3(0.74, 0.10, 0.36), _Atmosphere * 0.45);
                float3 neonGreen   = lerp(float3(0.04, 0.72, 0.34), float3(0.14, 0.68, 0.28), _Atmosphere * 0.35);
                float3 deepViolet  = float3(0.36, 0.09, 0.74);
                float3 cyberMint   = float3(0.03, 0.60, 0.46);

                float dNW = length(float2((w.x + 22.0) * 0.65, (w.y - (hh - 0.9)) * 1.15));
                float dN1 = length(float2((w.x +  7.5) * 0.70, (w.y - (hh - 0.9)) * 1.15));
                float dN2 = length(float2((w.x -  7.5) * 0.70, (w.y - (hh - 0.9)) * 1.15));
                float dNE = length(float2((w.x - 22.0) * 0.65, (w.y - (hh - 0.9)) * 1.15));

                float dSW = length(float2((w.x + 22.0) * 0.65, (w.y + (hh - 0.9)) * 1.15));
                float dS1 = length(float2((w.x +  7.5) * 0.70, (w.y + (hh - 0.9)) * 1.15));
                float dS2 = length(float2((w.x -  7.5) * 0.70, (w.y + (hh - 0.9)) * 1.15));
                float dSE = length(float2((w.x - 22.0) * 0.65, (w.y + (hh - 0.9)) * 1.15));

                float dM1 = length(float2((w.x + 14.0) * 0.85, (w.y - 2.6) * 1.20));
                float dM2 = length(float2((w.x - 14.0) * 0.85, (w.y - 2.6) * 1.20));
                float dM3 = length(float2((w.x + 14.0) * 0.85, (w.y + 2.6) * 1.20));
                float dM4 = length(float2((w.x - 14.0) * 0.85, (w.y + 2.6) * 1.20));

                neonPools += cyberPurple * exp(-dNW * 0.24) * 0.19 * fA;
                neonPools += neonGreen   * exp(-dN1 * 0.25) * 0.18 * fB;
                neonPools += cyberPurple * exp(-dN2 * 0.25) * 0.19 * fA;
                neonPools += neonGreen   * exp(-dNE * 0.24) * 0.18 * fB;

                neonPools += neonGreen   * exp(-dSW * 0.24) * 0.17 * fB;
                neonPools += deepViolet  * exp(-dS1 * 0.25) * 0.17 * fA;
                neonPools += cyberMint   * exp(-dS2 * 0.25) * 0.17 * fB;
                neonPools += cyberPurple * exp(-dSE * 0.24) * 0.18 * fA;

                neonPools += deepViolet  * exp(-dM1 * 0.34) * 0.12 * fA;
                neonPools += neonGreen   * exp(-dM2 * 0.34) * 0.11 * fB;
                neonPools += cyberMint   * exp(-dM3 * 0.34) * 0.11 * fB;
                neonPools += cyberPurple * exp(-dM4 * 0.34) * 0.12 * fA;

                roadCol += neonPools * (1.0 - _BossDarkness * 0.55);

                // Fade outgoing side-streets into glowing violet-emerald night mist
                float outsideFade = saturate(max((ax - hw) / 6.8, (ay - hh) / 5.8));
                float3 alleyMist = float3(0.032, 0.015, 0.058);
                roadCol = lerp(roadCol, alleyMist, outsideFade * 0.80);

                if (!inNorthSouthRoad)
                {
                    float wallShadow = smoothstep(hh - 2.2, hh, w.y);
                    roadCol *= (1.0 - wallShadow * 0.42);
                }

                if (_BossDarkness > 0.01)
                {
                    float duelFade = lerp(1.0, 0.30, _BossDarkness);
                    float bossSpotlight = exp(-length(float2(w.x * 0.72, w.y * 1.05)) * 0.08);
                    roadCol *= lerp(duelFade, 0.90, bossSpotlight * 0.65);
                    roadCol += float3(0.32, 0.04, 0.26) * _BossDarkness * (1.0 - bossSpotlight) * 0.45;
                }

                float3 col;
                if (isOpenStreet)
                {
                    col = roadCol;
                    // Futuristic glowing Purple & Neon Green curb LED strips!
                    if (insidePlaza && !inNorthSouthRoad && abs(ay - hh) < 0.26)
                    {
                        float3 curb = lerp(cyberPurple, neonGreen, saturate(0.5 + sin(w.x * 0.42) * 0.5));
                        col += lerp(curb, float3(0.88, 0.10, 0.28), _BossDarkness) * 0.58;
                    }
                    if (insidePlaza && !inWestEastRoad && abs(ax - hw) < 0.26)
                    {
                        float3 curb = lerp(neonGreen, cyberPurple, saturate(0.5 + sin(w.y * 0.46) * 0.5));
                        col += lerp(curb, float3(0.88, 0.10, 0.28), _BossDarkness) * 0.58;
                    }
                }
                else if (northWallFace)
                {
                    float hNorm = saturate((w.y - hh) / 2.45);
                    float2 brick = frac(float2(w.x * 1.3 + floor(w.y * 3.0) * 0.5, w.y * 3.0));
                    float bEdge = (brick.x < 0.06 || brick.y < 0.10) ? 0.72 : 1.0;
                    col = lerp(float3(0.032, 0.025, 0.058), float3(0.075, 0.058, 0.125), hNorm) * bEdge;

                    // Dual futuristic Purple & Neon Green storefront neon bands!
                    float trimTop = smoothstep(0.09, 0.0, abs(hNorm - 0.84));
                    float trimLow = smoothstep(0.08, 0.0, abs(hNorm - 0.30));
                    float3 bandA = lerp(cyberPurple, neonGreen, saturate(0.5 + sin(w.x * 0.26) * 0.5));
                    float3 bandB = lerp(neonGreen, cyberPurple, saturate(0.5 + cos(w.x * 0.22) * 0.5));
                    col += (bandA * trimTop * 0.88 + bandB * trimLow * 0.60) * (1.0 - _BossDarkness * 0.40);
                }
                else if (cornerSidewalk)
                {
                    float2 sw = frac(w * 0.75);
                    float swLine = (sw.x < 0.06 || sw.y < 0.06) ? 0.74 : 1.0;
                    col = float3(0.055, 0.048, 0.092) * swLine * (1.0 - _BossDarkness * 0.45);
                    col += neonPools * 0.60;
                }
                else
                {
                    col = float3(0.015, 0.012, 0.032);
                }

                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }
}
