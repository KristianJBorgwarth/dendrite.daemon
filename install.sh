#!/bin/sh
set -e

REPO="KristianJBorgwarth/dendrite.daemon"
BINARY="dendrite"

OS="$(uname -s)"
case "$OS" in
  Linux)  GOOS="linux" ;;
  Darwin) GOOS="darwin" ;;
  *)
    echo "Unsupported OS: $OS"
    exit 1
    ;;
esac

ARCHITECTURE="$(uname -m)"
case "$ARCHITECTURE" in
  x86_64)          GOARCH="amd64" ;;
  arm64 | aarch64) GOARCH="arm64" ;;
  *)
    echo "Unsupported architecture: $ARCHITECTURE"
    exit 1
    ;;
esac

if [ "$GOOS" = "darwin" ]; then
  INSTALL_DIR="/usr/local/bin"
else
  INSTALL_DIR="$HOME/.local/bin"
  mkdir -p "$INSTALL_DIR"
fi

echo "Fetching latest release..."
TAG="$(curl -fsSL "https://api.github.com/repos/$REPO/releases/latest" \
  | grep '"tag_name"' \
  | sed 's/.*"tag_name": *"\(.*\)".*/\1/')"

if [ -z "$TAG" ]; then
  echo "Could not determine latest release tag."
  exit 1
fi

ASSET="${BINARY}-${GOOS}-${GOARCH}.tar.gz"
URL="https://github.com/$REPO/releases/download/$TAG/$ASSET"

echo "Downloading $ASSET ($TAG)..."
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT
curl -fsSL "$URL" -o "$TMP/$ASSET"
mkdir "$TMP/pkg"
tar -xzf "$TMP/$ASSET" -C "$TMP/pkg"

# The daemon loads the native SQLite library from its own folder.
for FILE in "$TMP"/pkg/*; do
  NAME="$(basename "$FILE")"
  case "$NAME" in
    "$BINARY") chmod 755 "$FILE" ;;
    *)         chmod 644 "$FILE" ;;
  esac
  mv "$FILE" "$INSTALL_DIR/$NAME"
done

echo ""
echo "dendrite $TAG installed to $INSTALL_DIR/$BINARY"

case ":$PATH:" in
  *":$INSTALL_DIR:"*) ;;
  *)
    echo ""
    echo "Warning: $INSTALL_DIR is not on your PATH."
    echo "Add the following to your shell profile:"
    echo ""
    echo "  export PATH=\"$INSTALL_DIR:\$PATH\""
    ;;
esac
