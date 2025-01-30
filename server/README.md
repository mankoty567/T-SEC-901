# Server

This server aim to store information. There are plenty of informations gathered : login, password, bank information,..

## Side setup

### HTTPS (docker only)

If you want https, you need to generate self signed certificate, in the certs directory.

To do so : 
```Bash
cd certs
openssl req -x509 -newkey rsa:4096 -keyout key.pem -out cert.pem -sha256 -days 365
```

### ENV

Before starting up, you need to source your env. Two ways : 
- Create a .env file following the [example file](./.env.example).
- Using export command on Linux or set command on windows. You may create a script to set them.

## Quick start up (docker)

Before starting up, be sure to have [docker](https://docs.docker.com/engine/install/) installed on your machine.

For each time code changes or at your first time, you need to build : 
```bash
docker compose build
```

Next, you simply need to run services on your servers. Three ways : 
```Bash
# If you need all logs
docker compose up

# If mongoDB is to talkative for you
docker compose up --no-attach mongo 

# If you need mongoDB debug a client running on http://localhost:8081/
docker compose --profile debug up
```

Then you have everything in hand. Happy hacking ! 

## Quick start up (no docker)

**Be sure to have the dotnet cli installed before starting up.**
**Be sure to have a mongoDB instance runnable and reachable too.**

To execute this project, you need two commands : 
```Bash
cd Epitech.TSec901.Stg1.Api
dotnet run
```

Then you have everything in hand. Happy hacking ! 

## Project annexes

### Modules

There is four modules : 
- http-client aim to send information on the distant server.
- reverse-shell aim to open a backdoor on the machine.
- keylogger aim to gather every stroke on the keyboard.
- file-scanner aim to check every files on the machine. And send them serialized on the server.

### Discretion techniques

#### Comunication protocol

The communication protocol choosen is https. This protocol is widely used on each machine, and everyone allow them on their firewalls.
Usually, http use 443 or 80 port. Or even 8080 and 4043 for non privileged ports.

We add SSL/TLS for a layer of security, providing both thrust about endpoint and encrypt data to avoid any listening.

#### Fake DNS usage

We use well known DNS to become less visible. For example, on the local version, there is an usage of "google.localhost", to be less visible.
