# Seminario 5 - Mundos VIrtuales

1. ﻿﻿﻿¿Qué funciones y propiedades se pueden usar en los scripts de Unity para llevar a cabo traslaciones, rotaciones y escalados tanto en espacio local como en espacio global?
2. ﻿﻿﻿Supón que aplicas las siguientes dos secuencias de transformaciones a un objeto en Unity mediante script:
	- ﻿﻿Secuencia A: Escala el objeto al doble en el eje X (Vector3(2, 1, 1)) y posteriormente aplícale una rotación de 45° respecto al eje Z
	- ﻿﻿Secuencia B: Rota el objeto 45º respecto al eje Z y posteriormente aplícale un escalado al doble en el eje X (Vector3(2, 1, 1)).
3. ﻿﻿﻿¿Obtendrías el mismo resultado en ambos casos? Justifica la respuesta geométricamente y mediante el álgebra matricial de transformaciones afines.
4. ﻿﻿﻿Dado un objeto con Position (2, 0, -5) y Rotation (0, 90, 0) en el Inspector, ¿cómo puedes calcular mediante código las coordenadas globales de un punto definido en su espacio local como Plocal= (1, 1, 1)? Indica la función específica de Unity que realiza esta operación.
5. ﻿﻿﻿Sitúa una esfera de radio 1 en el campo de visión de la cámara y configura mediante script el volumen de vista (frustum) de modo que quede recortada parcialmente por el plano de corte cercano (Near Clip Plane).
6. ﻿﻿﻿Sitúa la esfera de radio 1 en el campo de visión de la cámara y configura mediante script el volumen de vista para que quede completamente fuera de la vista por estar por delante del plano cercano.
7. ﻿﻿﻿¿Cómo puedes modificar por código el ángulo de visión de la cámara en proyección en perspectiva? ¿Qué efecto visual produce disminuir significativamente dicho ángulo compensándolo con el alejamiento físico de la cámara respecto al objeto (efecto Dolly Zoom)?
8. ﻿﻿﻿Es correcta la siguiente afirmación: "Para realizar la proyección al espacio 2D, en el inspector de la cámara, cambiaremos el valor de projection, asignandole el valor de orthographic". Indicar cómo se realiza esta misma operación desde un script en C#.
9. ﻿﻿﻿Especifica cómo realizar las siguientes operaciones de rotación utilizando exclusivamente la estructura Quaternion (evitando Transform.Rotate o el uso de angulos de Euler directos):
	- ﻿﻿Una rotación de 60º alrededor del eje Y global.
	- ﻿﻿Orientar el eje frontal de un objeto hacia un punto objetivo en el espacio.
	- ﻿﻿Una interpolación esférica suave entre dos orientaciones.
10. ﻿﻿﻿﻿¿Cómo puedes averiguar la matriz de proyección en perspectiva que se ha usado para proyectar la escena al último frame renderizado desde la API de Unity?
11. ﻿﻿﻿﻿¿Cómo puedes averiguar la matriz de proyección ortográfica que se ha usado para proyectar la escena al último frame renderizado desde la API de Unity?
12. ﻿﻿﻿﻿¿Cómo puedes obtener la matriz de transformación entre el sistema de coordenadas local de un objeto y el sistema mundial (World)?
13. ﻿﻿﻿﻿¿Cómo puedes obtener la matriz para cambiar al sistema de referencia de vista (Camera/View space)? ¿Por qué los valores del eje Z cambian de signo en este espacio respecto al espacio mundial?
14. ﻿﻿﻿﻿Escribe un script en Unity que calcule la matriz completa de transformación modelo-vista-proyección (M * V * P) para un objeto determinado en la escena y la muestre por consola.
15. ﻿﻿﻿﻿Aplica una rotación en el Start de uno de los objetos de la escena y muestra en la consola o pantalla la matriz de cambio al sistema de referencias mundial resultante.
16. ﻿﻿﻿﻿Explicita la matriz de transformación de modelo (M) 4x4 correspondiente a un objeto cuyo Transform en el Inspector indica: Position (3, 1, 1), Rotation (0, 0, 0) y Scale (2, 2, 2). Realiza la multiplicación matricial sobre el punto local P=(0.5,0.5,0.5) para obtener sus coordenadas en el espacio de mundo.
17. ﻿﻿﻿﻿Crea una escena en Unity con los siguientes elementos: cámara principal, plano base (como suelo) y tres cubos de distinto color (rojo, verde, azul) colocados en posiciones distintas en el espacio. Realiza un script de depuración adjunto a la cámara que permita visualizar en consola o en pantalla las matrices de transformación (Model, View, Projection) y sus resultados aplicados sobre un vértice de cada cubo.
18. ﻿﻿﻿﻿Dibuja en un programa de edición gráfica o diagrama el recorrido de las coordenadas de un vértice específico del cubo rojo a lo largo del pipeline gráfico: Local→World→Camera/View→Clip Space→NDC→Viewport/Screen\ Indica cómo cambia su valor en cada espacio y aplica la transformación manualmente a un punto (por ejemplo, el vértice (0.5,0.5,0.5) registrando los resultados paso a paso.
19. ﻿﻿﻿﻿En la escena del ejercicio 16, mueve o rota uno de los cubos y muestra cómo cambian los valores de su matriz de modelo. Rota la cámara y muestra cómo se modifica la matriz de vista. Cambia entre proyección ortografica y perspectiva en tiempo de ejecución y compara las diferencias numéricas de los elementos de la matriz de proyección.