# Day 14: Capstone - TaskFlow Management Web API (.NET 10)

## Overview
Built the end-to-end **TaskFlow Management Web API** integrating all concepts from Days 01–13:
- **Clean Architecture (4 Layers)**: Domain, Application, Infrastructure, and Api.
- **CQRS Pattern**: Isolated Command and Query handlers with DTO mapping and validation.
- **EF Core & SQLite**: Relational schema (Users, Projects, Tasks) with automatic migrations/creation and seeded Admin/User accounts.
- **Security & RBAC**: PBKDF2 password hashing, JWT Bearer authentication, and Role-Based Access Control (Admin-only project creation and task deletion).
- **Production Features**: RFC 7807 Global Exception Middleware, pagination/filtering, IMemoryCache with cache invalidation, and /health endpoint.
- **Testing & DevOps**: 7 passing xUnit Unit & WebApplicationFactory Integration tests, multi-stage Dockerfile, Docker Compose, and GitHub Actions CI/CD.
