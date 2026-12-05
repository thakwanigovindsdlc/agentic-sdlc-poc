# Agentic AI SDLC Automation for .NET 8 Web API

## Introduction

This Proof of Concept (POC) demonstrates how **Agentic AI** can automate the end-to-end **Software Development Lifecycle (SDLC)** for **.NET 8 Web API** projects using **n8n** as the central orchestration engine.

Rather than relying on isolated, copy-paste AI prompts, this prototype connects specialized AI agents directly into real engineering tools—taking a plain-English **Gherkin `.feature` file** all the way to tested, CI-verified C# code in GitHub with **human-in-the-loop governance** at critical checkpoints:

## Traditional SDLC

> **⚡ Traditional Day-to-Day SDLC at a Glance**
>
> | SDLC Stage | The Bottleneck |
> | :--- | :--- |
> | **Requirements & Backlog Refinement**<br>*(BA / Product Owner)* | Translating business scenarios into API specs, chasing stakeholder sign-off, and logging Jira tickets delays sprint readiness. |
> | **Development & Unit Testing**<br>*(Software Engineer / QA)* | Writing repetitive API boilerplate and unit tests consumes valuable sprint capacity on every ticket pickup. |
> | **Version Control & CI**<br>*(DevOps / Git)* | Unverified commits and broken builds stall pipelines and waste team bandwidth. |
>
> *In a traditional SDLC, every stage relies on manual handoffs across multiple stakeholders—Product Owners, Developers, QA Engineers, and DevOps—consuming significant time, coordination, and engineering resources before a single feature reaches production. This POC streamlines those handoffs by pairing human decision-makers with autonomous AI agents*

## Agentic SDLC

> **⚡ The SDLC Transformation at a Glance**
>
> | Traditional Day-to-Day SDLC | Agentic AI Transformation |
> | :--- | :--- |
> | **BA / PO** manually writes specs & Jira tickets | 🤖 **Spec Agent** drafts .NET 8 contracts & logs Jira Stories after human sign-off |
> | **Developer** writes boilerplate APIs & DTOs | 🤖 **Dev Agent** implements C# Controllers, Services & DTOs on ticket pickup |
> | **QA Engineer** writes & runs unit tests | 🤖 **QA Agent** authors xUnit tests & gates execution on `dotnet test` |
> | **DevOps / Git** branches, pushes & triggers CI | 🤖 **Git Agent** cuts `feature/*` branches & triggers GitHub Actions on green builds |
>
> *Every traditional handoff in the software lifecycle is reimagined as an autonomous, event-driven AI agent—keeping humans in control of decisions while agents handle the heavy lifting.*

If you find this project useful, please give it a star. Thanks! ⭐

## Getting started

### Prerequisites

* **.NET 8.0 SDK** or later (`dotnet --version` output `8.0.x`)
* **n8n** (Self-hosted via Docker with .NET 8 SDK or n8n Cloud connected to a build runner)
* **Jira Cloud** account with API Token and Webhook permissions (`issue_updated`)
* **GitHub** Personal Access Token (PAT) with `repo` and `workflow` scopes
* **LLM API Credentials** (OpenAI, Azure OpenAI, GitHub Models) and **SMTP** for approvals

### Clone and verify the .NET 8 solution

```bash
git clone https://github.com
cd agentic-sdlc-poc
dotnet test ./src/YourSolution.sln
```

### Import and configure n8n workflows

Import workflow definitions from `/workflows` into n8n (**Workflows > Import from File**) and configure:

| Option | Values | Default |
| :--- | :--- | :--- |
| `GITHUB_OWNER` | GitHub username or organization | `thakwanigovindsdlc` |
| `GITHUB_REPO` | Target GitHub repository name | `agentic-sdlc-poc` |
| `BASE_BRANCH` | `main`, `develop` | `main` |
| `DOTNET_SLN_PATH` | Relative path to target `.sln` file | `./src/YourSolution.sln` |
| `JIRA_PROJECT_KEY` | Target Jira project key | `PROJ` |

**Workflows:**
* 📋 **Phase 1 — Specification & Governance** (`workflows/01-spec-and-jira-creation.json`): Converts Gherkin `.feature` files to .NET 8 specs, sends approval emails, and creates Jira Stories.
* ⚙️ **Phase 2 — Autonomous Dev, QA & Git Delivery** (`workflows/02-dotnet-dev-qa-git-agents.json`): Triggered via Jira webhook when a story moves to `In Progress`; generates code/tests, runs `dotnet build`/`dotnet test`, and pushes `feature/*` branches.

### Run the workflow

1. Trigger or upload a `.feature` file in **Phase 1**.
2. Review the API contract via email and click **Approve** to generate the Jira Story.
3. Move the Jira Story to **In Progress** to trigger **Phase 2**.
4. Verify the passing `dotnet build`/`dotnet test` execution and the pushed `feature/PROJ-*` branch on GitHub.

## Architecture overview

**n8n** orchestrates AI agents, human approval gates, Jira, local .NET 8 SDK runners, and GitHub CI/CD.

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

### Execution flow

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

## Technologies

* **ASP.NET Core 8** (Web API, C# 12)
* **xUnit** (Automated Unit Testing)
* **n8n** (Multi-Agent Workflow & Orchestration)
* **Jira Cloud REST API** (Backlog & Lifecycle Webhooks)
* **GitHub & GitHub Actions** (Source Control & CI Pipeline)
* **OpenAI / Azure OpenAI / GitHub Models** (LLM Providers)
* **SMTP / Gmail / Outlook** (Approval Notifications)

## Repository structure

```text
├── .github/workflows/dotnet-ci.yml # GitHub Actions CI pipeline
├── docs/decisions/                 # Architecture Decision Records (ADRs)
├── examples/order-discount.feature # Sample Gherkin feature file
├── prompts/                        # System prompts for Spec, Dev, and QA agents
├── src/                            # Target .NET 8 API & xUnit test projects
├── workflows/                      # n8n workflow definitions
└── README.md
```

## Architectural decisions

* **Human-in-the-Loop Governance:** Email sign-off required prior to Jira backlog creation.
* **Event-Driven Jira Handshake:** Agents trigger only when a story moves to `In Progress`.
* **Green-Build Quality Gate:** Code pushes to GitHub only after passing `dotnet build` and `dotnet test`.

## Learn more & support

* 📖 [n8n AI Agent Workflows](https://n8n.io)
* 📖 [ASP.NET Core 8 Web API](https://microsoft.com)

For enhancements or issues, please raise an issue in the repository.

## License

MIT License.
