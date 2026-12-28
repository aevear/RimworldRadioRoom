#!/bin/bash
# Films the scene in Capture.cs with the real game and without a window: ./capture.sh <empty folder for the frames>
# The game renders in software, so it needs no graphics card, no screen, and none of the player's saves or settings.
set -e
out=$(realpath -m "$1"); here=$(cd "$(dirname "$0")" && pwd); mods=$(realpath "$here/../../../.."); mod="$mods/RimRadioCapture_temp"; data="$out/data"
trap 'rm -rf "$mod"' EXIT
mkdir -p "$mod/About" "$data/Config" "$out/home"
dotnet build -v q --nologo -c Release "$here/Capture.csproj" -o "$mod/Assemblies" -p:BaseIntermediateOutputPath="$out/obj/" -p:MSBuildProjectExtensionsPath="$out/obj/"
cat > "$mod/About/About.xml" <<X
<?xml version="1.0" encoding="utf-8"?><ModMetaData><packageId>aevear.rimradiocapture</packageId><name>RimRadio capture (temporary)</name><author>aevear</author><supportedVersions><li>1.7</li></supportedVersions></ModMetaData>
X
{ echo '<?xml version="1.0" encoding="utf-8"?><ModsConfigData><version>1.7</version><activeMods><li>brrainz.harmony</li>'
  for m in '' .royalty .ideology .biotech .anomaly .odyssey; do echo "<li>ludeon.rimworld$m</li>"; done
  echo '<li>aevear.rimradio</li><li>aevear.rimradiocapture</li></activeMods></ModsConfigData>'; } > "$data/Config/ModsConfig.xml"
cat > "$data/Config/Prefs.xml" <<X
<?xml version="1.0" encoding="utf-8"?><PrefsData><volumeMaster>0</volumeMaster><screenWidth>1280</screenWidth><screenHeight>854</screenHeight><fullscreen>False</fullscreen><uiScale>1.5</uiScale><plantWindSway>False</plantWindSway><textureCompression>False</textureCompression><adaptiveTrainingEnabled>False</adaptiveTrainingEnabled><runInBackground>True</runInBackground><edgeScreenScroll>False</edgeScreenScroll><devMode>False</devMode><resetModsConfigOnCrash>False</resetModsConfigOnCrash><langFolderName>English</langFolderName></PrefsData>
X
cd "$mods/.."
XDG_CONFIG_HOME="$out/home" XDG_DATA_HOME="$out/home" XDG_CACHE_HOME="$out/home" VK_DRIVER_FILES=/usr/share/vulkan/icd.d/lvp_icd.json WAYLITH_BACKEND=offscreen WAYLITH_FATAL_ERROR_DIALOG=0 \
  timeout "${LIMIT:-590}" ./RimWorld -savedatafolder="$data" -logfile "$out/game.log" -NoCrashDialog -quicktest -screen-width 1280 -screen-height 854 -rimradiocapture="$out" > "$out/game.out" 2>&1 || echo "The game ended with $?"
ls "$out"/*.png 2>/dev/null | wc -l
