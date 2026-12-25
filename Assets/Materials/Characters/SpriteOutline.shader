// The normal sprite look plus a thin line around the character, so it stands out from any background
Shader "Sprites/Character Outline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _OutlineColor ("Outline Color", Color) = (1,1,1,.8)
        _OutlineWidth ("Outline Width (pixels of the sprite)", Range(0, 4)) = 1
        [HideInInspector] _SpriteArea ("Part of the texture the sprite uses", Vector) = (0,0,1,1)
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _OutlineColor;
            float _OutlineWidth;
            float4 _SpriteArea; // set by CharacterOutline, so the next animation frame on the sheet is never outlined

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            fixed AlphaAt (float2 uv)
            {
                float2 inside = step(_SpriteArea.xy, uv) * step(uv, _SpriteArea.zw);
                return tex2D(_MainTex, uv).a * inside.x * inside.y;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 sprite = tex2D(_MainTex, i.uv);
                float2 pixel = _MainTex_TexelSize.xy * _OutlineWidth;

                fixed near = max(max(AlphaAt(i.uv + float2(pixel.x, 0)), AlphaAt(i.uv - float2(pixel.x, 0))),
                                 max(AlphaAt(i.uv + float2(0, pixel.y)), AlphaAt(i.uv - float2(0, pixel.y))));

                // hidden and fading characters hide and fade their outline too
                fixed outline = saturate(near - sprite.a) * _OutlineColor.a * i.color.a;

                sprite *= i.color;
                sprite.rgb *= sprite.a;
                return fixed4(sprite.rgb + _OutlineColor.rgb * outline, saturate(sprite.a + outline));
            }
            ENDCG
        }
    }
}
