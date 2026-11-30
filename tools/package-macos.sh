#!/usr/bin/env bash
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
case "$(uname -m)" in
  arm64) runtime=osx-arm64 ;;
  x86_64) runtime=osx-x64 ;;
  *) echo "Unsupported Mac architecture." >&2; exit 1 ;;
esac

version="${PET_VERSION:-$(dotnet msbuild "$root/DesktopPetOrHuman/DesktopPetOrHuman.csproj" -getProperty:Version)}"
version="${version#v}"
if [[ ! "$version" =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]]; then
  echo "Use a release version such as v0.2.0." >&2
  exit 1
fi

dist="$root/dist"
app="$dist/桌寵.app"
mkdir -p "$dist"
stage="$(mktemp -d "$dist/.desktop-pet.XXXXXX")"
trap 'rm -rf "$stage"' EXIT
bundle="$stage/桌寵.app"
mkdir -p "$bundle/Contents/MacOS"
mkdir -p "$bundle/Contents/Resources"
cp "$root/DesktopPetOrHuman/Assets/Icon/companion.icns" "$bundle/Contents/Resources/companion.icns"

dotnet publish "$root/DesktopPetOrHuman/DesktopPetOrHuman.csproj" \
  --configuration Release --runtime "$runtime" --self-contained true \
  --disable-build-servers -p:UsedAvaloniaProducts= \
  --output "$bundle/Contents/MacOS" "$@"

cat > "$bundle/Contents/Info.plist" <<'PLIST'
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleExecutable</key><string>DesktopPetOrHuman</string>
  <key>CFBundleIdentifier</key><string>local.DesktopPetOrHuman</string>
  <key>CFBundleName</key><string>桌寵</string>
  <key>CFBundleIconFile</key><string>companion.icns</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>CFBundleShortVersionString</key><string>0.2.0</string>
  <key>CFBundleVersion</key><string>2</string>
  <key>LSUIElement</key><true/>
  <key>NSHighResolutionCapable</key><true/>
</dict>
</plist>
PLIST
plutil -replace CFBundleShortVersionString -string "$version" "$bundle/Contents/Info.plist"
plutil -replace CFBundleVersion -string "$version" "$bundle/Contents/Info.plist"
plutil -lint "$bundle/Contents/Info.plist"
codesign --force --deep --sign - "$bundle"
if [ -d "$app" ]; then
  mv "$app" "$stage/previous.app"
fi
if ! mv "$bundle" "$app"; then
  if [ -d "$stage/previous.app" ]; then
    mv "$stage/previous.app" "$app"
  fi
  exit 1
fi
printf '%s\n' "$app"
