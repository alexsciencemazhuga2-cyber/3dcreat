#version 450

layout(location = 0) in vec3 inWorldPosition;
layout(location = 1) in vec3 inNormal;
layout(location = 2) in vec2 inUv;

layout(location = 0) out vec4 outColor;

layout(set = 0, binding = 0) uniform Camera
{
    vec3 cameraPosition;
} camera;

layout(set = 0, binding = 1) uniform Material
{
    vec4 baseColor;
    vec4 params;
} material;

layout(set = 0, binding = 2) uniform sampler2D albedoMap;

float distributionGGX(vec3 normal, vec3 halfVector, float roughness)
{
    float a = roughness * roughness;
    float a2 = a * a;
    float nDotH = max(dot(normal, halfVector), 0.0);
    float nDotH2 = nDotH * nDotH;
    float denominator = nDotH2 * (a2 - 1.0) + 1.0;
    return a2 / max(3.14159265 * denominator * denominator, 0.000001);
}

float geometrySchlickGGX(float nDotDirection, float roughness)
{
    float r = roughness + 1.0;
    float k = (r * r) / 8.0;
    return nDotDirection / max(nDotDirection * (1.0 - k) + k, 0.000001);
}

void main()
{
    vec3 normal = normalize(inNormal);
    vec3 viewDirection = normalize(camera.cameraPosition - inWorldPosition);
    vec3 lightDirection = normalize(vec3(0.45, 0.8, 0.35));
    vec3 halfDirection = normalize(lightDirection + viewDirection);

    vec3 baseColor = pow(texture(albedoMap, inUv).rgb, vec3(2.2)) * material.baseColor.rgb;
    float roughness = clamp(material.params.x, 0.04, 1.0);
    float metallic = clamp(material.params.y, 0.0, 1.0);

    vec3 f0 = mix(vec3(0.04), baseColor, metallic);
    float ndf = distributionGGX(normal, halfDirection, roughness);
    float geometry = geometrySchlickGGX(max(dot(normal, lightDirection), 0.0), roughness)
        * geometrySchlickGGX(max(dot(normal, viewDirection), 0.0), roughness);
    vec3 fresnel = f0 + (1.0 - f0) * pow(1.0 - max(dot(halfDirection, viewDirection), 0.0), 5.0);
    vec3 specular = ndf * geometry * fresnel / max(4.0 * max(dot(normal, viewDirection), 0.0) * max(dot(normal, lightDirection), 0.0), 0.001);
    vec3 diffuse = (1.0 - metallic) * baseColor / 3.14159265;
    float nDotLight = max(dot(normal, lightDirection), 0.0);
    vec3 color = (diffuse + specular) * vec3(1.0, 0.96, 0.9) * nDotLight * 3.0;
    color += baseColor * 0.08;
    color = color / (color + vec3(1.0));
    outColor = vec4(pow(color, vec3(1.0 / 2.2)), 1.0);
}
