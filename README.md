# LibraryManagementSystem

Simple ASP.NET Core Web API for library management.

## Features
- Manage books
- Manage readers
- Create borrow records
- Return borrowed books
- Get app version from /info

## Technologies
- C#
- ASP.NET Core Web API
- Swagger

## Main endpoints
- GET /api/Books
- POST /api/Books
- GET /api/Readers
- POST /api/Readers
- GET /api/BorrowRecords
- POST /api/BorrowRecords
- PUT /api/BorrowRecords/{id}/return
- GET /info