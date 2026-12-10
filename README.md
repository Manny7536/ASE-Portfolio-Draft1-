# 3D StarChart Explorer

A WPF (.NET 10) 3D star chart and space simulation built from real HYG catalogue data. Stars are rendered in 3D in their spectral-class colours, with navigation, search, selection, labelling, a compass, dust motion, and smooth camera flights between stars.

---

## 1. Student details

| Field | Value |
|---|---|
| **Author** | [Your Name] |
| **Student ID** | [Your ID] |
| **CRN** | 10532 |
| **Group** | [Your Group] |
| **Module** | Advanced Software Engineering |
| **Tutor / Module Leader** | Dr Duncan Mullier |
| **Submission date** | 9/11/2026 |

---

## 2. Links

| Item | Link |
|---|---|
| **YouTube demo** | [Add after recording] |
| **GitHub repository** | [ASE Classroom50 repo URL] |
| **Google Demo Form** | Submitted on [date] — receipt confirmed |

---

## 3. AI system choice and rationale

I used **[GitHub Copilot, model GPT-5.6 Luna]** as my primary AI programming assistant inside **[Visual Studio / VS Code]**, and **[ChatGPT (model version)]** for the astronomy domain-expert research recorded in `AI_domainExpert_log.md`.

**Why GitHub Copilot:**
- [Reason 1 — e.g. inline completions from design comments written directly in the source file.]
- [Reason 2 — e.g. IDE integration means generated code arrives in context and is easy to review before committing.]
- [Reason 3 — e.g. token budget sufficient for the project; no local GPU available for a local LLM.]

**How I used it:**
I treated the AI as a junior developer. For each sub-facility I wrote design comments in the source file, prompted Copilot to implement them, then reviewed, critiqued, tested, and corrected the output before committing. Every prompt, full response, critique, and commit reference is recorded in `AI_programming_log.md`.

**Declaration:** All AI-generated code was reviewed, tested, and where necessary corrected. AI output is documented transparently in the logs and acknowledged in §11.

---

## 4. Environment setup

### Operating system and IDE
- Windows [version]
- [Visual Studio 2022 version / VS Code version]

### .NET
- .NET SDK 10 (`net10.0-windows` target)
- WPF workload installed
- Nullable reference types and implicit usings enabled

### AI tooling
- **GitHub Copilot** extension, model **GPT-5.6 Luna** — [installed via Visual Studio Marketplace / VS Code extension]
- **ChatGPT** [model version] — used via browser for domain research
- [If a local LLM was used: which model, how installed, hardware]

### Repository
- Cloned from the **ASE Classroom50 Classroom** repo
- Branch structure: `main`, `feature1-create-star-chart`, `feature2-visualising-star-chart`, `feature3-3d_movement`, `feature4-additional-facilities`

### Build, run, test
```bash
# Build
dotnet build StarChart3D/StarChart3D.csproj

# Run the application
dotnet run --project StarChart3D/StarChart3D.csproj

# Run unit tests
dotnet test StarChart3D.Tests/StarChart3D.Tests.csproj
