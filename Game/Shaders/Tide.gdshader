shader_type spatial;
render_mode unshaded, cull_disabled;
uniform vec4 shallows: source_color = vec4(0.364,0.816,0.807,1.0);
uniform vec4 deep: source_color = vec4(0.107,0.618,0.682,1.0);
uniform vec4 cream: source_color = vec4(0.854,1.0,0.955,1.0);
varying vec2 location;
float noise(vec2 p) {
    return fract(sin(dot(p, vec2(261.819,127.31)))*5234.568);
}
void vertex(){
    location=(MODEL_MATRIX*vec4(VERTEX,1.0)).xz;
    float t = TIME*1.23;
    VERTEX.y += .046*sin(t+VERTEX.x*1.64)+.028*cos(VERTEX.z*2.686+t*1.3);
}
void fragment(){
    vec2 p=location;
    float t=TIME;
    float a=sin(p.y*2.66+t*1.49+sin(.9*p.x-t*.81)*.79);
    float b=sin(p.y*3.41+p.x*.71-t*1.13+cos(p.x*1.65+t*1.06));
    float c=cos(p.x*.84+p.y*.37+t*.73);
    float foam=smoothstep(1.576,1.668,a+b)*.45+smoothstep(1.819,1.921,a+b)*.55;
    float d=length(max(abs(p)-vec2(6.86,5.9),vec2(0.0)));
    float ring=1.0-smoothstep(.025,.113,abs(d-(.18+.066*b+.048*a)));
    float depth=clamp(d*.083+(a+b)*.054+.087*c,0.0,1.0);
    vec3 water=mix(shallows.rgb,deep.rgb,depth);
    water+=shallows.rgb*(.056*b+.05*a+.04*c);
    ALBEDO=mix(water,cream.rgb,max(ring*.724,foam*(.49+.24*c)));
}
