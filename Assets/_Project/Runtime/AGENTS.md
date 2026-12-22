# Runtime code

- Use the Planet_IO layout as the project grows. Put RD.DependencyInjection lifetime scopes in `Bootstrap/LifetimeScopes`, rules in `Core`,
  use cases in `Application`, Unity gameplay components in `Gameplay`, external adapters in `Infrastructure`, and
  runtime presenters in `UI`. Add assemblies as actual dependency boundaries emerge.
- Register session state in the relevant scene or session scope. Keep project-wide services in the application scope
  when they must survive scene changes. Supply scene references at composition time.
- Keep heat, weather, progression and persistence owned by gameplay. Drive visuals and audio from their state. Keep
  persistent IDs stable and authoring definitions immutable during play.