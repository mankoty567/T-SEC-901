# T-SEC-901-STG_1

This is a project for Epitech, that aims to create a malware. This virus aim machines running on windows system, like windows 10 or windows 7.

## Repository structure

This project is separated between an hosted server and an application :
- The [first folder](./malware/README.md) named "malware" contains the virus source code. It aim to gather information about user, and send it from HTTP.
- The [second folder](./server/README.md), named "server", is a server hosted behind a docker compose. It stores information from user (login, password, keypressed, ..).

```txt
malware/
├─ ...
server/
├─ ...
```

The technical stack used will be on C#, for server and malware.
Language used : C#.

## Git methodology

For commits, the norm used is [conventionnal commits](https://www.conventionalcommits.org/en/v1.0.0/#summary).
For branch methodology, the norm used is [gitflow](https://www.atlassian.com/git/tutorials/comparing-workflows/gitflow-workflow).
