param([switch]$Test,[switch]$Preview)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$framework="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$common=@('/nologo','/optimize+','/resource:behaviors.png,behaviors.png','/resource:jardin.png,jardin.png','/resource:real.png,real.png','Duck.cs','Art.cs','Motion.cs','Jardin.cs')
if($Test){
    & "$framework\csc.exe" /main:Tests /out:TestDuck.exe @common Tests.cs
    if($LASTEXITCODE){throw "Test build failed"}
    & .\TestDuck.exe
    if($LASTEXITCODE){throw "Tests failed"}
}elseif($Preview){
    & "$framework\csc.exe" /main:DemoProgram /out:Demo.exe /reference:System.Xaml.dll "/reference:$framework\WPF\PresentationCore.dll" "/reference:$framework\WPF\WindowsBase.dll" @common Demo.cs
    if($LASTEXITCODE){throw "Preview build failed"}
    & .\Demo.exe
    if($LASTEXITCODE){throw "Preview failed"}
}else{
    & "$framework\csc.exe" /target:winexe /win32icon:duck.ico /out:CallDuck.exe @common
    if($LASTEXITCODE){throw "Build failed. Close CallDuck before rebuilding."}
}

