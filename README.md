# Serilog Demo - Console App

Cette demo implemente les fonctionnalites principales mises en avant sur les pages officielles Serilog:

- Logs structures avec message templates (`{Property}`)
- Destructuring d'objets (`{@Property}`)
- Stringification forcee (`{$Property}`)
- Sinks multiples (Console + File)
- Niveau minimum global et niveau minimum par sink
- Enrichers (machine, environnement, thread, propriete applicative)
- Contexte par operation avec `LogContext`
- Filtrage explicite en pipeline (`Filter.ByExcluding`)
- Gestion propre des exceptions (`Error`, `Fatal`)
- Fermeture fiable du pipeline (`CloseAndFlushAsync`)

## Execution

```bash
dotnet run
```

## Sorties

- `logs/all-<date>.log` : tous les evenements a partir de `Debug`
- `logs/warnings-<date>.log` : uniquement `Warning` et plus critique (sink dedie)
- Console : `Information` et plus critique

## Correspondance avec la documentation officielle

- Site officiel: https://serilog.net
- Getting Started: https://github.com/serilog/serilog/wiki/Getting-Started
- Configuration Basics: https://github.com/serilog/serilog/wiki/Configuration-Basics
- Structured Data: https://github.com/serilog/serilog/wiki/Structured-Data

## Bonnes pratiques appliquees

- Initialisation centralisee du logger au demarrage
- Separation code/configuration via `appsettings.json`
- Utilisation de proprietes structurees (evite les logs concatnes)
- Enrichissement systematique du contexte de diagnostic
- Flush explicite en fin d'application
- Gestion des erreurs fatales au plus haut niveau
