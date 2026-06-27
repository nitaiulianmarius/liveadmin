POWERSHELL ?= powershell
DOTNET ?= dotnet

.PHONY: all debug release clean install

all: release debug

debug:
	$(DOTNET) build client/LiveAdmin.Client.csproj -c Debug -o build/debug/client
	$(DOTNET) build server/LiveAdmin.Server.csproj -c Debug -o build/debug/server

release:
	$(DOTNET) publish client/LiveAdmin.Client.csproj -c Release -o build/release/client --self-contained false
	$(DOTNET) publish server/LiveAdmin.Server.csproj -c Release -o build/release/server --self-contained false

clean:
	$(POWERSHELL) -NoProfile -Command "if (Test-Path 'build') { Remove-Item -Recurse -Force 'build' }; if (Test-Path 'dist') { Remove-Item -Recurse -Force 'dist' }"

install: release
	$(POWERSHELL) -NoProfile -Command "New-Item -ItemType Directory -Force 'dist/bin/client','dist/bin/server' | Out-Null; Copy-Item -Recurse -Force 'build/release/client/*' 'dist/bin/client'; Copy-Item -Recurse -Force 'build/release/server/*' 'dist/bin/server'"
