# LibraryApi (ASP.NET Core + EF Core)

Proste API REST z CRUD dla encji:
- **Author** (`/authors`)
- **Book** (`/books`) – relacja: Author 1..* Books
- **Copy** (`/copies`, aliasy: `/exemplars`, `/egzemplarze`) – relacja: Book 1..* Copies

## Uruchomienie

```bash
dotnet restore
dotnet run
```

Domyślnie API startuje na `http://localhost:5000` (ustawione w `Properties/launchSettings.json`).
Baza danych to SQLite (`library.db` w katalogu projektu) – **plik jest kasowany przy starcie aplikacji**, żeby każde uruchomienie zaczynało od "czystej" bazy (ważne dla automatycznych testów).

> Aplikacja automatycznie wykona `migrate`, jeśli w projekcie są migracje, w przeciwnym razie zrobi `EnsureCreated()`.

## Format danych

### Author
- Response: `id`, `first_name`, `last_name`

Create/Update (POST/PUT):
```json
{ "first_name": "Adam", "last_name": "Mickiewicz" }
```

### Book
- Response: `id`, `title`, `year`, `author` (pełny obiekt autora)

Create/Update (POST/PUT):
```json
{ "title": "Pan Tadeusz", "year": 1834, "authorId": 1 }
```

Filtrowanie:
- `GET /books?authorId=1` (wspierane też `author_id`)

### Copy
- Response: `id`, `book` (pełny obiekt książki wraz z autorem)

Create/Update:
```json
{ "bookId": 1 }
```

Filtrowanie:
- `GET /copies?bookId=1` (wspierane też `book_id`)

## Statusy HTTP
- `GET` -> 200
- `POST` -> 201 (z `Location`)
- `PUT` -> 204
- `DELETE` -> 204
- brak zasobu -> 404
- błędne dane / brak FK -> 400
"# LibraryApi" 
