# AgenticSDLC — Multi-Agent SDLC Orchestration with n8n

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](./LICENSE)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4.svg)
![n8n](https://img.shields.io/badge/n8n-Cloud-EA4B71.svg)
![Google Gemini](https://img.shields.io/badge/Google_Gemini-LLM-4285F4.svg)
![Jira Cloud](https://img.shields.io/badge/Jira_Cloud-Integration-0052CC.svg)
![GitHub Actions](https://img.shields.io/badge/GitHub_Actions-CI%2FCD-2088FF.svg)

This Proof of Concept (POC) demonstrates how **Agentic AI** can automate the end-to-end **Software Development Lifecycle (SDLC)** using **n8n** as the central orchestration engine.

> **🚧 Proof of Concept (POC) — Initial Draft:** This repository is an early-stage architectural prototype demonstrating an end-to-end Agentic AI SDLC workflow using **n8n**, **Google Gemini**, **Jira Cloud**, and **.NET 10**. Workflows, prompts, and repository structure are actively evolving as additional capabilities (such as automated build/test feedback loops and multi-service support) are added.

## 📋 Table of Contents

- 🚀 [Introduction](#introduction)
- 💡 [From Traditional SDLC to Human-in-the-Loop Agentic SDLC](#-from-traditional-sdlc-to-human-in-the-loop-agentic-sdlc)
- 🎥 [Live Demo Walkthrough](#-live-demo-walkthrough)
- 🏗️ [Architecture Overview & Detailed Workflows](#architecture-overview)
- ⚙️ [Getting Started & Configuration](#getting-started)
- 🛠️ [Technologies & Repository Structure](#technologies)
- 🧠 [Architectural Decisions & AI Fundamentals](#architectural-decisions)
- 📖 [Learn More, Support & License](#learn-more--support)

## Introduction

Most teams today treat AI like a glorified autocomplete trapped inside a browser tab:
* **Endless Copy-Pasting:** Copying requirements into a chat window, pasting generated snippets back into an IDE, and manually stitching files together.
* **Zero Tool Awareness:** The chat window cannot see your Jira board, run `dotnet test` to verify its own code, or open a Git branch.
* **Manual Glue Work:** Engineers still waste hours updating tickets, writing boilerplate tests, fixing broken builds, and pushing commits by hand.

This prototype breaks out of the chat box by wiring specialized AI agents directly into your live engineering stack via **n8n**:
* **End-to-End Tool Execution:** Agents connect natively to **Jira**, the **.NET 10 SDK**, and **GitHub**—executing real actions instead of just suggesting text.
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
> | **BA / PO** manually writes specs & Jira tickets | 🤖 **Spec Agent** drafts .NET 10 contracts & logs Jira Stories after human sign-off |
> | **Developer** writes boilerplate APIs & DTOs | 🤖 **Dev Agent** implements C# Controllers, Services & DTOs on ticket pickup |
> | **QA Engineer** writes & runs unit tests | 🤖 **QA Agent** authors xUnit tests & gates execution on `dotnet test` |
> | **DevOps / Git** branches, pushes & triggers CI | 🤖 **Git Agent** cuts `feature/*` branches & triggers GitHub Actions on green builds |
>
> *Every traditional handoff in the software lifecycle is reimagined as an autonomous, event-driven AI agent—keeping humans in control of decisions while agents handle the heavy lifting.*

If you find this project useful, please give it a star. Thanks! ⭐

## 🎥 Live Demo Walkthrough

Watch the end-to-end execution of the two n8n agentic workflows in action:

### 📋 Workflow 1: Spec & Jira Governance
**Gherkin BDD → AI PO Agent → Gmail Approval → Jira Story**


### ⚙ Workflow 2: Autonomous Dev, QA & Git
**Jira "In Progress" → AI Dev & QA Agents → Feature Branch & PR**

https://youtu.be/cq39PrZhbOk

## 🎥 Live Demo Walkthrough

Watch the end-to-end execution of the two n8n agentic workflows in action *(Tip: Ctrl+Click or Middle-Click to open in a new tab)*:

| 📋 Workflow 1: Spec & Jira Governance | ⚙ Workflow 2: Autonomous Dev, QA & Git |
| :--- | :--- |
| **Gherkin BDD → AI PO Agent → Gmail Approval → Jira Story** | **Jira "In Progress" → AI Dev & QA Agents → Feature Branch & PR** |
| <a href="https://youtu.be/AlGN-sEeY4o"><img src="https://github.com/user-attachments/assets/c10270ef-8402-4650-8f4f-ac61174a3fc2" /></a> | <a href="https://youtu.be/cq39PrZhbOk"><img src="https://github.com/user-attachments/assets/c10270ef-8402-4650-8f4f-ac61174a3fc2" /></a> |
| [▶ Watch Part 1 on YouTube]([https://youtu.be/AlGN-sEeY4o]) | [▶ Watch Part 2 on YouTube]([https://youtu.be/cq39PrZhbOk]) |

## Architecture overview

**n8n Cloud** orchestrates Google Gemini AI agents, Gmail approval gates, Jira Cloud webhooks, and GitHub Pull Request CI pipelines.

```mermaid
flowchart TB
    subgraph Inputs ["1. Input & Governance"]
        Gherkin[("Submit Feature (BDD)\nn8n Form Trigger")]
        Human(["Product Owner / Tech Lead"])
    end

    subgraph n8n ["2. n8n Cloud Orchestration Engine"]
        direction TB
        SpecAgent["🤖 AI Product Owner Agent\n(Gherkin → Jira Story JSON)"]
        ApprovalGate{"✉️ Gmail Approval\n(sendAndWait Gate)"}
        JiraTrigger["🪝 Jira Trigger\n(Status: In Progress)"]
        DevAgent["🤖 AI Developer Agent\n(.NET 10 Single-File Controller)"]
        QAAgent["🤖 AI QA Test Agent\n(xUnit Test Suite)"]
        GitAgent["🤖 GitHub Automation\n(Branch, Commit Files & Open PR)"]
    end

    subgraph External ["3. External Systems & CI Pipeline"]
        LLM[("Google Gemini\nChat Model + Output Parser")]
        Jira[("Jira Cloud\n(Backlog & Webhooks)")]
        GitHub[("GitHub Repo\n(feature/* Branch & PR)")]
        ActionsCI["⚙️ GitHub Actions CI\n(dotnet build & dotnet test)"]
    end

    Gherkin --> SpecAgent
    SpecAgent <--> LLM
    SpecAgent --> ApprovalGate
    ApprovalGate <-->|"Approval Email"| Human
    ApprovalGate -->|"Approved ✅"| Jira

    Jira -->|"Developer moves to In Progress"| JiraTrigger
    JiraTrigger --> DevAgent
    DevAgent <--> LLM
    DevAgent --> QAAgent
    QAAgent <--> LLM
    QAAgent --> GitAgent
    GitAgent -->|"Create Branch, Commit & Open PR"| GitHub
    GitHub -->|"Triggers PR Check"| ActionsCI
```

### Execution flow

```mermaid
sequenceDiagram
    autonumber
    actor User as PO / Stakeholder
    participant N8N as n8n Cloud Orchestrator
    participant LLM as Google Gemini (LLM)
    participant Jira as Jira Cloud
    actor Dev as Developer
    participant GH as GitHub Repo
    participant CI as GitHub Actions (.NET 10)

    rect rgb(235, 245, 255)
        Note over User,Jira: Phase 1: Requirement Analysis & Gmail Approval
        User->>N8N: Submit Feature (BDD) Form
        N8N->>LLM: [AI Product Owner Agent] Parse Gherkin & Constraints
        LLM-->>N8N: Return Structured Jira Story JSON
        N8N->>User: Send Approval Email (Gmail sendAndWait)
        User->>N8N: Click Approve ✅
        N8N->>Jira: Create Jira Story (Summary, Specs & Gherkin)
    end

    rect rgb(235, 255, 240)
        Note over Dev,CI: Phase 2: Autonomous .NET 10 Dev, QA & PR Delivery
        Dev->>Jira: Move Story to "In Progress"
        Jira->>N8N: Fire Webhook (issue_updated)
        N8N->>LLM: [AI Developer Agent] Generate .NET 10 Controller
        LLM-->>N8N: Return C# Controller Code & File Path
        N8N->>LLM: [AI QA Test Agent] Generate xUnit Unit Tests
        LLM-->>N8N: Return C# xUnit Test Code & File Path
        N8N->>GH: Create `feature/PROJ-123` Branch & Commit Files
        N8N->>GH: Open Pull Request to `main`
        GH->>CI: Trigger `.github/workflows/dotnet-ci.yml` (`dotnet build` & `dotnet test`)
    end
```

## 🔍 Detailed Workflow Breakdowns

Dive into the node-by-node execution flow, Mermaid diagrams, and retry logic for each n8n workflow:

* 📋 **[Workflow 1: Requirement Analysis & Human-in-the-Loop Governance](./docs/workflow-1-spec-and-governance.md)** — How Gherkin `.feature` files are transformed into structured Jira User Stories with email sign-off.
* ⚙️ **[Workflow 2: Autonomous .NET 10 Dev, QA & Git Delivery](./docs/workflow-2-autonomous-dev-qa-git.md)** — How moving a Jira Story to **In Progress** triggers Google Gemini Dev and QA agents to generate `.NET 10` Controllers and `xUnit` tests, cut a feature branch, commit files, and open a Pull Request for GitHub Actions CI verification.

### 📋 Workflow 1: Requirement Analysis & Human-in-the-Loop Governance

This workflow converts plain-English Gherkin `.feature` specifications submitted via an n8n Form into structured, developer-ready Jira User Stories—enforcing a **Gmail human-in-the-loop approval gate** before anything enters the engineering backlog.

---

#### 📊 Workflow 1 Execution Diagram

```mermaid
flowchart TD
    A["📝 Submit Feature (BDD): n8n Form Trigger"] --> B["🤖 AI Product Owner Agent"]
    B <--> B1["🧠 Google Gemini Chat Model + Structured Output Parser"]
    B --> C["✉️ Send Approval Mail: Gmail sendAndWait"]
    C -.->|"Stakeholder Clicks Approve ✅"| D["📋 Create Jira Story: Jira Create Issue"]
    D --> E["✅ Ready for Sprint / Workflow 2"]
```

---

#### 🪜 Step-by-Step Node Execution

1. **Submit Feature (BDD) (`On form submission` Trigger):**
   * Provides a clean web form where a Product Owner or BA pastes or submits the raw Gherkin `.feature` specification (including tags like `@dotnet10`, `@controllers`, `@single-file`, and `# Technical & Architectural Constraints`).
2. **AI Product Owner Agent (`AI Agent` + `Google Gemini Chat Model` + `Structured Output Parser`):**
   * Acts as a **Senior Technical Product Owner** powered by Google Gemini to transform the Gherkin scenarios into an actionable Jira User Story.
   * Enforces a strict JSON schema containing `summary`, Jira Wiki Markup `description` (with `{code:gherkin}` blocks and technical guardrails), Fibonacci `storyPoints`, `labels`, and `technicalConstraints`.
3. **Send Approval Mail (`Gmail` — `sendAndWait: message`):**
   * Sends an approval email containing the proposed Jira Summary, Story Points, and Acceptance Criteria, and automatically pauses workflow execution until the stakeholder clicks **Approve**.
   * If the stakeholder does not approve, the workflow remains paused without modifying Jira.
4. **Create Jira Story (`Jira` — `create: issue`):**
   * Once approved, automatically creates the **Story** in Jira Cloud populated with the structured `summary`, `description`, `storyPoints`, and `labels`.
   * Moving this ticket to **In Progress** automatically triggers **Workflow 2**.


### ⚙️ Workflow 2: Autonomous .NET 10 Dev, QA & Git Delivery

This workflow automates C# code generation, xUnit test authoring, branch creation, file commits, and Pull Request creation whenever a developer moves a Jira Story to **In Progress**.

---

#### 📊 Workflow 2 Execution Diagram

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

#### 🪜 Step-by-Step Node Execution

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

* **.NET 10 SDK** or later (`dotnet --version` output `10.0.x`)
* **n8n** (Self-hosted via Docker with .NET 10 SDK or n8n Cloud connected to a build runner)
* **Jira Cloud** account with API Token and Webhook permissions (`issue_updated`)
* **GitHub** Personal Access Token (PAT) with `repo` and `workflow` scopes
* **LLM API Credentials** Google Gemini API Key and Gmail OAuth2 Credentials (for sendAndWait)

### Clone and verify the .NET 10 solution

```bash
git clone https://github.com/thakwanigovindsdlc/agentic-sdlc-poc.git
cd agentic-sdlc-poc
dotnet test agentic-sdlc-poc.slnx --configuration Release
```

### Import and configure n8n workflows

1. Import the sanitized workflow JSON files from `/workflows` into n8n (**Workflows > Import from File**):
   - 📋 **Phase 1 — Specification & Governance**: `workflows/01-spec-and-jira-creation.json`
   - ⚙️ **Phase 2 — Autonomous Dev, QA & Git Delivery**: `workflows/02-dotnet-dev-qa-git-agents.json`

2. Reconnect your credentials (**Google Gemini**, **Gmail**, **Jira Cloud**, **GitHub**) and replace the following configuration placeholders:

#### Shared Placeholders (Workflows 1 & 2)
* **`<YOUR_GEMINI_CREDENTIAL_ID>`**: Google Gemini Chat Model nodes (WF 1 & 2) — Replace with your Gemini API credential ID.
* **`<YOUR_JIRA_CREDENTIAL_ID>`**: Jira nodes / triggers — Replace with your Jira Cloud credential ID.
* **`<YOUR_N8N_INSTANCE_ID>`**: Workflow `meta` block — Auto-populated upon import.

#### Workflow 1 Placeholders (`1 - PO Agent`)
* **Jira & Approval Settings**: Replace `<YOUR_APPROVER_EMAIL>` (sign-off email), `<YOUR_GMAIL_CREDENTIAL_ID>` (Gmail OAuth2), `<YOUR_JIRA_PROJECT_ID>` / `<YOUR_JIRA_PROJECT_KEY>` (project details), `<YOUR_STORY_ISSUE_TYPE_ID>` (issue type), `<YOUR_JIRA_ASSIGNEE_ID>` / `<YOUR_JIRA_ASSIGNEE_NAME>` (assignee), and `<YOUR_SPRINT_CUSTOM_FIELD_ID>` (Sprint field) in the respective node parameters.
* **Webhooks**: `<YOUR_FORM_WEBHOOK_ID>` and `<YOUR_GMAIL_WEBHOOK_ID>` are regenerated automatically by n8n upon saving or activating.

#### Workflow 2 Placeholders (`2 - Dev & QA Agents`)
* **GitHub & Project Settings**: Replace `<YOUR_GITHUB_CREDENTIAL_ID>` (PAT credential ID), `<YOUR_GITHUB_USERNAME>` (user/org), and `<YOUR_REPO_NAME>` in GitHub nodes.
* **Code Paths & Namespaces**: Configure `<YOUR_PROJECT_FOLDER>`, `<YOUR_PROJECT_NAMESPACE>`, `<YOUR_TEST_PROJECT_FOLDER>`, and `<YOUR_TEST_PROJECT_NAMESPACE>` inside the AI Developer & QA agent system prompts.

### Run the workflow

1. Trigger or upload a `.feature` file in **Phase 1**.
2. Review the API contract via email and click **Approve** to generate the Jira Story.
3. Move the Jira Story to **In Progress** to trigger **Phase 2**.
4. Verify the passing `dotnet build`/`dotnet test` execution and the pushed `feature/PROJ-*` branch on GitHub.

## Technologies

* **ASP.NET Core 10** (Web API, C# 14)
* **xUnit** (Automated Unit Testing)
* **n8n** (Multi-Agent Workflow & Orchestration)
* **Jira Cloud REST API** (Backlog & Lifecycle Webhooks)
* **GitHub & GitHub Actions** (Source Control & CI Pipeline)
* **Google Gemini** (LLM Providers)
* **Gmail (sendAndWait)** (Approval Notifications)

## Repository structure

```text
├── .github/workflows/          # GitHub Actions CI pipeline (dotnet build & test)
├── agentic-sdlc-poc/           # .NET 10 Web API project
├── agentic-sdlc-test-poc/      # .NET 10 xUnit test project
├── prompts/                    # System prompts & JSON schemas (PO, Dev, QA agents)
├── workflows/                  # Exported n8n workflow JSONs (Workflow 1 & Workflow 2)
├── agentic-sdlc-poc.slnx       # Visual Studio 2026 / .NET 10 solution file
├── products-controller.feature # Sample Gherkin BDD specification
└── README.md
```

## Architectural decisions

- **Human-in-the-Loop Governance:** Requires explicit stakeholder approval via Gmail (`sendAndWait`) before any AI-generated User Story is created in Jira.
- **Event-Driven Jira Handshake:** Autonomous development agents remain idle until a developer transitions a Jira Story to **In Progress**, preventing premature code generation.
- **Pull Request & CI Quality Gate:** Agents commit generated `.NET 10` controllers and `xUnit` tests to isolated `feature/*` branches and open a Pull Request, automatically triggering GitHub Actions (`dotnet build` and `dotnet test`) before any code merges to `main`.

## 🧠 Core AI & Agentic Fundamentals

Before diving into the n8n workflows, here is a quick primer on the core concepts powering this prototype—and how they work together inside the SDLC pipeline:

* **Artificial Intelligence (AI):** The broad discipline of building systems capable of performing tasks that typically require human intelligence, such as understanding requirements, reasoning through edge cases, and writing software. *(Reference: [Google Cloud — What is Artificial Intelligence?](https://google.com))*
* **Large Language Model (LLM) & Foundation Models:** Deep-learning models (such as GPT-4o, Claude, or Gemini) trained on vast amounts of text and code. In this POC, the **Model** acts as the reasoning engine that translates Gherkin scenarios into technical specs and writes C#/.NET 10 code. *(Reference: [Cloudflare — What is an LLM?](https://cloudflare.com))*
* **System Prompts & Persona:** Role-specific instructions given to an LLM to constrain its behavior and output format—for example, instructing one model call to act strictly as a *Senior .NET Architect* and another as an *xUnit QA Engineer*. *(Reference: [OpenAI — Prompt Engineering Guide](https://openai.com))*
* **Tool Use (Function Calling):** The ability for an LLM to interact with external systems rather than just returning text. In this workflow, agents use tools to create **Jira** issues, execute `dotnet build` and `dotnet test` commands, and push branches to **GitHub**. *(Reference: [OpenAI — Function Calling & Tool Use](https://developers.openai.com/api/docs/guides/function-calling))*
* **AI Agent:** An autonomous unit that combines an **LLM (brain)**, a **System Prompt (role)**, **Memory/Context**, and **Tools (hands)** to accomplish a specific goal—such as our **Spec Agent**, **Dev Agent**, **QA Agent**, and **Git Agent**. *(Reference: [n8n Docs — What Agents Do](https://docs.n8n.io/build/integrate-ai/understand-ai-components/what-agents-do))*
* **Agentic Workflow (Orchestration):** A structured pipeline (powered by **n8n**) where multiple specialized AI agents collaborate in sequence, passing validated outputs from one step to the next while enforcing deterministic rules. *(Reference: [Anthropic — Building Effective AI Agents](https://www.anthropic.com/research/building-effective-agents))*
* **Human-in-the-Loop (HITL):** Deliberate governance checkpoints where automated execution pauses for human judgment—such as requiring stakeholder **email approval** before a Jira Story is created or waiting for a developer to move a ticket to **`In Progress`**. *(Reference: [n8n Docs — Human-in-the-Loop / Wait Node](https://n8n.io))*


## Learn more & support

* 📖 [n8n AI Agent Workflows](https://n8n.io)
* 📖 [.NET 10 Web API](https://microsoft.com)

For enhancements or issues, please raise an issue in the repository.

## License

This project is licensed under the [MIT License](./LICENSE).
