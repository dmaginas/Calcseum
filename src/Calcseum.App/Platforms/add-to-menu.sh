#!/bin/sh
# Adds Calcseum with its icon to the application menu of a Linux desktop. An executable of Linux cannot contain an icon.
# Usage: sh add-to-menu.sh, again after the folder was moved.
set -eu

folder=$(cd "$(dirname "$0")" && pwd)
case "$folder" in
    *%*) echo "Move Calcseum to a folder without % in its path: many desktops do not start a program from there." >&2; exit 1 ;;
esac
menu="${XDG_DATA_HOME:-$HOME/.local/share}/applications"
# Inside the quotation marks of Exec, these characters need a backslash, which itself counts double.
program=$(printf '%s' "$folder/Calcseum.App" | sed -e 's/\\/\\\\\\\\/g' -e 's/["`$]/\\\\&/g')
icon=$(printf '%s' "$folder/calcseum.png" | sed -e 's/\\/\\\\/g')

mkdir -p "$menu"
cat > "$menu/calcseum.desktop" <<ENTRY
[Desktop Entry]
Type=Application
Name=Calcseum
Comment=Real pocket calculators
Exec="$program"
Icon=$icon
StartupWMClass=Calcseum.App
Categories=Utility;Calculator;
ENTRY
echo "Added: $menu/calcseum.desktop"
