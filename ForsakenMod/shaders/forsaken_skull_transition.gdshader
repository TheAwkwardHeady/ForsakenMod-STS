shader_type canvas_item;
render_mode unshaded;

uniform float threshold : hint_range(0.0, 1.0) = 0.0;
uniform sampler2D skull_mask : filter_linear, repeat_disable;

float skull_alpha(vec2 screen_uv, float aspect, vec2 center, float delay, float initial_span) {
    float progress = clamp((threshold - delay) / (1.0 - delay), 0.0, 1.0);
    if (progress <= 0.0) {
        return 0.0;
    }

    // Measure the stamp in screen-height units so the skull keeps its proportions.
    vec2 offset = (screen_uv - center) * vec2(aspect, 1.0);
    float span = mix(initial_span, max(aspect, 1.0) * 2.45, pow(progress, 3.55));
    vec2 mask_uv = offset / span + vec2(0.5, 0.42);
    if (any(lessThan(mask_uv, vec2(0.0))) || any(greaterThan(mask_uv, vec2(1.0)))) {
        return 0.0;
    }

    float texture_alpha = texture(skull_mask, mask_uv).a;
    float silhouette = smoothstep(0.10, 0.42, texture_alpha);
    return silhouette * smoothstep(0.0, 0.08, progress);
}

void fragment() {
    // Derive aspect from the transition rectangle, including letterboxed viewports.
    float aspect = abs(dFdy(UV.y)) / max(abs(dFdx(UV.x)), 0.000001);
    float alpha = 0.0;
    if (threshold >= 1.0) {
        alpha = 1.0;
    } else if (threshold > 0.0) {
        alpha = skull_alpha(UV, aspect, vec2(0.21, 0.27), 0.000, 0.058);
        alpha = max(alpha, skull_alpha(UV, aspect, vec2(0.73, 0.18), 0.055, 0.044));
        alpha = max(alpha, skull_alpha(UV, aspect, vec2(0.34, 0.76), 0.035, 0.051));
        alpha = max(alpha, skull_alpha(UV, aspect, vec2(0.81, 0.68), 0.018, 0.063));
    }
    COLOR = vec4(0.0, 0.0, 0.0, alpha);
}
