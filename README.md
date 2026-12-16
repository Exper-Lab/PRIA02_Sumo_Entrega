# PRIA02 · Sumo multijugador

José Carlos Cepero González · Máster de Videojuegos

## Versión LTS para la práctica

Este repositorio contiene el proyecto de entrega para **Unity 6000.3.8f1 LTS**. Clona el repositorio o descarga el ZIP desde el menú Code y descomprímelo. Añade a Unity Hub la carpeta que contiene Assets, Packages y ProjectSettings.

1. Abre el proyecto con Unity 6000.3.8f1 y espera a que termine la importación.
2. Abre `Assets/Scenes/Dohyo.unity`. El escenario empieza vacío. Cada participante recibe una instancia del prefab Sumotori al conectarse.
3. En el mismo ordenador, ejecuta la escena en el editor y en una compilación de escritorio. Pulsa **Host** en la primera ventana y **Client** en la segunda. La dirección local es `127.0.0.1` y el puerto es `7777`.
4. Comprueba que ambas ventanas indican dos jugadores. Mueve uno con WASD, cambia de ventana y mueve el otro con las flechas. Cada ventana debe mostrar las dos posiciones.
5. Pulsa **Color** en cada ventana por separado. Debe cambiar solo el luchador local y ambas instancias deben registrar el mismo RGB para ese jugador.

## Configuración

El proyecto utiliza Netcode for GameObjects 2.14.0, Unity Transport 2.6.0, Input System 1.20.1, Multiplayer Play Mode 2.0.1 y URP 17.3.0. Los scripts de juego están en `Assets/Scripts`. Los ajustes de la plantilla y las dependencias se han adaptado a la versión LTS.

## Dónde revisar el código

- [UIManager.cs](Assets/Scripts/UIManager.cs) enlaza los botones y busca el personaje de la conexión local.
- [MovementPlayer.cs](Assets/Scripts/MovementPlayer.cs) procesa el movimiento y las llamadas RPC que aplican un mismo color a las réplicas del luchador.
- [PrepararEscenaInicial.cs](Assets/Editor/PrepararEscenaInicial.cs) y [ConfigurarSumo.cs](Assets/Editor/ConfigurarSumo.cs) preparan el terreno, el prefab y el Canvas. La escena de entrega ya está configurada.

## Comprobación local del 16 de diciembre de 2026

Dos instancias de una compilación de prueba para macOS se conectaron en modo sin gráficos. La prueba automatizada usó los botones de la escena y el sistema de entrada de Unity. Se revisaron 75 muestras por instancia durante 14,8 segundos.

- Las dos instancias mostraron dos jugadores. El host avanzó con W y el cliente se desplazó hacia la derecha. Cada uno recorrió 2,35 unidades en su primer movimiento.
- El cliente empujó al luchador del host. Tras detenerse, las dos instancias registraron las mismas posiciones. La altura de ambos se mantuvo en 0,50 durante las muestras.
- Cada participante pulsó Color dos veces. Ambos recibieron los mismos valores para cada luchador. El host pasó de `#2A34CC` a `#12D13D` y el cliente de `#1BDE61` a `#1934E7`. Los colores son aleatorios y variarán en otra partida.

El prefab Sumotori tiene una masa de 0,35 y una fuerza de movimiento de 5. Con la masa anterior, el rozamiento impedía arrancar. La matriz de colisiones se guardó en el formato de Unity 6.3 para que el suelo sostenga a los luchadores.

La prueba verificó los datos de posición y el color en cada Renderer. La presentación en pantalla y la fluidez visual requieren una partida con gráficos. Los instrumentos de prueba solo se añadieron a una copia temporal.
