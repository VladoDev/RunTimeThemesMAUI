# RunTimeThemes

App MAUI de ejemplo que demuestra cómo cambiar el tema claro/oscuro en tiempo de ejecución usando `UserAppTheme` y `DynamicResource`.

## Requisitos
- .NET SDK: net10.0 (targets `net10.0-android`, `net10.0-ios`, y `net10.0-windows10.0.19041.0` en Windows)
- SDKs/plataformas de destino instaladas (Android/iOS/Windows según el dispositivo o emulador que uses)

## Ejecutar
1) Restaurar y compilar: `dotnet build`
2) Lanzar en el destino que prefieras, por ejemplo:
   - Android emulator: `dotnet build -t:Run -f net10.0-android`
   - iOS simulator (en macOS): `dotnet build -t:Run -f net10.0-ios`

## Qué hace
- Pantalla principal con un switch para alternar entre tema claro y oscuro.
- Colores definidos como recursos dinámicos; al cambiar `IsDarkMode` se actualiza `UserAppTheme` y la UI se refresca sin reiniciar la app.
- Lista de elementos de muestra para visualizar el cambio de estilos.


![Simulator Screen Recording - iPhone 17 Pro Max - 2025-12-04 at 18 07 54](https://github.com/user-attachments/assets/48025d97-2b01-4f49-a0cf-5fbf33b64024)

