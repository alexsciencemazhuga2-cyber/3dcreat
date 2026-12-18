# NovaEngine

NovaEngine — foundation репозитория игрового движка на C# .NET 8 и C++20. Текущий этап содержит math/ECS-ядро, RHI-контракты, Android-shell с вращающимся кубом, native math-модуль и GLSL шейдеры.

## Возможности этапа

- `NovaEngine.Core`: векторы, матрицы, кватернионы, цвета, bounds, ECS с версиями сущностей и swap-remove, запросы, systems, job scheduler, object pool, fixed timestep, event bus и логирование.
- `NovaEngine.Render`: абстракции графического устройства, buffer, texture, shader, pipeline, command buffer и swapchain.
- `NovaEngine.SampleGame`: ECS-сцена с компонентом `Transform` и system вращения куба.
- `NovaEngine.Android`: .NET Android проект для API 26+, `MainActivity` и game view с игровым циклом.
- `NovaEngine.Native`: C++20 math library с CMake и smoke-тестом.
- `shaders`: GLSL 450 vertex/fragment шейдеры для PBR и спрайтов.

## Требования

- .NET 8 SDK
- Android workload: `dotnet workload install android`
- Android SDK Platform 26 или новее
- CMake 3.22+ и C++20 компилятор для native-модуля
- `glslangValidator` для компиляции шейдеров в SPIR-V

## Сборка

Установить Android workload и собрать solution одной командой:

```bash
dotnet workload install android && dotnet build NovaEngine.sln -c Release
```

Запустить C# smoke-тесты:

```bash
dotnet run --project tests/NovaEngine.Core.SmokeTests/NovaEngine.Core.SmokeTests.csproj -c Release
```

Собрать и проверить native-модуль:

```bash
cmake -S native/NovaEngine.Native -B native/NovaEngine.Native/build -DCMAKE_BUILD_TYPE=Release && cmake --build native/NovaEngine.Native/build && ctest --test-dir native/NovaEngine.Native/build --output-on-failure
```

Собрать APK, установить и запустить демо:

```bash
dotnet build src/NovaEngine.Android/NovaEngine.Android.csproj -c Release && adb install -r src/NovaEngine.Android/bin/Release/net8.0-android/*-Signed.apk && adb shell am start -n com.nova.engine/com.nova.engine.MainActivity
```

Скомпилировать шейдеры:

```bash
glslangValidator -V shaders/pbr.vert -o shaders/pbr.vert.spv
glslangValidator -V shaders/pbr.frag -o shaders/pbr.frag.spv
glslangValidator -V shaders/sprite.vert -o shaders/sprite.vert.spv
glslangValidator -V shaders/sprite.frag -o shaders/sprite.frag.spv
```

## Структура

```text
NovaEngine.sln
Directory.Build.props
global.json
src/
  NovaEngine.Core/
  NovaEngine.Render/
  NovaEngine.SampleGame/
  NovaEngine.Android/
native/
  NovaEngine.Native/
shaders/
tests/
  NovaEngine.Core.SmokeTests/
```

Vulkan и OpenGL ES backend-ы, render graph, физика, аудио, навигация, сеть и редактор вынесены в следующие этапы.
