HS-HEIC2JPG 1.3.1
=================
HubeSoft – Licence MIT

Convertit les photos HEIC/HEIF (p. ex. d'un iPhone) en JPG. Les données
EXIF (date de prise de vue, appareil, objectif, GPS, etc.) sont conservées.

Installation
------------
Prérequis : Windows 10 ou 11 (64 bits).

Avec le programme d'installation (recommandé) :
  Lancez HS-HEIC2JPG_Setup.exe et suivez l'assistant. Aucun droit
  d'administrateur n'est nécessaire. HS-HEIC2JPG figure ensuite dans le
  menu Démarrer ; désinstallation via Paramètres Windows > Applications.

À propos de Windows SmartScreen :
  Le programme et l'installateur ne sont pas signés numériquement. Au
  premier lancement, Windows peut donc afficher "Windows a protégé votre
  ordinateur" ou "Éditeur inconnu". Choisissez "Informations
  complémentaires" > "Exécuter quand même".

Sans installation (version portable) :
  Décompressez le fichier ZIP et double-cliquez sur HS-HEIC2JPG.exe. Ne
  supprimez pas et ne déplacez pas le dossier "ImageMagick" : il doit
  rester à côté de HS-HEIC2JPG.exe.

Utilisation
-----------
1. Faites glisser des photos HEIC ou des dossiers dans la fenêtre (les
   dossiers sont parcourus avec leurs sous-dossiers). Vous pouvez aussi
   utiliser "Ajouter des photos …" ou déposer les photos directement sur
   HS-HEIC2JPG.exe.
2. Choisissez l'emplacement : par défaut le dossier de l'original, ou un
   autre dossier.
3. Au besoin, réglez la qualité JPG et "remplacer les JPG existants" :
     Basse       fichiers les plus petits (env. 1/3), pertes visibles de près
     Moyenne     bien pour l'e-mail et le web (env. 1/2 de la taille)
     Élevée      différence à peine visible (env. 2/3 de la taille)
     Très élevée aucune différence visible avec l'original (par défaut)
   Les tailles sont indiquées par rapport à "Très élevée".
4. Cliquez sur "Convertir en JPG".

Remarques
---------
- Par défaut, les JPG existants ne sont pas remplacés mais ignorés.
- Les photos en mode portrait sont pivotées correctement.
- Le JPG reçoit les dates de création et de modification de l'original.
- Un double-clic sur une ligne ouvre le dossier dans l'Explorateur ; Suppr
  retire de la liste les entrées sélectionnées.
- La conversion peut être annulée à tout moment ; aucun fichier à moitié
  écrit ne subsiste.
- Menu "Langue" : "Comme Windows" (par défaut) reprend la langue
  d'affichage de Windows (allemand, anglais, espagnol ou français, sinon
  anglais). Le changement est immédiat et mémorisé. Le paramètre de
  démarrage /lang:de, /lang:en, /lang:es ou /lang:fr ne vaut que pour ce
  démarrage.
- Menu "Apparence" : "Système" (par défaut) suit le mode clair/sombre de
  Windows ; vous pouvez aussi fixer "Clair" ou "Sombre".
  Les choix sont enregistrés dans
  %APPDATA%\HubeSoft\HS-HEIC2JPG\einstellungen.ini
- Clavier : Alt affiche les touches d'accès (p. ex. Alt+E pour convertir,
  Alt+A pour le menu Apparence) ; Tab passe d'un champ à l'autre.
- Accessibilité : la police suit le réglage "Taille du texte" de Windows
  (10 pt au minimum) et tous les textes respectent le contraste minimal
  des WCAG 2.1 AA. Les thèmes de contraste de Windows sont appliqués.

Ligne de commande
-----------------
Pour les utilisateurs avancés, HEIC2JPG_loc.ps1 est fourni. Il convertit un
dossier entier sans interface et y écrit un fichier journal :
  .\HEIC2JPG_loc.ps1 -Source 'D:\Photos\iPhone' -Recurse -Quality 92
Les messages suivent la langue de Windows ; -Language de|en|es|fr permet de
la choisir. Les noms allemands des paramètres fonctionnent aussi
(-Quelle, -Qualitaet, -Rekursiv, -Sprache).
Il utilise le même ImageMagick fourni et doit donc lui aussi rester à côté
du dossier "ImageMagick".

Licence
-------
HS-HEIC2JPG : licence MIT, Copyright (c) 2026 HubeSoft (voir LICENSE.txt).
Contient ImageMagick 7 (licence ImageMagick, voir
ImageMagick\LICENSE.txt).

Composants tiers
----------------
Le fichier ImageMagick\magick.exe (ImageMagick 7.1.2-36 Q16 x64 portable,
https://imagemagick.org) est fourni sans modification ; il provient de
  https://github.com/ImageMagick/ImageMagick/releases/tag/7.1.2-36
magick.exe contient des bibliothèques liées statiquement sous leurs propres
licences, notamment libheif et libde265 (décodage HEIC), glib, fribidi,
libraw et liblzma sous la GNU LGPL, et cairo sous la Mozilla Public License.
Liste complète, versions et textes des licences : ImageMagick\NOTICE.txt.
Le code source de ces bibliothèques est disponible dans les dépôts qui y
sont indiqués sur https://github.com/ImageMagick (révisions exactes dans
NOTICE.txt). HS-HEIC2JPG exécute magick.exe uniquement comme programme
séparé ; la licence MIT de HS-HEIC2JPG ne s'applique pas à ImageMagick.

Versions
--------
1.3.1  Script en ligne de commande : noms de paramètres en anglais (les noms
       allemands restent valables) ; plus d'erreur avec d'autres langues.
1.3.0  Interface, installation et documentation en allemand, anglais,
       espagnol et français.
1.2.1  Correction d'un plantage lors du retrait de photos sélectionnées.
1.2.0  Nouvelle présentation : en-tête en couleur, zone de dépôt, liste plus
       claire avec couleurs d'état, alignement homogène.
1.1.0  Barre de menus avec Apparence et À propos ; qualité JPG par niveaux ;
       accessibilité améliorée (contraste, taille de police, clavier) ;
       installateur ; script en ligne de commande dans le paquet.
1.0.0  Première version.
