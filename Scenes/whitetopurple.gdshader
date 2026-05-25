shader_type canvas_item;

void fragment() {
    vec4 col = texture(TEXTURE, UV);
    // Substitui #cee5ff por #c589dc
    vec3 alvo = vec3(0.808, 0.898, 1.000);
    vec3 substituta = vec3(0.773, 0.537, 0.863);
    if (distance(col.rgb, alvo) < 0.1)
        COLOR = vec4(substituta, col.a);
    else
        COLOR = col;
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
