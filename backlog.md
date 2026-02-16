# Project Backlog & Future Features

This document tracks features and improvements planned for future development cycles.

## Future Ideas

- [ ] Role-based access and user authentication via Active Directory (login, Read-only vs. Editor permissions).
- [ ] Export Dashboard data to Excel/CSV *(button exists but currently a stub — needs actual export logic)*.
- [ ] Email notifications when a request is assigned or completed.
- [ ] Combine the landing page and dashboard into one page.
- [ ] Wrike + ticketing integration: when a request is submitted, auto-create a Wrike task and a ticket in an internal ticketing system. Generate a Word document stored in the DB and linked to the ticket.
- [ ] Separate database table for ECN documents and form data, linked to the ticketing system and Wrike.
- [ ] **Redline Analysis & Summary Generator**: When a submitter uploads redlined drawings with a request, automatically analyze the redline markups (using AI/computer vision) and generate a summary file listing all the changes called out. Designers can open this summary to quickly understand the scope of work before diving into the drawings.
  - Detect redline annotations (circles, arrows, text callouts, strikethroughs, clouds) from PDF or image attachments.
  - Produce a structured output (e.g., Word doc, PDF, or text file) with each redline item listed and described.
  - Save the summary alongside the request in the database and link it to the attachment.
  - Stretch: categorize redlines by type (dimension change, note addition, tolerance update, etc.).
  - **Note**: Not all redlines are red — one team member uses blue ink due to colorblindness. Detection must support multiple ink colors (red, blue, etc.), not just red.

## Completed

- [x] ~~Make it an executable file so it can run on any computer without Visual Studio.~~ *(Done — standalone single-file publish configured)*
- [x] ~~Integrate Wrike to create a task for each request.~~ *(Done — WrikeService.cs implemented with bearer token auth)*
- [x] ~~Robust Search Capability (Dashboard)~~ *(Done — search bar filters EWR/ECN/DEV by number, title, project, assigned to, prepared by, requested by in real-time)*
- [x] ~~Shared Database for Multi-User Deployment~~ *(Done — configurable connection string in appsettings.json, WAL mode, busy timeout, retry logic for concurrent access)*
- [x] ~~Auto-Identify Request Submitter~~ *(Done — `Environment.UserName` auto-populates Requested By on ECN/DEV forms; RequestedBy field stored in DB)*
- [x] ~~Attachment support~~ *(Done — file browse & path storage on ECN/DEV forms, AttachmentPath column in dashboard)*
- [x] ~~Back button on each form~~ *(Done — both EWR and ECN/DEV forms have a Back button)*
