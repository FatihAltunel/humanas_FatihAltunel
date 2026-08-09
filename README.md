# Humanas Profile API - Take Home Exercise

## How to Run
Navigate to the source directory and run the application using the .NET CLI:
\`\`\` bash
cd src && dotnet run

\`\`\`
*(The API will start at `http://localhost:5000`)*

---

## How to Test

You can test the endpoints using your terminal (cURL) or Postman.

### Option 1: Via Terminal (cURL)

**1. Create a Profile (POST)**
\`\`\` bash
curl -X POST http://localhost:5000/profiles \
-H "Content-Type: application/json" \
-d '{"name": "Fatih Altunel", "headline": "Software Engineer", "skills": ["C#", ".NET", "AI"]}'

\`\`\`

*(This will return a 201 Created response containing the generated short `id`)*

**2. Retrieve the Profile (GET)**
\`\`\` bash
curl http://localhost:5000/profiles/{generated-id}

\`\`\`

### Option 2: Via Postman

**1. Create a Profile (POST)**
- **URL:** `http://localhost:5000/profiles`
- **Body (raw JSON):**
  \`\`\` json
  {
    "name": "Fatih Altunel",
    "headline": "Software Engineer",
    "skills": ["C#", ".NET", "AI"]
  }
  
  \`\`\`

**2. Retrieve the Profile (GET)**
- **URL:** `http://localhost:5000/profiles/{generated-id}`