<div align="center">

<img src="docs/logo.png" width="88" alt="Underpass">

# Underpass

<a href="README.md"><img src="docs/lang-en.svg" height="32" alt="English"></a>
<a href="README.tr.md"><img src="docs/lang-tr.svg" height="32" alt="Türkçe"></a>
<a href="README.ru.md"><img src="docs/lang-ru.svg" height="32" alt="Русский"></a>
<a href="README.ar.md"><img src="docs/lang-ar.svg" height="32" alt="العربية"></a>
<a href="README.fa.md"><img src="docs/lang-fa.svg" height="32" alt="فارسی"></a>
<a href="README.zh.md"><img src="docs/lang-zh.svg" height="32" alt="中文"></a>
<a href="README.vi.md"><img src="docs/lang-vi.svg" height="32" alt="Tiếng Việt"></a>
<img src="docs/lang-es-on.svg" height="32" alt="Español">

### Como una VPN solo para las aplicaciones que elijas, pero sin VPN.

<a href="../../releases/latest"><img src="docs/button-download-es.svg" height="48" alt="Descargar para Windows"></a>
<a href="https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f"><img src="docs/button-virustotal-es.svg" height="48" alt="Informe de VirusTotal"></a>
<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support-es.svg" height="48" alt="Apoyar en Kreosus"></a>

Totalmente gratis. Sin instalador, sin cuenta y sin anuncios. Por ahora, solo para Windows.

</div>

> [!WARNING]
> **Tu antivirus puede bloquear la descarga.** Creemos que es una falsa alarma y solo apareció al descargar el zip. En nuestro PC elegimos **Permitir** en Seguridad de Windows, lo descargamos de nuevo y el programa se abrió y funcionó con normalidad. Microsoft Defender no encontró nada al analizar uno por uno los archivos que contiene. **No hace falta desactivar el antivirus.**
>
> Si se bloqueó, abre **Seguridad de Windows > Protección contra virus y amenazas > Historial de protección**, selecciona la entrada de Underpass, elige **Permitir** y descárgalo de nuevo. Si está en cuarentena, elige **Restaurar** y después **Permitir en el dispositivo**. Hazlo solo con un archivo descargado desde esta página; si no estás seguro, déjalo bloqueado. **Permitir** vale para todos los archivos que reciban el mismo nombre de alerta; cuando hayas extraído el zip, retira el permiso en **Amenazas permitidas**.

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/compare-dark-es.svg">
  <img src="docs/compare-light-es.svg" width="640" alt="Con una VPN, Discord, el navegador y el juego pasan por el servidor VPN. Con Underpass solo Discord pasa por la puerta; el navegador y el juego van directos a internet.">
</picture>

</div>

¿Tu proveedor de internet tiene **bloqueado Discord o Roblox**? Underpass supera el bloqueo solo para las aplicaciones que elijas. Si activas Discord, solo cambia Discord. Tus juegos, tu navegador y tus descargas se conectan igual que antes, con el mismo ping.

<div align="center">
<img src="docs/underpass-es.gif" width="540" alt="Underpass en marcha: las aplicaciones cruzan una puerta hacia el lado protegido">
</div>

| 🎯 Solo lo que eliges | ⚡ El mismo ping | 🪶 Ligero |
|:--|:--|:--|
| Un interruptor para cada aplicación. Discord y Roblox ya vienen incluidos; el resto de tus aplicaciones y juegos se detecta automáticamente. | No hay ningún servidor de por medio. En [nuestra prueba](docs/DETAILS.md#how-it-works) el ping fue de 68 ms con Underpass apagado y de 68 ms encendido. | Menos de 50 MB de memoria en segundo plano. Es solo una carpeta, sin instalación. |
| 🔒 **Privado** | 🌍 **Doce idiomas** | 💚 **Gratis** |
| Los sitios que visitas no se guardan ni se envían a ninguna parte. | Se abre en el idioma de tu Windows, con aspecto claro u oscuro. | Sin anuncios, sin cuenta y sin límite de tiempo ni de velocidad. |

## ¿VPN o Underpass?

| | Underpass | GoodbyeDPI | Una VPN normal |
|---|---|---|---|
| Qué abarca | **Solo las aplicaciones que activas** | Todo el equipo o una lista de sitios | Todo el equipo, salvo que configures el túnel dividido |
| Cómo se usa | Una ventana con interruptores | Línea de comandos | Una aplicación, a menudo con cuenta |
| Servidor intermedio | No | No | Sí |
| Ping en los juegos | Igual que antes | Sin servidor, pero también abarca los juegos | Normalmente más alto |
| Apagarlo para una sola aplicación | Un clic | No es posible | Solo con túnel dividido |
| Oculta tu dirección IP | **No** | No | Sí |
| Precio | Gratis | Gratis, código abierto | A menudo con suscripción o límite de datos |

- **Elige Underpass** si quieres que funcione una aplicación bloqueada y que tus juegos, tu navegador y tus descargas sigan yendo rápido.
- **Elige una VPN** si quieres ocultar tu dirección IP o necesitas privacidad en una red Wi-Fi pública.

[Comparación completa (en inglés)](docs/DETAILS.md#vpn-or-underpass)

## ¿Dónde están bloqueados?

| Aplicación | Países donde se ha informado de un bloqueo |
|---|---|
| **Discord** | Turquía, Rusia, Irán, China, Camboya, Tanzania |
| **Roblox** | Turquía, Egipto, Irak, Omán, Catar, Palestina |

Comprobado el 1 de enero de 2027 con mediciones de [OONI](https://explorer.ooni.org/) y noticias; puede cambiar en cualquier momento. Hasta ahora solo hemos probado Underpass en Turquía. En otros países puede que no funcione. [Cuéntanos cómo va en el tuyo](../../issues/new/choose).

## Cómo empezar

1. [Descarga el zip](../../releases/latest), haz clic derecho y elige **Extraer todo**.
2. Abre `Underpass.exe` y acepta el permiso de administrador; el controlador de red lo necesita.
3. Activa tus aplicaciones y después el interruptor grande de arriba. Eso es todo.

> [!TIP]
> ¿La aplicación ya estaba abierta? Ciérrala y vuelve a abrirla. Apaga antes cualquier VPN. Si tu aplicación no está en la lista, usa **Elegir aplicación**, abajo.

| La aplicación dice | Qué significa |
|---|---|
| **lista** | Espera a que abras la aplicación |
| **activa** | La aplicación se conectó y no encontró ningún bloqueo |
| **conectada** | Superó un bloqueo |
| **no detectada** | La aplicación no está en este equipo |

Hecho para Windows 10 y 11 de 64 bits. Puede funcionar en Windows 7 y 8.1, pero sin garantía; si no funciona, [envíanos tu registro](#algo-no-funciona) y buscaremos una solución.

## Ajustes

- **Iniciar con Windows:** no abre ninguna ventana y espera junto al reloj.
- **Pedir permiso de administrador solo una vez:** después se abre sin preguntar.
- **Avisar de nuevas versiones:** consulta GitHub una vez al día y no descarga nada.
- **Apariencia:** como Windows, claro u oscuro.
- **Guardar un registro:** ayuda a encontrar un problema. Está apagado hasta que lo actives.

## Cómo funciona

Tu proveedor lee el nombre del sitio en el primer paquete de la conexión y la corta. Esto se llama bloqueo DPI. En las aplicaciones que activas, Underpass divide en dos solo ese paquete para que no se pueda leer el nombre, y corrige las respuestas DNS falsas con DNS cifrado. El resto de la conexión, incluidos el tráfico de los juegos y la voz, nunca pasa por el programa.

Los bloqueos cambian de un proveedor a otro. Si no funciona con el tuyo, dinos cuál usas.

## ¿Es seguro?

- **El código está aquí.** Cualquiera puede leerlo y comprobarlo.
- **VirusTotal, versión 1.0:** [64 de 67](https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f) antivirus no encontraron nada en el zip y [67 de 69](https://www.virustotal.com/gui/file/449d5b51eedc9f3ab8ff2b2ef3843854f15ee81e0c5251920db5bfb7c39756ea) no encontraron nada en el exe; Microsoft no encontró nada en ninguno. Dos de los tres avisos del zip (Kaspersky y Elastic) señalan WinDivert, el controlador de red que también usa GoodbyeDPI. El propio Kaspersky lo etiqueta como "not-a-virus" (no es un virus). [Quién marcó el exe y por qué (en inglés)](docs/DETAILS.md#is-it-safe)
- **Windows puede avisarte** de un editor desconocido, porque Underpass no tiene un certificado de pago. Descárgalo solo desde esta página.

> [!WARNING]
> A algunos juegos con sistema antitrampas puede no gustarles el controlador de red. Antes de abrir uno, haz clic derecho en el icono junto al reloj y elige **Salir**. Nadie puede prometerte que no te sancionarán.

Eres responsable de cumplir las normas del lugar donde vives.

## Preguntas frecuentes

<details>
<summary><b>¿Mis juegos irán con lag?</b></summary>

No. Los juegos que no activas no se tocan. En las aplicaciones que sí activas, solo se modifica el primer paquete de cada conexión nueva.

</details>
<details>
<summary><b>¿Sirve para otras aplicaciones bloqueadas o para mi navegador?</b></summary>

Sí. Activa cualquier aplicación de la lista. Funciona cuando el bloqueo mira el nombre del sitio o da respuestas DNS falsas. No puede abrir servicios bloqueados por dirección IP ni cerrados para tu país.

</details>
<details>
<summary><b>¿Puedo usarlo junto con una VPN?</b></summary>

No hace falta. Apaga antes la VPN, también la que algunos navegadores llevan integrada.

</details>
<details>
<summary><b>¿Cómo recibo las actualizaciones?</b></summary>

Underpass te avisa cuando hay una versión nueva. Tú decides si la descargas; nada se instala solo.

</details>
<details>
<summary><b>¿Cómo lo elimino?</b></summary>

En Ajustes, desactiva **Iniciar con Windows** y **Pedir permiso de administrador solo una vez**, elige **Salir** en el icono junto al reloj y borra la carpeta.

</details>
<details>
<summary><b>¿Puedo cerrar la ventana?</b></summary>

Sí. Underpass sigue funcionando junto al reloj. Para detenerlo del todo, haz clic derecho en el icono y elige **Salir**; tu internet volverá a funcionar como antes.

</details>

## ¿Algo no funciona?

Abre **Ajustes**, activa **Guardar un registro**, repite el problema y pulsa **Mostrar archivo**. Después [abre un informe](../../issues/new/choose) con ese archivo y una captura de pantalla. El formulario está en inglés, pero puedes escribir en español. El registro no contiene los sitios que visitas.

¿Tienes una idea, necesitas una pequeña aplicación gratuita o has visto un error en esta traducción? [Cuéntanoslo también](../../issues/new/choose).

## Apoyar

Underpass lo hace una sola persona y seguirá siendo gratis. Si te ha servido, puedes invitar a un café a la próxima corrección. Una estrella en esta página o compartirla con un amigo ayuda igual.

<div align="center">

<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support-es.svg" height="48" alt="Apoyar en Kreosus"></a>

[$1](https://kreosus.com/yatkoraca?tier=1&monthly=0) &nbsp;|&nbsp; [$5](https://kreosus.com/yatkoraca?tier=5&monthly=0) &nbsp;|&nbsp; [$10](https://kreosus.com/yatkoraca?tier=10&monthly=0) &nbsp;|&nbsp; [$20](https://kreosus.com/yatkoraca?tier=20&monthly=0) &nbsp;|&nbsp; [$50](https://kreosus.com/yatkoraca?tier=50&monthly=0) &nbsp;|&nbsp; [$100](https://kreosus.com/yatkoraca?tier=100&monthly=0) &nbsp;|&nbsp; [$500](https://kreosus.com/yatkoraca?tier=500&monthly=0)

</div>

**¿Quieres patrocinarlo?** Escribe un mensaje privado en [Kreosus](https://kreosus.com/yatkoraca) o abre una [solicitud de patrocinio](../../issues/new?template=sponsor.yml) pública.

## Licencia

Copyright © 2026 [YatkoRaca](https://github.com/YatkoRaca). Puedes usarlo gratis y compartirlo sin modificar. No se permite venderlo, publicar versiones modificadas ni presentarlo como propio; se aplica el archivo [LICENSE](LICENSE). No está afiliado a Discord, Roblox ni Microsoft.

[Todos los detalles: pruebas, ajustes, eliminación y más preguntas (en inglés)](docs/DETAILS.md)
