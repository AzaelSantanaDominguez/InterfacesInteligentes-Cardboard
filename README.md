# Práctica Google Cardboard en Unity

Aplicación de realidad virtual para Android con **Google Cardboard**. El jugador recorre un terreno, recoge objetos mirándolos y puede recuperarlos mirando un objeto especial.

- **APK:** [`Cardboard.apk`](Build/Cardboard.apk) <!-- ajustar la ruta -->
- **Vídeo:** [ver demostración](ENLACE_AL_VIDEO)

## Enunciado

1. Crear el proyecto Cardboard, experimentar y generar una APK para Android.
2. Crear una escena con un terreno y objetos de la Asset Store, en la que el jugador recolecta objetos con la vista al llegar a ellos. El jugador se desplaza con la vista o con un mando.
3. Elegir un objeto de la escena que, al seleccionarlo con la vista, haga que los objetos recolectados se dirijan hacia el jugador.

---

## 1. Proyecto Cardboard

- **Unity** 6000.6.4f1 con módulo Android.
- **Google Cardboard XR Plugin**, instalado desde *Package Manager → Add package from git URL*: `https://github.com/googlevr/cardboard-xr-plugin.git`. Se importó el ejemplo **Hello Cardboard** y se compiló primero tal cual, para comprobar la configuración antes de crear la escena propia.

### Configuración

| Apartado | Ajuste |
|---|---|
| Plataforma | Android |
| Resolution and Presentation | Default Orientation *Landscape Left*; *Optimized Frame Pacing* desactivado |
| Graphics APIs | OpenGLES3 |
| Minimum / Target API Level | 26 / 36 |
| Scripting Backend · Arquitectura | IL2CPP · ARM64 |
| Active Input Handling | Input System Package (New) |
| Application Entry Point | **Activity** (GameActivity desactivado) |
| XR Plug-in Management (Android) | *Cardboard XR Plugin* marcado |
| Publishing Settings | *Custom Main Gradle Template*, *Custom Launcher Gradle Template* y *Custom Gradle Properties Template* |

Dependencias añadidas en `Assets/Plugins/Android/mainTemplate.gradle`:

```gradle
implementation 'androidx.appcompat:appcompat:1.6.1'
implementation 'com.google.android.gms:play-services-vision:20.1.3'
implementation 'com.google.android.material:material:1.12.0'
implementation 'com.google.protobuf:protobuf-javalite:3.19.4'
```

Y en `gradleTemplate.properties`:

```properties
android.enableJetifier=true
android.useAndroidX=true
```

### Problemas encontrados y solución

**Error del enunciado en `CardboardStartup.cs`** (`Please initialize Cardboard XR loader before calling this function`). En el editor no se carga el loader de Cardboard, así que la llamada a `Api.UpdateScreenParams()` falla. Se limita a las compilaciones para el dispositivo:

```csharp
#if !UNITY_EDITOR
    Api.UpdateScreenParams();
#endif
```

**Gradle: `checkReleaseAarMetadata` / `compiled against android-32`.** El plugin de Cardboard necesita compilar con la API 35 o superior, y las librerías AndroidX con la 33 o la 34. Aunque el *Target API Level* era 36, Unity sustituía `**APIVERSION**` por 32. Se fijó el valor a mano en los dos módulos del proyecto Gradle:

- `mainTemplate.gradle` (módulo `unityLibrary`): `compileSdk 36`
- `launcherTemplate.gradle` (módulo `launcher`): `compileSdk 36`

**Instalación en Xiaomi: `INSTALL_FAILED_VERIFICATION_FAILURE`.** MIUI/HyperOS bloquea por defecto las instalaciones por USB. Se activó *Opciones de desarrollador → Instalar vía USB* (alternativa: copiar la APK al móvil e instalarla a mano).

---

## 2. Escena y recolección con la vista

### Escena

- **Terreno** de Unity (*Terrain*) con texturas pintadas mediante Terrain Layers.
- **Entorno** de un paquete gratuito de la Asset Store: árboles, rocas y vegetación. <!-- nombre del paquete -->
  Sus materiales eran del pipeline Built-in y se convirtieron a URP con *Window → Rendering → Render Pipeline Converter* (*Material Shader Converter* y *Material Reference Converter*).
- **Recolectables:** esferas con un material emisivo y un `Sphere Collider`, repartidas por el terreno a la altura de los ojos.
- **Jugador:** objeto `Player` con `CharacterController`; la cámara de Cardboard es su hija, a la altura de los ojos.

### Scripts

| Script | Va en | Función |
|---|---|---|
| [`IGazeTarget.cs`](Assets/Scripts/IGazeTarget.cs) | — | Interfaz para los objetos que reaccionan a la mirada (`OnGazeEnter`, `OnGazeStay`, `OnGazeExit`) |
| [`GazePointer.cs`](Assets/Scripts/GazePointer.cs) | Cámara | Raycast desde la cámara hacia donde se mira; avisa al `IGazeTarget` que haya delante |
| [`GazeWalk.cs`](Assets/Scripts/GazeWalk.cs) | Player | Desplazamiento con la vista o con mando |
| [`Collectible.cs`](Assets/Scripts/Collectible.cs) | Esferas | Se recoge al mirarlo estando cerca; también vuela hacia el jugador al recuperarlo |
| [`Recaller.cs`](Assets/Scripts/Recaller.cs) | Objeto recuperador | Punto 3 |

**Diseño.** La detección de la mirada está separada de lo que hace cada objeto. `GazePointer` no sabe nada de recolectables: solo lanza el rayo y llama a la interfaz `IGazeTarget`. Cada objeto decide cómo reaccionar. Así el recuperador del punto 3 se añadió sin tocar el puntero.

**Desplazamiento (`GazeWalk`):**
- **Con la vista:** si la cabeza mira hacia abajo entre 30° y 80°, el jugador avanza en la dirección horizontal de la mirada. Al levantar la vista se detiene.
- **Con mando:** si hay un gamepad Bluetooth conectado, el stick izquierdo mueve al jugador respecto a la dirección de la mirada.
- Se usa `CharacterController.SimpleMove`, que aplica la gravedad, de modo que el jugador sigue el relieve del terreno y choca con los objetos.

**Recolección (`Collectible`):**
- Al mirarlo, el objeto crece un 25 % como aviso visual.
- Si además el jugador está a menos de `collectDistance` (2,5 m), se recoge: se desactiva y se añade a la lista estática `Collectible.Collected`.
- Exigir las dos condiciones (llegar y mirar) evita recoger objetos desde lejos. Como los recolectables están a la altura de los ojos y para caminar se mira hacia abajo, al andar no se recoge nada sin querer.

---

## 3. Objeto recuperador

Un objeto del paquete de la Asset Store <!-- indicar cuál --> lleva el script `Recaller` y un Collider.

- Al mirarlo durante `dwellTime` (1 s), todos los objetos de `Collectible.Collected` reaparecen donde se recogieron y **vuelan hacia el jugador** (`Vector3.MoveTowards`). Al alcanzarlo vuelven a quedar recogidos.
- El tiempo de mirada evita activarlo al pasar la vista por encima.
- Se activa una vez por mirada: para repetirlo hay que apartar la vista y volver a mirarlo.
- Mientras vuelan, los objetos no se pueden recoger con la mirada.

---

## Parámetros ajustables (Inspector)

| Script | Parámetro | Por defecto |
|---|---|---|
| GazePointer | `maxDistance` | 50 m |
| GazeWalk | `speed` | 2 m/s |
| GazeWalk | `walkAngle` / `maxAngle` | 30° / 80° |
| Collectible | `collectDistance` | 2,5 m |
| Collectible | `flySpeed` | 6 m/s |
| Recaller | `dwellTime` | 1 s |

## Controles

| Acción | Cómo |
|---|---|
| Caminar | Mirar hacia abajo (o stick izquierdo del mando) |
| Parar | Mirar al frente |
| Recoger | Acercarse a menos de 2,5 m de una esfera y mirarla |
| Recuperar | Mirar el objeto recuperador durante 1 s |
