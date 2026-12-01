# LibraryApi

To API do zarządzania biblioteką. Pozwala dodawać, wyświetlać, edytować i usuwać książki, autorów oraz egzemplarze książek. Projekt został zrobiony w ASP.NET Core i korzysta z bazy SQLite.

## Co można zrobić?

- **Autorzy (Authors)** – dodawać, wyświetlać i zarządzać autorami.
- **Książki (Books)** – dodawać książki, przypisywać je do autorów i zarządzać nimi.
- **Egzemplarze (Copies)** – obsługiwać poszczególne egzemplarze książek.

API udostępnia endpointy REST, które można testować za pomocą Swaggera.

## Użyte pakiety

- `Microsoft.EntityFrameworkCore` – obsługa bazy danych.
- `Microsoft.EntityFrameworkCore.Sqlite` – połączenie z bazą SQLite.
- `Microsoft.EntityFrameworkCore.Design` – tworzenie i obsługa migracji.
- `Swashbuckle.AspNetCore` – Swagger do testowania API.

## Jak uruchomić?

1. Otworzyć projekt `LibraryApi` w Visual Studio.
2. Przywrócić pakiety.
3. Uruchomić projekt.
4. Po uruchomieniu aplikacji przez Visual Studio 2026
  - Odpali się nam program w przeglądarce np. https://localhost:63063/
  - Po https://localhost:63063/ należy dopisać swagger
  - https://localhost:port/swagger

Baza danych jest tworzona i aktualizowana za pomocą migracji Entity Framework Core.

