# AI Jira Assistant

## Overview

AI Jira Assistant is an AI-powered automation platform built using ASP.NET Core, OpenAI, Jira Webhooks, and Jira REST APIs. The system automatically analyzes newly created Jira issues, classifies them, assigns priorities, generates fix recommendations, and updates Jira tickets in real time.

The goal of this project is to reduce manual triaging effort, improve issue resolution efficiency, and standardize ticket handling across development teams.

---

## Features

### Automated Issue Analysis

* Receives Jira issue data through webhooks
* Analyzes issue summary and description using OpenAI
* Identifies issue type (Bug, Feature, Task)

### Priority Classification

* Automatically determines issue priority
* Updates Jira issue priority based on AI analysis

### AI-Powered Fix Suggestions

* Generates suggested resolution steps
* Posts recommendations directly to Jira comments

### Jira Integration

* Real-time Jira webhook processing
* Automatic Jira comment creation
* Jira field updates using REST APIs

### Human-in-the-Loop Workflow

* Developers remain in control of implementation decisions
* AI provides recommendations while maintaining review and approval processes

---

## Architecture

Jira Issue Created
↓
Jira Webhook
↓
ASP.NET Core API
↓
OpenAI Analysis
↓
JSON Response Processing
↓
Jira Comment & Field Updates
↓
Developer Review

---

## Technology Stack

### Backend

* ASP.NET Core (.NET)

### AI

* OpenAI API
* GPT-4o-mini

### Project Management

* Jira Cloud
* Jira REST APIs
* Jira Automation Rules
* Jira Webhooks

### Development Tools

* Visual Studio 2022
* Git
* GitHub
* ngrok

---

## Project Workflow

1. User creates a Jira issue.
2. Jira Automation Rule triggers a webhook.
3. ASP.NET Core API receives issue details.
4. OpenAI analyzes the issue.
5. AI returns:

   * Issue Type
   * Priority
   * Suggested Fix
6. The application updates the Jira ticket.
7. AI-generated recommendations are posted as comments.

Example Output:

Type: BUG

Priority: HIGH

Suggested Fix:
Investigate API authentication logic and validate user permissions before processing requests.

---

## Future Enhancements

* AI-generated code suggestions
* Pull Request generation
* GitHub / Azure DevOps integration
* CI/CD integration
* Deployment confirmation workflow
* Automatic ticket closure after deployment verification
* Duplicate issue detection
* Intelligent developer assignment
* Analytics dashboard

---

## Business Value

* Reduces manual ticket triaging effort
* Improves developer productivity
* Standardizes issue prioritization
* Accelerates issue resolution
* Enhances workflow automation
* Supports AI adoption within development teams

---

## Repository Structure

Controllers/
Models/
Services/
Properties/

Program.cs

appsettings.json

README.md

---

## Security Notes

Sensitive configuration values such as OpenAI API keys and Jira API tokens are stored outside source control and are not included in this repository.

---

## Author

Atharva Utekar

Software Engineer | .NET Developer | AI Automation Enthusiast
