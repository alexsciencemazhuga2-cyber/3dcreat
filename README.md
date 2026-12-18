# NovaEngine

NovaEngine — foundation репозитория игрового движка на C# .NET 8 и C++20. Текущий этап содержит math/ECS-ядро, runtime, assets, input, AI, RHI-контракты, Android-shell с вращающимся кубом, native math-модуль и GLSL шейдеры.

## Возможности этапа

- `NovaEngine.Core`: векторы, матрицы, кватернионы, цвета, bounds, ECS с версиями сущностей и swap-remove, запросы, systems, job scheduler, object pool, fixed timestep, event bus и логирование.
- `NovaEngine.Runtime`: `Application`, `GameLoop`, fixed/variable `UpdatePipeline`, `SceneManager` и `AppConfig`.
- `NovaEngine.Assets`: `AssetManager`, `AssetHandle`, PNG/glTF/shader/audio/font импортеры и JSON `SceneSerializer`.
- `NovaEngine.Input`: touch input, виртуальные кнопки и джойстик, tap/swipe/pinch жесты и rebinding.
- `NovaEngine.AI`: grid `NavMesh`, A* `NavMeshQuery`, behavior trees с blackboard и `StateMachine<TState>`.
- `NovaEngine.Render`: абстракции графического устройства, buffer, texture, shader, pipeline, command buffer и swapchain.
- `NovaEngine.SampleGame`: ECS-сцена с компонентом `Transform`, system вращения куба, runtime `Application` и steering от виртуального джойстика.
- `NovaEngine.Android`: .NET Android проект для API 26+, package `com.nova.engine`, `MainActivity` и game view с игровым циклом и touch steering. Для prototype trimming/AOT отключены.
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

Запустить C# smoke-тесты ядра и feature-тесты новых модулей:

```bash
dotnet run --project tests/NovaEngine.Core.SmokeTests/NovaEngine.Core.SmokeTests.csproj -c Release
dotnet run --project tests/NovaEngine.FeatureTests/NovaEngine.FeatureTests.csproj -c Release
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
  NovaEngine.Runtime/
  NovaEngine.Assets/
  NovaEngine.Input/
  NovaEngine.AI/
  NovaEngine.Render/
  NovaEngine.SampleGame/
  NovaEngine.Android/
native/
  NovaEngine.Native/
shaders/
tests/
  NovaEngine.Core.SmokeTests/
  NovaEngine.FeatureTests/
```

Vulkan и OpenGL ES backend-ы, render graph, физика, аудио, сеть и редактор вынесены в следующие этапы.
