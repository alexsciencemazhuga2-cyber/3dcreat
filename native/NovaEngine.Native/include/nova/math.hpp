#pragma once

namespace nova
{
struct Vec3
{
    float x;
    float y;
    float z;
};

struct Mat4
{
    float m[16];
};

float dot(Vec3 left, Vec3 right);
Vec3 cross(Vec3 left, Vec3 right);
Vec3 normalize(Vec3 value);
Mat4 identity();
Mat4 translation(Vec3 value);
Vec3 transform_point(Mat4 matrix, Vec3 point);
}
