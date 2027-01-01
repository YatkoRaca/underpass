<div align="center">

<img src="../logo.png" width="88" alt="Underpass">

# Underpass

<a href="../../README.md"><img src="../lang-en.svg" height="32" alt="English"></a>
<a href="README.tr.md"><img src="../lang-tr.svg" height="32" alt="Türkçe"></a>
<a href="README.ru.md"><img src="../lang-ru.svg" height="32" alt="Русский"></a>
<a href="README.ar.md"><img src="../lang-ar.svg" height="32" alt="العربية"></a>
<a href="README.fa.md"><img src="../lang-fa.svg" height="32" alt="فارسی"></a>
<a href="README.zh.md"><img src="../lang-zh.svg" height="32" alt="中文"></a>
<a href="README.vi.md"><img src="../lang-vi.svg" height="32" alt="Tiếng Việt"></a>
<img src="../lang-es-on.svg" height="32" alt="Español">

### Acceso a aplicaciones bloqueadas sin VPN, solo para las aplicaciones que seleccione.

<a href="https://github.com/YatkoRaca/UnderPass/releases/latest"><img src="../button-download-es.svg" height="48" alt="Descargar para Windows"></a>
<a href="https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f"><img src="../button-virustotal-es.svg" height="48" alt="Informe de VirusTotal"></a>
<a href="https://kreosus.com/yatkoraca"><img src="../button-support-es.svg" height="48" alt="Apoyar en Kreosus"></a>

Totalmente gratuito. Sin instalación, sin cuenta y sin publicidad. Disponible actualmente solo para Windows.

</div>

> [!WARNING]
> **Es posible que su antivirus bloquee la descarga.** Se considera que esta advertencia es un falso positivo. Solo se ha observado durante la descarga del archivo zip, y el programa funcionó con normalidad una vez concedido el permiso. **No es necesario desactivar el antivirus.**
>
> **Si la descarga se bloquea:**
>
> 1. Abra **Seguridad de Windows > Protección contra virus y amenazas > Historial de protección**.
> 2. Seleccione la entrada de Underpass y haga clic en **Permitir**. Si el archivo está en cuarentena, haga clic primero en **Restaurar** y después en **Permitir en el dispositivo**.
> 3. Descargue de nuevo el archivo desde esta página.
>
> Siga estos pasos únicamente con un archivo descargado desde esta página. Si no está seguro de su procedencia, manténgalo bloqueado. El permiso también se aplica a otros archivos detectados con el mismo nombre de amenaza, por lo que se recomienda retirarlo en **Amenazas permitidas** después de extraer el zip.

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="../compare-dark-es.svg">
  <img src="../compare-light-es.svg" width="640" alt="Con una VPN, Discord, el navegador y el juego pasan por el servidor VPN. Con Underpass, solo Discord pasa por la puerta; el navegador y el juego se conectan directamente a internet.">
</picture>

</div>

Underpass restablece el acceso a aplicaciones como **Discord y Roblox cuando están bloqueadas** por el proveedor de internet, únicamente para las aplicaciones que usted seleccione. Al activar Discord, solo cambia la conexión de Discord. Los juegos, el navegador y las descargas siguen conectándose como antes, con el mismo ping.

<div align="center">
<img src="../underpass-es.gif" width="540" alt="Underpass en funcionamiento: las aplicaciones cruzan una puerta hacia el lado protegido">
</div>

| 🎯 Control por aplicación | ⚡ El mismo ping | 🪶 Ligero |
|:--|:--|:--|
| Cada aplicación tiene su propio interruptor. Discord y Roblox están incluidos; las demás aplicaciones y juegos se detectan automáticamente. | No hay ningún servidor intermedio. En las [pruebas realizadas](../DETAILS.md#how-it-works), el ping fue de 68 ms tanto con Underpass desactivado como activado. | Utiliza menos de 50 MB de memoria en segundo plano. Funciona desde una sola carpeta y no requiere instalación. |
| 🔒 **Privacidad** | 🌍 **Doce idiomas** | 💚 **Gratuito** |
| Los sitios visitados no se registran ni se envían a ninguna parte. | Se abre en el idioma de Windows, con apariencia clara u oscura. | Sin publicidad, sin cuenta y sin límite de tiempo ni de velocidad. |

## ¿VPN o Underpass?

| | Underpass | GoodbyeDPI | VPN convencional |
|---|---|---|---|
| Alcance | **Solo las aplicaciones activadas** | Todo el equipo o una lista de sitios | Todo el equipo, salvo que se configure el túnel dividido |
| Forma de uso | Ventana con interruptores | Línea de comandos | Aplicación, a menudo con cuenta |
| Servidor intermedio | No | No | Sí |
| Ping en los juegos | Sin cambios | Sin servidor, pero también abarca los juegos | Normalmente más alto |
| Desactivación para una sola aplicación | Un clic | No es posible | Solo con túnel dividido |
| Oculta la dirección IP | **No** | No | Sí |
| Precio | Gratuito | Gratuito, código abierto | A menudo con suscripción o límite de datos |

- **Underpass** es adecuado cuando se necesita una aplicación bloqueada y se desea mantener la velocidad de los juegos, el navegador y las descargas.
- **Una VPN** es adecuada cuando se necesita ocultar la dirección IP o proteger la privacidad en una red Wi-Fi pública.

[Comparación completa (en inglés)](../DETAILS.md#vpn-or-underpass)

## ¿Dónde están bloqueados?

| Aplicación | Países donde se ha informado de un bloqueo |
|---|---|
| **Discord** | Turquía, Rusia, Irán, China, Camboya, Tanzania |
| **Roblox** | Turquía, Egipto, Irak, Omán, Catar, Palestina |

Esta lista se elaboró el 1 de enero de 2027 a partir de mediciones de [OONI](https://explorer.ooni.org/) y de noticias, y puede cambiar. Hasta la fecha, Underpass solo se ha probado en Turquía, en una única conexión doméstica, por lo que podría no funcionar con otros proveedores o en otros países. Los resultados de otros países pueden comunicarse mediante el [formulario de comentarios](https://github.com/YatkoRaca/UnderPass/issues/new/choose).

## Primeros pasos

1. [Descargue el archivo zip](https://github.com/YatkoRaca/UnderPass/releases/latest), haga clic derecho en él y seleccione **Extraer todo**.
2. Abra `Underpass.exe` y acepte la solicitud de permisos de administrador. El controlador de red requiere este permiso.
3. Active las aplicaciones que necesite y, a continuación, el interruptor principal situado en la parte superior.

> [!TIP]
> Si la aplicación ya estaba abierta, ciérrela y vuelva a abrirla. Desactive antes cualquier VPN. Si la aplicación no aparece en la lista, utilice el botón **Elegir aplicación** de la parte inferior.

| Estado | Significado |
|---|---|
| **lista** | A la espera de que se abra la aplicación |
| **activa** | La aplicación se ha conectado sin encontrar bloqueos |
| **conectada** | Se ha superado un bloqueo |
| **no detectada** | La aplicación no se ha encontrado en este equipo |

Underpass está desarrollado para Windows 10 y 11 de 64 bits. Puede funcionar en Windows 7 y 8.1, pero sin garantía. Si se produce un problema, [envíe el archivo de registro](#notificar-un-problema).

## Ajustes

- **Iniciar con Windows:** El programa se inicia sin abrir ninguna ventana y permanece en el área de notificación.
- **Pedir permiso de administrador solo una vez:** La solicitud de administrador no vuelve a mostrarse en los siguientes inicios.
- **Avisar de nuevas versiones:** Consulta GitHub una vez al día; no se descarga nada automáticamente.
- **Apariencia:** Según la configuración de Windows, clara u oscura.
- **Guardar un registro:** Ayuda a identificar la causa de un problema. Desactivado de forma predeterminada.

## Cómo funciona

El proveedor de internet lee el nombre del sitio en el primer paquete de la conexión y la interrumpe. Este método se conoce como bloqueo DPI. En las aplicaciones activadas, Underpass divide en dos únicamente ese primer paquete para impedir la lectura del nombre, y corrige las respuestas DNS falsificadas mediante DNS cifrado. El resto de la conexión, incluido el tráfico de juegos y de voz, no pasa por el programa.

Los métodos de bloqueo varían según el proveedor. Si el programa no funciona, indique su proveedor en el informe.

## Seguridad

- **El código fuente está disponible para su revisión.** Cualquier persona puede leerlo y examinarlo en esta página.
- **VirusTotal, versión 1.0:** [64 de 67](https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f) analizadores no encontraron amenazas en el archivo zip y [67 de 69](https://www.virustotal.com/gui/file/449d5b51eedc9f3ab8ff2b2ef3843854f15ee81e0c5251920db5bfb7c39756ea) no encontraron amenazas en el archivo exe. Microsoft no encontró amenazas en ninguno de los dos. Dos de los tres avisos sobre el zip (Kaspersky y Elastic) se refieren a WinDivert, el controlador de red que también utiliza GoodbyeDPI. Kaspersky etiqueta este controlador como "not-a-virus" (no es un virus). [Detalles de los avisos sobre el archivo exe (en inglés)](../DETAILS.md#is-it-safe)
- **Windows puede mostrar una advertencia de editor desconocido,** ya que el programa no dispone de un certificado de firma de pago. Descargue el programa únicamente desde esta página.

> [!WARNING]
> Algunos juegos con sistemas antitrampas pueden no ser compatibles con el controlador de red. Antes de iniciar uno de estos juegos, haga clic derecho en el icono situado junto al reloj y seleccione **Salir**. No es posible garantizar que no se apliquen sanciones a una cuenta de juego.

El usuario es responsable de cumplir las normas vigentes en su lugar de residencia.

## Preguntas frecuentes

<details>
<summary><b>¿Afecta Underpass al rendimiento de los juegos?</b></summary>

No. Los juegos que no están activados no se modifican. En las aplicaciones activadas solo se procesa el primer paquete de cada conexión nueva.

</details>
<details>
<summary><b>¿Puede utilizarse con otras aplicaciones bloqueadas o con el navegador?</b></summary>

Sí. Puede activarse cualquier aplicación de la lista. Underpass es eficaz cuando el bloqueo se basa en el nombre del sitio o en respuestas DNS falsificadas. No proporciona acceso a servicios bloqueados por dirección IP ni a servicios no disponibles en su país.

</details>
<details>
<summary><b>¿Puede utilizarse junto con una VPN?</b></summary>

No es necesario. Desactive antes cualquier VPN, incluida la que integran algunos navegadores.

</details>
<details>
<summary><b>¿Cómo se reciben las actualizaciones?</b></summary>

Underpass muestra un aviso cuando se publica una versión nueva. La decisión de descargarla corresponde al usuario; no se instala nada automáticamente.

</details>
<details>
<summary><b>¿Cómo se elimina el programa?</b></summary>

En Ajustes, desactive **Iniciar con Windows** y **Pedir permiso de administrador solo una vez**. Después, haga clic derecho en el icono situado junto al reloj, seleccione **Salir** y elimine la carpeta del programa.

</details>
<details>
<summary><b>¿Sigue funcionando el programa al cerrar la ventana?</b></summary>

Sí. Underpass continúa en el área de notificación. Para detenerlo por completo, haga clic derecho en el icono y seleccione **Salir**. La conexión a internet vuelve entonces a su estado anterior.

</details>

## Notificar un problema

1. Abra **Ajustes** y active **Guardar un registro**.
2. Reproduzca el problema y haga clic en **Mostrar archivo**.
3. Envíe el archivo de registro con una captura de pantalla mediante el [formulario](https://github.com/YatkoRaca/UnderPass/issues/new/choose).

El formulario está en inglés, pero puede rellenarse en español. El registro no contiene los sitios visitados. Las sugerencias, las solicitudes de nuevas aplicaciones gratuitas y los errores de traducción pueden comunicarse mediante el mismo [formulario](https://github.com/YatkoRaca/UnderPass/issues/new/choose).

## Apoyo al proyecto

Underpass se desarrolla de forma independiente y seguirá siendo gratuito. Es posible contribuir a su desarrollo a través de Kreosus. Marcar esta página con una estrella o compartirla también ayuda al proyecto.

<div align="center">

<a href="https://kreosus.com/yatkoraca"><img src="../button-support-es.svg" height="48" alt="Apoyar en Kreosus"></a>

[$1](https://kreosus.com/yatkoraca?tier=1&monthly=0) &nbsp;|&nbsp; [$5](https://kreosus.com/yatkoraca?tier=5&monthly=0) &nbsp;|&nbsp; [$10](https://kreosus.com/yatkoraca?tier=10&monthly=0) &nbsp;|&nbsp; [$20](https://kreosus.com/yatkoraca?tier=20&monthly=0) &nbsp;|&nbsp; [$50](https://kreosus.com/yatkoraca?tier=50&monthly=0) &nbsp;|&nbsp; [$100](https://kreosus.com/yatkoraca?tier=100&monthly=0) &nbsp;|&nbsp; [$500](https://kreosus.com/yatkoraca?tier=500&monthly=0)

</div>

**Patrocinio:** Envíe un mensaje privado en [Kreosus](https://kreosus.com/yatkoraca) o abra una [solicitud de patrocinio](https://github.com/YatkoRaca/UnderPass/issues/new?template=sponsor.yml) pública.

## Licencia

Copyright © 2026-2027 [YatkoRaca](https://github.com/YatkoRaca). Se permite el uso gratuito del programa y su distribución sin modificaciones. Queda prohibido venderlo, publicar versiones modificadas o presentarlo como obra de otra persona. Se aplica el archivo [LICENSE](../../LICENSE). Underpass no está afiliado a Discord, Roblox ni Microsoft.

[Información completa: pruebas, ajustes, eliminación y otras preguntas (en inglés)](../DETAILS.md)
