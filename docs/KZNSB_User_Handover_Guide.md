# KZNSB System User Handover Guide

Last updated: 20 May 2026

This guide explains how KwaZulu-Natal Society for the Blind users are expected to use the system for client registration, assistance visits, services, cases, referrals, achievements, and reporting.

## 1. System Purpose

The system is used to keep one shared operational record of:

- clients or people assisted by the organization;
- staff users who work in the system;
- visits or assistance sessions provided to clients;
- services available from the organization or external providers;
- cases that represent the client's journey for a need or support plan;
- internal referrals between staff members;
- external transfers or service referrals to another service/provider;
- achievements and outcomes recorded for clients;
- reports by user, service, location, period, and case activity.

The recommended operating model is:

1. Search for the client first.
2. Register the client only if they do not already exist.
3. Record every walk-in or assistance session as a visit.
4. Let the visit open, reuse, or reopen the client's single case journey.
5. Continue all internal work, notes, referrals, services, and achievements on the same case.
6. Close the case only when the current work is complete; if the client returns later, the same case is reopened.

## 2. User Roles

The menus available to a user depend on their role.

| Role | Main purpose |
| --- | --- |
| Admin User | Organization setup, users, services, cases, and organization-wide reports. |
| KZNSB Staff Member | Employee access for client intake, visits, cases, referrals, notes, assessments, reports, and supervisor-style operational work. |

Technical note: the system may still store the staff role internally as `SocialWorker`, but the frontend should present this user type as **KZNSB Staff Member**.

## 3. Logging In and Navigation

After logging in, users work from the left-hand menu.

Key menu areas:

- Organization Dashboard: summary of organization activity.
- Clients: search, view, add, and edit clients/people.
- Assist Client: record a walk-in or assistance visit.
- Services: manage service types, categories, services, and service referrals.
- Cases: view and manage client cases, internal referrals, and assignments.
- Users: create and manage staff accounts.
- Reports: dashboard, case, service, visit, and performance reports.

## 4. Dashboard Views

The Organization Dashboard changes based on the logged-in user's role.

### 4.1 Organization Admin Dashboard

Admin users see an organization-wide operations dashboard. It is intended for management oversight and reporting.

The dashboard shows:

- total registered clients;
- active and closed cases;
- visits recorded;
- active services;
- shared/collaborative cases;
- open and completed internal referrals;
- open and completed external transfers/service referrals;
- achievements recorded;
- assessments completed;
- optional approvals, where notes/documents were deliberately marked for review;
- overdue activities;
- case trend by month;
- staff workload snapshot.

Use this dashboard to answer:

- How much work is happening in the organization?
- Which work is still open?
- Which referrals or follow-ups need attention?
- Which staff members have active workload?
- Are services, cases, visits, and achievements being captured consistently?

### 4.2 KZNSB Staff Member Dashboard

KZNSB Staff Members see a personal work dashboard. It is intended for daily work.

The dashboard shows information relevant to the logged-in user, such as:

- their active cases;
- visits they recorded;
- internal referrals assigned to them;
- achievements they recorded;
- overdue follow-ups or activities;
- external referrals linked to their work where applicable.

The quick actions are also role-friendly, such as:

- Assist Client;
- My Cases;
- My Internal Referrals;
- Create Case;
- Create Referral;
- My Reports.

Users should start from this dashboard each day to see what requires their attention.

## 5. Adding and Managing Users

Use this when a staff member needs access to the system.

Steps:

1. Go to Users > Create User.
2. Capture first name, last name, email address, optional ID number, date of birth, and gender.
3. Choose the correct role.
4. Assign the user to the correct organization where required.
5. Use the generated password or enter a compliant password.
6. Save the user and share login details through the agreed secure process.

Good practice:

- Do not give every user admin rights.
- KZNSB employees who assist clients should use the KZNSB Staff Member role, not administrator access.
- Deactivate users who leave the organization instead of reusing their account.

## 6. Adding and Managing Clients/People

Clients are managed under Clients.

Before creating a new client:

1. Go to Clients > All Clients.
2. Search by name, ID number, phone, or email.
3. Open the existing client if found.
4. Create a new client only if there is no matching record.

To add a client:

1. Go to Clients > Add New Client.
2. Capture personal information such as name, surname, ID number, date of birth, gender, and race where available.
3. Capture contact information such as phone and email.
4. Capture address information, especially district and municipality for reporting.
5. Capture emergency contact information where available.
6. Capture disability profile details.
7. Capture consent/data sharing information where applicable.
8. Save the client.

Important data quality rules:

- Avoid duplicate clients by searching first.
- ID number and municipality are important for reliable reporting.
- Keep phone numbers and addresses updated when the client returns.

## 7. Assisting a Client / Visits

The visit flow is the preferred entry point when a client walks in or is assisted by staff.

Use Assist Client > Assist Client.

The wizard has four main steps:

1. Client selection: search for an existing client or create a new basic client record.
2. Service selection: choose the service type and visit date.
3. Assessment/action details: capture notes, results, next action, referral notes, and follow-up date.
4. Review and submit.

When submitted, the system:

- creates a person if a new client was entered;
- finds the client's case if one exists;
- reopens the existing case if it was closed;
- creates a new case only if the client has never had a case;
- creates a visit record;
- can create a service referral based on the selected service type;
- adds the current staff member as a participant on the case.
- records case timeline activity for the visit and any service/referral created.

Use visits for every actual assistance interaction, even when the client already has a case. This keeps service history and reporting accurate.

## 8. Services

Services describe what the organization or another provider can offer.

Service setup is usually done by an Admin User. KZNSB Staff Members can view services and create referrals as part of client work.

Service-related areas:

- Service Types: broad type of assistance, such as mobility, counselling, education, assistive devices.
- Service Categories: grouping under service types.
- Services: specific services available from a provider organization.
- Service Referrals: referral or external transfer records linked to services.

To create a service:

1. Go to Services > Create Service.
2. Enter service name and description.
3. Select service type and category.
4. Select provider organization.
5. Add contact details, province, district, and location.
6. Add cost, capacity, duration, eligibility, and whether referral/assessment is required.
7. Mark the service active.
8. Save.

Good practice:

- Keep inactive services disabled so users do not refer clients to unavailable support.
- Use capacity fields to help reporting show whether a service is available, waiting, or full.

## 9. Cases

A case is the single working journey for a client. It connects visits, staff actions, internal referrals, external transfers, achievements, notes, documents, assessments, services provided, and closure/reopen history.

Example:

A client walks in and is assisted by a social worker. The social worker records a visit. The system creates, reuses, or reopens the client's case. The social worker records what was done, then refers the case internally to a staff member responsible for assistive devices. That staff member receives the referral, records their own action, completes the referral, and the work remains visible on the same case timeline.

### 9.1 When to Create a Case

Recommended approach:

- Prefer using Assist Client because it automatically creates, reuses, or reopens the client's case.
- Create a case manually only when a case must be opened before a visit is recorded or when an admin needs to set up a case directly.
- The system should not create multiple cases for the same client. If a case already exists, manual case creation continues that case instead.

Manual case creation:

1. Go to Cases > Create Case.
2. Search and select the client.
3. Enter case title, status, priority, description, summary, goals, and internal notes.
4. Choose primary and optional secondary worker.
5. Save.

### 9.2 When to Continue the Same Case

Continue the same case when:

- the client returns for help;
- another staff member helps the client;
- the client is referred internally;
- one or more services are added for the client;
- an external service referral/transfer is created;
- follow-up or achievements are recorded.

### 9.3 When to Close a Case

Close a case when:

- the reason for opening the case has been resolved or completed;
- all internal referrals are completed or cancelled;
- all external transfers/service referrals are completed, cancelled, or no longer required;
- required achievements/outcomes have been recorded;
- closure reason and outcome are captured.

Do not close a case while another staff member still has active work to complete on it. Closing does not end the client's record permanently; it marks the journey complete until the client needs help again.

### 9.4 Reopening a Closed Case

If a client with a closed case returns for assistance, the system reopens the same case. This keeps the client's full support history, services, referrals, notes, and achievements in one place.

Users can also reopen a closed case manually from the case detail screen when they need to continue work.

Do not create a new case just because the client returns later, receives another service, or is referred to another internal staff member. That should remain on the same case.

### 9.5 Case Timeline and Logs

The case timeline records important work done on the case, including:

- case opened, reused, reopened, updated, and closed;
- visits recorded through Assist Client;
- services recorded from visits;
- service referrals and external transfers created, updated, completed, or cancelled;
- internal referrals created, updated, and completed;
- manual case actions and achievements.

Audit logs also record system-level changes for traceability and reporting.

## 10. Working Inside a Case

Open a case from Cases or from the visit completion screen.

Main case areas:

- Overview: core case details, worker, dates, goals, description, and progress.
- Record Assistance: capture what the staff member did on the case.
- Record Achievement: capture client progress or milestone.
- Refer Internally: send the case to another user inside the organization.
- External Transfer: create a service referral to an external service/provider.
- Case Team: shows staff participants on the case.
- Internal Referrals: shows internal referral status and allows start/complete actions.
- Referrals tab: shows service referrals/external transfers linked to the case.
- Notes tab: shows case note summaries.
- Documents tab: shows case document summaries.
- Assessments tab: shows assessment summaries.
- Timeline: shows visits, actions, achievements, referrals, and notes in date order.

### 10.1 Recording Assistance

Use this when a staff member has done work on the case.

Steps:

1. Open the case.
2. In Record Assistance, enter what was done.
3. Add the details, advice, action, service, or outcome.
4. Save Action.

This records a case activity and supports reporting by user and case.

### 10.2 Recording Achievements

Use this when the client reaches a milestone.

Examples:

- Mobility training completed.
- Assistive device issued.
- Client successfully referred to another service.
- Client attended follow-up appointment.

Steps:

1. Open the case.
2. In Record Achievement, enter the achievement title.
3. Add description and optional outcome/evidence.
4. Save Achievement.

Achievements appear in the case timeline and reporting.

### 10.3 Internal Referrals

Use internal referrals when another staff member in the organization must assist on the same client case.

Steps to refer internally:

1. Open the case.
2. Choose the staff member.
3. Enter the service area, such as Assistive devices.
4. Enter clear instructions.
5. Add a due date if needed.
6. Send Referral.

The assigned user can:

- see the referral under Cases > My Internal Referrals;
- open the case;
- start the referral;
- add completion notes;
- complete the referral.

When completed, the referral is recorded on the case timeline.

### 10.4 External Transfers / Service Referrals

Use external transfer when the client must be referred to another service/provider.

Steps:

1. Open the case.
2. Choose the external service.
3. Confirm the receiving organization shown by the system.
4. Add the transfer reason.
5. Set priority and urgency.
6. Add a follow-up date where needed.
7. Create External Transfer.

External transfers are stored as service referrals and reported under service/referral reporting.

## 11. Case Notes, Documents, and Assessments

### 11.1 Case Notes

The backend supports case notes with:

- title and content;
- note type and priority;
- confidentiality flag;
- tags;
- follow-up date and follow-up completion;
- assigned user;
- optional approval/rejection flow;
- comments and replies.

Current user-facing status:

- The case detail screen displays note summaries if notes exist.
- Users can create and edit notes from the case.
- Users can open a note detail page, read full content, add comments, approve/reject notes where approval was deliberately requested, and complete follow-ups.
- The API and Angular service for notes are wired into frontend routes.

Operational recommendation:

- Use Record Assistance for quick action/outcome logging.
- Use Case Notes when a fuller note, follow-up, approval, or comment trail is needed.
- Do not mark notes as requiring approval unless the organization specifically wants another user to review them. Approval is optional and should be reported on, not forced for every note.

### 11.2 Documents

The backend has case document endpoints for searching, uploading, downloading, approving, rejecting, and expiry tracking.

Current user-facing status:

- The case detail screen can display document summaries if documents exist.
- Users can upload a case document through the document upload route.
- Download and delete buttons on the case detail screen call the document API.

Documents are usable for upload, download, delete, and case display. Approval/rejection endpoints exist for documents deliberately marked for review, but a dedicated approval queue is still a future refinement.

### 11.3 Assessments

The backend has assessment services and reporting support.

Current user-facing status:

- The case detail screen can display assessment summaries if assessments exist.
- Users can create a basic assessment from a case.
- The assessments API is exposed and registered.

Assessments are usable for basic scheduling from a case. Full assessment scoring/templates remain a future refinement.

## 12. Reporting

Reports are available under Reports.

Main report areas:

- Reports Dashboard: high-level totals and quick links.
- Case Reports: case status, closed/open cases, shared cases, internal referrals, achievements, and external transfer counts.
- Service Reports: services, service referrals, utilization, availability, and transfer activity.
- Visit Reports: assistance history over time.
- Performance Reports: user workload, user activity, actions, visits, and service delivery metrics.
- Location Reports: client counts by province, district, and municipality.

Admin users can filter reporting by user where available. This helps answer:

- Which users assisted clients during a period?
- Which services were provided by a specific user?
- Which clients were assisted?
- Which cases were collaborative?
- Which internal and external referrals are open or completed?
- Which achievements were recorded?

For best reports:

- always record visits for walk-ins;
- record actions when staff work on cases;
- complete internal referrals with completion notes;
- create services and referrals consistently;
- close cases only with closure reason and outcome.

## 13. Recommended Daily Workflow

### KZNSB Staff Member / Intake

1. Search for the client.
2. If the client does not exist, register them or use the new-client option in Assist Client.
3. Record the visit through Assist Client.
4. Open the case created or reused by the visit.
5. Record what was done under Record Assistance.
6. Refer internally if another staff member must help.
7. Record achievements or outcomes as the client progresses.
8. Close the case once the journey is complete.

### Staff Receiving an Internal Referral

1. Go to Cases > My Internal Referrals.
2. Open the referral/case.
3. Start the referral.
4. Do the required work.
5. Record assistance or achievement where relevant.
6. Add completion notes.
7. Complete the referral.

### Admin User

1. Create and maintain user accounts.
2. Keep service types, categories, and services updated.
3. Review cases, assignments, and internal referrals.
4. Check reports by user, service, location, and period.
5. Follow up on open referrals and overdue activity.
6. Ensure cases are closed with proper outcomes.

## 14. Current Case Functionality Audit

The following case functionality is available:

- create cases manually;
- create/reuse cases automatically from visits;
- search/select clients on case creation;
- remove a selected client before saving a case;
- assign primary and secondary workers during case creation;
- record assistance/action on a case;
- record achievements on a case;
- create internal referrals to staff members;
- notify assigned internal users;
- start and complete internal referrals;
- create external transfers/service referrals from a case;
- show case team/participants;
- show visits, actions, achievements, internal referrals, service referrals, and notes on the timeline;
- close cases with reason and outcome;
- reopen closed cases with a reason;
- change status and priority from the case detail modal;
- assign/reassign primary and secondary workers from the case detail modal;
- upload, download, and delete case documents;
- create, edit, view, optionally approve/reject, comment on, and complete follow-ups for case notes;
- create basic assessments from the case;
- edit existing cases from the case detail screen;
- export a case as a JSON file;
- report on cases, visits, actions, achievements, internal referrals, and external transfers.

The following case functionality still needs follow-up:

- A dedicated document approval queue is not yet exposed in the frontend.
- Assessment scoring/templates are not yet exposed in the frontend.
- Case delete is still not supported by the API.
- Frontend role checks are now stricter on the case detail screen, but full backend authorization rules should still be reviewed before production.

## 15. Handover Checklist

Before handover, confirm:

- Admin users can create and edit staff users.
- Staff can search for existing clients before creating a new client.
- Staff can register a client with required fields.
- Staff can record an assistance visit.
- A visit creates or reuses an active case.
- Staff can record case assistance/actions.
- Staff can create and complete internal referrals.
- Staff can create external transfers/service referrals.
- Achievements appear in case timeline and reports.
- Reports show data by user, service, location, and period.
- Case closure records a reason and outcome.
- Remaining enhancements, especially document approval queues, assessment scoring/templates, case delete support, and backend authorization review, are formally listed as post-handover refinements.
