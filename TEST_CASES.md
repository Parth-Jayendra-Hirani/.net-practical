# Practical 11 test checklist

| Test | Steps | Expected |
|------|-------|----------|
| Startup | Ctrl+F5 | Dashboard and 5 resources display |
| Reservation | Create future one-hour booking | Pending booking appears, no errors |
| Empty fields | Submit without a name | Validation warning, no record |
| Invalid date | Set end before start | Validation warning, no record |
| Overlap | Same resource and overlapping time | Conflict, second booking rejected |
| Different resource | Same time, different resource | Allowed |
| Adjacent time | Book 11:00-12:00 after 10:00-11:00 | Allowed |
| Approve | Click Approve on Pending | Approved |
| Decline | Click Decline on Pending | Declined; slot released |
| Complete | Click Mark complete on Approved | Completed; slot released |
| API read | GET /api/resources | 200 with JSON list |
| API create | POST /api/bookings with valid body | 201 and booking data |
| API duplicate | Repeat same POST | 409 Conflict |
| API invalid | POST invalid name or time | 400 validation error |
| API status | PATCH /api/bookings/{id}/status | 200 when valid; 409 when invalid |

Note: Status actions shown in the dashboard are demo reviewer actions with no login.
