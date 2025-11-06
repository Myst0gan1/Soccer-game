shader_type canvas_item;

// Shape settings
uniform float cut_size : hint_range(0.0, 1000.0, 0.1) = 20.0;
uniform float chamfer_smoothness : hint_range(0.0, 100.0, 0.1) = 2.0;
uniform float bevel_angle : hint_range(0.001, 3.14159, 0.001) = 0.7854;

// Main node color and texture
uniform vec4 bg_color : source_color = vec4(0.2, 0.2, 0.2, 1.0);
uniform bool enable_texture_overlay = false;
uniform sampler2D overlay_texture;
uniform float texture_opacity : hint_range(0.0, 1.0) = 0.5;

// Shadow settings
uniform bool is_shadow = false;
uniform float shadow_blur : hint_range(0.0, 50.0, 0.1) = 15.0;
uniform vec4 shadow_color : source_color = vec4(0.0, 0.0, 0.0, 0.5); // Adjust alpha for opacity (e.g., 0.6 for macOS-like)

// Rect size for calculations
uniform vec2 rect_size = vec2(500.0, 500.0);

float get_shape_alpha(vec2 uv) {
    // Check if UV is outside 0-1 range
    if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) {
        return 0.0;
    }

    // Calculate distance from top-right corner
    float dist_from_right = 1.0 - uv.x;
    float dist_from_top = uv.y;
    
    // Convert pixel values to UV space
    float cut_x = cut_size / rect_size.x;
    float cut_y = max(cut_size * tan(bevel_angle) / rect_size.y, 0.0001);
    
    // Calculate chamfer
    float sum_dist = (dist_from_right / cut_x) + (dist_from_top / cut_y);
    
    // Ensure body is fully opaque except for chamfered region
    if (sum_dist > 1.0) {
        return 1.0; // Main body is fully opaque
    }
    
    // Smooth chamfered edge
    float smooth_uv_x = chamfer_smoothness / rect_size.x;
    float sm_rel = smooth_uv_x / cut_x;
    return smoothstep(1.0 - sm_rel, 1.0 + sm_rel, sum_dist);
}

void fragment() {
    vec2 uv = UV;
    
    if (is_shadow) {
        // macOS-like drop shadow: downward offset + Gaussian blur
        vec2 offset = vec2(0.0, shadow_blur * 0.5) / rect_size; // Downward offset (half blur for distance)
        vec2 texel_size = 1.0 / rect_size;
        float total_alpha = 0.0;

        // 9-tap Gaussian kernel for soft blur (scaled by shadow_blur)
        float weights[9] = float[](
            0.077847, 0.123317, 0.077847,
            0.123317, 0.195346, 0.123317,
            0.077847, 0.123317, 0.077847
        );
        
        vec2 offsets[9] = vec2[](
            vec2(-1.0, -1.0), vec2(0.0, -1.0), vec2(1.0, -1.0),
            vec2(-1.0,  0.0), vec2(0.0,  0.0), vec2(1.0,  0.0),
            vec2(-1.0,  1.0), vec2(0.0,  1.0), vec2(1.0,  1.0)
        );

        for (int i = 0; i < 9; i++) {
            vec2 sample_uv = uv + offsets[i] * texel_size * shadow_blur + offset;
            total_alpha += get_shape_alpha(sample_uv) * weights[i];
        }

        COLOR = vec4(shadow_color.rgb, shadow_color.a * total_alpha);
    } else {
        // Main shape
        float alpha = get_shape_alpha(uv);
        vec4 final_color = bg_color;
        
        if (enable_texture_overlay) {
            vec4 tex_color = texture(overlay_texture, uv);
            final_color = mix(bg_color, tex_color, texture_opacity * tex_color.a);
        }
        
        COLOR = vec4(final_color.rgb, final_color.a * alpha);
    }
}