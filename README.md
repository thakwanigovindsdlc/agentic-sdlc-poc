# Agentic AI SDLC Automation for .NET 8 Web API (with n8n)

![Build](https://shields.io)
![.NET](https://shields.io)
![Orchestrator](https://shields.io)
![License](https://shields.io)

An end-to-end **Agentic AI Software Development Lifecycle (SDLC)** prototype built on **n8n** targeting **.NET 8 Web API** projects. This system orchestrates specialized AI agents to transform Gherkin `.feature` files into approved Jira stories, generate C# application code and xUnit tests, verify `dotnet build` and `dotnet test` execution, and push tested feature branches for GitHub Actions CI.

If you find this project useful, please give it a star. Thanks! ⭐

---

## Getting started

### Prerequisites

Before importing and running the workflows, ensure you have:
* **.NET 8.0 SDK** installed in the runner environment executing the QA Agent's test runner (`dotnet --version` should output `8.0.x`).
* **n8n** instance (Self-hosted via Docker with the .NET 8 SDK available, or n8n Cloud connected to a self-hosted build runner).
* **LLM API Credentials** configured in n8n (OpenAI, Azure OpenAI, or GitHub Models).
* **Jira Cloud** account with an API Token and Webhook permissions (`issue_updated` events).
* **GitHub Personal Access Token (PAT)** with `repo` and `workflow` scopes.
* **Email / SMTP Credentials** (Gmail, Outlook, or SMTP) for the human approval step.

### Setup & Installation

1. **Clone the Repository**
   ```bash
   git clone https://github.com
   cd agentic-sdlc-poc
   ```

2. **Verify Local .NET 8 Environment**
   Ensure the environment executing the QA Agent's test runner compiles and passes tests cleanly:
   ```bash
   dotnet --version # Should output 8.0.x
   dotnet restore ./src/YourSolution.sln
   dotnet build ./src/YourSolution.sln --configuration Release
   dotnet test ./src/YourSolution.sln --configuration Release
   ```

3. **Import Workflows into n8n**
   * Open your n8n dashboard and navigate to **Workflows > Import from File**.
   * Import `workflows/01-spec-and-jira-creation.json` and `workflows/02-dotnet-dev-qa-git-agents.json`.

4. **Configure Credentials & Environment Variables**
   Map your Jira, GitHub, Email, and LLM credentials inside the respective n8n nodes, and set the workflow configuration parameters:

   | Variable | Description | Example |
   | :--- | :--- | :--- |
   | `GITHUB_OWNER` | GitHub username or organization | `thakwanigovindsdlc` |
   | `GITHUB_REPO` | Target GitHub repository name | `agentic-sdlc-poc` |
   | `BASE_BRANCH` | Base branch for feature branches | `main` |
   | `DOTNET_SLN_PATH` | Relative path to the `.sln` file | `./src/YourSolution.sln` |
   | `JIRA_PROJECT_KEY` | Target Jira project key | `PROJ` |

5. **Activate Webhooks**
   * Copy the production webhook URL from the Phase 2 Jira Trigger node and register it in **Jira Settings > System > WebHooks** filtered to your target project (`issue_updated`).

---

## System Architecture Diagram

The diagram below illustrates how **n8n** acts as the central orchestration plane connecting the AI agents, human approval gates, Jira backlog, local/sandboxed .NET 8 SDK runner, and GitHub CI/CD.

```mermaid
flowchart TB
    subgraph Inputs ["1. Input & Governance"]
        Gherkin[("Gherkin .feature File")]
        Human(["Product Owner / Tech Lead"])
    end

    subgraph n8n ["2. n8n Orchestration Engine"]
        direction TB
        SpecAgent["🤖 Spec Agent\n(Gherkin → API Specs)"]
        ApprovalGate{"✉️ Email Approval\n& Wait Gate"}
        JiraTrigger["🪝 Jira Webhook\n(Status: In Progress)"]
        DevAgent["🤖 .NET 8 Dev Agent\n(Controllers, Services, DTOs)"]
        QAAgent["🤖 xUnit QA Agent\n(Test Gen & Runner)"]
        QualityGate{"🚦 Build & Test Gate\n(Exit Code == 0?)"}
        GitAgent["🤖 Git Agent\n(Branch, Commit, Push)"]
    end

    subgraph External ["3. External Systems & Build Runner"]
        LLM[("LLM Provider\n(OpenAI / Azure / GitHub Models)")]
        Jira[("Jira Cloud\n(Backlog & Webhooks)")]
        DotnetRunner["⚙️ .NET 8 SDK Runner\n(dotnet build & dotnet test)"]
        GitHub[("GitHub Repo &\nGitHub Actions CI")]
    end

    Gherkin --> SpecAgent
    SpecAgent <--> LLM
    SpecAgent --> ApprovalGate
    ApprovalGate <-->|"Approval Link"| Human
    ApprovalGate -->|"Approved"| Jira

    Jira -->|"Developer moves to In Progress"| JiraTrigger
    JiraTrigger --> DevAgent
    DevAgent <--> LLM
    DevAgent --> QAAgent
    QAAgent <--> LLM
    QAAgent <--> DotnetRunner
    DotnetRunner --> QualityGate
    QualityGate -->|"Green ✅"| GitAgent
    GitAgent -->|"Create Branch & Push"| GitHub
```

---

## End-to-End Execution Flow Diagram

This sequence diagram details the step-by-step chronological handoff across **Phase 1 (Specification & Governance)** and **Phase 2 (Autonomous Code, Test & Delivery)**.

```mermaid
sequenceDiagram
    autonumber
    actor User as PO / Stakeholder
    participant N8N as n8n Orchestrator
    participant LLM as AI Agents (LLM)
    participant Jira as Jira Cloud
    actor Dev as Developer
    participant SDK as .NET 8 CLI Runner
    participant GH as GitHub & Actions CI

    rect rgb(235, 245, 255)
        Note over User,Jira: Phase 1: Requirement Analysis & Human-in-the-Loop Approval
        User->>N8N: Upload / Trigger Gherkin (.feature)
        N8N->>LLM: [Spec Agent] Generate .NET 8 API Specs
        LLM-->>N8N: Return Markdown API Contract & Rules
        N8N->>User: Send Approval Email with Specs
        User->>N8N: Click Approve (Resumes Wait Node)
        N8N->>Jira: Create Jira Story (Specs + Gherkin)
    end

    rect rgb(235, 255, 240)
        Note over Dev,GH: Phase 2: Autonomous .NET 8 Development, QA & CI Delivery
        Dev->>Jira: Move Story to "In Progress"
        Jira->>N8N: Fire Webhook (issue_updated)
        N8N->>LLM: [Dev Agent] Generate C# Controllers, Services & DTOs
        LLM-->>N8N: Return .NET 8 Source Files
        N8N->>LLM: [QA Agent] Generate xUnit Test Suite
        LLM-->>N8N: Return xUnit Test Files
        N8N->>SDK: Execute `dotnet build` & `dotnet test`
        SDK-->>N8N: Build Succeeded & All Tests Passed (Green ✅)
        N8N->>GH: [Git Agent] Create `feature/PROJ-123` & Push Code
        GH->>GH: Trigger `.github/workflows/dotnet-ci.yml`
    end
```

---

## Workflow Breakdown

### Phase 1: Requirement Analysis & Governance
1. **Gherkin Ingestion:** Accepts `.feature` files or raw Gherkin scenarios (`Given/When/Then`).
2. **Specification Generation:** The **Spec Agent** expands Gherkin acceptance criteria into detailed functional and API specifications (endpoints, request/response DTO contracts, status codes, and edge cases).
3. **Human-in-the-Loop Approval:** Dispatches an approval email containing the generated specifications. The n8n workflow pauses execution (`Wait` / Webhook approval node) until explicit sign-off is received.
4. **Backlog Creation:** Upon approval, automatically creates a structured **Jira Story** populated with the approved API specifications and original Gherkin criteria.

### Phase 2: Autonomous .NET 8 Development, Verification & Delivery
5. **Jira Status Trigger:** Listens via webhook for a developer transitioning the Jira Story to **`In Progress`**.
6. **Dev Agent (Code Generation):** Reads the Jira ticket context and generates clean, idiomatic C# code for **.NET 8 Web API** (Controllers/Minimal APIs, Services, Interfaces, and DTOs).
7. **QA Agent (xUnit Generation & Test Runner):** Analyzes the generated C# code and acceptance criteria to write **xUnit** unit tests, then runs `dotnet build` and `dotnet test` in a sandboxed execution environment.
8. **Quality Gate:** Evaluates the CLI exit code and test runner output. Execution only proceeds if the solution compiles cleanly and all unit tests pass (**Green**).
9. **Git Agent (SCM & CI):** Creates a new feature branch (e.g., `feature/PROJ-123-endpoint-name`), commits and pushes the `.cs` implementation and test files to GitHub, and triggers the `.NET` GitHub Actions CI workflow.

---

## Technologies

* **ASP.NET Core 8** (Web API, C# 12)
* **xUnit** (Automated Unit Testing)
* **n8n** (Workflow, Webhook, Wait & AI Agent Orchestration)
* **Jira Cloud REST API** (Backlog & Status Lifecycle Management)
* **GitHub & GitHub Actions** (Source Control & Continuous Integration)
* **OpenAI / Azure OpenAI / GitHub Models** (Configurable LLM Providers)
* **SMTP / Gmail / Outlook** (Human-in-the-Loop Approval Notifications)

---

## Repository Structure

```text
├── .github/
│   └── workflows/
│       └── dotnet-ci.yml           # GitHub Actions CI pipeline (`dotnet build` & `dotnet test`)
├── docs/
│   └── decisions/                  # Architecture Decision Records (ADRs)
├── examples/
│   └── order-discount.feature      # Sample Gherkin .feature file for testing
├── prompts/
│   ├── 01-spec-agent.md            # System prompt for Gherkin -> API Specs
│   ├── 02-dotnet-dev-agent.md      # System prompt for .NET 8 Web API code generation
│   └── 03-xunit-qa-agent.md        # System prompt for xUnit test suite generation
├── src/
│   ├── YourProject.Api/            # Target .NET 8 Web API project
│   └── YourProject.UnitTests/      # Target xUnit test project
├── workflows/
│   ├── 01-spec-and-jira-creation.json
│   └── 02-dotnet-dev-qa-git-agents.json
└── README.md
```

---

## Architectural Decisions & Roadmap

### Key Architectural Decisions
