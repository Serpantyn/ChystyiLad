# ChystyiLad 🎸

ChystyiLad is a social network built for guitarists who want to share their passion for music. 
Users can create and publish guitar tablature, making it easy for others to learn and play their favorite songs. 
The platform supports a full social experience - like and comment on posts, discover new content from the community and share yours. 
Whether you're a beginner looking for easy tabs or an experienced player sharing your own arrangements, ChystyiLad has a place for you. 

---

## 🧰 Tech Stack

### Backend
- **.NET 8 Web API**
- **Entity Framework Core** - Code First, automatic migrations
- **JWT Authentication**
- **Repository Pattern + Unit of Work**
- **Services Layer** for business logic
- **DTO + AutoMapper** for model transformation
- **Fluent API** for EF Core configuration

### Frontend
- **React 19 + Vite**
- **React Router** for routing
- **Axios** for API requests
- **Tailwind CSS** for styling
- **Framer Motion** for animations
- **Custom Contexts & Hooks** (`useAuth`, `useUI`) for auth, toasts and modals

### Infrastructure
- **Docker + Docker Compose** - frontend, backend and database in one command
- **Visual Studio / VS Code** for development
- **Postman / Swagger** for API testing

---

## 🚀 Running with Docker

### 1. Set up environment variables

In the **root** directory, copy `.env.example` → `.env`:

```bash
cp .env.example .env
```

```env
SA_PASSWORD=YourStrong!Password
```

In **`ChystyiLad-Client/`**, copy `.env.example` → `.env`:

```bash
cp ChystyiLad-Client/.env.example ChystyiLad-Client/.env
```

```env
VITE_API_URL=http://localhost:5028/api
```

### 2. Start

```bash
docker-compose up --build
```

### 3. Services

| Service | URL |
|---------|-----|
| Frontend | http://localhost:5173 |
| Backend / Swagger | http://localhost:5028/swagger |
| MSSQL | localhost:1433 |

### 4. Stop

```bash
docker-compose down
```

---

## 📝 Migrations

Migrations are applied automatically on backend startup. The database is created if it does not exist.

---

## 📸 Screenshots


### Start Screen
<img src="screenshots/home.png" height="400" alt="Start" />

### Community Feed
<img src="screenshots/posts.png" height="500" alt="Posts" />

### Profile & Stats
<img src="screenshots/profile.png" height="500" alt="Profile" />

### Tab view
<img src="screenshots/tab_view.png" height="500" alt="TabView" />

### Tab Editor
<img src="screenshots/tab_edit.png" height="400" alt="TabEditor" />
