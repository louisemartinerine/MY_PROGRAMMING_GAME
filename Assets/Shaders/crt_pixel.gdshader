shader_type canvas_item;

// Cyberpunk Pixel CRT Scanline & Chromatic Glow Shader
uniform float scanline_count : hint_range(0.0, 1080.0) = 360.0;
uniform float scanline_intensity : hint_range(0.0, 1.0) = 0.15;
uniform float vignette_intensity : hint_range(0.0, 2.0) = 0.35;
uniform float chromatic_aberration : hint_range(0.0, 0.02) = 0.002;

void fragment() {
    vec2 uv = SCREEN_UV;

    // Chromatic aberration (pixel neon split)
    float r = texture(TEXTURE, uv + vec2(chromatic_aberration, 0.0)).r;
    float g = texture(TEXTURE, uv).g;
    float b = texture(TEXTURE, uv - vec2(chromatic_aberration, 0.0)).b;
    float a = texture(TEXTURE, uv).a;

    vec3 col = vec3(r, g, b);

    // Subtle scanlines
    float scanline = sin(uv.y * scanline_count * 3.14159) * 0.5 + 0.5;
    col -= scanline * scanline_intensity;

    // Pixel vignette
    vec2 v_uv = uv * (1.0 - uv.yx);
    float vig = v_uv.x * v_uv.y * 15.0;
    vig = clamp(pow(vig, vignette_intensity), 0.0, 1.0);
    col *= vig;

    COLOR = vec4(col, a);
}
