#version 330 core
layout(location = 0) in vec2 aPos;
layout(location = 1) in vec3 aColor;

uniform mat4 uProjection;
uniform vec2 uTranslate;
uniform float uAngle;
uniform vec2 uScale;      // a negative x value reflects horizontally

out vec3 vColor;

void main()
{
    // GLSL matrices are written column by column
    float c = cos(uAngle), s = sin(uAngle);
    mat4 T = mat4(1,0,0,0,  0,1,0,0,  0,0,1,0,  uTranslate,0,1);
    mat4 R = mat4(c,s,0,0,  -s,c,0,0,  0,0,1,0,  0,0,0,1);
    mat4 S = mat4(uScale.x,0,0,0,  0,uScale.y,0,0,  0,0,1,0,  0,0,0,1);

    gl_Position = uProjection * T * R * S * vec4(aPos, 0.0, 1.0);
    vColor = aColor;
}
