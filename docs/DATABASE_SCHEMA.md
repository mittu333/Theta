# Database Schema

## Users
| Column | Type | Description |
| :--- | :--- | :--- |
| Id | INT (PK) | Unique ID |
| Email | VARCHAR | Unique login |
| PwdHash | VARCHAR | Hashed credential |
| Role | ENUM | `Traveler`, `Companion`, `Admin` |
| TrustScore | INT | 0-100 rating |

## TravelRequests (Trips)
| Column | Type | Description |
| :--- | :--- | :--- |
| Id | INT (PK) | Unique ID |
| UserId | INT (FK) | Owner |
| Origin | VARCHAR | IATA/City |
| Destination | VARCHAR | IATA/City |
| Status | ENUM | `Open`, `Matched`, `Completed` |
| OfferAmount | DECIMAL | Proposed fee/tip |

## Matches
| Column | Type | Description |
| :--- | :--- | :--- |
| Id | INT (PK) | Unique ID |
| TripId | INT (FK) | Related Trip |
| CompanionId | INT (FK) | User proposing help |
| Status | ENUM | `Proposed`, `Accepted`, `Rejected` |
| IsUnlocked | BOOL | True if contact revealed |

## Messages
| Column | Type | Description |
| :--- | :--- | :--- |
| Id | INT (PK) | Unique ID |
| MatchId | INT (FK) | Conversation context |
| SenderId | INT (FK) | Author |
| Content | TEXT | Message body |
| IsBlocked | BOOL | Moderation flag |
