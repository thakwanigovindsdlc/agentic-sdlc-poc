# agentic-sdlc-poc
Agentic SDLC
# Agentic AI SDLC Automation for .NET 8 Web API (with n8n)

An end-to-end **Agentic AI Software Development Lifecycle (SDLC)** prototype built on **n8n** targeting **.NET 8 Web API** projects. This system orchestrates specialized AI agents to transform Gherkin `.feature` files into approved Jira stories, generate C# application code and xUnit tests, verify `dotnet build` and `dotnet test` execution, and push tested feature branches for GitHub Actions CI.

---

## Architecture & Workflow Overview

The pipeline is divided into two event-driven phases separated by human-in-the-loop checkpoints:

```text
[Gherkin .feature] ──▶ [Spec Agent] ──▶ [Email Approval Gate]
                                               │ (Approved)
                                               ▼
[Dev Moves to "In Progress"] ◀── [Jira Story Created]
       │
       ▼
  [Dev Agent] ──▶ Generates .NET 8 Controllers, Services & DTOs
       │
       ▼
  [QA Agent]  ──▶ Generates xUnit Tests & Runs `dotnet test`
       │ (Build & Tests Green ✅)
       ▼
  [Git Agent] ──▶ Creates Feature Branch ──▶ Pushes Code ──▶ Triggers GitHub Actions CI
```

### Phase 1: Requirement Analysis & Governance
1. **Gherkin Ingestion:** Accepts `.feature` files or raw Gherkin scenarios (`Given/When/Then`).
2. **Specification Generation:** An AI agent expands the Gherkin acceptance criteria into detailed functional and API specifications (endpoints, request/response contracts, status codes, and edge cases).
3. **Human-in-the-Loop Approval:** Dispatches an approval email containing the generated specifications. The n8n workflow pauses execution (`Wait` / Webhook approval node) until explicit sign-off is received.
4. **Backlog Creation:** Upon approval, automatically creates a structured **Jira Story** populated with the approved API specifications and original Gherkin criteria.

### Phase 2: Autonomous .NET 8 Development, Verification & Delivery
5. **Jira Status Trigger:** Listens via webhook for a developer transitioning the Jira Story to **`In Progress`**.
6. **Dev Agent (Code Generation):** Reads the Jira ticket context and generates clean, idiomatic C# code for **.NET 8 Web API** (Controllers/Minimal APIs, Services, Interfaces, and DTOs).
7. **QA Agent (xUnit Generation & Test Runner):** Analyzes the generated C# code and acceptance criteria to write **xUnit** unit tests (with Moq/NSubstitute), then runs `dotnet build` and `dotnet test` in a sandboxed execution environment.
8. **Quality Gate:** Evaluates the CLI exit code and test runner output. Execution only proceeds if the solution compiles cleanly and all unit tests pass (**Green**).
9. **Git Agent (SCM & CI):** Creates a new feature branch (e.g., `feature/PROJ-123-endpoint-name`), commits and pushes the `.cs` implementation and test files to GitHub, and triggers the `.NET` GitHub Actions CI workflow.

---

## Tech Stack & Integrations

* **Orchestration:** [n8n](https://n8n.io) (Workflow & AI Agent Nodes)
* **Target Application Stack:** .NET 8 Web API (C# 12), xUnit
* **AI / LLM:** Configurable LLM provider (e.g., OpenAI / Azure OpenAI / GitHub Models)
* **Project Management:** Jira Cloud (Webhooks & REST API)
* **Source Control & CI:** GitHub (REST API / Git CLI & GitHub Actions)
* **Notifications:** SMTP / Gmail / Outlook Email Nodes

---

## Prerequisites

Before importing and running the workflows, ensure you have:
* An active **n8n** instance (Self-hosted via Docker with the **.NET 8 SDK** installed in the runner environment, or n8n Cloud connected to a self-hosted build runner).
* **LLM API Credentials** configured in n8n.
* **Jira API Token** and a configured Webhook listening for `issue_updated` events.
* **GitHub Personal Access Token (PAT)** with `repo` and `workflow` scopes.
* **Email / SMTP Credentials** for the human approval step.

---

## Setup & Installation

1. **Clone the Repository**
   ```bash
   git clone https://github.com<your-username>/<your-repo-name>.git
   cd <your-repo-name>
   ```

2. **Verify Local .NET 8 Environment**
   Ensure the environment executing the QA Agent's test runner has the .NET 8 SDK available:
   ```bash
   dotnet --version # Should output 8.0.x
   dotnet test ./src/YourSolution.sln
   ```

3. **Import Workflows into n8n**
   * Open your n8n dashboard and navigate to **Workflows > Import from File**.
   * Import `workflows/01-spec-and-jira-creation.json` and `workflows/02-dotnet-dev-qa-git-agents.json` *(update filenames to match your repo)*.

4. **Configure Credentials & Environment Variables**
   * Map your Jira, GitHub, Email, and LLM credentials inside the respective n8n nodes.
   * Update repository owner, repo name, base branch (`main`/`develop`), `.sln` path, and Jira project keys in the workflow configuration nodes.

5. **Activate Webhooks**
   * Copy the production webhook URL from the Phase 2 Jira Trigger node and register it in **Jira Settings > System > WebHooks** filtered to your target project.

---

## Repository Structure

```text
├── .github/
│   └── workflows/
│       └── dotnet-ci.yml           # GitHub Actions CI pipeline (`dotnet build` & `dotnet test`)
├── src/
│   ├── YourProject.Api/            # Target .NET 8 Web API project
│   └── YourProject.UnitTests/      # Target xUnit test project
├── workflows/                      # Exported n8n workflow JSON files
├── examples/                       # Sample .feature Gherkin files for testing
├── prompts/                        # System prompts for Spec, .NET Dev, and xUnit QA agents
└── README.md
```

---

## Future Enhancements

* **Self-Healing Retry Loop:** Route `dotnet build` compiler errors or failing `dotnet test` stack traces back to the Dev Agent for automated fixes (up to $N$ retries) before failing the pipeline.
* **Architecture Guardrails:** Add **NetArchTest** rules into the QA Agent verification step to automatically enforce Clean Architecture and SOLID boundaries on AI-generated C# classes before pushing code.
* **Automated Pull Request Creation:** Extend the Git Agent to open a PR against `main` with `dotnet test` coverage reports attached to the Jira ticket.
