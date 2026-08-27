# Ollama Document Summarizer (.NET 10)

A high-performance, enterprise-structured ASP.NET Core Web API that extracts text from multiple document formats and leverages local/cloud LLMs via Ollama to generate concise summaries. 

This project serves as a proof-of-concept for AI integration, robust HTTP client management, and binary file parsing in a modern .NET environment.

## 🚀 Features

* **Multi-Format Document Parsing:** Automatically detects and extracts plain text from multiple file types.
  * `.pdf` (using `UglyToad.PdfPig` for spatial reading-order extraction)
  * `.docx` (using Microsoft's `DocumentFormat.OpenXml` SDK)
  * `.txt` (using native asynchronous `StreamReader`)
* **Enterprise AI Integration:** Connects to local/cloud LLMs (e.g., `gemma4:31b-cloud`) via the Ollama REST API.
* **Resilient HTTP Architecture:** Utilizes typed clients via `IHttpClientFactory` to prevent socket exhaustion and manage connection pooling.
* **Strongly Typed DTOs:** Ensures strict JSON serialization/deserialization contracts between the .NET backend and the Ollama API using `[JsonPropertyName]`.
* **Clean Dependency Injection:** Fully decoupled architecture using interfaces (`ISummarizer`) mapped to concrete services (`SummarizerService`).

## 🛠️ Tech Stack

* **Framework:** .NET 10 / ASP.NET Core
* **API Documentation:** Scalar / OpenAPI
* **Document Parsing:** `DocumentFormat.OpenXml`, `UglyToad.PdfPig`
* **AI Runtime:** Ollama

## ⚙️ Prerequisites

* [.NET 10 SDK](https://dotnet.microsoft.com/)
* [Ollama](https://ollama.com/) installed and running locally.
* Your preferred LLM pulled via Ollama (e.g., `ollama run gemma4:31b-cloud`).

## 🚦 Getting Started

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/YOUR_GITHUB_USERNAME/ollama-document-summarizer-dotnet.git](https://github.com/YOUR_GITHUB_USERNAME/ollama-document-summarizer-dotnet.git)
   cd ollama-document-summarizer-dotnet
