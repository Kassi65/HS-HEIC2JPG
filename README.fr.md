[English](README.md) · [Deutsch](README.de.md) · [Español](README.es.md) · **Français**

# HS-HEIC2JPG

Convertissez des photos HEIC/HEIF (p. ex. d’un iPhone) en JPG sous Windows – par glisser-déposer, en local et **avec toutes les données EXIF** (date de prise de vue, appareil, objectif, GPS). Un ImageMagick portable est fourni ; rien d’autre à installer.

<p>
  <img src="docs/screenshot-fr-hell.png" alt="HS-HEIC2JPG en apparence claire" width="49%">
  <img src="docs/screenshot-fr-dunkel.png" alt="HS-HEIC2JPG en apparence sombre" width="49%">
</p>

## Fonctions

- Glissez des photos ou des dossiers entiers (avec sous-dossiers) dans la fenêtre et convertissez-les
- Les données EXIF, XMP et le profil colorimétrique sont conservés ; les photos en portrait sont pivotées correctement
- Le JPG conserve les dates de création et de modification de l’original
- Enregistrement à côté de l’original (par défaut) ou dans le dossier de votre choix
- Qualité JPG en quatre niveaux clairs (de Basse à Très élevée)
- Les JPG existants sont ignorés ; annulation à tout moment sans fichiers incomplets
- Interface et installateur en allemand, anglais, espagnol et français – suit la langue de Windows, modifiable à tout moment
- Apparence claire et sombre (suit Windows par défaut), thèmes de contraste Windows
- Accessible : contraste minimal WCAG 2.1 AA, police suivant la taille de texte de Windows, utilisation complète au clavier
- Script en ligne de commande `HEIC2JPG_loc.ps1` pour convertir des dossiers entiers sans interface

## Téléchargement et installation

Prérequis : Windows 10 ou 11 (64 bits). Le .NET Framework 4.8 nécessaire fait partie de Windows.

Disponible dans les [**Releases**](https://github.com/Kassi65/HS-HEIC2JPG/releases/latest) :

| Fichier | Description |
|---|---|
| `HS-HEIC2JPG_Setup.exe` | Installateur (recommandé). Installe sans droits d’administrateur pour l’utilisateur actuel ou, avec ces droits, pour tous les utilisateurs ; entrée dans le menu Démarrer, désinstallation via *Paramètres › Applications*. |
| `HS-HEIC2JPG.zip` | Version portable : décompressez puis lancez `HS-HEIC2JPG.exe`. Le dossier `ImageMagick` doit rester à côté. |

> **À propos de SmartScreen :** le programme et l’installateur ne sont pas signés numériquement. Windows peut afficher « Windows a protégé votre ordinateur » au premier lancement. Choisissez *Informations complémentaires › Exécuter quand même*.

## Utilisation

1. Glissez des photos HEIC ou des dossiers dans la fenêtre (ou cliquez sur la zone de dépôt).
2. Choisissez l’emplacement – par défaut le dossier de l’original.
3. Au besoin, réglez la qualité JPG et « remplacer les JPG existants ».
4. Cliquez sur **Convertir en JPG**.

| Niveau | Taille* | Usage |
|---|---|---|
| Basse | env. 1/3 | fichiers les plus petits, pertes visibles de près |
| Moyenne | env. 1/2 | e-mail et web |
| Élevée | env. 2/3 | différence à peine visible |
| Très élevée | 100 % | aucune différence visible avec l’original (par défaut) |

\* par rapport à « Très élevée », mesuré sur une photo d’iPhone de 12 Mpx

Ligne de commande (un dossier, avec fichier journal) :

```powershell
.\HEIC2JPG_loc.ps1 -Source 'D:\Photos\iPhone' -Recurse -Quality 92
```

D’autres indications figurent dans [ReadMe.fr.txt](ReadMe.fr.txt), également fourni avec le programme.

## Compiler soi-même

Il faut un [SDK .NET](https://dotnet.microsoft.com/download) récent (testé avec .NET 10) et, pour l’installateur, [Inno Setup 6](https://jrsoftware.org/isinfo.php) (`winget install JRSoftware.InnoSetup --scope user`).

```powershell
.\build.ps1
```

Au premier lancement, le script télécharge l’ImageMagick portable depuis GitHub (vérifié par SHA256), compile l’application et crée dans `dist\` le dossier du programme, le ZIP et l’installateur. Le nom et la version ne sont gérés que dans `src\HEIC2JPG\HEIC2JPG.csproj`. Les identifiants et commentaires du code source sont en allemand.

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

- Committers and reviewers: [Kassi65](https://github.com/Kassi65)
- Approvers: [Kassi65](https://github.com/Kassi65)

Les fichiers du programme et l’installation sont compilés depuis ce dépôt par GitHub Actions ([release.yml](.github/workflows/release.yml)) et signés via SignPath ; chaque signature est approuvée manuellement.

Confidentialité : le programme ne transmet aucune information à d’autres systèmes du réseau, sauf demande expresse de l’utilisateur ou de la personne qui l’installe ou l’utilise. (Original : « This program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it. »)

## Licence

HS-HEIC2JPG est publié sous [licence MIT](LICENSE.txt) – © 2026 HubeSoft.

Les paquets contiennent sans modification l’[ImageMagick](https://imagemagick.org) 7.1.2-36 portable ([licence ImageMagick](https://imagemagick.org/license/)). `magick.exe` contient des bibliothèques liées statiquement sous leurs propres licences, notamment libheif et libde265 (LGPL) et cairo (MPL) ; la liste complète, les textes de licence et les sources se trouvent dans `ImageMagick\NOTICE.txt` du paquet. HS-HEIC2JPG exécute `magick.exe` uniquement comme programme séparé.

Page du programme : [hubesoft.de/projekte/hs-heic2jpg](https://hubesoft.de/projekte/hs-heic2jpg/)
