using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Logowanie
{
    public enum ApiOperation
    {
        Login,
        Register,
        DownloadProfile,
        EditProfile,
        DeleteProfile,
        LogoutProfile
    }
    public static class ApiErrorHandler
    {
        public static void Show(ApiException ex, ApiOperation operation)
        {
            string message;
            string title = "Błąd";
            switch (ex.StatusCode)
            {
                case HttpStatusCode.BadRequest:
                    message = operation switch
                    {
                        ApiOperation.Login => "Nieprawidłowe dane logowania. Sprawdź swój email i hasło.",
                        ApiOperation.Register => "Nieprawidłowe dane rejestracji. Sprawdź wprowadzone informacje.",
                        ApiOperation.EditProfile => "Nieprawidłowe żądanie edycji profilu.",
                        ApiOperation.DeleteProfile => "Nieprawidłowe żądanie usunięcia profilu.",
                        _ => "Wystąpił błąd. Spróbuj ponownie."
                    };
                    break;
                case HttpStatusCode.Unauthorized:
                    message = operation == ApiOperation.Login
                        ? "Nieprawidłowy email lub hasło."
                        : "Twoja sesja wygasła lub token jest nieprawidłowy. Zaloguj się ponownie.";
                    break;

                case HttpStatusCode.Forbidden:
                    message = "Nie masz uprawnień do wykonania tej operacji.";
                    break;

                case HttpStatusCode.NotFound:
                    message = operation switch
                    {
                        ApiOperation.DownloadProfile => "Nie znaleziono profilu użytkownika.",
                        ApiOperation.EditProfile => "Nie znaleziono profilu do edycji.",
                        ApiOperation.DeleteProfile => "Nie znaleziono konta do usunięcia.",
                        _ => "Nie znaleziono żądanego zasobu."
                    };
                    break;

                case HttpStatusCode.Conflict:
                    message = operation == ApiOperation.Register
                        ? "Konto z podanym adresem email już istnieje."
                        : "Wystąpił konflikt danych.";
                    break;

                case HttpStatusCode.UnprocessableEntity:
                    message = "Serwer nie może przetworzyć podanych danych.";
                    break;

                case HttpStatusCode.TooManyRequests:
                    message = "Wykonano zbyt wiele prób. Spróbuj ponownie później.";
                    break;

                case HttpStatusCode.InternalServerError:
                    message = "Serwer ma obecnie problemy. Spróbuj ponownie później.";
                    break;

                case HttpStatusCode.BadGateway:
                case HttpStatusCode.ServiceUnavailable:
                case HttpStatusCode.GatewayTimeout:
                    message = "Serwer jest obecnie niedostępny. Spróbuj ponownie później.";
                    break;

                default:
                    message = $"Wystąpił błąd API (HTTP {(int)ex.StatusCode}).";
                    break;
            }
            title = operation switch
            {
                ApiOperation.Login => "Błąd podczas logowania",
                ApiOperation.Register => "Błąd podczas rejestracji",
                ApiOperation.DownloadProfile => "Błąd pobierania profilu",
                ApiOperation.EditProfile => "Błąd edycji profilu",
                ApiOperation.DeleteProfile => "Błąd usuwania konta",
                ApiOperation.LogoutProfile => "Błąd wylogowywania",
                _ => "Błąd API"
            };
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
