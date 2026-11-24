# Copilot Instructions

## Wytyczne projektu
- Preferuje architekturę, w której wszystkie wywołania API są w jednym AuthApiClient implementującym IAuthApi, używany jest jeden HttpClient, konfiguracja adresu pochodzi z appsettings.json, sesja jest reprezentowana przez token i datę wygaśnięcia, nawigacja WinForms odbywa się przez DialogResult, ostrzeżenia kompilatora są traktowane jako błędy, a AuthApiClient ma testy jednostkowe xUnit z fałszywym HttpMessageHandlerem.