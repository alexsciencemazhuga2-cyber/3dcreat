#version 450

layout(location = 0) in vec3 inPosition;
layout(location = 1) in vec3 inNormal;
layout(location = 2) in vec2 inUv;

layout(location = 0) out vec3 outWorldPosition;
layout(location = 1) out vec3 outNormal;
layout(location = 2) out vec2 outUv;

layout(push_constant) uniform PushConstants
{
    mat4 model;
    mat4 viewProjection;
} pc;

void main()
{
    vec4 worldPosition = pc.model * vec4(inPosition, 1.0);
    outWorldPosition = worldPosition.xyz;
    outNormal = normalize(mat3(pc.model) * inNormal);
    outUv = inUv;
    gl_Position = pc.viewProjection * worldPosition;
}
