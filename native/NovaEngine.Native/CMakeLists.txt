cmake_minimum_required(VERSION 3.22)
project(NovaEngine.Native VERSION 0.1.0 LANGUAGES CXX)

add_library(novanative STATIC src/math.cpp)
target_include_directories(novanative PUBLIC ${CMAKE_CURRENT_SOURCE_DIR}/include)
target_compile_features(novanative PUBLIC cxx_std_20)
set_target_properties(novanative PROPERTIES POSITION_INDEPENDENT_CODE ON)

include(CTest)
if(BUILD_TESTING)
  add_executable(novanative_smoke tests/math_smoke.cpp)
  target_link_libraries(novanative_smoke PRIVATE novanative)
  add_test(NAME novanative_smoke COMMAND novanative_smoke)
endif()
