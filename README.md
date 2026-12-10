# MathGarden

A small 2D educational game built with Unity. You guide a rabbit through a maze, collecting food while avoiding enemies; when you reach a door you must solve a math operation (addition, subtraction, multiplication or division) to open the way. The project includes a full source Unity project, a Windows build and a playable WebGL version.

### ▶ Play in the browser: https://fernans.github.io/MathGarden/
### ▶ Watch gameplay: https://fernans.github.io/MathGarden/gameplay.html

> **This project is shared ONLY for educational purposes. Its use, direct or derived, for professional or economic purposes is not permitted.**

For security reasons, some parts of the project may have been edited or removed.

## Requirements / How to run

- **Engine:** Unity 6 (6000.0.33f1) with the Universal Render Pipeline (URP).
- **Language:** C# (compiled into `Assembly-CSharp.dll`).
- **Packages:** Input System, TextMesh Pro, Visual Scripting and standard Unity packages (see `Packages/packages-lock.json`).
- **OS / toolchain:** Windows for the packaged build; any modern browser for the WebGL version. Unity Editor is only needed to modify the project.

**Play the browser version (no install):** open https://fernans.github.io/MathGarden/ (served from the `docs/` folder via GitHub Pages).

**Play the Windows build:**
1. Download `MathGarden_Windows.zip` from the **Releases** tab.
2. Extract it into any folder, keeping the files together (the `.exe` must stay next to `MathGarden_Data`, `MonoBleedingEdge` and `UnityPlayer.dll`).
3. Run `MathGarden.exe`.

> **Voice input (Windows build only):** math operations can be answered by voice using Windows speech recognition (`KeywordRecognizer`), in addition to selecting the on-screen options. The browser (WebGL) version does not support voice recognition — answer by clicking the on-screen options there.

**Open the source project:** open the `MathGarden` folder with Unity 6000.0.33f1 and play the `INICIO` scene.

> **Large files / multimedia assets**: files and builds that do not belong in the repository tree are distributed from the **Releases** tab: `MathGarden_Windows.zip` (Windows build) and `MathGarden_Gameplay.mp4` (full-quality gameplay video). Extract the ZIP into any folder, preserving the folder structure, then run `MathGarden.exe`. The in-browser player (`gameplay.html`) uses a compressed preview; the full-quality original is the Release asset.

## Disclaimer

The software is provided "as is", without warranty of any kind, express or implied. No liability is accepted for any errors or damages resulting from its use.

**AI training**: the use of the content of this repository (code, assets, documentation) to train or fine-tune machine learning models or AI systems is expressly **not permitted**. All of the repository is licensed under CC-BY-NC-4.0 (see the `LICENSE` file).

---

# MathGarden (Español)

Pequeño juego educativo 2D creado con Unity. Guías a un conejo por un laberinto recogiendo comida y esquivando enemigos; al llegar a una puerta debes resolver una operación matemática (suma, resta, multiplicación o división) para abrir el paso. El proyecto incluye el proyecto fuente completo de Unity, un build para Windows y una versión jugable en WebGL.

### ▶ Jugar en el navegador: https://fernans.github.io/MathGarden/
### ▶ Ver gameplay: https://fernans.github.io/MathGarden/gameplay.html

> **Este proyecto se comparte SOLO con valor educativo. No está permitido su uso (directo o derivado) para fines profesionales o económicos.**

Por motivos de seguridad, es posible que algunas partes se encuentren editadas o eliminadas.

## Requisitos / Cómo ejecutar

- **Motor:** Unity 6 (6000.0.33f1) con el Universal Render Pipeline (URP).
- **Lenguaje:** C# (compilado en `Assembly-CSharp.dll`).
- **Paquetes:** Input System, TextMesh Pro, Visual Scripting y paquetes estándar de Unity (ver `Packages/packages-lock.json`).
- **SO / toolchain:** Windows para el build empaquetado; cualquier navegador moderno para la versión WebGL. Solo se necesita el Editor de Unity para modificar el proyecto.

**Jugar la versión de navegador (sin instalar):** abre https://fernans.github.io/MathGarden/ (servida desde la carpeta `docs/` mediante GitHub Pages).

**Jugar el build de Windows:**
1. Descarga `MathGarden_Windows.zip` desde la pestaña **Releases**.
2. Extráelo en cualquier carpeta manteniendo juntos los archivos (el `.exe` debe quedar junto a `MathGarden_Data`, `MonoBleedingEdge` y `UnityPlayer.dll`).
3. Ejecuta `MathGarden.exe`.

> **Entrada por voz (solo build de Windows):** las operaciones pueden responderse por voz mediante el reconocimiento de voz de Windows (`KeywordRecognizer`), además de seleccionar las opciones en pantalla. La versión de navegador (WebGL) no admite reconocimiento de voz: allí se responde pulsando las opciones en pantalla.

**Abrir el proyecto fuente:** abre la carpeta `MathGarden` con Unity 6000.0.33f1 y reproduce la escena `INICIO`.

> **Archivos grandes / recursos multimedia**: los archivos y builds que no corresponden al árbol del repositorio se distribuyen en la pestaña **Releases**: `MathGarden_Windows.zip` (build de Windows) y `MathGarden_Gameplay.mp4` (vídeo de gameplay en alta calidad). Extrae el ZIP en cualquier carpeta manteniendo la estructura de carpetas y ejecuta `MathGarden.exe`. El reproductor del navegador (`gameplay.html`) usa una previsualización comprimida; el original de alta calidad es el asset del Release.

## Aviso

El software se proporciona "tal cual", sin ningún tipo de garantía, expresa o implícita. No se acepta responsabilidad alguna por errores o daños derivados de su uso.

**Entrenamiento de IA**: no se permite expresamente el uso del contenido de este repositorio (código, recursos, documentación) para entrenar o ajustar (*fine-tune*) modelos de aprendizaje automático o sistemas de IA. Todo el repositorio se publica con licencia CC-BY-NC-4.0 (ver el archivo `LICENSE`).
