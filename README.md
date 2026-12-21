
# LocalStorage API

### Scalable File Management, Resumable Uploads & Adaptive Video Streaming

<p align="center">
  <b>A Robust File Management API Built with ASP.NET Core</b>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/ASP.NET%20Core-API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/C%23-Backend-239120?style=for-the-badge&logo=csharp&logoColor=white" />
  <img src="https://img.shields.io/badge/REST-API-005571?style=for-the-badge" />
  <img src="https://img.shields.io/badge/Video-Streaming-FF6B35?style=for-the-badge" />
</p>

---

## Overview

**LocalStorage API** is a file management and storage solution designed to handle large file transfers, unreliable network conditions, and efficient media delivery.

The system provides a comprehensive set of APIs for uploading, managing, downloading, and streaming files, with a particular focus on reliability, data integrity, and secure access.

Unlike traditional upload implementations, the system supports **chunked and resumable uploads**, allowing interrupted transfers to continue without restarting from the beginning.

It also introduces JWT-based temporary download links, role-based access control, and multi-quality video streaming with HTTP Range Requests support.

---

## Core Features

### 1. Advanced File Upload Management

- **Chunked Uploads:** Divide large files into smaller chunks for efficient transfer.
- **Resumable Uploads:** Resume interrupted upload sessions without retransmitting completed chunks.
- **Integrity Validation:** Verify uploaded chunk integrity before final file assembly.
- **Parallel Uploads:** Support uploading multiple files through coordinated upload sessions.
- **Master Upload Sessions:** Manage and track multiple file uploads under a single master session.
- **Upload Progress Tracking:** Retrieve individual session progress and monitor active uploads.

### 2. Secure File Access & Management

- **JWT-Based Temporary Links:** Generate expiring download URLs for controlled file access.
- **Role-Based Access Control (RBAC):** Apply permission-based policies to file operations.
- **Direct File Downloads:** Retrieve files through dedicated download endpoints.
- **Soft Delete:** Hide files without permanently removing their contents.
- **Hard Delete:** Permanently remove stored files.
- **Metadata Management:** Update file information and metadata.
- **File Information:** Retrieve detailed file information and optional access information.

### 3. Video Streaming & Processing

- **Multi-Quality Streaming:** Deliver video content using different available quality levels.
- **HTTP Range Requests:** Support partial content delivery for efficient video playback and seeking.
- **Video Metadata Extraction:** Retrieve information such as duration and codec.
- **Thumbnail Extraction:** Generate and retrieve video thumbnails.

---

## System Architecture

The application separates HTTP API responsibilities from file storage and processing operations.

### High-Level Architecture

```mermaid
flowchart TB
    Client["Client Applications"]

    subgraph API["ASP.NET Core API"]
        Upload["File Upload Controller"]
        Management["File Management Controller"]
    end

    subgraph Processing["File Processing Layer"]
        Session["Upload Session Management"]
        Chunk["Chunk Processing"]
        Integrity["Integrity Verification"]
        Merge["File Assembly"]
        Access["Access Control & JWT Links"]
        Video["Video Processing & Streaming"]
    end

    Storage[("File Storage")]

    Client --> Upload
    Client --> Management

    Upload --> Session
    Upload --> Chunk
    Chunk --> Integrity
    Integrity --> Merge
    Merge --> Storage

    Management --> Access
    Management --> Video
    Management --> Storage

    Video --> Storage
    Access --> Storage
```

---

## Chunked & Resumable Upload Workflow

One of the core engineering aspects of this project is its resumable upload mechanism.

Instead of transferring a complete file in a single request, the file is divided into smaller chunks and managed through an upload session.

```mermaid
sequenceDiagram
    autonumber
    participant Client
    participant API
    participant Session
    participant Storage

    Client->>API: Create Upload Session
    API->>Session: Initialize Session
    Session-->>Client: Session ID

    loop Upload Chunks
        Client->>API: Upload Chunk
        API->>Storage: Store Chunk
        Storage-->>API: Chunk Stored
        API-->>Client: Upload Confirmation
    end

    Client->>API: Verify Chunk Integrity
    API->>Storage: Validate Uploaded Chunks
    Storage-->>API: Integrity Result

    Client->>API: Merge Uploaded Chunks
    API->>Storage: Assemble Final File
    Storage-->>API: File Created

    API-->>Client: Upload Completed
```

### Why This Approach?

- Reduces the impact of network interruptions.
- Avoids restarting large file transfers.
- Enables upload progress tracking.
- Supports integrity validation before file assembly.
- Provides a foundation for parallel and bulk upload operations.

---

## Video Streaming Architecture

The video streaming implementation uses HTTP Range Requests to deliver partial content instead of requiring the entire video file to be downloaded before playback.

```mermaid
flowchart LR
    Client["Video Player"]
    API["Streaming API"]
    Range["HTTP Range Processing"]
    Quality["Quality Selection"]
    Storage[("Video Storage")]

    Client -->|"Range Request"| API
    API --> Range
    Range --> Quality
    Quality --> Storage
    Storage -->|"Requested Content"| Range
    Range -->|"206 Partial Content"| Client
```

This approach supports:

- Partial video delivery.
- Seeking within video content.
- Multi-quality streaming.
- More efficient network bandwidth utilization.
- Video metadata and thumbnail retrieval.

---

## API Reference

The following endpoints represent the main exposed API operations.

### File Upload API

Base Route: `/api/v1/FileUpload`

| Method | Endpoint | Description |
|---|---|---|
| POST | `/create-session` | Create a chunked upload session |
| POST | `/merge` | Merge uploaded chunks |
| POST | `/parallel-upload` | Upload multiple files in parallel |
| PATCH | `/update-session` | Update an upload session |
| POST | `/verify-integrity` | Verify uploaded chunk integrity |
| GET | `/active-sessions` | Retrieve active upload sessions |
| GET | `/session/{sessionId}` | Get session details |
| GET | `/progress/{sessionId}` | Track upload progress |

### File Management API

Base Route: `/api/v1/FileManagement`

| Method | Endpoint | Description |
|---|---|---|
| POST | `/upload` | Upload a single file |
| POST | `/bulk-upload` | Upload multiple files |
| POST | `/master-session` | Create a master upload session |
| POST | `/complete-master-session/{masterSessionId}` | Complete a master session |
| DELETE | `/hard-delete` | Permanently delete a file |
| DELETE | `/soft-delete` | Soft-delete a file |
| PUT | `/update` | Update file metadata or content |
| GET | `/download/{fileId}` | Download a file |
| GET | `/download-url/{fileId}` | Generate a temporary download URL |
| GET | `/info/{fileId}` | Retrieve file information |
| GET | `/exists/{fileId}` | Check file existence |
| GET | `/stream-video/{fileId}?quality=720p` | Stream video at a selected quality |
| GET | `/video-info/{fileId}` | Retrieve video metadata |
| GET | `/video-thumbnails/{videoFileId}` | Retrieve video thumbnails |

---

## Security & Access Control

The API incorporates several mechanisms to control access to stored files:

- JWT-based temporary download links with expiration.
- Role-based authorization policies.
- Controlled access to file management operations.
- Separate soft-delete and permanent-delete operations.
- File integrity verification during chunked uploads.

Temporary download links provide time-limited access without requiring the client to expose permanent storage paths.

---

## Technology & Engineering Concepts

| Area | Implementation |
|---|---|
| Backend Framework | ASP.NET Core |
| Language | C# |
| API Architecture | RESTful APIs |
| Authentication | JWT |
| Authorization | Role-Based Access Control |
| Upload Strategy | Chunked & Resumable Uploads |
| Parallel Processing | Parallel & Bulk Uploads |
| Data Integrity | Chunk Integrity Verification |
| Video Delivery | HTTP Range Requests |
| Media Processing | Video Metadata & Thumbnail Extraction |
| Storage | File-Based Storage |

---

## Project Structure

```text
LocalStorage/
│
├── Api/
│   ├── Controllers/
│   ├── Services/
│   ├── Configuration/
│   └── API Entry Point
│
├── FileStorage/
│   ├── Upload/
│   ├── Download/
│   ├── Streaming/
│   └── File Processing
│
├── Common/
│   ├── Models/
│   ├── DTOs/
│   ├── Helpers/
│   └── Shared Components
│
└── README.md
```

---

## Getting Started

### Prerequisites

- Windows, Linux, or macOS development environment.
- .NET SDK version compatible with the project.
- Visual Studio 2022 or Visual Studio Code.

### 1. Clone the Repository

```bash
git clone https://github.com/Otaka123/LocalStorage.git

cd LocalStorage
```

### 2. Open the Project

Open the solution in Visual Studio or navigate to the API project directory.

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Build the Application

```bash
dotnet build
```

### 5. Run the API

Run the ASP.NET Core API project from Visual Studio or use:

```bash
dotnet run --project <ApiProject.csproj>
```

Replace the placeholder with the actual API project file name.

---

## Engineering Highlights

This project demonstrates practical experience in:

- Designing file management systems for large-scale file transfers.
- Implementing resumable upload mechanisms and session lifecycle management.
- Handling chunk integrity verification and file reconstruction.
- Building parallel and bulk file upload workflows.
- Implementing JWT-based temporary access mechanisms.
- Designing role-based authorization policies.
- Delivering video content through HTTP Range Requests.
- Implementing media metadata extraction and thumbnail processing.
- Developing modular ASP.NET Core API components.

---

## Future Improvements

Potential areas for future development:

- Distributed storage support.
- Background processing for large file operations.
- Advanced upload concurrency management.
- Storage quotas and lifecycle policies.
- Enhanced observability and performance metrics.
- Automated integration and load testing.
- Cloud storage provider integration.

---

## Author

**Marwan Osama Ebrahim**

.NET Developer | ASP.NET Core | C# | Backend Engineering

- GitHub: [Otaka123](https://github.com/Otaka123)
- LinkedIn: [Marwan Osama Ebrahim](https://www.linkedin.com/in/marwan-osama-ebrahim/)

---

<p align="center">
  <b>Built with C# and ASP.NET Core</b>
  <br/>
  File Management • Resumable Transfers • Secure Access • Video Streaming
</p>
