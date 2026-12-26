Shader "Shahab/Caryon" {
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
          fixed4 PixelColor = _Color *.85; 
          fixed4 percsionFactor =  1 - TextureColor.a ;
          percsionFactor *=.42;       

          PixelColor.r = (1 - PixelColor.r) * percsionFactor + PixelColor.r;
          PixelColor.g = (1 - PixelColor.g) * percsionFactor + PixelColor.g;
          PixelColor.b = (1 - PixelColor.b) * percsionFactor + PixelColor.b;

         o.Albedo = PixelColor;
            
      }
      ENDCG
    } 
    Fallback "Diffuse"
  }