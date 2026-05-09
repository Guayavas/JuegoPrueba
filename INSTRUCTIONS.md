# Instrucciones para el Montaje del Proyecto en Unity 2022.3.62f3

Este documento detalla los pasos necesarios para configurar el proyecto visualmente después de haber importado los scripts.

## 1. Configuración del Proyecto
- Asegúrate de que el **Project Settings > Player > Other Settings > Configuration > Api Compatibility Level** esté en `.NET Framework` o `.NET Standard 2.1`.
- En **Window > Package Manager**, verifica que los siguientes paquetes estén instalados (si no, añádelos usando "Add package from git URL" o búscalos en el registro):
    - `com.unity.netcode.gameobjects`
    - `com.unity.services.relay`
    - `com.unity.services.core`
    - `com.unity.render-pipelines.universal`

## 2. Configuración de la Red
1. Crea un objeto vacío en la escena llamado `NetworkManager`.
2. Añade los componentes:
   - `NetworkManager`
   - `UnityTransport` (configura el Protocolo a `WebSockets` para WebGL si es necesario, o déjalo en UDP para pruebas).
   - `RelayManager` (Script proporcionado).
3. En el componente `NetworkManager`, arrastra el prefab de la nave del jugador a la ranura `Player Prefab`.

## 3. Estructura de la Escena (Game Scene)
1. **Suelo:** Crea un Plano grande (ej. 100x100) y ponle un material oscuro o espacial.
2. **Managers:** Crea un objeto `Managers` y añade:
   - `GameManager`
   - `ScoreManager`
   - `SpawnerManager`
3. **SpawnerManager Config:**
   - Crea prefabs básicos para Asteroides, Recursos (cubos amarillos), Escudos (esferas azules) y Velocidad (flechas verdes).
   - Asígnalos en las listas del `SpawnerManager`.
   - Asegúrate de que los Recursos tengan el Tag "Resource".

## 4. Configuración de Prefabs
### Jugador (Ship)
1. Crea un modelo de nave (o un cubo alargado).
2. Añade components:
   - `NetworkObject`
   - `NetworkTransform` (Para sincronizar la posición entre jugadores).
   - `Rigidbody` (Desactiva Use Gravity, pon Constraints en Y position y X/Z rotation).
   - `PlayerController`
   - `PlayerShooting`
   - `PlayerState`
   - `BoxCollider` (como Trigger).
3. Crea un objeto hijo para el `FirePoint` delante de la nave y asígnalo al script de disparo.
4. Crea un objeto hijo visual para el `Shield` (una esfera semitransparente) y asígnalo al `PlayerState`.

### Proyectil (Bullet)
1. Crea una esfera pequeña.
2. Añade components:
   - `NetworkObject`
   - `Bullet` (Script).
   - `SphereCollider` (como Trigger).
3. Guárdalo como Prefab y asígnalo al `PlayerShooting` de la nave.

## 5. Interfaz de Usuario (UI)
1. Crea un **Canvas**.
2. **Main Menu:** Crea paneles para el menú, selección de naves e información lateral. Asigna el script `MainMenuController`.
3. **HUD:** Crea una imagen de fondo para el enfriamiento (tipo Fill) y textos para el puntaje y tiempo. Asigna `InGameHUD`.
4. **EndGame:** Crea los paneles de Podio y Sala de espera con sus respectivos textos. Asigna `EndGameUI`.

## 6. Servicios de Unity
- Ve a **Project Settings > Services** y vincula el proyecto a una organización para que **Relay** funcione.
- Activa el servicio de Relay en el Unity Dashboard (es gratis hasta cierto límite).

## 7. Build para WebGL
- Cambia la plataforma a **WebGL** en Build Settings.
- En **Player Settings > Publishing Settings**, asegúrate de que el manejo de memoria sea adecuado para tu juego.
