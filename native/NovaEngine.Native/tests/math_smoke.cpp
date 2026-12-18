#include "nova/math.hpp"

#include <cassert>
#include <cmath>

namespace
{
bool near(float left, float right)
{
    return std::fabs(left - right) < 0.0001f;
}
}

int main()
{
    nova::Vec3 x{1.0f, 0.0f, 0.0f};
    nova::Vec3 y{0.0f, 1.0f, 0.0f};
    assert(near(nova::dot(x, y), 0.0f));
    nova::Vec3 z = nova::cross(x, y);
    assert(near(z.x, 0.0f) && near(z.y, 0.0f) && near(z.z, 1.0f));
    nova::Vec3 normalized = nova::normalize(nova::Vec3{3.0f, 0.0f, 4.0f});
    assert(near(normalized.x, 0.6f) && near(normalized.z, 0.8f));
    nova::Vec3 translated = nova::transform_point(nova::translation(nova::Vec3{5.0f, 6.0f, 7.0f}), x);
    assert(near(translated.x, 6.0f) && near(translated.y, 6.0f) && near(translated.z, 7.0f));
    return 0;
}
