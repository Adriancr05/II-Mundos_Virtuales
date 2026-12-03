# Seminario 5 - Mundos Virtuales

Asignatura: Interfaces Inteligentes  
Universidad: Universidad de La Laguna  
Titulación: Grado en Ingeniería Informática  
Curso: 2026/2027  
Fecha: 23 de octubre de 2026

Resolución del seminario de transformaciones, cámaras y matrices en Unity. El enunciado está en [`Docs/Seminario 5 - Mundos VIrtuales.md`](Docs/Seminario%205%20-%20Mundos%20VIrtuales.md).

- Las preguntas teóricas (1, 2–3, 4 y 16) se responden directamente con su justificación.
- Las prácticas se han hecho en Unity con los scripts de [`Assets/Scripts/`](Assets/Scripts/). Cada ejercicio indica su escena, cómo reproducirlo, las capturas (carpeta [`Screenshots/`](Screenshots/)) y los **valores numéricos obtenidos en la ejecución**, comprobados con la teoría.

### Cómo abrir el proyecto

1. Abrir la carpeta raíz del repositorio con **Unity 6000.6.3f1** (Unity 6.6, URP) desde Unity Hub. La carpeta `Library/` se regenera al abrirlo.
2. Abrir la escena del ejercicio en `Assets/Scenes/` y pulsar **Play**.
3. Los scripts usan botones `OnGUI`, no el teclado, así que funcionan con el Input System del proyecto. Todos usan [`MatrixUtil.cs`](Assets/Scripts/MatrixUtil.cs) para imprimir las matrices en pantalla y en la Console.

### Índice

| Ej. | Tema | Escena | Script | Capturas |
|---|---|---|---|---|
| 1 | Funciones de traslación, rotación y escalado | — | — | — |
| 2–3 | Orden de las transformaciones (R·S frente a S·R) | `Ejercicios_2_3` | — | `ej03_A_vs_B.png` |
| 4 | `TransformPoint`: punto local → mundo | — | — | — |
| 5–6 | Near Clip Plane: recorte parcial y total | `Ejercicios_5_6` | `Ej05_06_NearClip` | `ej05_*.png`, `ej06_*.png` |
| 7 | FOV por código y Dolly Zoom | `Ejercicio_7` | `Ej07_DollyZoom` | `ej07.gif` |
| 8 | Proyección ortográfica desde C# | `Ejercicio_8` | `Ej08_Proyeccion` | `ej08_*.png` |
| 9 | Rotaciones con `Quaternion` | `Ejercicio_9` | `Ej09_Quaternions` | `ej09.gif` |
| 10–13 | Matrices P (perspectiva y ortográfica), M y V | `Ejercicios_10_13` | `Ej10_13_Matrices` | `ej10_persp.png`, `ej11_ortho.png`, `ej13.png` |
| 14 | Script que calcula la MVP | `Ejercicio_14` | `Ej14_MVP` | `ej14_consola.png` |
| 15 | Rotación en el Start y matriz local → mundo | `Ejercicio_15` | `Ej15_RotacionStart` | `ej15.png` |
| 16 | Matriz de modelo a mano | — | — | — |
| 17–19 | Escena de tres cubos y depuración del pipeline | `Ejercicios_17_19` | `Ej17_19_DebugMatrices` | `ej17_*.png`, `ej18_diagrama.png`, `ej19_*.png` |

---

## 1. Funciones y propiedades para traslación, rotación y escalado (local y global)

Todo se hace mediante el componente `Transform` (`transform` dentro de un `MonoBehaviour`).

| Operación | Espacio global (World) | Espacio local (relativo al padre / al propio objeto) |
|---|---|---|
| **Traslación (asignar)** | `transform.position = v;` | `transform.localPosition = v;` |
| **Traslación (incremental)** | `transform.Translate(v, Space.World);` | `transform.Translate(v);` / `transform.Translate(v, Space.Self);` |
| **Rotación (asignar)** | `transform.rotation = q;` / `transform.eulerAngles = e;` | `transform.localRotation = q;` / `transform.localEulerAngles = e;` |
| **Rotación (incremental)** | `transform.Rotate(e, Space.World);` / `transform.Rotate(eje, ang, Space.World);` / `transform.rotation = q * transform.rotation;` | `transform.Rotate(e);` (Space.Self por defecto) / `transform.rotation = transform.rotation * q;` |
| **Rotación alrededor de un punto** | `transform.RotateAround(punto, eje, ang);` | — |
| **Orientar hacia un punto** | `transform.LookAt(objetivo, Vector3.up);` | — |
| **Escalado** | `transform.lossyScale` (**solo lectura**: escala global aproximada, incluye la de los padres) | `transform.localScale = s;` |

Otras funciones útiles:

- `SetPositionAndRotation(pos, rot)` y `SetLocalPositionAndRotation(pos, rot)`: asignan ambas a la vez (más eficiente).
- Ejes del objeto en coordenadas globales: `transform.right`, `transform.up`, `transform.forward`.
- Conversión entre espacios:
  - Puntos (aplica posición, rotación y escala): `TransformPoint` / `InverseTransformPoint`.
  - Direcciones (solo rotación): `TransformDirection` / `InverseTransformDirection`.
  - Vectores (rotación y escala): `TransformVector` / `InverseTransformVector`.
- Matrices: `transform.localToWorldMatrix`, `transform.worldToLocalMatrix`, `Matrix4x4.TRS(t, r, s)`.

> **Nota:** Unity no permite asignar una escala global directamente. Para conseguir una escala global `S`, hay que dividir por la escala del padre: `localScale = S / parent.lossyScale`, componente a componente.

---

## 2 y 3. Secuencia A (escalar y luego rotar 45° en Z) frente a secuencia B (rotar 45° en Z y luego escalar)

### Respuesta corta

**No, en general no se obtiene el mismo resultado.** La composición de transformaciones afines **no es conmutativa** cuando se mezclan rotación y escalado no uniforme: `R·S ≠ S·R`.

### Justificación geométrica

Tomamos un cubo unidad y miramos la cara frontal, que es un cuadrado:

- **Secuencia A (S y después R):** primero se estira el cuadrado en X y queda un **rectángulo** 2×1. Al rotarlo 45° sigue siendo un rectángulo, solo que inclinado. Los ángulos de 90° se conservan.
- **Secuencia B (R y después S):** primero se gira el cuadrado 45° y queda un **rombo** (con las diagonales sobre los ejes). Después se estira en el eje X **global**, que ya no coincide con ningún lado del cuadrado. La figura se deforma en un **romboide**: los ángulos dejan de ser de 90°, como si hubiera una cizalla (*shear*).

```
   A: S luego R                    B: R luego S
     ╱╲                              ____
    ╱  ╲  rectángulo                ◇────◇  rombo estirado
    ╲   ╲ inclinado 45°            (ángulos ≠ 90°)
     ╲  ╱
      ╲╱
```

### Justificación algebraica

Con vectores columna (la convención de Unity), aplicar primero T1 y después T2 equivale a `M = T2 · T1`.

Con c = cos 45° = s = sin 45° = √2/2 ≈ 0.7071:

$$
S=\begin{pmatrix}2&0&0&0\\0&1&0&0\\0&0&1&0\\0&0&0&1\end{pmatrix}
\qquad
R_z(45^\circ)=\begin{pmatrix}c&-s&0&0\\s&c&0&0\\0&0&1&0\\0&0&0&1\end{pmatrix}
$$

**Secuencia A:** M_A = R · S

$$
M_A=\begin{pmatrix}2c&-s&0&0\\2s&c&0&0\\0&0&1&0\\0&0&0&1\end{pmatrix}
=\begin{pmatrix}1.414&-0.707&0&0\\1.414&0.707&0&0\\0&0&1&0\\0&0&0&1\end{pmatrix}
$$

**Secuencia B:** M_B = S · R

$$
M_B=\begin{pmatrix}2c&-2s&0&0\\s&c&0&0\\0&0&1&0\\0&0&0&1\end{pmatrix}
=\begin{pmatrix}1.414&-1.414&0&0\\0.707&0.707&0&0\\0&0&1&0\\0&0&0&1\end{pmatrix}
$$

M_A ≠ M_B. Por ejemplo, el punto (1, 0, 0) acaba en (1.414, 1.414, 0) con A y en (1.414, 0.707, 0) con B.

Las columnas de la matriz son las imágenes de los ejes locales:

- En **A**: (1.414, 1.414) · (−0.707, 0.707) = −1 + 1 = **0**. Los ejes siguen siendo perpendiculares, así que no hay deformación angular.
- En **B**: (1.414, 0.707) · (−1.414, 0.707) = −2 + 0.5 = **−1.5 ≠ 0**. Los ejes ya no son perpendiculares, así que aparece una **cizalla**.

### Matiz importante en Unity

Un **único** `Transform` guarda posición, rotación y escala por separado y **siempre** las compone como **M = T · R · S** (primero escala, luego rota y al final traslada), sin importar el orden en que se ejecuten las líneas del script:

**Secuencia A** (escalar y luego rotar):

```csharp
transform.localScale = new Vector3(2, 1, 1);
transform.Rotate(0, 0, 45);
```

**Secuencia B** (rotar y luego escalar):

```csharp
transform.Rotate(0, 0, 45);
transform.localScale = new Vector3(2, 1, 1);
```

**Las dos producen exactamente el mismo resultado en Unity** (el de la secuencia A, R·S), porque el estado final del Transform es igual en ambos casos (escala (2,1,1) y rotación (0,0,45)).

Para obtener de verdad la secuencia B (S·R) en Unity hay que usar **jerarquía**: un objeto **padre** con escala (2,1,1) y un **hijo** rotado 45° en Z. Así, `M_hijo_mundo = M_padre · M_hijo = S · R`, y se ve el cubo deformado. Esta es también la razón de que `lossyScale` sea "lossy": una escala no uniforme en el padre combinada con una rotación en el hijo produce una cizalla que no se puede representar con un simple vector de escala.

> 🛠️ **Escena `Ejercicios_2_3`:** `CubeA` tiene escala (2, 1, 1) y rotación (0, 0, 45), que es la secuencia A. `PadreB` es un objeto vacío con escala (2, 1, 1), y su hijo `CubeB` tiene rotación (0, 0, 45) y escala 1, que es la secuencia B.
> 📸 Vista frontal con los dos cubos: A es un rectángulo inclinado 45° (conserva los ángulos rectos) y B un romboide aplastado (cizalla).

![ej03_A_vs_B](Screenshots/ej03_A_vs_B.png)

---

## 4. Coordenadas globales de P_local = (1, 1, 1) con Position (2, 0, −5) y Rotation (0, 90, 0)

**Función de Unity:** `Transform.TransformPoint`

```csharp
Vector3 pGlobal = transform.TransformPoint(new Vector3(1, 1, 1));
// Equivalente con matrices:
Vector3 pGlobal2 = transform.localToWorldMatrix.MultiplyPoint3x4(new Vector3(1, 1, 1));
```

**Cálculo a mano** (suponiendo escala (1,1,1) y que el objeto no tiene padre): `p_world = T · R_y(90°) · p_local`.

En Unity,

$$R_y(\theta)=\begin{pmatrix}\cos\theta&0&\sin\theta\\0&1&0\\-\sin\theta&0&\cos\theta\end{pmatrix}$$

y con θ = 90°, (x, y, z) → (z, y, −x).

- Rotación: (1, 1, 1) → (1, 1, −1)
- Traslación: (1, 1, −1) + (2, 0, −5) = **(3, 1, −6)**

(La operación inversa es `transform.InverseTransformPoint(pGlobal)`.)

---

## 5. Esfera de radio 1 recortada parcialmente por el Near Clip Plane

**Idea:** la esfera primitiva de Unity tiene **radio 0.5**, así que para que tenga radio 1 hay que darle **escala (2,2,2)**. Ponemos la cámara en el origen mirando a +Z y la esfera en (0, 0, 3), de modo que ocupa en Z el intervalo [2, 4]. Si el plano cercano está a una distancia entre 2 y 4, corta la esfera. Usamos `nearClipPlane = 2.5`, que elimina el casquete delantero.

**Por qué no 3:** con near = 3 la esfera también queda recortada, pero no se ve nada. Desde el origen, la parte de la esfera que ve la cámara (la que va hasta el contorno) solo llega a z = 3 − 1/3 ≈ 2.67. El plano a z = 3 la elimina entera, y la mitad trasera que queda se ve por dentro. Esas caras interiores las descarta el *backface culling*. Por eso usamos un near < 2.67 y además un material de doble cara (`_Cull = 0`, equivalente a *Render Face = Both* en URP Lit), para que a través del hueco se vea el interior.

```csharp
Camera cam = GetComponent<Camera>();
cam.nearClipPlane = 2.5f;   // 2 < near < 4  -> recorte parcial
// Material de doble cara para ver el interior por el hueco
esfera.GetComponent<Renderer>().material.SetFloat("_Cull", 0f);
```

Script completo: [`Assets/Scripts/Ej05_06_NearClip.cs`](Assets/Scripts/Ej05_06_NearClip.cs) (crea la esfera, la coloca y configura el frustum).

> 🛠️ **Cómo reproducirlo** (escena `Ejercicios_5_6`)
> 1. La **Main Camera** lleva `Ej05_06_NearClip` con **Modo = Ej5_RecortadaParcialmente**. La esfera la crea el script al pulsar **Play**.
> 2. En Play se ve la esfera "abierta": falta el casquete más cercano a la cámara y por el hueco circular se ve el interior (más oscuro, porque está a contraluz).
> 3. En la vista **Scene**, con la cámara seleccionada, se ve el frustum y el plano cercano atravesando la esfera.
>
> 📸 Vista Game con la esfera recortada.
> 📸 Vista Scene con el frustum cortando la esfera, más el Inspector de la cámara mostrando `Clipping Planes → Near = 2.5`.

![ej05 game](Screenshots/ej05_game.png)
![ej05 scene](Screenshots/ej05_scene.png)

---

## 6. Esfera completamente fuera de la vista por estar delante del plano cercano

Con la misma escena (esfera en z ∈ [2, 4]), basta con poner el plano cercano **más lejos que el punto más alejado de la esfera** (near > 4). La esfera queda entera entre la cámara y el plano cercano, fuera del frustum, y no se renderiza:

```csharp
cam.nearClipPlane = 5f;   // near > 4 -> esfera totalmente fuera (por delante del plano cercano)
cam.farClipPlane  = 100f; // far siempre debe ser > near
```

> 🛠️ **Cómo reproducirlo** (escena `Ejercicios_5_6`)
> 1. Mismo script con **Modo = Ej6_FueraDeVista**. En Play, la vista Game queda vacía (solo el skybox).
> 2. En la vista Scene se ve la esfera **entre la cámara y el plano cercano** del frustum.
>
> 📸 Vista Game sin esfera.
> 📸 Vista Scene con la esfera delante del plano near, más el Inspector con `Near = 5`.

![ej06 game](Screenshots/ej06_game.png)
![ej06 scene](Screenshots/ej06_scene.png)

---

## 7. Cambiar el FOV por código y efecto Dolly Zoom

**Por código:** con la propiedad `Camera.fieldOfView`, que es el ángulo **vertical** en grados (solo tiene efecto en perspectiva):

```csharp
Camera.main.fieldOfView = 30f;
```

(Si se quiere trabajar con el ángulo horizontal se puede usar `Camera.VerticalToHorizontalFieldOfView` / `HorizontalToVerticalFieldOfView`.)

**Dolly Zoom (efecto "Vértigo")**

La altura visible a una distancia *d* es `h = 2·d·tan(FOV/2)`. Si se reduce el FOV y a la vez se aleja la cámara según `d = h / (2·tan(FOV/2))`, el objeto enfocado **mantiene el mismo tamaño en pantalla**, pero:

- El **fondo parece acercarse y agrandarse**, como si "se echara encima" del sujeto: la escena se **comprime en profundidad**.
- La **distorsión de perspectiva disminuye**: las líneas que convergen hacia el punto de fuga se vuelven más paralelas y las diferencias de tamaño entre objetos cercanos y lejanos se reducen.
- En el límite (FOV → 0, d → ∞) se tiende a una **proyección ortográfica**.
- Al hacer lo contrario (aumentar el FOV y acercar la cámara) el fondo "se aleja" y la perspectiva se exagera.

El efecto produce una sensación de desorientación y se usa en cine (*Vértigo* de Hitchcock, *Tiburón*).

Script: [`Assets/Scripts/Ej07_DollyZoom.cs`](Assets/Scripts/Ej07_DollyZoom.cs).

> 🛠️ **Cómo reproducirlo** (escena `Ejercicio_7`)
> 1. Un cubo como sujeto y tres cilindros detrás a distintas distancias, que hacen de fondo.
> 2. La cámara lleva `Ej07_DollyZoom` con el cubo como **Objetivo**.
> 3. En **Play**, el FOV oscila entre 60° y 10°: el cubo mantiene su tamaño en pantalla mientras el fondo "se estira y encoge".
>
> 📸 Animación del Dolly Zoom (FOV de 60 a 10).

![ej07 dolly zoom](Screenshots/ej07.gif)

---

## 8. ¿Es correcta la afirmación sobre "proyectar al espacio 2D" con Orthographic?

**No del todo.** Es cierto que el cambio se hace en el Inspector de la cámara, en **Projection → Orthographic**, pero la justificación no es correcta:

- **Ambas** proyecciones (perspectiva y ortográfica) proyectan la escena 3D sobre el plano 2D de la pantalla. La perspectiva también "proyecta al espacio 2D".
- Lo que cambia la ortográfica es que es una **proyección paralela**: los rayos de proyección son paralelos, **no hay escorzo** (el tamaño de un objeto no depende de su distancia a la cámara) y las líneas paralelas siguen siendo paralelas. El frustum pasa de ser una pirámide truncada a ser un **ortoedro** (caja), definido por `orthographicSize` (la mitad de la altura visible) y el *aspect*.
- Se usa en juegos 2D, vistas isométricas, interfaces y planos técnicos, pero la escena sigue siendo 3D (la profundidad Z sigue existiendo y se usa para el *z-buffer*).

**Desde C#:**

```csharp
Camera cam = Camera.main;
cam.orthographic = true;       // Projection = Orthographic
cam.orthographicSize = 5f;     // mitad de la altura visible en unidades de mundo
// Volver a perspectiva:
cam.orthographic = false;
cam.fieldOfView = 60f;
```

Script con botón para alternar: [`Assets/Scripts/Ej08_Proyeccion.cs`](Assets/Scripts/Ej08_Proyeccion.cs).

> 🛠️ **Escena `Ejercicio_8`:** un suelo y una fila de cubos iguales a distintas distancias. La cámara lleva `Ej08_Proyeccion`, con un botón que alterna `cam.orthographic`.
> 📸 La misma escena en perspectiva (los cubos lejanos se ven más pequeños y las líneas convergen) y en ortográfica (todos del mismo tamaño y las paralelas siguen paralelas).

![ej08_persp](Screenshots/ej08_persp.png)
![ej08_ortho](Screenshots/ej08_ortho.png)

---

## 9. Rotaciones usando exclusivamente `Quaternion`

```csharp
// a) 60º alrededor del eje Y GLOBAL
Quaternion q = Quaternion.AngleAxis(60f, Vector3.up);
transform.rotation = q * transform.rotation;   // pre-multiplicar => eje global
// (transform.rotation * q giraría sobre el eje Y LOCAL del objeto)

// b) Orientar el eje frontal (+Z / forward) hacia un punto objetivo
Vector3 dir = objetivo.position - transform.position;
transform.rotation = Quaternion.LookRotation(dir, Vector3.up);

// c) Interpolación esférica suave entre dos orientaciones
//    t va de 0 a 1 (por ejemplo, t += Time.deltaTime / duracion en Update)
transform.rotation = Quaternion.Slerp(qOrigen, qDestino, Mathf.SmoothStep(0, 1, t));
// Alternativa a velocidad angular constante:
transform.rotation = Quaternion.RotateTowards(transform.rotation, qDestino, gradosPorSegundo * Time.deltaTime);
```

- `AngleAxis(θ, eje)` construye el cuaternión q = (eje·sin(θ/2), cos(θ/2)).
- El orden de la multiplicación decide si la rotación es global o local: `q * rot` gira en el espacio del mundo y `rot * q` en el espacio local.
- `Slerp` interpola sobre la hipersfera unidad: la velocidad angular es constante y se evitan el *gimbal lock* y las deformaciones que daría interpolar ángulos de Euler. `SmoothStep` suaviza el principio y el final.

Script de prueba: [`Assets/Scripts/Ej09_Quaternions.cs`](Assets/Scripts/Ej09_Quaternions.cs). En el Start rota 60° en Y global y, al pulsar el botón **Iniciar Slerp**, interpola (3 s) hasta mirar al objetivo.

> 🛠️ **Cómo reproducirlo** (escena `Ejercicio_9`)
> 1. `Giratorio` es un cubo en (0, 0.5, 0) con un cubo hijo como "nariz" en local (0, 0, 0.75) y escala (0.2, 0.2, 0.5), para ver hacia dónde mira.
> 2. La esfera objetivo está en (−4, 0.5, 2), a unos −63° en Y, así que el Slerp gira ~120° desde la orientación inicial (60°).
> 3. `Giratorio` lleva `Ej09_Quaternions` con la esfera como *Objetivo*. En Play se pulsa **Iniciar Slerp**.
>
> 📸 El Slerp completo, desde el cubo girado 60° hasta que apunta al objetivo (ángulo = 0°).

![ej09](Screenshots/ej09.gif)

---

## 10. Matriz de proyección en perspectiva del último frame

```csharp
Camera cam = Camera.main;                 // con cam.orthographic == false
Matrix4x4 P    = cam.projectionMatrix;    // convención OpenGL (independiente de la plataforma)
Matrix4x4 Pgpu = GL.GetGPUProjectionMatrix(cam.projectionMatrix, false); // la que se envía realmente a la GPU
Matrix4x4 VPprev = cam.previousViewProjectionMatrix; // V·P usada en el frame anterior
```

- `projectionMatrix` devuelve la matriz que la cámara usa para renderizar. Si se lee en `OnPostRender`/`LateUpdate` o al final del frame, es la del último frame renderizado.
- `GL.GetGPUProjectionMatrix` la adapta a la API gráfica real (Direct3D/Metal/Vulkan: Y invertida si se renderiza a textura, Z en [0, 1] y *reversed-Z*). En shaders es `UNITY_MATRIX_P`.
- También se puede construir a mano con `Matrix4x4.Perspective(fov, aspect, near, far)`.

Forma de la matriz (n = near, f = far):

$$
P_{persp}=\begin{pmatrix}
\dfrac{1}{aspect\cdot\tan(fov/2)}&0&0&0\\
0&\dfrac{1}{\tan(fov/2)}&0&0\\
0&0&-\dfrac{f+n}{f-n}&-\dfrac{2fn}{f-n}\\
0&0&-1&0
\end{pmatrix}
$$

Ejemplo con FOV = 60°, aspect 16:9, near = 0.3 y far = 1000:

```
| 0.9743  0.0000   0.0000   0.0000 |
| 0.0000  1.7321   0.0000   0.0000 |
| 0.0000  0.0000  -1.0006  -0.6002 |
| 0.0000  0.0000  -1.0000   0.0000 |
```

> 🛠️ **Escena `Ejercicios_10_13`:** la cámara lleva `Ej10_13_Matrices` con el cubo como **Objeto**. En Play se pulsa **Volcar matrices**.
> 📸 Volcado en perspectiva.
> ✍️ **Resultado obtenido** (cámara en (0, 1, −10), Game view *Free Aspect*):
> ```
> P (projectionMatrix) =
> |    0.9036    0.0000    0.0000    0.0000 |
> |    0.0000    1.7321    0.0000    0.0000 |
> |    0.0000    0.0000   -1.0006   -0.6002 |
> |    0.0000    0.0000   -1.0000    0.0000 |
>
> P GPU (GL.GetGPUProjectionMatrix) =
> |    0.9036    0.0000    0.0000    0.0000 |
> |    0.0000    1.7321    0.0000    0.0000 |
> |    0.0000    0.0000    0.0003    0.3001 |
> |    0.0000    0.0000   -1.0000    0.0000 |
> ```

![ej10_persp](Screenshots/ej10_persp.png)

**Comprobación con la fórmula:**
- P₁₁ = 1/tan(30°) = **1.7321**, así que FOV = 60°.
- P₀₀ = 1.7321 / aspect = 0.9036, así que **aspect ≈ 1.917**. Es el de la Game View en *Free Aspect*; por eso no sale el 0.9743 del ejemplo con 16:9.
- P₂₂ = −(f+n)/(f−n) = −1.0006 y P₂₃ = −2fn/(f−n) = −0.6002, que corresponden a **near = 0.3 y far = 1000**.
- P₃₂ = −1, así que w_clip = −z_view: la división de perspectiva.
- La versión GPU (Metal) usa ***reversed-Z*** con Z en [0, 1]: la fila 2 pasa a ser n/(f−n) = 0.0003 y fn/(f−n) = 0.3001, de modo que el plano near va a 1 y el far a 0.

---

## 11. Matriz de proyección ortográfica del último frame

Es **la misma propiedad**. `Camera.projectionMatrix` devuelve la matriz ortográfica cuando `cam.orthographic == true`:

```csharp
cam.orthographic = true;
Matrix4x4 P    = cam.projectionMatrix;
Matrix4x4 Pgpu = GL.GetGPUProjectionMatrix(cam.projectionMatrix, false);
// Construcción manual:
float h = cam.orthographicSize, w = h * cam.aspect;
Matrix4x4 Pman = Matrix4x4.Ortho(-w, w, -h, h, cam.nearClipPlane, cam.farClipPlane);
```

Forma (size = orthographicSize):

$$
P_{ortho}=\begin{pmatrix}
\dfrac{1}{size\cdot aspect}&0&0&0\\
0&\dfrac{1}{size}&0&0\\
0&0&-\dfrac{2}{f-n}&-\dfrac{f+n}{f-n}\\
0&0&0&1
\end{pmatrix}
$$

Ejemplo con size = 5, aspect 16:9, near = 0.3 y far = 1000:

```
| 0.1125  0.0000   0.0000   0.0000 |
| 0.0000  0.2000   0.0000   0.0000 |
| 0.0000  0.0000  -0.0020  -1.0006 |
| 0.0000  0.0000   0.0000   1.0000 |
```

La última fila es (0, 0, 0, 1), así que **w = 1**: no hay división de perspectiva.

> 🛠️ Con el mismo script, se pulsa **-> Ortográfica** y luego **Volcar matrices**.
> 📸 Volcado en ortográfica.
> ✍️ **Resultado obtenido:**
> ```
> P (projectionMatrix) =
> |    0.1043    0.0000    0.0000    0.0000 |
> |    0.0000    0.2000    0.0000    0.0000 |
> |    0.0000    0.0000   -0.0020   -1.0006 |
> |    0.0000    0.0000    0.0000    1.0000 |
>
> P GPU (GL.GetGPUProjectionMatrix) =
> |    0.1043    0.0000    0.0000    0.0000 |
> |    0.0000    0.2000    0.0000    0.0000 |
> |    0.0000    0.0000    0.0010    1.0003 |
> |    0.0000    0.0000    0.0000    1.0000 |
> ```

![ej11_ortho](Screenshots/ej11_ortho.png)

**Comprobación:**
- P₁₁ = 1/size = 0.2, así que **size = 5**.
- P₀₀ = 1/(5 · 1.917) = **0.1043**, con el mismo aspect que en el ejercicio 10.
- P₂₂ = −2/(f−n) = −0.0020 y P₂₃ = −(f+n)/(f−n) = −1.0006, con near = 0.3 y far = 1000.
- La última fila es **(0, 0, 0, 1)**, así que w = 1 y no hay división de perspectiva.

**Observación:** en ese mismo volcado, `previousViewProjectionMatrix` todavía muestra la matriz **en perspectiva** (y con la Y invertida y *reversed-Z*, porque URP renderiza a textura). Es la del frame **anterior**, de antes de cambiar a ortográfica. Por tanto, para obtener la proyección realmente usada en el último frame lo fiable es `projectionMatrix` / `GL.GetGPUProjectionMatrix`, leídas después de renderizar.

---

## 12. Matriz local → mundo (World)

```csharp
Matrix4x4 M    = transform.localToWorldMatrix;   // Local -> World (incluye toda la jerarquía de padres)
Matrix4x4 Minv = transform.worldToLocalMatrix;   // World -> Local (inversa)
// Si el objeto NO tiene padre, equivale a:
Matrix4x4 M2 = Matrix4x4.TRS(transform.position, transform.rotation, transform.localScale);
// Desde un Renderer: GetComponent<Renderer>().localToWorldMatrix
```

En shaders es `unity_ObjectToWorld` (`UNITY_MATRIX_M`). Las columnas 0–2 de la matriz son los ejes locales (ya escalados) expresados en el mundo, y la columna 3 es la posición.

**Resultado obtenido** para el cubo con Position (1, 0.5, 3), Rotation (0, 45, 0) y Scale (1, 2, 1):

```
M (localToWorldMatrix de Cube) =
|    0.7071    0.0000    0.7071    1.0000 |
|    0.0000    2.0000    0.0000    0.5000 |
|   -0.7071    0.0000    0.7071    3.0000 |
|    0.0000    0.0000    0.0000    1.0000 |
```

- Columna 0 = eje X local = (cos 45°, 0, −sin 45°) · 1
- Columna 1 = eje Y local = (0, 1, 0) · **2** (la escala)
- Columna 2 = eje Z local = (sin 45°, 0, cos 45°) · 1
- Columna 3 = posición (1, 0.5, 3)

Es decir, M = T · R · S.

---

## 13. Matriz mundo → vista y el cambio de signo de Z

```csharp
Matrix4x4 V = Camera.main.worldToCameraMatrix;   // World -> View (Camera space)
Matrix4x4 Vinv = Camera.main.cameraToWorldMatrix;
```

En shaders es `UNITY_MATRIX_V`.

**¿Por qué cambia el signo de Z?** El sistema de coordenadas del **mundo** de Unity es de **mano izquierda**, y en él la cámara mira hacia su **+Z** (`transform.forward`). El **espacio de vista** de Unity, en cambio, sigue la **convención de OpenGL**: es de **mano derecha** y la cámara mira hacia **−Z**. Por eso `worldToCameraMatrix` incluye una reflexión del eje Z:

```csharp
// Relación exacta:
V == Matrix4x4.Scale(new Vector3(1, 1, -1)) * cam.transform.worldToLocalMatrix
```

Consecuencias:

- Todo lo que está **delante** de la cámara tiene **z negativa** en espacio de vista.
- La matriz de proyección está hecha para esa convención: tiene −1 en la posición [3,2], lo que hace que w_clip = −z_view, que es positivo para los puntos visibles.
- El script `Ej10_13_Matrices.cs` imprime `worldToCameraMatrix` y `cam.transform.worldToLocalMatrix`. Comparándolas se ve que **la tercera fila tiene el signo cambiado**.

> 📸 Las dos matrices V en la salida del script (escena `Ejercicios_10_13`).
> ✍️ **Resultado obtenido** (cámara en (0, 1, −10), sin rotación):
> ```
> V (worldToCameraMatrix) =                 cam.transform.worldToLocalMatrix =
> |  1.0000  0.0000   0.0000    0.0000 |    |  1.0000  0.0000  0.0000   0.0000 |
> |  0.0000  1.0000   0.0000   -1.0000 |    |  0.0000  1.0000  0.0000  -1.0000 |
> |  0.0000  0.0000  -1.0000  -10.0000 |    |  0.0000  0.0000  1.0000  10.0000 |
> |  0.0000  0.0000   0.0000    1.0000 |    |  0.0000  0.0000  0.0000   1.0000 |
> ```
> Cambia de signo la **tercera fila (fila Z)**: (0, 0, 1, 10) pasa a ser (0, 0, −1, −10). Es exactamente la reflexión `Scale(1, 1, −1)`. Por ejemplo, el origen del mundo, que está 10 unidades **delante** de la cámara, queda en z_view = **−10**.

![ej13](Screenshots/ej13.png)

---

## 14. Script que calcula la MVP y la muestra por consola

> **Nota sobre el orden:** el enunciado pone `M * V * P`, que es el **orden de aplicación** (primero modelo, luego vista, luego proyección). Como Unity usa **vectores columna** (`Matrix4x4 * Vector4`), la multiplicación real es **MVP = P · V · M** y p_clip = P · V · M · p_local. (`M·V·P` sería correcto con la convención de vectores fila de DirectX.)

```csharp
using UnityEngine;

public class Ej14_MVP : MonoBehaviour
{
    public Transform objeto;
    public Camera cam;

    void Start()
    {
        if (cam == null) cam = Camera.main;

        Matrix4x4 M = objeto.localToWorldMatrix;
        Matrix4x4 V = cam.worldToCameraMatrix;
        Matrix4x4 P = cam.projectionMatrix;
        Matrix4x4 MVP = P * V * M;

        Debug.Log(MatrixUtil.Fmt(M, "M") + MatrixUtil.Fmt(V, "V") +
                  MatrixUtil.Fmt(P, "P") + MatrixUtil.Fmt(MVP, "MVP = P·V·M"));

        Vector4 clip = MVP * new Vector4(0.5f, 0.5f, 0.5f, 1f);
        Vector3 ndc  = new Vector3(clip.x, clip.y, clip.z) / clip.w;
        Debug.Log($"clip = {MatrixUtil.Fmt(clip)}  ndc = {MatrixUtil.Fmt(ndc)}");
    }
}
```

(Archivo: [`Assets/Scripts/Ej14_MVP.cs`](Assets/Scripts/Ej14_MVP.cs).)

> 🛠️ **Escena `Ejercicio_14`:** la Main Camera lleva `Ej14_MVP` con el cubo como **Objeto**. El cálculo se hace en `Start` al pulsar **Play**.
> 📸 Console con las cuatro matrices y el vértice de prueba en clip y NDC.
> ✍️ **Resultado obtenido** (cámara en (0, 1, −10); cubo con Position (1, 0.5, 3), Rotation (0, 45, 0) y Scale (1, 2, 1)):
> ```
> P =
> |    0.5030    0.0000    0.0000    0.0000 |
> |    0.0000    1.7321    0.0000    0.0000 |
> |    0.0000    0.0000   -1.0006   -0.6002 |
> |    0.0000    0.0000   -1.0000    0.0000 |
>
> MVP = P·V·M =
> |    0.3557    0.0000    0.3557    0.5030 |
> |    0.0000    3.4641    0.0000   -0.8660 |
> |   -0.7075    0.0000    0.7075   12.4076 |
> |   -0.7071    0.0000    0.7071   13.0000 |
>
> clip = (0.8587, 0.8660, 12.4076, 13.0000)  ndc = (0.0661, 0.0666, 0.9544)
> ```

![ej14_consola](Screenshots/ej14_consola.png)

**Comprobación:**
- M y V son las mismas que en los ejercicios 12 y 13.
- En P, P₀₀ = 0.5030 en lugar de 0.9036 porque la Game View era más ancha en esta ejecución (aspect = 1.7321 / 0.5030 ≈ 3.44). El resto de P (FOV 60°, near 0.3, far 1000) es igual.
- La **última fila de la MVP** es (−0.7071, 0, 0.7071, 13): es la fila Z de V·M con el signo cambiado, porque la fila (0, 0, −1, 0) de P hace w_clip = −z_view.
- El vértice (0.5, 0.5, 0.5) da w = 13, que es la profundidad a la que está delante de la cámara. Al dividir entre w queda en NDC (0.066, 0.067, 0.954), dentro del cubo [−1, 1]³, así que es **visible** y está cerca del centro de la pantalla, como se ve en la Game View.

---

## 15. Rotación en el Start y matriz local → mundo resultante

```csharp
using UnityEngine;

public class Ej15_RotacionStart : MonoBehaviour
{
    public Vector3 rotacion = new Vector3(0, 45, 30);
    string texto;

    void Start()
    {
        Debug.Log(MatrixUtil.Fmt(transform.localToWorldMatrix, "M ANTES de rotar"));
        transform.Rotate(rotacion, Space.World);
        texto = MatrixUtil.Fmt(transform.localToWorldMatrix, $"M DESPUÉS de rotar {rotacion}");
        Debug.Log(texto);
    }

    void OnGUI() => GUI.Label(new Rect(10, 10, 600, 200), texto);
}
```

(Archivo: [`Assets/Scripts/Ej15_RotacionStart.cs`](Assets/Scripts/Ej15_RotacionStart.cs).)

**Qué debe salir:** antes de rotar, la submatriz 3×3 es la identidad (multiplicada por la escala) y la columna 4 es la posición. Después de rotar, la 3×3 pasa a contener la matriz de rotación (sus columnas son los nuevos `right`, `up` y `forward` del objeto, multiplicados por la escala) y **la columna de traslación no cambia**.

Por ejemplo, con `rotacion` = (0, 90, 0) en un cubo en (0, 0.5, 0) con escala 1 saldría:

```
| 0  0  1  0.0 |
| 0  1  0  0.5 |
|-1  0  0  0.0 |
| 0  0  0  1.0 |
```

> 🛠️ **Escena `Ejercicio_15`:** el script está en la Main Camera.
> 📸 Game View con la matriz DESPUÉS y Console con ANTES y DESPUÉS.

**Resultado obtenido.** El script se añadió a la **Main Camera**, que también es un objeto de la escena, en Position (0, 1, −10), con `rotacion` = (0, 45, 30):

```
M ANTES de rotar =                          M DESPUÉS de rotar (0, 45, 30) =
|  1.0000  0.0000  0.0000    0.0000 |       |  0.6124  -0.3536  0.7071    0.0000 |
|  0.0000  1.0000  0.0000    1.0000 |       |  0.5000   0.8660  0.0000    1.0000 |
|  0.0000  0.0000  1.0000  -10.0000 |       | -0.6124   0.3536  0.7071  -10.0000 |
|  0.0000  0.0000  0.0000    1.0000 |       |  0.0000   0.0000  0.0000    1.0000 |
```

**Comprobación:**
- **La columna de traslación no cambia:** (0, 1, −10) antes y después.
- Unity aplica los ángulos de Euler en orden Z, X, Y, así que la 3×3 es R = R_y(45°) · R_z(30°):

$$
\begin{pmatrix}0.7071&0&0.7071\\0&1&0\\-0.7071&0&0.7071\end{pmatrix}
\begin{pmatrix}0.8660&-0.5&0\\0.5&0.8660&0\\0&0&1\end{pmatrix}=
\begin{pmatrix}0.6124&-0.3536&0.7071\\0.5&0.8660&0\\-0.6124&0.3536&0.7071\end{pmatrix}
$$

  que coincide con la salida.
- Las columnas son los nuevos ejes del objeto en el mundo: right = (0.6124, 0.5, −0.6124), up = (−0.3536, 0.866, 0.3536) y forward = (0.7071, 0, 0.7071).
- Como se ha rotado la cámara, la Game View muestra la escena inclinada 30° y girada 45° hacia la derecha.

![ej15](Screenshots/ej15.png)

---

## 16. Matriz de modelo para Position (3, 1, 1), Rotation (0, 0, 0) y Scale (2, 2, 2)

M = T · R · S, con R = I:

$$
M=\begin{pmatrix}1&0&0&3\\0&1&0&1\\0&0&1&1\\0&0&0&1\end{pmatrix}
\begin{pmatrix}1&0&0&0\\0&1&0&0\\0&0&1&0\\0&0&0&1\end{pmatrix}
\begin{pmatrix}2&0&0&0\\0&2&0&0\\0&0&2&0\\0&0&0&1\end{pmatrix}
=\begin{pmatrix}2&0&0&3\\0&2&0&1\\0&0&2&1\\0&0&0&1\end{pmatrix}
$$

Aplicada al punto local P = (0.5, 0.5, 0.5), en coordenadas homogéneas (0.5, 0.5, 0.5, 1):

$$
M\cdot P=\begin{pmatrix}2\cdot0.5+3\\2\cdot0.5+1\\2\cdot0.5+1\\1\end{pmatrix}=\begin{pmatrix}4\\2\\2\\1\end{pmatrix}
$$

**P_world = (4, 2, 2)**

(En Unity: `transform.TransformPoint(new Vector3(0.5f,0.5f,0.5f))` devuelve (4, 2, 2).)

---

## 17. Escena con cámara, suelo y tres cubos + script de depuración de matrices

> 🛠️ **Montaje de la escena `Ejercicios_17_19`** (el ejercicio 18 está calculado a mano con estos valores)
>
> 1. **Main Camera:** Position **(0, 3, −10)**, Rotation **(0, 0, 0)**, Scale (1,1,1). Projection **Perspective**, FOV **60**, Near **0.3**, Far **1000**.
> 2. **Suelo:** `GameObject → 3D Object → Plane`, nombre `Suelo`, Position (0, 0, 0), Scale (2, 1, 2).
> 3. **Cubos** (`GameObject → 3D Object → Cube`), todos con Rotation (0,0,0) y Scale (1,1,1):
>    - `CuboRojo` → Position **(−2, 0.5, 0)**
>    - `CuboVerde` → Position **(0, 0.5, 3)**
>    - `CuboAzul` → Position **(2, 0.5, 0)**
> 4. **Colores:** materiales URP `MatRojo`, `MatVerde` y `MatAzul` (en `Assets/Materials/`), uno por cubo.
> 5. **Script:** `Ej17_19_DebugMatrices` en la **Main Camera**, con los tres cubos asignados.
> 6. **Game View en Full HD (1920×1080):** los píxeles del ejercicio 18 dependen de la resolución.
> 7. **Play**. A la derecha aparecen V, P y, para cada cubo, M y el vértice (0.5, 0.5, 0.5) en Local, World, View, Clip, NDC y Screen. También sale todo en la Console.
>
> 📸 Vista Scene con la escena montada y la Hierarchy.
> 📸 Vista Game en Play con el texto de las matrices.
> 📸 Console con el volcado completo.

![ej17_scene](Screenshots/ej17_scene.png)
![ej17_game](Screenshots/ej17_game.png)
![ej17_consola](Screenshots/ej17_consola.png)

El script ([`Assets/Scripts/Ej17_19_DebugMatrices.cs`](Assets/Scripts/Ej17_19_DebugMatrices.cs)) hace esto para cada cubo:

```csharp
Matrix4x4 M = cubo.localToWorldMatrix;
Matrix4x4 V = cam.worldToCameraMatrix;
Matrix4x4 P = cam.projectionMatrix;

Vector4 local = new Vector4(0.5f, 0.5f, 0.5f, 1f);
Vector4 world = M * local;
Vector4 view  = V * world;
Vector4 clip  = P * view;
Vector3 ndc   = new Vector3(clip.x, clip.y, clip.z) / clip.w;           // división de perspectiva
Vector3 screen = new Vector3((ndc.x + 1) * 0.5f * cam.pixelWidth,       // viewport transform
                             (ndc.y + 1) * 0.5f * cam.pixelHeight,
                             (ndc.z + 1) * 0.5f);
// Comprobación: cam.WorldToScreenPoint(world) da los mismos x,y (su z es la distancia en unidades)
```

**Resultados obtenidos** (vértice local (0.5, 0.5, 0.5); Game View en Full HD, 1920×1080):

```
V (worldToCameraMatrix) =                 P (perspectiva) =
|  1.0000  0.0000   0.0000    0.0000 |    |  0.9743  0.0000   0.0000   0.0000 |
|  0.0000  1.0000   0.0000   -3.0000 |    |  0.0000  1.7321   0.0000   0.0000 |
|  0.0000  0.0000  -1.0000  -10.0000 |    |  0.0000  0.0000  -1.0006  -0.6002 |
|  0.0000  0.0000   0.0000    1.0000 |    |  0.0000  0.0000  -1.0000   0.0000 |
```

Las tres M son traslaciones puras: T(−2, 0.5, 0), T(0, 0.5, 3) y T(2, 0.5, 0).

| Cubo | World | View | Clip | NDC | Screen (px) |
|---|---|---|---|---|---|
| Rojo | (−1.5, 1, 0.5) | (−1.5, −2, −10.5) | (−1.4614, −3.4641, 9.9061, 10.5) | (−0.1392, −0.3299, 0.9434) | (826.4, 361.8), depth 0.9717 |
| Verde | (0.5, 1, 3.5) | (0.5, −2, −13.5) | (0.4871, −3.4641, 12.9079, 13.5) | (0.0361, −0.2566, 0.9561) | (994.6, 401.4), depth 0.9781 |
| Azul | (2.5, 1, 0.5) | (2.5, −2, −10.5) | (2.4357, −3.4641, 9.9061, 10.5) | (0.2320, −0.3299, 0.9434) | (1182.7, 361.8), depth 0.9717 |

En los tres casos el cálculo manual (P·V·M) coincide con `Camera.WorldToScreenPoint` en x e y; en z, Unity da la distancia (10.5, 13.5, 10.5).

**Observaciones:**
- Los cubos rojo y azul están a la misma profundidad, así que tienen el mismo w (10.5), la misma y en NDC y la misma y en pantalla. Son simétricos en x respecto al centro, salvo por el +0.5 del vértice.
- El verde está más lejos (w = 13.5). Su NDC.z es mayor (0.956) y su y en NDC está más cerca de 0 que en los otros: al alejarse, el punto converge hacia el centro de la imagen. Es el efecto de la perspectiva.

---

## 18. Recorrido del vértice (0.5, 0.5, 0.5) del cubo rojo por el pipeline

Datos de partida (escena del ejercicio 17): cubo rojo en (−2, 0.5, 0) con escala 1 y sin rotación; cámara en (0, 3, −10) sin rotación, FOV 60°, near 0.3, far 1000, pantalla 1920×1080 (aspect = 1.7778).

### Diagrama

```mermaid
flowchart LR
    A["<b>Local / Object</b><br/>(0.5, 0.5, 0.5, 1)"] -- "M (localToWorld)" --> B["<b>World</b><br/>(-1.5, 1, 0.5, 1)"]
    B -- "V (worldToCamera)" --> C["<b>View / Camera</b><br/>(-1.5, -2, -10.5, 1)"]
    C -- "P (projection)" --> D["<b>Clip</b><br/>(-1.4614, -3.4641, 9.9061, 10.5)"]
    D -- "÷ w" --> E["<b>NDC</b><br/>(-0.1392, -0.3299, 0.9434)"]
    E -- "Viewport" --> F["<b>Screen</b><br/>(826.4, 361.8) px<br/>depth 0.9717"]
```

Diagrama como imagen (SVG renderizado a PNG), con los valores obtenidos en Unity a 1920×1080:

![ej18 diagrama](Screenshots/ej18_diagrama.png)

### Cálculo paso a paso

**1) Local → World** (matriz M = T(−2, 0.5, 0), porque R = I y S = I)

$$
M=\begin{pmatrix}1&0&0&-2\\0&1&0&0.5\\0&0&1&0\\0&0&0&1\end{pmatrix},\quad
M\begin{pmatrix}0.5\\0.5\\0.5\\1\end{pmatrix}=\begin{pmatrix}-1.5\\1\\0.5\\1\end{pmatrix}
$$

**2) World → View** (cámara sin rotación: se resta su posición y se invierte Z)

$$
V=\begin{pmatrix}1&0&0&0\\0&1&0&-3\\0&0&-1&-10\\0&0&0&1\end{pmatrix},\quad
V\begin{pmatrix}-1.5\\1\\0.5\\1\end{pmatrix}=\begin{pmatrix}-1.5\\-2\\-10.5\\1\end{pmatrix}
$$

El vértice está 1.5 a la izquierda, 2 por debajo de la cámara y 10.5 por delante (z negativa = delante).

**3) View → Clip** (perspectiva; 1/tan 30° = 1.7321)

- P00 = 1.7321 / 1.7778 = 0.9743
- P22 = −(1000.3)/(999.7) = −1.0006
- P23 = −2·1000·0.3/999.7 = −0.6002

$$
P=\begin{pmatrix}0.9743&0&0&0\\0&1.7321&0&0\\0&0&-1.0006&-0.6002\\0&0&-1&0\end{pmatrix}
$$

$$
\text{clip}=P\begin{pmatrix}-1.5\\-2\\-10.5\\1\end{pmatrix}=
\begin{pmatrix}0.9743\cdot(-1.5)\\1.7321\cdot(-2)\\(-1.0006)(-10.5)-0.6002\\10.5\end{pmatrix}=
\begin{pmatrix}-1.4614\\-3.4641\\9.9061\\10.5\end{pmatrix}
$$

El punto es visible porque −w ≤ x, y, z ≤ w.

**4) Clip → NDC** (división de perspectiva entre w = 10.5)

$$
\text{NDC}=(-1.4614,\,-3.4641,\,9.9061)/10.5=(-0.1392,\,-0.3299,\,0.9434)
$$

Todas las componentes están en [−1, 1], así que el punto está dentro del volumen de vista.

**5) NDC → Viewport → Screen** (1920×1080, origen abajo a la izquierda)

- Viewport: ((x+1)/2, (y+1)/2) = (0.4304, 0.3350)
- Screen: x = 0.4304 · 1920 = **826.4 px**, y = 0.3350 · 1080 = **361.8 px**
- Profundidad (depth buffer, [0, 1]) = (0.9434 + 1)/2 = **0.9717**

> `Camera.WorldToScreenPoint((-1.5, 1, 0.5))` devuelve (826.4, 361.8, **10.5**). Unity pone en z la distancia a la cámara en unidades de mundo, no la profundidad normalizada.

### Resumen

| Espacio | Coordenadas | Qué ha cambiado |
|---|---|---|
| Local | (0.5, 0.5, 0.5, 1) | esquina superior-derecha-trasera del cubo |
| World | (−1.5, 1, 0.5, 1) | se suma la posición del cubo |
| View | (−1.5, −2, −10.5, 1) | relativo a la cámara; Z invertida |
| Clip | (−1.4614, −3.4641, 9.9061, 10.5) | proyectado; w = distancia de profundidad |
| NDC | (−0.1392, −0.3299, 0.9434) | cubo normalizado [−1, 1]³ |
| Screen | (826.4, 361.8) px, depth 0.9717 | píxeles |

> ✅ **Comprobación con la salida del script (ejercicio 17), Game View a 1920×1080:** la fila de CuboRojo coincide **exactamente** con el cálculo manual: P00 = 0.9743, Clip = (−1.4614, −3.4641, 9.9061, 10.5), NDC = (−0.1392, −0.3299, 0.9434) y Screen = (826.4, 361.8) px con depth 0.9717. `Camera.WorldToScreenPoint` devuelve los mismos x e y, y en z la distancia, 10.5.

---

## 19. Cambios en M, V y P al mover objetos, rotar la cámara y cambiar la proyección

> El enunciado dice "escena del ejercicio 16", pero se refiere a la del **17** (la de los tres cubos).

> 🛠️ **Cómo reproducirlo** (escena `Ejercicios_17_19`, script `Ej17_19_DebugMatrices`, botones arriba a la izquierda)
> 1. **Play** (Game View a 1920×1080).
> 2. **Mover cubo rojo +1 X**.
> 3. **Rotar cubo rojo 30º Y**.
> 4. **Rotar cámara 15º Y**.
> 5. **Proyección -> Ortográfica**.
>
> Los cambios son acumulativos: cada paso parte del estado anterior. Hay una captura por paso.

![ej19 inicial](Screenshots/ej19_0_inicial.png)

Seguimiento del vértice local (0.5, 0.5, 0.5) del **cubo rojo** en cada paso (valores del script):

| Paso | World | View | Clip | NDC | Screen (px) |
|---|---|---|---|---|---|
| 0. Inicial | (−1.5, 1, 0.5) | (−1.5, −2, −10.5) | (−1.4614, −3.4641, 9.9061, 10.5) | (−0.1392, −0.3299, 0.9434) | (826.4, 361.8) |
| 1. Mover +1 X | (−0.5, 1, 0.5) | (−0.5, −2, −10.5) | (−0.4871, −3.4641, 9.9061, 10.5) | (−0.0464, −0.3299, 0.9434) | (915.5, 361.8) |
| 2. Rotar cubo 30° | (−0.3170, 1, 0.1830) | (−0.3170, −2, −10.1830) | (−0.3088, −3.4641, 9.5889, 10.1830) | (−0.0303, −0.3402, 0.9417) | (930.9, 356.3) |
| 3. Rotar cámara 15° | (−0.3170, 1, 0.1830) | (−2.9417, −2, −9.7540) | (−2.8661, −3.4641, 9.1597, 9.7540) | (−0.2938, −0.3551, 0.9391) | (677.9, 348.2) |
| 4. Ortográfica | (−0.3170, 1, 0.1830) | (−2.9417, −2, −9.7540) | (−0.3309, −0.4000, −0.9811, **1**) | (−0.3309, −0.4000, −0.9811) | (642.3, 324.0) |

Cada operación afecta solo a su etapa del pipeline:
- Mover o rotar el cubo cambia **World** en adelante.
- Rotar la cámara deja World igual y cambia **View** en adelante.
- Cambiar la proyección deja World y View iguales y cambia **Clip** en adelante.

### a) Mover el cubo → cambia la matriz de modelo M

Solo cambia la **columna de traslación** (m03, m13, m23). La 3×3 no se modifica.

| | Antes | Después de +1 X (esperado) | Obtenido |
|---|---|---|---|
| m03 | −2 | **−1** | **−1.0000** ✅ |
| m13 | 0.5 | 0.5 | 0.5000 ✅ |
| m23 | 0 | 0 | 0.0000 ✅ |

La 3×3 sigue siendo la identidad. El vértice en World pasa de (−1.5, 1, 0.5) a (−0.5, 1, 0.5), y en pantalla se desplaza de x = 826.4 a **915.5 px**. Las matrices V y P, y las M de los cubos verde y azul, no cambian.

![ej19 mover](Screenshots/ej19_1_mover.png)

### b) Rotar el cubo 30° en Y → cambia la 3×3 de M

Con cos 30° = 0.8660 y sin 30° = 0.5, la 3×3 pasa a ser:

```
|  0.8660  0  0.5000 |
|  0       1  0      |
| -0.5000  0  0.8660 |
```

La columna de traslación no cambia. El vértice en World ya no es simplemente posición + 0.5.

**M obtenida tras rotar** (después de haberlo movido a x = −1):
```
|    0.8660    0.0000    0.5000   -1.0000 |
|    0.0000    1.0000    0.0000    0.5000 |
|   -0.5000    0.0000    0.8660    0.0000 |
|    0.0000    0.0000    0.0000    1.0000 |
```
Coincide con lo esperado. La traslación (−1, 0.5, 0) se mantiene y el vértice pasa a World = (−1, 0.5, 0) + R_y(30°)·(0.5, 0.5, 0.5) = (−1 + 0.683, 1, −0.25 + 0.433) = **(−0.3170, 1, 0.1830)**.

![ej19 rotar](Screenshots/ej19_2_rotar.png)

### c) Rotar la cámara 15° en Y → cambia la matriz de vista V

V es la inversa de la transformación de la cámara (con Z invertida), así que:

- La **3×3 de V** pasa a ser la rotación **inversa** (−15°), con la tercera fila cambiada de signo.
- La **columna de traslación de V** también cambia, aunque la cámara no se haya movido, porque vale −Rᵀ·posición_cámara.
- **M de los cubos no cambia**, y **P tampoco**. Los cubos se desplazan en pantalla solo por el cambio de V.

**V obtenida, antes y después de rotar la cámara 15° en Y:**
```
Antes:                                      Después:
|  1.0000  0.0000   0.0000    0.0000 |      |  0.9659  0.0000  -0.2588   -2.5882 |
|  0.0000  1.0000   0.0000   -3.0000 |      |  0.0000  1.0000   0.0000   -3.0000 |
|  0.0000  0.0000  -1.0000  -10.0000 |      | -0.2588  0.0000  -0.9659   -9.6593 |
|  0.0000  0.0000   0.0000    1.0000 |      |  0.0000  0.0000   0.0000    1.0000 |
```
- Fila 0 = (cos 15°, 0, −sin 15°) y fila 2 = −(sin 15°, 0, cos 15°): es la rotación inversa con la Z cambiada de signo.
- Traslación: −Rᵀ·(0, 3, −10) = (−10·sin 15°, −3, −10·cos 15°) con Z negada, que da **(−2.5882, −3, −9.6593)**. Cambia aunque la cámara no se haya movido.
- Las tres M y la P no cambian. El vértice del cubo rojo sigue en World (−0.3170, 1, 0.1830), pero en View pasa a (−2.9417, −2, −9.7540) y en pantalla se va de x = 930.9 a **677.9 px**: al girar la cámara a la derecha, la escena se desplaza a la izquierda.

![ej19 cámara](Screenshots/ej19_3_camara.png)

### d) Perspectiva ↔ Ortográfica → cambia la matriz de proyección P

| Elemento | Perspectiva (FOV 60, 16:9) | Ortográfica (size 5, 16:9) | Significado |
|---|---|---|---|
| P00 | 0.9743 = 1/(aspect·tan(fov/2)) | 0.1125 = 1/(size·aspect) | escala horizontal |
| P11 | 1.7321 = 1/tan(fov/2) | 0.2000 = 1/size | escala vertical |
| P22 | −1.0006 = −(f+n)/(f−n) | −0.0020 = −2/(f−n) | mapeo de Z |
| P23 | −0.6002 = −2fn/(f−n) | −1.0006 = −(f+n)/(f−n) | desplazamiento de Z |
| P32 | **−1** | **0** | copia −z_view en w |
| P33 | **0** | **1** | w = 1 |

**Diferencias clave:**

- En **perspectiva**, la última fila es (0, 0, −1, 0), así que **w_clip = −z_view** (la distancia). Al dividir entre w, los objetos lejanos se hacen más pequeños (escorzo), y la profundidad NDC es **no lineal** (mucha precisión cerca y poca lejos).
- En **ortográfica**, la última fila es (0, 0, 0, 1), así que **w = 1**: no hay división de perspectiva, el tamaño no depende de la distancia y la profundidad es **lineal**.
- P00 y P11 dependen del FOV en perspectiva y de `orthographicSize` en ortográfica.
- Mientras tanto, M y V no cambian.

**P obtenidas (1920×1080):**
```
Perspectiva:                                Ortográfica (size 5):
|  0.9743  0.0000   0.0000   0.0000 |       |  0.1125  0.0000   0.0000   0.0000 |
|  0.0000  1.7321   0.0000   0.0000 |       |  0.0000  0.2000   0.0000   0.0000 |
|  0.0000  0.0000  -1.0006  -0.6002 |       |  0.0000  0.0000  -0.0020  -1.0006 |
|  0.0000  0.0000  -1.0000   0.0000 |       |  0.0000  0.0000   0.0000   1.0000 |
```
Coinciden exactamente con los valores teóricos de la tabla.

Con la proyección ortográfica, el vértice del cubo rojo en Clip tiene **w = 1** y en NDC = **(−0.3309, −0.4000, −0.9811)**. Clip y NDC son iguales porque dividir entre 1 no cambia nada.

**Consecuencias numéricas:**
- **y en NDC = −0.4 para los tres cubos.** Sus vértices tienen la misma y_view (−2) y, sin perspectiva, la y en pantalla ya no depende de la distancia: −2 · 0.2 = −0.4. En perspectiva salían −0.3299 y −0.2566, distintas según la profundidad. En la captura se ve: los tres cubos aparecen a la misma altura y del mismo tamaño.
- **La profundidad pasa a ser lineal.** NDC.z = −0.0020·(−9.754) − 1.0006 = −0.9811. Los tres vértices quedan cerca de −1 porque están muy cerca del plano near en comparación con far = 1000. En perspectiva estaban en torno a 0.94.

![ej19 ortográfica](Screenshots/ej19_4_orto.png)

---

### Estructura del repositorio

```
.
├── Readme.md                  (este documento)
├── Docs/
│   └── Seminario 5 - Mundos VIrtuales.md   (enunciado)
├── Assets/
│   ├── Scenes/                (una escena por ejercicio o grupo de ejercicios)
│   ├── Scripts/               (scripts de los ejercicios + MatrixUtil.cs)
│   ├── Materials/             (materiales de los cubos)
│   └── Settings/              (URP)
├── Packages/
├── ProjectSettings/
├── Scripts/                   (copia de Assets/Scripts para consultarlos sin abrir Unity)
└── Screenshots/               (capturas y GIFs de cada ejercicio)
```
