    Shader "Shahab/Water" {
        Properties {
          _MainTex ("Texture", 2D) = "white" {}
          _Color ("Color" , Color) = (1,1,1,1)
        }
        SubShader {
          Tags { "RenderType" = "Opaque" }
          CGPROGRAM
          #pragma surface surf Lambert
          struct Input {
              float2 uv_MainTex;
        
          };
          sampler2D _MainTex;
          float4 _Color ; 
          void surf (Input IN, inout SurfaceOutput o) {

                fixed4 TextureColor  = tex2D (_MainTex, IN.uv_MainTex).rgba;
                fixed4 PixelColor = _Color *0.8;

                fixed4   percsionFactor = (TextureColor.r * (0.28f+(((_Color.r*.33)+(.33*_Color.g)+(.33*_Color.b))*.5)));
             
                PixelColor.r = (1 - PixelColor.r) * percsionFactor + PixelColor.r;
                PixelColor.g = (1 - PixelColor.g) * percsionFactor + PixelColor.g;
                PixelColor.b = (1 - PixelColor.b) * percsionFactor + PixelColor.b;

                o.Albedo = PixelColor;
               
          }
          ENDCG
        } 
        Fallback "Diffuse"
      }