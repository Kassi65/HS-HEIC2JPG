HS-HEIC2JPG 1.3.1
=================
HubeSoft – Licencia MIT

Convierte fotos HEIC/HEIF (p. ej. de un iPhone) a JPG. Se conservan los
datos EXIF (fecha de captura, cámara, objetivo, GPS, etc.).

Instalación
-----------
Requisito: Windows 10 u 11 (64 bits).

Con el programa de instalación (recomendado):
  Ejecute HS-HEIC2JPG_Setup.exe y siga el asistente. No se necesitan
  permisos de administrador. Después, HS-HEIC2JPG aparece en el menú
  Inicio; se desinstala desde Configuración de Windows > Aplicaciones.

Aviso sobre Windows SmartScreen:
  El programa y el instalador no están firmados digitalmente, por lo que
  Windows puede mostrar "Windows protegió su PC" o "Editor desconocido" al
  iniciarlo por primera vez. Elija "Más información" > "Ejecutar de todas
  formas".

Sin instalación (portátil):
  Descomprima el archivo ZIP y haga doble clic en HS-HEIC2JPG.exe. No
  borre ni mueva la carpeta "ImageMagick": debe permanecer junto a
  HS-HEIC2JPG.exe.

Uso
---
1. Arrastre fotos HEIC o carpetas enteras a la ventana (las carpetas se
   recorren con sus subcarpetas). También puede usar "Añadir fotos …" o
   soltar las fotos directamente sobre HS-HEIC2JPG.exe.
2. Elija dónde guardar: de forma predeterminada, la carpeta del original,
   u otra carpeta.
3. Si lo desea, elija la calidad JPG y "sobrescribir JPG existentes":
     Baja      archivos mínimos (aprox. 1/3), pérdidas visibles al fijarse
     Media     buena para el correo y la web (aprox. 1/2 del tamaño)
     Alta      diferencia apenas visible (aprox. 2/3 del tamaño)
     Muy alta  sin diferencia visible con el original (predeterminada)
   Los tamaños son relativos a "Muy alta".
4. Pulse "Convertir a JPG".

Observaciones
-------------
- De forma predeterminada no se sobrescriben los JPG existentes: se omiten.
- Las fotos verticales se giran correctamente.
- El JPG recibe la fecha de creación y de modificación del original.
- Con doble clic en una fila se abre la carpeta en el Explorador; Supr
  quita de la lista las entradas seleccionadas.
- La conversión puede cancelarse en cualquier momento; no quedan archivos
  a medio escribir.
- Menú "Idioma": "Como Windows" (predeterminado) usa el idioma de
  presentación de Windows (alemán, inglés, español o francés; en otro
  caso, inglés). El cambio se aplica al instante y se guarda. El parámetro
  de inicio /lang:de, /lang:en, /lang:es o /lang:fr solo vale para ese
  inicio.
- Menú "Apariencia": "Sistema" (predeterminado) sigue el modo claro/oscuro
  de Windows; también puede fijar "Claro" u "Oscuro".
  Las opciones se guardan en
  %APPDATA%\HubeSoft\HS-HEIC2JPG\einstellungen.ini
- Teclado: Alt muestra las teclas de acceso (p. ej. Alt+N para convertir,
  Alt+A para el menú Apariencia); Tab cambia de campo.
- Accesibilidad: la fuente sigue el ajuste "Tamaño del texto" de Windows
  (al menos 10 pt) y todos los textos cumplen el contraste mínimo de las
  WCAG 2.1 AA. Se aplican los temas de contraste de Windows.

Línea de comandos
-----------------
Para usuarios avanzados se incluye HEIC2JPG_loc.ps1. Convierte una carpeta
entera sin interfaz y escribe en ella un archivo de registro:
  .\HEIC2JPG_loc.ps1 -Source 'D:\Fotos\iPhone' -Recurse -Quality 92
Los mensajes siguen el idioma de Windows; con -Language de|en|es|fr puede
elegirlo. También funcionan los nombres alemanes de los parámetros
(-Quelle, -Qualitaet, -Rekursiv, -Sprache).
Usa el mismo ImageMagick incluido, por lo que también debe estar junto a la
carpeta "ImageMagick".

Licencia
--------
HS-HEIC2JPG: licencia MIT, Copyright (c) 2026 HubeSoft (véase LICENSE.txt).
Incluye ImageMagick 7 (licencia de ImageMagick, véase
ImageMagick\LICENSE.txt).

Componentes de terceros
-----------------------
Se incluye sin modificaciones el ImageMagick 7.1.2-36 Q16 x64 portátil
(ImageMagick\magick.exe) de https://imagemagick.org, obtenido de
  https://github.com/ImageMagick/ImageMagick/releases/tag/7.1.2-36
magick.exe contiene bibliotecas enlazadas estáticamente con sus propias
licencias, entre ellas libheif y libde265 (decodificación HEIC), glib,
fribidi, libraw y liblzma bajo la GNU LGPL, y cairo bajo la Mozilla Public
License. Lista completa, versiones y textos de las licencias:
ImageMagick\NOTICE.txt. El código fuente de estas bibliotecas está en los
repositorios allí indicados en https://github.com/ImageMagick (versiones
exactas en NOTICE.txt). HS-HEIC2JPG solo ejecuta magick.exe como programa
independiente; la licencia MIT de HS-HEIC2JPG no se aplica a ImageMagick.

Versiones
---------
1.3.1  Script de línea de comandos: los parámetros tienen ahora nombres ingleses
       (los alemanes siguen valiendo); sin error con otros idiomas de Windows.
1.3.0  Interfaz, instalación y documentación en alemán, inglés, español y
       francés.
1.2.1  Corregido un fallo al quitar de la lista las fotos seleccionadas.
1.2.0  Nuevo diseño: cabecera de color, zona para soltar fotos, lista más
       clara con colores de estado, alineación uniforme.
1.1.0  Barra de menús con Apariencia y Acerca de; calidad JPG por niveles;
       mejor accesibilidad (contraste, tamaño de letra, teclado);
       instalador; script de línea de comandos en el paquete.
1.0.0  Primera versión.
