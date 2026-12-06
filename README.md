# AgenticSDLC — Multi-Agent SDLC Orchestration with n8n

This Proof of Concept (POC) demonstrates how **Agentic AI** can automate the end-to-end **Software Development Lifecycle (SDLC)** using **n8n** as the central orchestration engine.

## 📋 Table of Contents

- [Introduction](#introduction)
- [From Traditional SDLC to Human-in-the-Loop Agentic SDLC](#-from-traditional-sdlc-to-human-in-the-loop-agentic-sdlc)
- [Architecture Overview](#architecture-overview)
  - [Execution Flow](#execution-flow)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Clone and Verify the .NET 8 Solution](#clone-and-verify-the-net-8-solution)
  - [Import and Configure n8n Workflows](#import-and-configure-n8n-workflows)
  - [Run the Workflow](#run-the-workflow)
- [Technologies](#technologies)
- [Repository Structure](#repository-structure)
- [Architectural Decisions](#architectural-decisions)
- [Core AI & Agentic Fundamentals](#-core-ai--agentic-fundamentals)
- [Learn More & Support](#learn-more--support)
- [License](#license)

## Introduction

Most teams today treat AI like a glorified autocomplete trapped inside a browser tab:
* **Endless Copy-Pasting:** Copying requirements into a chat window, pasting generated snippets back into an IDE, and manually stitching files together.
* **Zero Tool Awareness:** The chat window cannot see your Jira board, run `dotnet test` to verify its own code, or open a Git branch.
* **Manual Glue Work:** Engineers still waste hours updating tickets, writing boilerplate tests, fixing broken builds, and pushing commits by hand.

This prototype breaks out of the chat box by wiring specialized AI agents directly into your live engineering stack via **n8n**:
* **End-to-End Tool Execution:** Agents connect natively to **Jira**, the **.NET 8 SDK**, and **GitHub**—executing real actions instead of just suggesting text.
* **Role-Based Specialization:** Dedicated **Spec**, **Dev**, **QA**, and **Git** agents collaborate in sequence, passing structured outputs from one stage to the next.
* **Built-In Governance & Quality Gates:** Plain-English **Gherkin `.feature` files** flow all the way to tested, CI-verified C# code in GitHub—protected by **human email approval** and automated **green-build gates** (`dotnet test`) at critical checkpoints.


## 💡 From Traditional SDLC to Human-in-the-Loop Agentic SDLC

> **⚡ Traditional Day-to-Day SDLC**
>
> | SDLC Stage | Manual Handoffs |
> | :--- | :--- |
> | **Requirements & Backlog Refinement**<br>*(BA / Product Owner)* | Translating business scenarios into API specs, chasing stakeholder sign-off, and logging Jira tickets delays sprint readiness. |
> | **Development & Unit Testing**<br>*(Software Engineer / QA)* | Writing repetitive API boilerplate and unit tests consumes valuable sprint capacity on every ticket pickup. |
> | **Version Control & CI**<br>*(DevOps / Git)* | Unverified commits and broken builds stall pipelines and waste team bandwidth. |
>
> *In a traditional SDLC, every stage relies on manual handoffs across multiple stakeholders—Product Owners, Developers, QA Engineers, and DevOps—consuming significant time, coordination, and engineering resources before a single feature reaches production. This POC streamlines those handoffs by pairing human decision-makers with autonomous AI agents*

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

## 🔍 Detailed Workflow Breakdowns

Dive into the node-by-node execution flow, Mermaid diagrams, and retry logic for each n8n workflow:

* 📋 **[Workflow 1: Requirement Analysis & Human-in-the-Loop Governance](./docs/workflow-1-spec-and-governance.md)** — How Gherkin `.feature` files are transformed into structured Jira User Stories with email sign-off.
* ⚙️ **[Workflow 2: Autonomous .NET 10 Dev, QA & Self-Healing CI Loop](./docs/workflow-2-autonomous-dev-qa-git.md)** — How Jira status changes trigger C# Controller generation, xUnit test authoring, GitHub Actions `.NET 10` verification, and automated self-healing retries.

# 📋 Workflow 1: Requirement Analysis & Human-in-the-Loop Governance

This workflow converts plain-English Gherkin `.feature` specifications into structured, developer-ready Jira User Stories—enforcing a **human-in-the-loop email approval gate** before anything enters the engineering backlog.

---

## 📊 Workflow 1 Execution Diagram

```mermaid
flowchart TD
    A[📄 Trigger: Upload / Read Gherkin .feature File] --> B[🤖 Product Owner AI Agent]
    B <--> C[🧠 LLM + Structured Output Parser]
    B --> D[✉️ Send Approval Email to PO / Tech Lead]
    D --> E[⏸️ Wait Node: On Webhook Call]
    E -.->|Human Reviews Specs| F{👤 Stakeholder Decision}
    F -->|Clicks Approve ✅| G[📋 Create Jira User Story]
    G --> H[🏷️ Attach Story Points, Labels & Gherkin Block]
    H --> I[✅ Notify Confirmation / Ready for Sprint]
```

---

## 🪜 Step-by-Step Node Execution

1. **Trigger & Feature File Ingestion (`Manual` / `Webhook` / `GitHub` Node):**
   * Reads the raw Gherkin `.feature` file (such as `products-controller.feature`), preserving all scenario steps, data tables, tags (`@dotnet10`, `@controllers`, `@single-file`), and `# Technical & Architectural Constraints` comments.
2. **Product Owner AI Agent (`AI Agent` Node):**
   * Acts as a **Senior Technical Product Owner** to translate the Gherkin scenarios into an actionable Jira User Story.
   * Extracts technical guardrails (target framework `.NET 10`, single-file controller path `agentic-sdlc-poc/Controllers/`, and expected HTTP status codes) so downstream agents in Workflow 2 do not over-engineer the solution.
3. **Structured Output Parser (`JSON Schema` Node):**
   * Enforces strict JSON output containing:
     * `summary`: Action-oriented Jira title starting with a verb.
     * `description`: Jira Wiki Markup containing the User Story, Technical & Architectural Constraints, API Contract, and the raw `{code:gherkin} ... {code}` specification.
     * `storyPoints`: Fibonacci effort estimate (`1`, `2`, `3`, `5`, or `8`).
     * `labels`: Clean Jira labels parsed from Gherkin `@tags`.
     * `technicalConstraints`: Structured metadata (`framework`, `architectureStyle`, `targetFilePath`).
4. **Stakeholder Approval Email (`SMTP` / `Gmail` / `Outlook` Node):**
   * Sends a formatted email to the Product Owner or Tech Lead displaying the proposed Jira Summary, Story Points, API Acceptance Criteria, and two action links (`Approve` and `Reject`) powered by `$execution.resumeUrl`.
5. **Human-in-the-Loop Gate (`Wait` Node):**
   * Pauses the n8n execution (`On Webhook Call`) until the human reviewer clicks **Approve** in their email client—preventing unverified AI-generated tickets from cluttering the Jira board.
7. **Create Jira User Story (`Jira` Node):**
   * Automatically creates the **Story** in Jira Cloud using the parsed `summary`, `description`, `storyPoints`, and `labels`.
   * Once a developer moves this ticket to **In Progress**, it automatically triggers **Workflow 2**.

# ⚙️ Workflow 2: Autonomous .NET 10 Dev, QA & Self-Healing CI Loop

This workflow automates code generation, unit testing, build verification, and pull request creation whenever a developer moves a Jira Story to **In Progress**.

# ⚙️ Workflow 2: Autonomous .NET 10 Dev, QA & Git Delivery

This workflow automates C# code generation, xUnit test authoring, branch creation, file commits, and Pull Request creation whenever a developer moves a Jira Story to **In Progress**.

---

## 📊 Workflow 2 Execution Diagram

```mermaid
flowchart TD
    A[🪝 Jira Trigger: Issue Updated] --> B{🔀 If: Status == In Progress?}
    B -->|False| Z[🛑 Ignore Event]
    B -->|True| C[🤖 AI Developer Agent]
    C <--> C1[🧠 Google Gemini Chat Model + Structured Output Parser]
    C --> D[🧪 AI QA Test Agent]
    D <--> D1[🧠 Google Gemini Chat Model1 + Structured Output Parser2]
    D --> E[🌐 Get Main SHA: GET GitHub Ref]
    E --> F[🌿 Create Branch: POST GitHub Refs]
    F --> G[📤 Commit Feature Code: GitHub Create File]
    G --> H[📤 Commit Unit Test: GitHub Create File]
    H --> I[🔀 Create Pull Request: POST GitHub Pulls]
    I -.->|Triggers CI| J[⚙️ GitHub Actions: dotnet build & test]
```

---

## 🪜 Step-by-Step Node Execution

1. **Jira Trigger (`Jira Trigger` Node):**
   * Listens for incoming Jira Cloud webhook events whenever an issue is updated.
2. **Status Filter (`If` Node):**
   * Checks whether the ticket transitioned to **In Progress** (`true` branch). Non-matching status updates are ignored (`false` branch).
3. **AI Developer Agent (`AI Agent` + `Google Gemini Chat Model` + `Structured Output Parser`):**
   * Reads the Jira User Story, Technical & Architectural Constraints, and Gherkin scenarios.
   * Generates clean, self-contained `.NET 10` Controller code (`agentic-sdlc-poc/Controllers/...`) formatted into a strict JSON schema (`filePath`, `code`, etc.).
4. **AI QA Test Agent (`AI Agent` + `Google Gemini Chat Model1` + `Structured Output Parser2`):**
   * Takes the Jira acceptance criteria along with the exact C# production code produced by the AI Developer Agent.
   * Generates a complete `xUnit` test class targeting `agentic-sdlc-test-poc/Controllers/...` and outputs structured JSON.
5. **Get Main SHA (`HTTP Request` — `GET`):**
   * Calls the GitHub REST API (`GET /repos/{owner}/{repo}/git/ref/heads/main`) to fetch the latest commit SHA of the `main` branch.
6. **Create Branch (`HTTP Request` — `POST`):**
   * Calls `POST /repos/{owner}/{repo}/git/refs` using the retrieved `main` SHA to cut a new feature branch (e.g., `refs/heads/feature/{JIRA-KEY}`).
7. **Commit Feature Code (`GitHub` — `Create File`):**
   * Commits the generated `.NET 10` Controller file into `agentic-sdlc-poc/Controllers/` on the newly created feature branch.
8. **Commit Unit Test (`GitHub` — `Create File`):**
   * Commits the generated `xUnit` test file into `agentic-sdlc-test-poc/Controllers/` on the same feature branch.
9. **Create Pull Request (`HTTP Request` — `POST`):**
   * Calls `POST /repos/{owner}/{repo}/pulls` to open a Pull Request from the feature branch into `main`, automatically triggering your GitHub Actions `.NET 10` build and test workflow.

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
| `GITHUB_OWNER` | GitHub username or organization | `<your-github-username>` |
| `GITHUB_REPO` | Target GitHub repository name | `<your-repo-name>` |
| `BASE_BRANCH` | `main`, `develop` | `main` |
| `DOTNET_SLN_PATH` | Relative path to target `.sln` file | `./src/<YourSolution>.sln` |
| `JIRA_PROJECT_KEY` | Target Jira project key | `<PROJECT_KEY>` |


**Workflows:**
* 📋 **Phase 1 — Specification & Governance** (`workflows/01-spec-and-jira-creation.json`): Converts Gherkin `.feature` files to .NET 8 specs, sends approval emails, and creates Jira Stories.
* ⚙️ **Phase 2 — Autonomous Dev, QA & Git Delivery** (`workflows/02-dotnet-dev-qa-git-agents.json`): Triggered via Jira webhook when a story moves to `In Progress`; generates code/tests, runs `dotnet build`/`dotnet test`, and pushes `feature/*` branches.

### Run the workflow

1. Trigger or upload a `.feature` file in **Phase 1**.
2. Review the API contract via email and click **Approve** to generate the Jira Story.
3. Move the Jira Story to **In Progress** to trigger **Phase 2**.
4. Verify the passing `dotnet build`/`dotnet test` execution and the pushed `feature/PROJ-*` branch on GitHub.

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

## 🧠 Core AI & Agentic Fundamentals

Before diving into the n8n workflows, here is a quick primer on the core concepts powering this prototype—and how they work together inside the SDLC pipeline:

* **Artificial Intelligence (AI):** The broad discipline of building systems capable of performing tasks that typically require human intelligence, such as understanding requirements, reasoning through edge cases, and writing software. *(Reference: [Google Cloud — What is Artificial Intelligence?](https://google.com))*
* **Large Language Model (LLM) & Foundation Models:** Deep-learning models (such as GPT-4o, Claude, or Gemini) trained on vast amounts of text and code. In this POC, the **Model** acts as the reasoning engine that translates Gherkin scenarios into technical specs and writes C#/.NET 8 code. *(Reference: [Cloudflare — What is an LLM?](https://cloudflare.com))*
* **System Prompts & Persona:** Role-specific instructions given to an LLM to constrain its behavior and output format—for example, instructing one model call to act strictly as a *Senior .NET Architect* and another as an *xUnit QA Engineer*. *(Reference: [OpenAI — Prompt Engineering Guide](https://openai.com))*
* **Tool Use (Function Calling):** The ability for an LLM to interact with external systems rather than just returning text. In this workflow, agents use tools to create **Jira** issues, execute `dotnet build` and `dotnet test` commands, and push branches to **GitHub**. *(Reference: [OpenAI — Function Calling & Tool Use](https://developers.openai.com/api/docs/guides/function-calling))*
* **AI Agent:** An autonomous unit that combines an **LLM (brain)**, a **System Prompt (role)**, **Memory/Context**, and **Tools (hands)** to accomplish a specific goal—such as our **Spec Agent**, **Dev Agent**, **QA Agent**, and **Git Agent**. *(Reference: [n8n Docs — What Agents Do](https://docs.n8n.io/build/integrate-ai/understand-ai-components/what-agents-do))*
* **Agentic Workflow (Orchestration):** A structured pipeline (powered by **n8n**) where multiple specialized AI agents collaborate in sequence, passing validated outputs from one step to the next while enforcing deterministic rules. *(Reference: [Anthropic — Building Effective AI Agents](https://www.anthropic.com/research/building-effective-agents))*
* **Human-in-the-Loop (HITL):** Deliberate governance checkpoints where automated execution pauses for human judgment—such as requiring stakeholder **email approval** before a Jira Story is created or waiting for a developer to move a ticket to **`In Progress`**. *(Reference: [n8n Docs — Human-in-the-Loop / Wait Node](https://n8n.io))*


## Learn more & support

* 📖 [n8n AI Agent Workflows](https://n8n.io)
* 📖 [ASP.NET Core 8 Web API](https://microsoft.com)

For enhancements or issues, please raise an issue in the repository.

## License

MIT License.
