[English](README.md) · [Deutsch](README.de.md) · **Español** · [Français](README.fr.md)

# HS-HEIC2JPG

Convierta fotos HEIC/HEIF (p. ej. de un iPhone) a JPG en Windows: arrastrando y soltando, en local y **con todos los datos EXIF** (fecha de captura, cámara, objetivo, GPS). Incluye un ImageMagick portátil; no hay que instalar nada más.

<p>
  <img src="docs/screenshot-es-hell.png" alt="HS-HEIC2JPG con apariencia clara" width="49%">
  <img src="docs/screenshot-es-dunkel.png" alt="HS-HEIC2JPG con apariencia oscura" width="49%">
</p>

## Funciones

- Arrastre fotos o carpetas enteras (con subcarpetas) a la ventana y conviértalas
- Se conservan los datos EXIF, XMP y el perfil de color; las fotos verticales se giran correctamente
- El JPG conserva las fechas de creación y modificación del original
- Salida junto al original (predeterminado) o en cualquier carpeta
- Calidad JPG en cuatro niveles claros (de Baja a Muy alta)
- Los JPG existentes se omiten; se puede cancelar en cualquier momento sin dejar archivos a medias
- Interfaz e instalador en alemán, inglés, español y francés: sigue el idioma de Windows y se puede cambiar en cualquier momento
- Apariencia clara y oscura (sigue a Windows de forma predeterminada), temas de contraste de Windows
- Accesible: contraste mínimo WCAG 2.1 AA, la fuente sigue el tamaño de texto de Windows, manejo completo con teclado
- Script de línea de comandos `HEIC2JPG_loc.ps1` para convertir carpetas enteras sin interfaz

## Descarga e instalación

Requisito: Windows 10 u 11 (64 bits). El .NET Framework 4.8 necesario forma parte de Windows.

Disponible en [**Releases**](https://github.com/Kassi65/HS-HEIC2JPG/releases/latest):

| Archivo | Descripción |
|---|---|
| `HS-HEIC2JPG_Setup.exe` | Instalador (recomendado). Instala sin permisos de administrador para el usuario actual o, con permisos de administrador, para todos los usuarios; entrada en el menú Inicio, desinstalación desde *Configuración › Aplicaciones*. |
| `HS-HEIC2JPG.zip` | Versión portátil: descomprima y ejecute `HS-HEIC2JPG.exe`. La carpeta `ImageMagick` debe permanecer junto a él. |

> **Aviso sobre SmartScreen:** el programa y el instalador no están firmados digitalmente. Windows puede mostrar «Windows protegió su PC» al iniciarlo por primera vez. Elija *Más información › Ejecutar de todas formas*.

## Uso

1. Arrastre fotos HEIC o carpetas a la ventana (o haga clic en la zona para soltar).
2. Elija dónde guardar: de forma predeterminada, la carpeta del original.
3. Si lo desea, ajuste la calidad JPG y «sobrescribir JPG existentes».
4. Pulse **Convertir a JPG**.

| Nivel | Tamaño* | Uso |
|---|---|---|
| Baja | aprox. 1/3 | archivos mínimos, pérdidas visibles al fijarse bien |
| Media | aprox. 1/2 | correo y web |
| Alta | aprox. 2/3 | diferencia apenas visible |
| Muy alta | 100 % | sin diferencia visible con el original (predeterminada) |

\* respecto a «Muy alta», medido con una foto de iPhone de 12 MP

Línea de comandos (una carpeta, con archivo de registro):

```powershell
.\HEIC2JPG_loc.ps1 -Source 'D:\Fotos\iPhone' -Recurse -Quality 92
```

Encontrará más indicaciones en [ReadMe.es.txt](ReadMe.es.txt), que también acompaña al programa.

## Compilarlo usted mismo

Se necesita un [SDK de .NET](https://dotnet.microsoft.com/download) actual (probado con .NET 10) y, para el instalador, [Inno Setup 6](https://jrsoftware.org/isinfo.php) (`winget install JRSoftware.InnoSetup --scope user`).

```powershell
.\build.ps1
```

En la primera ejecución, el script descarga el ImageMagick portátil desde GitHub (verificado con SHA256), compila la aplicación y crea en `dist\` la carpeta del programa, el ZIP y el instalador. El nombre y la versión solo se mantienen en `src\HEIC2JPG\HEIC2JPG.csproj`. Los identificadores y comentarios del código fuente están en alemán.

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

- Committers and reviewers: [Kassi65](https://github.com/Kassi65)
- Approvers: [Kassi65](https://github.com/Kassi65)

Los archivos del programa y la instalación se compilan desde este repositorio con GitHub Actions ([release.yml](.github/workflows/release.yml)) y se firman a través de SignPath; cada firma se aprueba manualmente.

Privacidad: el programa no transmite ninguna información a otros sistemas de la red, salvo que lo solicite expresamente el usuario o la persona que lo instala o maneja. (Original: «This program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it.»)

## Licencia

HS-HEIC2JPG se publica bajo la [licencia MIT](LICENSE.txt) – © 2026 HubeSoft.

Los paquetes incluyen sin modificaciones el [ImageMagick](https://imagemagick.org) 7.1.2-36 portátil ([licencia de ImageMagick](https://imagemagick.org/license/)). `magick.exe` contiene bibliotecas enlazadas estáticamente con sus propias licencias, entre ellas libheif y libde265 (LGPL) y cairo (MPL); la lista completa, los textos de las licencias y las fuentes están en `ImageMagick\NOTICE.txt` dentro del paquete. HS-HEIC2JPG solo ejecuta `magick.exe` como programa independiente.

Página del programa: [hubesoft.de/projekte/hs-heic2jpg](https://hubesoft.de/projekte/hs-heic2jpg/)
