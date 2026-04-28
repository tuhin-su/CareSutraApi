{ pkgs ? import <nixpkgs> {} }:

pkgs.mkShell {
  buildInputs = [
    pkgs.dotnet-sdk_8
    pkgs.flatbuffers
  ];

  shellHook = ''
    echo "Welcome to the .NET 8 development environment!"
    dotnet --version
  '';
}
