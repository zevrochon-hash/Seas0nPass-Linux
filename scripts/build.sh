#!/bin/bash
# Build script for Seas0nPass-Linux

set -e

echo "Building Seas0nPass-Linux..."

# Check for .NET 8.0
if ! command -v dotnet &> /dev/null; then
    echo "Error: .NET 8.0 SDK not found"
    echo "Install from: https://dotnet.microsoft.com/download/dotnet/8.0"
    exit 1
fi

# Check .NET version
DOTNET_VERSION=$(dotnet --version | cut -d. -f1)
if [ "$DOTNET_VERSION" -lt 8 ]; then
    echo "Error: .NET 8.0 or higher required (found $DOTNET_VERSION)"
    exit 1
fi

echo "✓ .NET 8.0 SDK found"

# Check for libimobiledevice
if ! command -v irecovery &> /dev/null; then
    echo "Warning: irecovery not found. DFU/restore will not work."
    echo "Install with: sudo apt install libirecovery-utils"
fi

if ! command -v ideviceinfo &> /dev/null; then
    echo "Warning: ideviceinfo not found. Device detection may not work."
    echo "Install with: sudo apt install libimobiledevice-utils"
fi

# Restore dependencies
echo "Restoring dependencies..."
dotnet restore src/Seas0nPass.Linux.csproj

# Build
echo "Building Release..."
dotnet build src/Seas0nPass.Linux.csproj -c Release --no-restore

# Optional: Publish as single file
if [ "$1" == "--publish" ]; then
    echo "Publishing single-file executable..."
    dotnet publish src/Seas0nPass.Linux.csproj -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -o ./publish
    echo "Published to ./publish/"
fi

echo "Build complete!"
echo ""
echo "Run with: dotnet run --project src/Seas0nPass.Linux.csproj -c Release"
echo "Or: ./publish/Seas0nPass (if published)"