# Порти мікросервісів

Single source of truth — кожен `builder.WebHost.UseUrls(...)` і кожна URL-константа
`RetryPoster`/`HttpClient` у кожному сервісі має відповідати цій таблиці.

| № | Мікросервіс | Порт | Примітка |
|---|---|---|---|
| 1 | Switch Identifier | 8501 | |
| 2 | Channel Identification | 8502 | |
| 3 | Channel Capacity | 8503 | |
| 4 | Host Identifier | 8504 | |
| 5 | Transmission Rate | 8505 | |
| 6 | Network Structure | 8506 | |
| 7 | Channel Capacity Matrix | 8507 | |
| 8 | Speed Matrix | 8508 | |
| 9 | Routing Matrix | 8509 | + синхронний `GET /path?srcIp=...&dstIp=...` |
| 10 | Routing Request Processing | **8500** | Незмінний — захардкожено в `PacketInRelay.java` (`WEBHOOK_URL`) |

Floodlight: 8080 (REST), 6653 (OpenFlow) — не чіпати.
Резерв: 8510–8519 (не використовується).

Кожен мікросервіс також має `GET /health` -> `200 {"status":"ok"}`.
