# API Reference

Base URL: `/api/v1`

## Authentication
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| POST | `/auth/register` | Register user | Public |
| POST | `/auth/login` | Login and get JWT + refresh token | Public |
| POST | `/auth/refresh` | Exchange refresh token | Public |
| GET | `/auth/me` | Current user profile | User |

## Config
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| GET | `/config/features` | Feature flags for frontend | Public |
| GET | `/explore/stats` | Explore stats + popular routes | Public |

## Trips
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| GET | `/trips/public` | Public explore list (filtered, paged) | Public |
| GET | `/trips` | List trips | User |
| GET | `/trips/{id}` | Trip details | User |
| POST | `/trips` | Create trip | User |
| PUT | `/trips/{id}/status` | Update status | Owner |

`GET /trips/public` supports query params:
- `from`, `to` (IATA codes)
- `start`, `end` (ISO dates)
- `page`, `pageSize`
- `sort` (`match` or `recent`)

Response:
```json
{
  "items": [
    {
      "tripId": 123,
      "fromAirport": "HYD",
      "toAirport": "JFK",
      "windowStart": "2026-01-12T08:00:00Z",
      "windowEnd": "2026-01-12T08:00:00Z",
      "needsTags": ["Language: Telugu", "First-time flyer"],
      "postedAt": "2026-01-01T12:00:00Z",
      "travelerPublicBadge": "Verified traveler",
      "trustScoreRange": "70-84",
      "matchCount": 0
    }
  ],
  "page": 1,
  "pageSize": 25,
  "total": 2413
}
```

## Matches
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| GET | `/matches` | List matches | User |
| POST | `/matches/propose` | Propose match | User |
| POST | `/matches/{id}/accept` | Accept match | Traveler |
| POST | `/matches/{id}/reject` | Reject match | Traveler |
| POST | `/matches/{id}/cancel` | Cancel match | Participant |
| POST | `/matches/{id}/complete` | Complete match | Participant |
| POST | `/matches/{id}/unlock-contact` | Unlock contact (credits) | User |
| GET | `/matches/{id}/contact` | Get contact details | User |

## Chat
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| GET | `/chats` | List chats | User |
| GET | `/chats/{id}/messages` | Chat messages | User |
| POST | `/chats/{id}/messages` | Send message (moderated) | User |

## Flags
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| POST | `/flags` | Report user or message | User |

## Admin
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| GET | `/admin/stats` | System stats | Admin |
| GET | `/admin/users` | Users list | Admin |
| POST | `/admin/users/{id}/ban` | Ban user | Admin |
| GET | `/admin/flags` | Flags queue | Admin |
| POST | `/admin/flags/{id}/resolve` | Resolve flag | Admin |
| GET | `/admin/audit` | Audit log | Admin |

## Paid (Scaffolded, gated by flags)
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| POST | `/payments/checkout` | Create Stripe checkout | User |
| POST | `/payments/webhook/stripe` | Stripe webhook | Public |
| POST | `/credits/purchase` | Purchase credits | User |
