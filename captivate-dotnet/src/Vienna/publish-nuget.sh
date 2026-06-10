#!/bin/bash

# Captivate Chat SDK - NuGet Publishing Script
# This script builds and publishes the NuGet package

set -e  # Exit on any error

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_DIR="$SCRIPT_DIR"
OUTPUT_DIR="$PROJECT_DIR/nupkg"

echo "🔨 Building Captivate Chat SDK..."
dotnet build -c Release

echo "📦 Creating NuGet package..."
dotnet pack -c Release -o "$OUTPUT_DIR"

echo "✅ Package created successfully!"
echo ""
echo "📋 Package information:"
ls -lh "$OUTPUT_DIR"/*.nupkg
echo ""

# Check if NUGET_API_KEY is set
if [ -z "$NUGET_API_KEY" ]; then
    echo "⚠️  NUGET_API_KEY environment variable is not set."
    echo ""
    echo "To publish to NuGet.org, run:"
    echo "  export NUGET_API_KEY='your-api-key'"
    echo "  ./publish-nuget.sh"
    echo ""
    echo "Or publish manually:"
    echo "  dotnet nuget push $OUTPUT_DIR/Vienna.*.nupkg --source https://api.nuget.org/v3/index.json --api-key YOUR_API_KEY"
    echo ""
    echo "To publish to a private feed:"
    echo "  dotnet nuget push $OUTPUT_DIR/Vienna.*.nupkg --source YOUR_FEED_URL --api-key YOUR_API_KEY"
else
    echo "🚀 Publishing to NuGet.org..."
    dotnet nuget push "$OUTPUT_DIR"/Vienna.*.nupkg \
        --source https://api.nuget.org/v3/index.json \
        --api-key "$NUGET_API_KEY" \
        --skip-duplicate
    
    echo ""
    echo "✨ Package published successfully!"
    echo "🔗 View at: https://www.nuget.org/packages/Vienna/"
fi
