# Tours App

Tours App is a web application that connects tourists and local guides through an interactive platform for creating, exploring, purchasing, and managing guided tours.

The system supports three user roles:

- Tourist
- Guide
- Administrator

Tourists can browse and purchase tours, guides can create and manage tours, while administrators maintain the system by reviewing reported issues and managing blocked users.

---

# Technologies

## Backend

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- JWT Authentication

## Frontend

- Angular
- TypeScript
- SCSS
- Leaflet

## Development Tools

- Visual Studio
- VS Code
- GitLab
- Trello
- pgAdmin

---

# Features

## User Registration

Tourists can create an account by providing:

- Username
- Password
- First name
- Last name
- Email address
- Interests

Available interests:

- Nature
- Art
- Sports
- Shopping
- Food

Users can also choose whether they want to receive personalized tour recommendations.

---

## Authentication & Authorization

The system provides:

- Secure login using JWT authentication
- Role-based authorization
- Protected routes and endpoints
- Failed login attempt tracking
- Automatic account blocking after multiple unsuccessful login attempts

---

## Tour Creation

Guides can create tours by defining:

- Tour name
- Description
- Difficulty level
- Category
- Price
- Date of the tour

Newly created tours are initially stored as drafts.

---

## Key Points

Guides can add key points to tours using an interactive map.

Each key point contains:

- Name
- Description
- Image
- Latitude
- Longitude

Leaflet is used for map visualization and location selection.

---

## Tour Publishing

A tour can be published only when:

- All required information is provided
- At least two key points have been added

Published tours become visible to tourists.

---

## Tour Management

Guides can:

- View all created tours
- Inspect tour details
- View routes and key points on a map
- Sort tours by date
- Manage published and draft tours

---

## Tour Exploration

Tourists can:

- Browse available tours
- View detailed tour information
- Explore routes on interactive maps
- Inspect tour key points

---

## Shopping Cart

Tourists can:

- Add tours to a cart
- Remove tours from a cart
- View total purchase cost
- Complete purchases

---

## Bonus Points

The system supports bonus points that can be used during future purchases.

Bonus points can:

- Reduce purchase cost
- Be partially spent
- Be saved for future transactions

The final purchase price can never become negative.

---

## Purchase Confirmation

After a successful purchase:

- The purchase is stored in the system
- A confirmation email is sent to the tourist

The email contains information about all purchased tours.

---

## Tour Reminders

The system automatically sends reminder emails:

- 48 hours before the tour date

Each reminder contains complete information about the upcoming tour.

---

## Tour Replacement Requests

Guides can request replacements when they are unable to conduct a tour.

Other guides can accept replacement requests if they do not already have another tour scheduled on the same date.

If no replacement is found before the deadline:

- The tour is canceled
- Tourists receive bonus points equal to the tour price

---

## Tour Ratings

Tourists can rate completed tours.

Features include:

- Ratings from 1 to 5
- Optional comments for ratings 3–5
- Mandatory comments for ratings 1–2
- Rating period limited to 7 days after the tour date

---

## Tour Recommendations

The system automatically sends recommendation emails when:

- A newly published tour matches a tourist's selected interests

Users can:

- Modify interests
- Enable recommendations
- Disable recommendations

---

## Problem Reporting

Tourists can report problems related to purchased tours.

A report contains:

- Title
- Description

Problem statuses:

- Pending
- In Review
- Resolved
- Rejected

Guides can:

- Resolve problems
- Forward problems for administrator review

Administrators can:

- Return problems to guides
- Reject invalid reports

Both tourists and guides can track the current status at any time.

---

## Event Tracking

All problem status changes are recorded through domain events.

Tracked transitions include:

- Pending
- In Review
- Resolved
- Rejected

---

## System Administration

Administrators can:

- View blocked users
- Review the number of times a user has been blocked
- Unblock eligible users

Rules:

- Users are automatically blocked after 5 unsuccessful login attempts
- Users blocked for the third time cannot be unblocked

---

# Running the Application

## Backend

1. Open the solution in Visual Studio.
2. Configure the PostgreSQL connection string in:

```json
appsettings.json
```

3. Apply database migrations:

```bash
Update-Database
```

4. Start:

```bash
ToursApp.API
```

Backend URL:

```text
https://localhost:7041
```

Swagger:

```text
https://localhost:7041/swagger
```

---

## Frontend

Navigate to the frontend project:

```bash
cd frontend/psw-tours-frontend
```

Install dependencies:

```bash
npm install
```

Start the Angular application:

```bash
ng serve
```

Frontend URL:

```text
http://localhost:4200
```

---

# Project Structure

```text
src
│
├── BuildingBlocks
│
├── Modules
│   ├── Users
│   ├── Tours
│   └── Shopping
│
└── ToursApp.API
```

Frontend:

```text
src
│
├── app
│   ├── core
│   ├── features
│   └── shared
│
└── environments
```

---

# Author

Danijela Medić

Developed as part of the PSW (Software Design) course project.
Faculty of Technical Sciences, University of Novi Sad.