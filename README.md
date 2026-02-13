# Minecraft Advancement Server

A C# TCP server that reads Minecraft player advancement data and serves it to clients. Designed to run on a Raspberry Pi, it demonstrates networking, JSON parsing, and logging best practices.

## Features

- Retrieves player advancement JSON from a Minecraft server.
- Responds to client requests via TCP with JSON data.
- Supports multiple simultaneous clients asynchronously.
- Logs connections, requests, warnings, and errors with timestamps.
- Configurable paths and port via `appsettings.json`.
- Lightweight and self-contained for ARM Linux deployment.

## Tech Stack

- C# (.NET 8)
- TCP networking
- JSON for data exchange
- Async multi-client support
- Raspberry Pi deployment (linux-arm / linux-arm64)

## Setup Overview

1. Clone repo:
   ```bash
   git clone https://github.com/yourusername/MinecraftAdvancementServer.git
    ```
2. Configure `appsettings.json` paths.

3. Publish for Pi architecture:
    ```bash
    dotnet publish -c Release -r linux-arm64 --self-contained true -o ./publish
    ```

4. Copy to Pi and Run:
    ```bash
    chmod +x MinecraftAdvancementServer
    ./MinecraftAdvancementServer

5. Connect with WinForms client.

## Highlights
- Multi-client support with async TCP
- Safe JSON handling and regex validation.
- Informational, warning, and error logging with timestamps.

## Logging
- ```[INFO:]``` - Informational messages (server started, request recieved)
- ```[WARN:]``` - Warnings (invalid requests, missing player name)
- ```[ERROR:]``` - Errors (failed to read JSON, client disconnect)

## Future Additions
- Add an HTTP layer
- Additional Requests
    - GET_PLAYERS_ONLINE
    - SEARCH_PLAYERS
    - EXPORT_JSON/CSV
- Persistant Logging