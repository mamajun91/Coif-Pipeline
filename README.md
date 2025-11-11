#  Coif API

Application **ASP.NET Core 9.0** pour la gestion de coiffeurs.  
Elle utilise un moteur interne **FluentPipeline** pour la logique fonctionnelle et **PostgreSQL** via **Docker Compose**.

---


- .NET 9
- Entity Framework Core
- PostgreSQL (Docker)
- AutoMapper
- FluentPipeline (Core, Domain, Advanced)
- Swagger / Minimal API

---


```bash
docker-compose up -d ou --build


```bash
dotnet ef database update

### Créer et lancer les tests
```bash
dotnet new xunit -n coif.Tests
dotnet add coif.Tests reference coif
dotnet test

Types de tests :

Unitaires : ServiceCoiffeursTests (logique métier)

Intégration : CoiffeursControllerTests (API endpoints)
