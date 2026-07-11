using System;
using System.Runtime.InteropServices;

namespace CyberBoard.Storage;

public static class PlatformHelper
{
    public static string GetPlatformIdentifier()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return RuntimeInformation.OSArchitecture switch
            {
                Architecture.X64 => "win-x64",
                Architecture.Arm64 => "win-arm64",
                _ => "win-x64"
            };
        }
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return RuntimeInformation.OSArchitecture switch
            {
                Architecture.X64 => "linux-x64",
                Architecture.Arm64 => "linux-arm64",
                _ => "linux-x64"
            };
        }
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return RuntimeInformation.OSArchitecture switch
            {
                Architecture.X64 => "osx-x64",
                Architecture.Arm64 => "osx-arm64",
                _ => "osx-arm64"
            };
        }
        return "win-x64";
    }

    public static string GetAssetFileName(string platformId)
    {
        return platformId switch
        {
            "win-x64" => "CyberBoard-win-x64.exe",
            "win-arm64" => "CyberBoard-win-arm64.exe",
            "linux-x64" => "CyberBoard-linux-x64.AppImage",
            "linux-arm64" => "CyberBoard-linux-arm64.AppImage",
            "osx-x64" => "CyberBoard-osx-x64.dmg",
            "osx-arm64" => "CyberBoard-osx-arm64.dmg",
            _ => "CyberBoard-win-x64.exe"
        };
    }

    public static string GetAssetFileName()
    {
        return GetAssetFileName(GetPlatformIdentifier());
    }
}