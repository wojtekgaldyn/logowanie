# Logowanie

Aplikacja desktopowa Windows Forms do rejestracji, logowania i zarządzania profilem użytkownika.

## Technologie

- .NET 10 (`net10.0-windows`)
- C#
- Windows Forms
- MaterialSkin 2
- `HttpClient`
- `System.Text.Json`

## Funkcje

- rejestracja użytkownika,
- logowanie za pomocą adresu e-mail i hasła,
- wyświetlanie danych profilu,
- zmiana nazwy użytkownika i biografii,
- wylogowanie,
- usunięcie konta po podaniu hasła.

## Struktura projektu

- `LoginForm.cs` — logowanie i rejestracja użytkownika,
- `ProfilForm.cs` — dane profilu, wylogowanie oraz przejście do pozostałych operacji,
- `EditForm.cs` — zmiana nazwy użytkownika i biografii,
- `DeleteForm.cs` — usuwanie konta,
- `ApiClient.cs` — komunikacja z API,
- `Session.cs` — token sesji i data jej wygaśnięcia,
- `ApiException.cs` — wyjątki zawierające kod HTTP,
- `LoginResponse.cs` — model odpowiedzi logowania,
- `User.cs` — model użytkownika.

Nawigacja pomiędzy formularzami odbywa się modalnie za pomocą `ShowDialog` i `DialogResult`. Formularz nadrzędny jest ukrywany na czas pracy formularza podrzędnego, dzięki czemu nie powstają widoczne kopie okien.

## API

Aplikacja korzysta z serwera:

```text
https://api.54-36-162-208.sslip.io
```

Używane endpointy:

| Operacja | Metoda | Endpoint |
| --- | --- | --- |
| Logowanie | `POST` | `/api/auth/login` |
| Rejestracja | `POST` | `/api/auth/register` |
| Pobranie profilu | `GET` | `/api/auth/me` |
| Edycja profilu | `PATCH` | `/api/auth/me` |
| Usunięcie konta | `DELETE` | `/api/auth/me` |
| Wylogowanie | `POST` | `/api/auth/logout` |

Po zalogowaniu aplikacja przechowuje token Bearer w obiekcie `Session`. Token jest używany do autoryzacji żądań dotyczących profilu.

## Wymagania

- Windows 10 lub nowszy,
- Visual Studio 2026 z obciążeniem **Programowanie aplikacji klasycznych .NET** albo .NET SDK obsługujący .NET 10,
- dostęp do internetu i działającego API.

## Uruchomienie w Visual Studio

1. Sklonuj repozytorium.
2. Otwórz plik `Logowanie/Logowanie.slnx`.
3. Ustaw projekt `Logowanie` jako projekt startowy.
4. Uruchom aplikację przyciskiem **Start** albo klawiszem `F5`.

## Uruchomienie z terminala

Z katalogu repozytorium wykonaj:

```powershell
dotnet restore .\Logowanie\Logowanie\Logowanie.csproj
dotnet run --project .\Logowanie\Logowanie\Logowanie.csproj
```

## Obsługa błędów

Błędy zwracane przez API są reprezentowane przez `ApiException`, która przechowuje kod HTTP. Formularze rozróżniają między innymi:

- nieprawidłowe dane logowania,
- wygasłą sesję,
- błędy serwera,
- brak połączenia z API.

## Budowanie projektu

```powershell
dotnet build .\Logowanie\Logowanie\Logowanie.csproj
```

## Uwagi

- Adres API jest obecnie zapisany w `ApiClient.cs`.
- Przed użyciem aplikacji należy upewnić się, że serwer API jest dostępny.
- Pliki `*.Designer.cs` są generowane przez Visual Studio i nie powinny być modyfikowane ręcznie.
