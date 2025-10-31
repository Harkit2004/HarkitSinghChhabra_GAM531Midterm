#version 330 core
out vec4 FragColor;

in vec3 FragPos;
in vec3 Normal;
in vec2 TexCoord;

uniform vec3 lightPos;
uniform vec3 viewPos;
uniform vec3 lightColor;
uniform vec3 objectColor;

uniform sampler2D texture0;

void main()
{
    // Ambient - very low
    float ambientStrength = 0.07;
    vec3 ambient = ambientStrength * vec3(1.0f, 1.0f, 1.0f);
 
    // Calculate light direction
    vec3 lightDir = normalize(lightPos - FragPos);
    vec3 viewDir = normalize(viewPos - FragPos);
    
    // Distance attenuation
    float distance = length(lightPos - FragPos);
    float attenuation = 1.0 / (1.0 + 0.5 * distance + 0.3 * distance * distance);
    
    // Flashlight cone effect
    vec3 flashlightDir = normalize(lightPos - viewPos); // Direction flashlight is pointing
    float theta = dot(lightDir, normalize(-flashlightDir));
    float cutoff = cos(radians(25.0)); // Outer cone angle
    float outerCutoff = cos(radians(35.0)); // Fade edge
    float epsilon = cutoff - outerCutoff;
    float intensity = clamp((theta - outerCutoff) / epsilon, 0.0, 1.0);
    
    // Diffuse
    vec3 norm = normalize(Normal);
    float diff = max(dot(norm, lightDir), 0.0);
    vec3 diffuse = diff * lightColor;
 
    // Specular
    float specularStrength = 0.3;
    vec3 reflectDir = reflect(-lightDir, norm);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), 16);
    vec3 specular = specularStrength * spec * lightColor;
 
    // Combine with attenuation and cone intensity
    diffuse *= attenuation * intensity;
    specular *= attenuation * intensity;
    
    vec3 result = (ambient + diffuse + specular) * objectColor;
    vec4 textureColor = texture(texture0, TexCoord);

    FragColor = textureColor * vec4(result, 1.0);
}