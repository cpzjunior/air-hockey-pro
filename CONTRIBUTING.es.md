| 🇺🇸 [en](CONTRIBUTING.md) | 🇪🇸 [es](CONTRIBUTING.es.md) | 🇮🇹 [it](CONTRIBUTING.it.md) | 🇧🇷 [pt-BR](CONTRIBUTING.pt-BR.md) | 🤖 [ai](CONTRIBUTING.ai.md) |
|---|---|---|---|---|

# Contribuir

Las contribuciones a Air Hockey Pro son bienvenidas.

Este es el segundo juego de una serie didáctica, así que el código está hecho para leerse
tanto como para jugarse. Las contribuciones pueden incluir correcciones de errores, ideas
de jugabilidad, ajustes de equilibrio, traducciones, mejoras en la documentación y código
más claro.

## Issues

Usa las issues para informar de errores, proponer ideas o discutir cambios importantes.

Para un error, indica cuando sea posible:

* Versión del juego (visible en el menú principal) y sistema operativo
* Control usado (teclado, ratón o gamepad)
* Pasos para reproducirlo, qué ocurrió y qué esperabas

Para una idea, explica la motivación y cómo cambia la forma de jugar.

## Pull Requests

Mantén los pull requests enfocados y explica qué se cambió y por qué.

Para cambios importantes (nuevos modos, nuevos torneos, cambios de arquitectura), abre
primero una issue para discutir la propuesta.

Antes de abrir un pull request:

* Ejecuta `dotnet build` y `dotnet test`. Los warnings son errores, así que el build debe
  quedar limpio.
* Juega el cambio al menos una vez: las pruebas no muestran si algo es divertido.

## Pautas de Código

Las contribuciones deben:

* Mantener `Core/` libre de MonoGame: las reglas del juego siguen siendo testeables sin
  ventana.
* Comunicarse mediante eventos (`EventBus`) en lugar de llamadas directas entre sistemas.
* Documentar cada miembro público con `/// <summary>`; el build falla sin ello.
* Escribir cada `using` explícitamente (los implicit usings están desactivados).
* Añadir o actualizar pruebas en `tests/` para cambios en `Core/`.
* Escribir los comentarios del código en inglés y explicar el porqué, no solo el qué: hay
  gente aprendiendo de ellos.
* Mantener los cambios de física en `Core/Match.cs` y `Core/Mallet.cs`, cubiertos por
  pruebas en `MatchTests`.
* Respaldar los cambios de equilibrio con números, por ejemplo una simulación de muchas
  partidas (ver las [Recetas](docs/03-how-to/README.es.md)).

## Traducciones

El juego y su documentación están disponibles en inglés, español, italiano, portugués de
Brasil y alemán (solo el juego).

* Un texto nuevo necesita su clave en todos los archivos de
  `src/AirHockeyPro/Content/Lang/`.
* Los textos solo pueden usar caracteres Latin-1 (el rango incluido en las fuentes) y deben
  ser cortos, porque los botones y las filas del menú tienen ancho fijo.
* Un cambio en la documentación debe llegar a todos los idiomas. Si no puedes traducirlo,
  cambia la versión en inglés e indícalo en el pull request.
* Los textos de la historia (capítulos, frases de los rivales, epílogos) son parte del
  juego: uno nuevo también necesita todos los idiomas.
* Los hablantes nativos son especialmente bienvenidos para revisar las traducciones
  existentes.

## Recursos

El arte está hecho de formas primitivas, y todos los sonidos y la música se sintetizan por
código. No añadas imágenes, sonidos, música ni fuentes que no tengas derecho a compartir.
Las fuentes nuevas deben tener una licencia que permita la redistribución, como la SIL Open
Font License.

## Discusiones

Las distintas perspectivas son bienvenidas. Critica ideas y código, no personas, y mantén
las discusiones constructivas.

## Licencia

Al contribuir, aceptas que tus contribuciones puedan distribuirse bajo la
[licencia MIT](LICENSE) del proyecto.
