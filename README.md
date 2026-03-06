# Meeting and Task Management API

A RESTful API built using ASP.NET Core that allows users to manage meetings and associated tasks. The system supports meeting management, task management, and report generation for meetings within a specified time period.

This solution follows clean architecture principles and uses modern .NET development practices including CQRS with MediatR, FluentValidation, and in-memory repositories as required by the assignment.

---

FEATURES

Meeting Management

* Create a meeting
* Retrieve a meeting by ID
* List all meetings (with pagination)
* Update meeting details
* Delete a meeting (soft delete)

Task Management

* Create a task associated with a meeting
* Retrieve tasks by meeting ID (with pagination)
* Update task details
* Delete a task

Report Generation
Generate a report summarizing meetings and their associated tasks within a given date range.

Optional filters

* Filter by attendee
* Filter by task status

---

TECH STACK

ASP.NET Core
C#
MediatR (CQRS pattern)
FluentValidation
Swagger / OpenAPI
In-memory repository (ConcurrentDictionary)
xUnit + Moq (Unit Testing)

---

ARCHITECTURE

The project follows a layered architecture with separation of concerns.

API Layer
Handles HTTP requests and responses via controllers.

Application Layer
Contains commands, queries, handlers, validators, DTOs, and mapping logic.

Domain Layer
Contains core business entities and enums.

Infrastructure Layer
Contains repository implementations (in-memory storage).

Tests
Contains unit tests for handlers, validators, repositories, and controllers.

---

PROJECT STRUCTURE

MeetingTaskManagement.Api
Controllers

MeetingTaskManagement.Application
Commands
Queries
DTOs
Validators
Mappings
Common

MeetingTaskManagement.Domain
Entities
Enums

MeetingTaskManagement.Infrastructure
Repositories

MeetingTaskManagement.Tests

---

PAGINATION

Pagination is implemented for the following endpoints

* List Meetings
* Retrieve Tasks by Meeting ID

Query parameters

pageNumber
pageSize

Example

GET /api/v1/meetings?pageNumber=1&pageSize=10

---

VALIDATION

Input validation is implemented using FluentValidation.

Examples of validation rules

* Meeting title is required
* EndTime must be greater than StartTime
* At least one attendee must be provided
* Task status must be a valid enum value
* Task must belong to an existing meeting

---

ERROR HANDLING

The API includes error handling for common scenarios

* Meeting not found
* Task not found
* Invalid input parameters
* Invalid date ranges
* Creating tasks for non-existing meetings

Appropriate HTTP responses are returned for each scenario.

---

RUNNING THE APPLICATION

1. Clone the repository

git clone <repository-url>

2. Navigate to the API project

cd MeetingTaskManagement.Api

3. Restore dependencies

dotnet restore

4. Run the application

dotnet run

5. Open Swagger UI

https://localhost:7035/swagger

Swagger provides an interactive UI to test the API endpoints.

---

RUNNING UNIT TESTS

Navigate to the test project and run

dotnet test

Unit tests cover

* Command handlers
* Query handlers
* Validators
* Repository implementations

---

EXAMPLE API REQUESTS

Create Meeting

POST /api/v1/meetings

Request Body

{
"title": "Sprint Planning",
"description": "Weekly planning meeting",
"startTime": "2026-03-10T10:00:00",
"endTime": "2026-03-10T11:00:00",
"attendees": ["Ankit", "Team"]
}

Create Task

POST /api/v1/tasks

Request Body

{
"meetingId": "meeting-guid",
"title": "Prepare Report",
"description": "Prepare weekly report",
"dueDate": "2026-03-12",
"status": "Todo"
}

---

ASSUMPTIONS

* In-memory storage is used as required by the assignment
* Meeting deletion is implemented as soft delete
* Task deletion is permanent
* Tasks must be associated with an existing meeting
* Authentication and authorization are not implemented

---

LIMITATIONS

* Data is not persisted between application restarts
* Not designed for distributed deployment
* No authentication layer is implemented

---

DESIGN DECISIONS

CQRS Pattern
Commands and queries are separated using MediatR to improve maintainability and testability.

Repository Pattern
Repositories abstract the data storage implementation, allowing easy replacement with a database in the future.

FluentValidation
Validation rules are separated from business logic to keep handlers clean and maintainable.

---

FUTURE IMPROVEMENTS

* Replace in-memory repositories with a relational database
* Add authentication and authorization
* Introduce caching (Redis)
* Add integration tests
* Implement structured logging and monitoring
* Add API versioning

---

AUTHOR

Ankit Sehgal
Senior Backend Engineer
C# | .NET | Microservices | Azure | Distributed Systems
