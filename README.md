# LocalStorage API — File Management System

A file management API built for large files and unreliable networks. Uploads are chunked and resumable with per-chunk integrity validation and session tracking, so an interrupted upload resumes instead of restarting. Downloads are served directly or through secure, expiring temporary links, and video is delivered with multi-quality streaming over HTTP range requests.

## Features

- **Chunked, resumable uploads** — create an upload session, send the file in parts, verify the integrity of the uploaded chunks, then merge them into the final file.
- **Parallel and bulk uploads** — upload multiple files at once, coordinated through master sessions for large batches.
- **Upload progress tracking** — query the progress of any active session, or list all active sessions.
- **Secure temporary download links** — JWT-based expiring links with role-based access control, alongside direct downloads.
- **Video streaming** — stream video at different qualities with HTTP **Range Requests** support, plus video metadata (duration, codec, …) and thumbnail extraction.
- **File management** — soft delete (hide) and hard delete (permanent), metadata/content updates, existence checks, and detailed file info with optional access information.

## API Overview

### Chunked Upload

| Method | Endpoint | Description |
| --- | --- | --- |
| POST | `/api/v1/FileUpload/create-session` | Create a chunked upload session |
| POST | `/api/v1/FileUpload/merge` | Merge all uploaded chunks into the final file |
| POST | `/api/v1/FileUpload/parallel-upload` | Upload multiple files in parallel |
| PATCH | `/api/v1/FileUpload/update-session` | Update a chunked upload session |
| POST | `/api/v1/FileUpload/verify-integrity` | Verify the integrity of uploaded chunks |
| GET | `/api/v1/FileUpload/active-sessions` | List all active upload sessions |
| GET | `/api/v1/FileUpload/session/{sessionId}` | Get details of a specific session |
| GET | `/api/v1/FileUpload/progress/{sessionId}` | Get upload progress for a session |

### File Management

| Method | Endpoint | Description |
| --- | --- | --- |
| POST | `/api/v1/FileManagement/upload` | Upload a single file (non-chunked) |
| POST | `/api/v1/FileManagement/bulk-upload` | Upload multiple files in one request |
| POST | `/api/v1/FileManagement/master-session` | Create a master session for multi-file uploads |
| POST | `/api/v1/FileManagement/complete-master-session/{masterSessionId}` | Complete a master session after uploads finish |
| DELETE | `/api/v1/FileManagement/hard-delete` | Permanently delete a file |
| DELETE | `/api/v1/FileManagement/soft-delete` | Soft-delete (hide) a file |
| PUT | `/api/v1/FileManagement/update` | Update file metadata or content |
| GET | `/api/v1/FileManagement/download/{fileId}` | Download a file directly |
| GET | `/api/v1/FileManagement/download-url/{fileId}` | Get a secure temporary download link |
| GET | `/api/v1/FileManagement/info/{fileId}?includeAccessInfo=true/false` | File details, with optional access info |
| GET | `/api/v1/FileManagement/exists/{fileId}` | Check whether a file exists |
| GET | `/api/v1/FileManagement/stream-video/{fileId}?quality=720p` | Stream video with Range Requests support |
| GET | `/api/v1/FileManagement/video-info/{fileId}` | Video metadata (duration, codec, …) |
| GET | `/api/v1/FileManagement/video-thumbnails/{videoFileId}` | Video thumbnails |

## Project Structure

- `Api` — the HTTP API layer exposing the endpoints above.
- `FileStorage` — file storage, chunk handling, and streaming logic.
- `Common` — shared code used across the solution.

## Author

**Marwan Osama** — Full-Stack .NET Developer
[LinkedIn](https://www.linkedin.com/in/marwan-osama-ebrahim/) · [GitHub](https://github.com/Otaka123)
