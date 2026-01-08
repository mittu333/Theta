# API Reference

Base URL: `/api/v1`

## Authentication
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| POST | `/auth/register` | Register new user | Public |
| POST | `/auth/login` | Login and get JWT | Public |

**Auth Header**: `Authorization: Bearer <token>`

## Trips
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| POST | `/trips` | Create a new trip request | Traveler |
| GET | `/trips` | List open trips (filterable) | Companion |
| GET | `/trips/{id}` | Get trip details | User |
| DELETE | `/trips/{id}` | Cancel/Delete trip | Owner/Admin |

## Matches
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| POST | `/matches/propose` | Propose assistance for a trip | Companion |
| GET | `/matches` | Get user's matches (sent/received) | User |
| POST | `/matches/{id}/accept` | Accept a proposal | Traveler |
| GET | `/matches/{id}` | Get match details and status | Participant |

## Chat
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| GET | `/matches/{matchId}/messages` | Get chat history | Participant |
| POST | `/matches/{matchId}/messages` | Send message (moderated) | Participant |

## Payments
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| POST | `/payments/unlock-session` | Create Stripe Checkout Session | Traveler |
| POST | `/payments/webhook` | Stripe Webhook Handler | Public |

## Admin
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| GET | `/admin/stats` | System overview stats | Admin |
| GET | `/admin/verification-queue` | Pending verifications | Admin |
