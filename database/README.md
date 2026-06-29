# Database Severino

## Ordem de aplicacao

1. Execute `001_initial_schema.sql`
2. Execute `002_seed_categorias.sql`

## Exemplo com MySQL local

```powershell
mysql -u root -p < .\001_initial_schema.sql
mysql -u root -p severino < .\002_seed_categorias.sql
```

## Observacoes

- O schema usa `utf8mb4` com collation `utf8mb4_unicode_ci`
- A tabela `enderecos` usa `POINT SRID 4326` com `SPATIAL INDEX`
- O banco segue o desenho DB-First previsto para scaffold posterior do EF Core