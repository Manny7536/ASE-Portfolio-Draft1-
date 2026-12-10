# Advanced Software Engineering
## Semester 1 2026
# Name: Subash Shah
# University ID: 77576160
# Group: 'E'
# Course: Advanced Software Engineering

### [YouTube Demo Link for Assignment1](https://insertYourLinkHere)

### [YouTube Demo Link for Assignment2](https://insertYourLinkHere)

---

## Assignment 1: AI Programming 3D Star Chart

### 1. Project overview

**3D StarChart** is a WPF (.NET 10) 3D star chart and space simulation built from real HYG catalogue data. It loads real star data, generates catalogue display names for unnamed stars, renders stars in 3D in their spectral-class colours, and provides navigation, search, selection, labelling, a compass, dust motion, and smooth camera flights between stars.

### 2. Links

| Item | Link |
|---|---|
| **YouTube demo (Assignment 1)** | [Add after recording] |
| **GitHub repository** | https://github.com/2026ASE/2026aseassignment-aseportfolio-manny7536.git |
| **Google Demo Form** | Submitted on [date] — receipt confirmed |

### 3. AI system choice and rationale

I used **GitHub Copilot (model GPT-5.6 Luna)** as my primary AI programming assistant inside Visual Studio for code generation and implementation, and **ChatGPT (model GPT-6 by OpenAI)** for the astronomy domain-expert research recorded in `AI_domainExpert_log.md`.

**Why GitHub Copilot:**
- Inline completions from design comments written directly in the source file, so generated code arrives in context.
- Integrated into the IDE, which makes reviewing and correcting output before committing straightforward.
- The monthly token budget was sufficient for the project.

**How I used it:**
I treated the Github Copilot AI as a code  generator. For each sub-facility I wrote design comments in the source file, attached the necessary source files to github add refrences, prompted Copilot to implement them, then reviewed, critiqued, tested, and corrected the output before committing. The critique step is where most of the work went: the AI produced plausible code that still had bugs, flawed assumptions, and gaps, and I recorded each of these in the log. Every prompt, full response, critique, and commit reference is recorded in `AI_programming_log.md`.

**Declaration:** All AI-generated code was reviewed, tested, and where necessary corrected. AI output is documented transparently in the logs and acknowledged.

### 4. Environment setup

**Operating system and IDE**
- Windows 11 
- Visual Studio 18.11.0 (WPF workload installed)

**.NET**
- .NET SDK 10.0.402 (`net10.0-windows` target)
- Nullable reference types and implicit usings enabled

**AI tooling**
- **GitHub Copilot** extension, model **GPT-5.6 Luna**
- **ChatGPT** used via browser for domain research

**Repository**
- Cloned from the **ASE Classroom50 Classroom** repo
- Branch structure: `main`, `feature1-create-star-chart`, `feature2-visualising-star-chart`, `feature3-3d_movement`, `feature4-additional-facilities`

**Build, run, test**

First, open a terminal in the repository root, which is the `2026aseassignment-aseportfolio-manny7536` folder (the one containing this README). If you have just cloned the repo, for example into `C:\Users\<your-username>\source\repos`, move into it with:

```bash
cd 2026aseassignment-aseportfolio-manny7536
```

Then run the following from that folder:

```bash
# Build
dotnet build 01Assignment1_AIprogramming_3DstarChart/StarChart3D.slnx

# Run unit tests
dotnet test 01Assignment1_AIprogramming_3DstarChart/StarChart3D.slnx

# Run the application
dotnet run --project 01Assignment1_AIprogramming_3DstarChart/StarChart3D/src/StarChart3D.csproj
```

## Assignment 2: BOOSE Programming Language interpreter

This section will be updated before the Component 2 deadline, once the BOOSE interpreter is completed.


