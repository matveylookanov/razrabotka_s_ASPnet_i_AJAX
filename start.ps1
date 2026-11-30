$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot

# Use an existing SDK if possible. A private SDK stays in the user's temp folder.
$dotnet = (Get-Command dotnet.exe -ErrorAction SilentlyContinue).Source
if (!$dotnet -or !((& $dotnet --list-sdks) -match '^10\.')) {
    $sdkFolder = Join-Path ([IO.Path]::GetTempPath()) 'ShoppingList-SDK-10'
    $dotnet = Join-Path $sdkFolder 'dotnet.exe'
    if (!(Test-Path -LiteralPath $dotnet) -or !((& $dotnet --list-sdks) -match '^10\.')) {
        $manifest = 'https://dotnetcli.blob.core.windows.net/dotnet/release-metadata/10.0/releases.json'
        Write-Host 'Downloading the .NET 10 SDK for this project...'
        $releases = Invoke-RestMethod -Uri $manifest
        $sdk = $releases.releases.sdk | Where-Object version -eq $releases.'latest-sdk' | Select-Object -First 1
        $arch = [Runtime.InteropServices.RuntimeInformation]::OSArchitecture.ToString().ToLowerInvariant()
        $file = $sdk.files | Where-Object { $_.rid -eq "win-$arch" -and $_.url.EndsWith('.zip') } | Select-Object -First 1
        if (!$file) { throw "SDK archive not found for win-$arch." }
        $archive = Join-Path ([IO.Path]::GetTempPath()) ("ShoppingList-" + [guid]::NewGuid() + ".zip")
        try {
            Invoke-WebRequest -UseBasicParsing -Uri $file.url -OutFile $archive
            if ((Get-FileHash -LiteralPath $archive -Algorithm SHA512).Hash -ne $file.hash) {
                throw 'SDK checksum mismatch.'
            }
            Expand-Archive -LiteralPath $archive -DestinationPath $sdkFolder -Force
        }
        finally {
            if (Test-Path -LiteralPath $archive) { Remove-Item -LiteralPath $archive }
        }
    }
}

& $dotnet run --project ShoppingList.csproj --launch-profile ShoppingList
exit $LASTEXITCODE
