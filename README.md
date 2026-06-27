# LiveAdmin

[2015-08] 
Client-server tool developed during high school for remote workstation administration, supporting real-time monitoring, screenshots, process restrictions, and system control. Use it only on computers you own or are explicitly authorized to administer.

## Requirements

- Windows
- .NET SDK 10 or newer
- GNU Make

## Build

```powershell
make
make debug
make release
make install
make clean
```

`make install` creates:

- `dist/bin/server/LiveAdmin.Server.exe`
- `dist/bin/client/LiveAdmin.Client.exe`

## Configuration

Default communication is local-only.

- Server bind host: `LIVEADMIN_BIND_HOST` (default: `127.0.0.1`)
- Server port: `LIVEADMIN_PORT` (default: `27015`)
- Client server host: `LIVEADMIN_SERVER_HOST` (default: `127.0.0.1`)
- Client server port: `LIVEADMIN_SERVER_PORT` (default: `27015`)
