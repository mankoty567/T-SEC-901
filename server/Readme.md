# Objectif de cette API

Pouvoir collecter et traiter de manière sécurisée la récupération de crédentials. Le tout doit être trié de manière très séparée pour pouvoir exploiter au mieux ce qui est présent.

Tout fonctionne sous docker-compose, et peut s'exécuter via `docker compose up`. En cas de besoin de debug, changer par : `docker compose --profile debug up`, puis se connecter sous `http://localhost:8081` pour naviguer en base de données. 

**L'objectif est donc d'avoir un crud agissant avec mongoDB, pour pouvoir stocker tout sous forme de string en base de données. Eventuellement sous forme de fichier, bien que le stream de fichier sous HTTP est assez tendu à faire dans certains langages.**
Le format de données se trouve dans le modèle [UserData](./Models/UserData.cs), et seront identifiés par MacAdress les urls (traité côté client).

Toutes requêtes passant sur le port 80 (http sans port) ou 443 (https sans port) sera pris en charge par traeffik et redirigé sur l'api en mode sécurisé. Cette partie est faite.
