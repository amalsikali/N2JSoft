# Expenses API - Documentation

## Endpoints

### 1. Create a New Expense
**POST** `/expenses`

Crée une nouvelle dépense.

#### Request Body
```json
{
  "description": "Déjeuner d'affaires",
  "amount": 45.50,
  "category": "Repas",
  "date": "2025-01-15T12:30:00Z"
}
```

#### Response (201 Created)
```json
{
  "id": "01933e4a-7b9c-7890-abcd-ef1234567890",
  "description": "Déjeuner d'affaires",
  "amount": 45.50,
  "category": "Repas",
  "date": "2025-01-15T12:30:00Z",
"created_at": "2025-01-15T12:35:00Z",
  "updated_at": "2025-01-15T12:35:00Z"
}
```

---

### 2. Get All Expenses (Paginated)
**GET** `/expenses?page=1&pageSize=10`

Récupère toutes les dépenses avec pagination.

#### Query Parameters
- `page` (optionnel) - Numéro de page (défaut: 1)
- `pageSize` (optionnel) - Nombre d'éléments par page (défaut: 10, max: 100)

#### Response (200 OK)
```json
{
  "data": [
    {
      "id": "01933e4a-7b9c-7890-abcd-ef1234567890",
      "description": "Déjeuner d'affaires",
    "amount": 45.50,
  "category": "Repas",
      "date": "2025-01-15T12:30:00Z",
      "created_at": "2025-01-15T12:35:00Z",
      "updated_at": "2025-01-15T12:35:00Z"
    }
  ],
  "page": 1,
  "page_size": 10,
  "total_count": 25,
  "total_pages": 3
}
```

---

### 3. Get Expense by ID
**GET** `/expenses/{id}`

Récupère une dépense spécifique par son ID.

#### Response (200 OK)
```json
{
  "id": "01933e4a-7b9c-7890-abcd-ef1234567890",
  "description": "Déjeuner d'affaires",
  "amount": 45.50,
  "category": "Repas",
  "date": "2025-01-15T12:30:00Z",
  "created_at": "2025-01-15T12:35:00Z",
  "updated_at": "2025-01-15T12:35:00Z"
}
```

#### Response (404 Not Found)
```json
{
  "message": "Expense with ID 01933e4a-7b9c-7890-abcd-ef1234567890 not found"
}
```

---

## Data Model

### Expense Entity
| Propriété | Type | Description |
|-----------|------|-------------|
| `id` | GUID | Identifiant unique (généré automatiquement) |
| `description` | string | Description de la dépense (max 500 caractères) |
| `amount` | decimal | Montant (précision 18,2) |
| `category` | string | Catégorie de la dépense (max 100 caractères) |
| `date` | DateTime | Date de la dépense |
| `created_at` | DateTime | Date de création (UTC) |
| `updated_at` | DateTime | Date de dernière modification (UTC) |

---

## Swagger UI

Accédez à la documentation Swagger interactive à l'URL :
```
https://localhost:{port}/swagger
```

---

## Architecture

Le projet utilise le **Repository Pattern** avec la structure suivante :

- **Domain Layer**
  - `Domain/Entities/Expense.cs` - Entité métier
  - `Domain/Repositories/IExpenseRepository.cs` - Interface du repository

- **Infrastructure Layer**
  - `Infrastructure/Persistence/Repositories/ExpenseRepository.cs` - Implémentation du repository
  - `Infrastructure/Persistence/ExpenseEntityTypeConfiguration.cs` - Configuration EF Core
  - `Infrastructure/Api/ExpenseEndpoints.cs` - Définition des endpoints API

- **Dependency Injection**
  - `Infrastructure/Api/DependencyInjectionExtensions.cs` - Enregistrement des services
