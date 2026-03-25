# ZH Prompt Video

Projeto de **biblioteca digital de VHS**: um catálogo organizado de fitas físicas com metadados (código local, conteúdo, marca/duração/modo), informações de digitalização e links para acesso (ex.: YouTube) e capa. O objetivo é facilitar **inventário, busca e acesso** ao acervo após a digitalização.

## O que já foi desenvolvido

- **API ASP.NET Core (.NET 9)** em `API/` com **Postgres + Dapper**.
- **Autenticação JWT**
  - `POST /api/auth/register`
  - `POST /api/auth/login`
  - `GET /api/usuarios/me` (rota autenticada)
- **Fitas VHS (rotas autenticadas)**
  - CRUD: `POST/PUT/DELETE /api/fitas-vhs`
  - Leitura: `GET /api/fitas-vhs/{id}` e `GET /api/fitas-vhs/by-codigo/{codigoLocal}`
  - Listagem com paginação e **busca full-text** em `conteudo`: `GET /api/fitas-vhs?search=&limit=&offset=`
- Script SQL com tabelas/índices: `DB.SQL`

## Como executar

1. Suba um Postgres e aplique o script `DB.SQL`.
2. Ajuste as configurações em `API/appsettings.json` (ou `API/appsettings.Development.json`):
   - `ConnectionStrings:Postgres`
   - `Jwt:SigningKey` (trocar `CHANGE_ME_TO_A_LONG_RANDOM_SECRET_KEY` por uma chave longa e aleatória)
3. Rode a API:

```bash
dotnet run --project .\API\ZHPromptVideo.Api.csproj
```

Requests de exemplo estão em `API/ZHPromptVideo.Api.http`.

## Próximos passos sugeridos

- Garantir constraints no banco (ex.: `usuarios.usuario` e `usuarios.email` como UNIQUE).
- Melhorar tratamento de erros (padronização de responses e validações).
- Adicionar papéis/perfis (admin/operador) para controlar CRUD do acervo.
- Implementar upload/armazenamento de capas (URL vs. storage).
- Criar o front-end Angular consumindo a API (login, grid de fitas, busca, cadastro/edição).

