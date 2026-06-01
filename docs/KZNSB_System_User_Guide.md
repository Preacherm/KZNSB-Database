# KZNSB System User Guide

Last updated: 23 May 2026

## Contents

1. About This Guide
2. System Purpose
3. Core Concepts and Definitions
4. Recommended Daily Operating Model
5. Access and Roles
6. Logging In and Navigation
7. Dashboard
8. Clients
9. Assist Client
10. Cases
11. Internal Referrals
12. Service Referrals and External Transfers
13. Case Notes
14. Documents
15. Assessments
16. Achievements and Outcomes
17. Closing and Reopening Cases
18. Services
19. Users
20. Organisations
21. Reports
22. Search, Filters, and Views
23. Printing and Exporting
24. Data Quality Rules
25. Privacy and POPIA Good Practice
26. Common Workflows
27. Troubleshooting
28. Administrator Checklist
29. Support Information to Include When Reporting an Issue
30. Glossary
31. Quick Reference

## 1. About This Guide

This guide explains how users should work in the KZN Blind system. It is written for staff, supervisors, administrators, and service coordinators who need a practical reference while using the system.

The guide covers:

- logging in and navigating the system;
- understanding user roles;
- registering and managing clients;
- recording assistance visits;
- creating and managing cases;
- using internal referrals between staff members;
- creating service referrals and external transfers;
- adding notes, documents, assessments, and outcomes;
- closing and reopening cases;
- using reports;
- administering users, services, and organisations.

## 2. System Purpose

The system is used by KZN Society for the Blind to keep one shared record of client support work. It helps staff track the full journey of a client from registration, daily assistance, case work, referrals, outcomes, and reporting.

The main goal is to make sure that:

- client information is captured once and reused safely;
- every assistance session is recorded;
- cases show all work done for a client;
- staff can refer work internally and complete it;
- service referrals and external transfers are visible;
- case notes, documents, assessments, and outcomes stay linked to the correct case;
- managers can see workload, referrals, services, visits, and performance through reports.

## 3. Core Concepts and Definitions

Before using the system, users should understand the main records and workflow terms. These concepts appear throughout the menus, dashboards, case screens, and reports.

### 3.1 Client

A client is a person who receives assistance or support from KZN Blind. Some technical screens, reports, or database fields may use the word "Person", but in everyday use this means the client.

A client record may include:

- name and surname;
- ID number;
- date of birth and age;
- gender;
- contact details;
- address and province;
- disability information;
- assigned worker;
- consent status;
- related cases, visits, referrals, documents, and assessments.

Create one client record per person. Always search first before registering a new client.

### 3.2 Visit or Assistance Session

A visit is a record of assistance provided to a client. It can be a walk-in visit, phone call, consultation, screening, assessment interaction, service session, or other client assistance event.

A visit usually records:

- the client assisted;
- the service provided;
- visit date;
- location;
- assessment notes;
- results;
- next action;
- follow-up date;
- staff member who captured the visit.

Visits help the organisation prove what assistance was provided and when.

### 3.3 Case

A case is an ongoing client journey for a specific need, support plan, problem, or service process. It is the main place where staff track work that continues beyond a single visit.

A case can contain:

- case title and description;
- client details;
- primary staff member;
- status and priority;
- internal referrals;
- service referrals and external transfers;
- case notes;
- documents;
- assessments;
- achievements and outcomes;
- timeline of actions;
- opened and closed dates.

Use a case when the client needs follow-up, coordination, referral, assessment, documents, or ongoing support. A case should tell the full story of what was done for the client.

### 3.4 Case Status

Case status shows whether a case is still active.

| Status | Meaning |
| --- | --- |
| Open | The case is active and work can continue. |
| Closed | The current case journey is complete. New work should not be added unless the case is reopened or automatically reopened by a new referral workflow. |

### 3.5 Case Priority

Priority indicates urgency and helps staff decide what needs attention first.

| Priority | Meaning |
| --- | --- |
| Low | Work is not urgent. |
| Medium | Normal priority. |
| High | Important work that should be handled soon. |
| Urgent | Time-sensitive work needing immediate attention. |

### 3.6 Primary Staff Member

The primary staff member is the main person responsible for a case. This user is accountable for monitoring progress, updating the case, following up referrals, and closing the case when work is complete.

### 3.7 Case Participant

A participant is another staff member involved in a case. A user may become involved through assignment, shared work, internal referral, or recorded actions. Participant involvement helps the user see cases they worked on, even when they are not the primary staff member.

### 3.8 Service

A service is a type of assistance that can be provided to a client or selected during a visit/referral. Services are managed in the Services module.

Examples of services may include:

- eye screening;
- assistive devices;
- mobility support;
- counselling or support work;
- assessment services;
- training;
- referral support;
- external provider services.

A service may include:

- service name;
- description;
- service type;
- category;
- provider organisation;
- contact person;
- location;
- cost;
- duration;
- capacity;
- waiting list;
- active/inactive status.

Only active services should be used for new visits and referrals.

### 3.9 Service Type

A service type groups similar services together. It helps users choose the correct service and helps reports group service activity.

Examples:

- Screening;
- Assistive Devices;
- Mobility Support;
- Assessment;
- Training;
- External Provider Support.

### 3.10 Service Category

A service category is another way of organising services for filtering and reporting. Categories help administrators keep the service catalogue structured.

### 3.11 Referral

A referral is a request for work, support, or service related to a case. The system uses two main referral types:

- internal referral;
- service referral.

Referrals must be completed, rejected, or cancelled when no longer active so that cases and reports stay accurate.

### 3.12 Internal Referral

An internal referral is a staff-to-staff referral inside the organisation. It is used when one staff member asks another staff member to assist on a case.

An internal referral usually includes:

- case;
- referring staff member;
- receiving staff member;
- service area or work area;
- instructions;
- due date;
- status;
- completion notes.

The receiving staff member can start and complete the referral. A case cannot be closed while it still has open internal referrals.

### 3.13 Service Referral

A service referral links a case/client to a service. It is used when the client needs a service from KZN Blind or another provider.

A service referral may include:

- case;
- client;
- selected service;
- referral reason;
- priority;
- urgency;
- expected service date;
- follow-up date;
- consent confirmation;
- status;
- outcome or completion notes.

### 3.14 External Transfer

An external transfer is a service referral to an outside provider or organisation. It is used when KZN Blind transfers or refers the client to another provider for further support.

External transfers require clear notes and client consent. They remain visible on the case and in service referral reports.

### 3.15 Referral Status

Referral status shows where a referral is in the workflow.

| Status | Meaning |
| --- | --- |
| Pending | The referral has been created but not completed. |
| Accepted | The referral has been accepted for action. |
| In Progress | Work has started. |
| On Waiting List | The client is waiting for the service. |
| Completed | The referral work is done. |
| Rejected | The referral was not accepted. |
| Cancelled | The referral is no longer needed or was created in error. |

### 3.16 Case Note

A case note is a written record linked to a case. Notes capture observations, decisions, actions taken, follow-up needs, or other important case information.

A note can optionally require approval. If approval is required, an authorised user can approve or reject it.

### 3.17 Document

A document is a file uploaded and linked to a case. Examples include forms, evidence, letters, assessment documents, consent records, or supporting files.

Documents should be uploaded only to the correct client and case.

### 3.18 Assessment

An assessment is a structured evaluation of a client. It can capture assessment type, assessor, scheduled date, findings, disability level, summary, outcome, and follow-up requirements.

Assessments help staff document professional evaluation and support reporting.

### 3.19 Achievement or Outcome

An achievement is a positive result or progress item recorded for a client. It helps show impact and completed work.

Examples:

- assistive device provided;
- referral completed;
- client linked to external provider;
- assessment completed;
- follow-up completed;
- support plan milestone achieved.

### 3.20 Timeline

The timeline is the chronological history of a case or client journey. It may show visits, notes, referrals, actions, assessments, documents, achievements, and status changes.

Use the timeline to understand what happened and when.

### 3.21 Notification

A notification alerts a user about something that needs attention, such as a new internal referral. Notifications appear in the header notification area.

### 3.22 Report

A report is a filtered view of system data. Reports help users and managers review activity, workload, service use, case progress, visits, performance, and location coverage.

### 3.23 Open Work

Open work means any item that still needs action. Examples include:

- open case;
- pending internal referral;
- active service referral;
- incomplete follow-up;
- pending approval;
- overdue activity.

Open work should be completed or cancelled before a case is closed.

### 3.24 Consent

Consent records whether the client has agreed to data sharing or referral activity. Consent is especially important for external transfers and information sharing with other providers.

Do not create external transfers or share client information without the required consent.

## 4. Recommended Daily Operating Model

Use this pattern consistently:

1. Search for the client first.
2. Register a new client only when no matching record exists.
3. Record every client interaction as an assistance visit.
4. Open a case when the client needs ongoing support.
5. Keep notes, documents, assessments, referrals, and outcomes on the same case.
6. Use internal referrals when another staff member must work on the case.
7. Complete or cancel all open referrals before closing a case.
8. Close the case only when the current journey is complete.
9. Reopen the case if the client returns with related work.

## 5. Access and Roles

Menus and actions depend on the user's role. If a user cannot see a menu or button, the most common reason is role access.

| Role | Main Access |
| --- | --- |
| Super Administrator | Full access across all organisations. Can manage organisations, users, services, cases, and reports. |
| Admin User | Organisation administration, users, services, case oversight, and organisation reports. |
| KZNSB Staff Member | Client assistance, visits, cases, referrals, notes, assessments, and reports related to their work. |
| Service Coordinator | Service setup, service referrals, and referral coordination. |
| Case Manager | Case coordination, activities, notes, and workflow management. |
| Assessor | Assessments, client viewing, case viewing, and assessment-related reporting. |
| Supervisor | Oversight, approvals, case supervision, workload review, and reports. |
| Viewer | Read-only access to permitted areas. |

Note: Some technical areas may still refer to KZNSB Staff Member as `SocialWorker`. In the user interface, this role should be understood as KZNSB Staff Member.

## 6. Logging In and Navigation

### 6.1 Login

1. Open the system URL in a browser.
2. Enter your email address and password.
3. Select Sign In.
4. After login, the system opens the dashboard that matches your role.

### 6.2 Main Navigation

The left sidebar is the main navigation area. Depending on your role, it may show:

- Organization Dashboard;
- Clients;
- Assist Client;
- Services;
- Cases;
- Users;
- Organizations;
- Reports;
- Quick Actions;
- Account.

### 6.3 Header

The top header contains:

- global search;
- theme/light mode controls;
- notifications;
- logged-in user profile initials.

### 6.4 Notifications

Notifications alert users about assigned work, especially internal referrals. Use the notification icon in the header to view new items. Select "View internal referrals" to go to the internal referrals work list.

## 7. Dashboard

### 7.1 Organization Dashboard

The Organization Dashboard gives a summary of work in the organisation. It is useful for managers, administrators, supervisors, and staff who need a quick operational view.

Common indicators include:

- total clients;
- active cases;
- closed cases;
- visits recorded;
- active services;
- shared cases;
- open internal referrals;
- completed internal referrals;
- open external transfers;
- completed external transfers;
- active service referrals;
- achievements;
- overdue work;
- completed assessments;
- optional approvals.

### 7.2 Staff Dashboard

Staff members see work relevant to them, such as:

- My Active Cases;
- Visits Recorded;
- Internal Referrals;
- Achievements;
- overdue activities or follow-ups;
- quick actions such as Assist Client, My Cases, My Internal Referrals, Create Case, Create Referral, and My Reports.

Use this dashboard at the beginning of the day to decide what to action first.

## 8. Clients

Use Clients to manage the people assisted by KZN Blind.

### 8.1 Search for a Client

1. Go to Clients > All Clients.
2. Search by name, ID number, or other available filters.
3. Open the correct client profile.

Always search first before registering a new client to avoid duplicates.

### 8.2 Register a Client

1. Go to Clients > Add New Client.
2. Capture required personal information.
3. Capture contact information.
4. Capture disability, location, and demographic details as required.
5. Save the client.

After saving, the client can be used in visits, cases, referrals, assessments, and reports.

### 8.3 Client Profile

The client profile shows:

- personal information;
- ID number and demographic details;
- contact details;
- province and location;
- consent status;
- profile completion status;
- active case count;
- related cases, visits, referrals, documents, and timeline information where available.

### 8.4 Consent

Consent is important for information sharing and external referrals. The profile shows whether consent has been granted.

When consent is required:

1. Confirm the client has given consent.
2. Record the consent in the relevant workflow.
3. Do not create external transfers without consent.

If consent is revoked, the system should reflect that data sharing is no longer permitted.

## 9. Assist Client

Assist Client is used to record daily assistance sessions.

### 9.1 Start an Assistance Visit

1. Go to Assist Client > Assist Client.
2. Search for an existing client or register the client if needed.
3. Select the service provided.
4. Capture visit date and location.
5. Add assessment notes, results, and next action.
6. Save the visit.

### 9.2 Visit Information

A visit may include:

- client;
- selected service;
- visit date;
- location;
- assessment notes;
- results;
- next action;
- follow-up date;
- visit status.

### 9.3 Today's Assistance

Use Assist Client > Today's Assistance to review visits recorded for the current day. This helps front-office and staff users confirm that daily work has been captured.

### 9.4 Assistance History

Use Assist Client > Assistance History to review past assistance records. Open a visit to review full detail.

### 9.5 Client Timeline

The client timeline shows a historical view of work done for the client, including visits, actions, referrals, notes, and other case-linked activity.

## 10. Cases

Cases represent ongoing client journeys. A case should contain the complete record of support around a specific client need or assistance journey.

### 10.1 Case Lists

Cases menu options include:

- All Cases: cases available to the user based on role and involvement.
- My Cases: cases where the user is responsible, participating, or has worked through actions/referrals.
- Create Case: opens a new case.
- My Internal Referrals: staff-to-staff work assigned to or sent by the user.
- Case Assignments: assignment and workload view for permitted users.

### 10.2 Create a Case

1. Go to Cases > Create Case.
2. Select the client.
3. Enter case title and description.
4. Select priority.
5. Assign the primary staff member.
6. Save the case.

Use clear case titles, for example:

- "Mobility support and assistive device application"
- "Eye screening follow-up"
- "Client support plan"

### 10.3 Case Detail Screen

The case detail screen shows:

- case number;
- client;
- case title;
- status;
- priority;
- primary staff member;
- opened date;
- closed date when applicable;
- completion percentage;
- referral count;
- note count;
- document count;
- assessment count;
- achievement count.

Tabs include:

- Overview;
- Referrals;
- Notes;
- Documents;
- Assessments;
- Timeline.

### 10.4 Case Actions

Depending on role and case status, users may see actions such as:

- Edit;
- Print;
- Duplicate;
- Reopen;
- Close;
- Export JSON;
- Delete.

The "More" button contains additional actions.

### 10.5 Case Status

Common case statuses include:

- Open;
- Closed.

A closed case cannot usually be edited until it is reopened. If new work is created on a closed case, such as an internal referral or service referral, the system may reopen the case so work can continue.

### 10.6 Case Priority

Priority helps staff identify urgency. Common priority values include:

- Low;
- Medium;
- High;
- Urgent.

Use priority consistently so reports and dashboards are meaningful.

## 11. Internal Referrals

Internal referrals are used when one staff member refers work on a case to another staff member.

### 11.1 When to Use an Internal Referral

Use an internal referral when:

- another staff member must assist on the case;
- specialist input is needed;
- a case needs follow-up by a different team member;
- the case owner wants another user to complete a specific action.

### 11.2 Create an Internal Referral

1. Open the case.
2. Go to the Referrals tab.
3. Select Add Referral.
4. Choose the internal referral option if available.
5. Select the staff member to receive the referral.
6. Add service area, instructions, due date, and priority where required.
7. Save the referral.

The receiving user should get a notification and the case should appear in their work views.

### 11.3 Start an Internal Referral

The assigned staff member can open the referral and select Start. This indicates that work has begun.

### 11.4 Complete an Internal Referral

1. Open the case or My Internal Referrals.
2. Find the internal referral.
3. Add completion notes.
4. Select Complete.

Completion notes should explain what was done and what outcome was achieved.

### 11.5 Cancel an Internal Referral

Cancel a referral only when the work is no longer required or was created in error. Add a clear cancellation reason if prompted.

### 11.6 Internal Referral and Case Closing

A case cannot be closed while it still has open internal referrals.

Before closing the case:

1. Review the Referrals tab.
2. Complete referrals that were actioned.
3. Cancel referrals that are no longer needed.
4. Confirm there are no pending internal referrals.
5. Close the case.

## 12. Service Referrals and External Transfers

Service referrals connect a client case to a service. If the service provider is outside the organisation managing the case, the referral acts as an external transfer.

### 12.1 Create a Service Referral

1. Go to Services > Create Referral or open a case and add a referral.
2. Select the client or case.
3. Select the service.
4. Add referral reason.
5. Select priority and urgency.
6. Add expected service date or follow-up date if needed.
7. Confirm client consent.
8. Save the referral.

### 12.2 Create an External Transfer from a Case

1. Open the case.
2. Go to the Referrals tab or external transfer section.
3. Select the external provider/service.
4. Enter transfer notes or referral reason.
5. Choose priority and urgency.
6. Set the expected date.
7. Confirm client consent.
8. Select Create External Transfer.

The transfer is saved as a service referral linked to the case.

### 12.3 Referral Statuses

Referral statuses may include:

- Pending;
- Accepted;
- In Progress;
- On Waiting List;
- Completed;
- Rejected;
- Cancelled.

### 12.4 Completing a Service Referral

When the service work is complete:

1. Open the referral.
2. Update status to Completed if permitted.
3. Add outcome or completion notes.
4. Save.

### 12.5 Cancelling or Rejecting a Referral

Use Cancelled when the referral is no longer needed. Use Rejected when the receiving service refuses or cannot accept the referral. Add a reason so reports and future review are clear.

## 13. Case Notes

Case notes capture narrative information, observations, decisions, and follow-up requirements.

### 13.1 Add a Case Note

1. Open a case.
2. Go to Notes.
3. Select Add Case Note.
4. Enter the title and note content.
5. Set category, priority, and follow-up fields if available.
6. Mark for approval only if review is required.
7. Save.

### 13.2 Note Approval

If a note requires approval:

- authorised users can approve it;
- authorised users can reject it and provide a reason;
- rejected notes should be updated or clarified if needed.

When rejecting a note, use a clear reason, for example:

- "Missing client outcome detail."
- "Please clarify follow-up date."
- "Incorrect case selected."

### 13.3 Comments

Users can add comments to a note to discuss updates or request clarification.

## 14. Documents

Documents are files linked to a case.

### 14.1 Upload a Document

1. Open the case or go to the document upload screen.
2. Select the case.
3. Choose the file.
4. Enter document title, type, and description.
5. Mark for approval only if review is required.
6. Upload.

### 14.2 Document Approval

Documents can be flagged for approval. Approved documents remain part of the case record. Rejected documents should be corrected or replaced where required.

### 14.3 Good Document Practice

- Use clear file names.
- Avoid duplicate uploads.
- Do not upload unrelated files.
- Check that the file belongs to the correct client and case.
- Follow POPIA and organisational privacy rules.

## 15. Assessments

Assessments capture structured evaluations for a client or case.

### 15.1 Create an Assessment

1. Go to Assessments > Create Assessment, or open a case and use the Assessments tab.
2. Select the client and case.
3. Capture assessment type.
4. Enter scheduled date and assessor.
5. Capture summary, findings, disability level, and follow-up requirement where applicable.
6. Save.

### 15.2 Complete an Assessment

Update the assessment when the assessment is complete. Add findings and outcome details so reports can reflect completed assessments.

## 16. Achievements and Outcomes

Achievements record meaningful client outcomes or progress.

Examples:

- assistive device provided;
- referral completed successfully;
- assessment completed;
- client received mobility support;
- client successfully linked to external provider;
- follow-up completed.

Achievements improve reporting and show the impact of staff work.

## 17. Closing and Reopening Cases

### 17.1 Before Closing a Case

Check the case carefully before closing.

The case should not have:

- open internal referrals;
- open service referrals that still need action;
- pending external transfers;
- incomplete critical follow-ups;
- unresolved required approval items.

### 17.2 Close a Case

1. Open the case.
2. Review Overview, Referrals, Notes, Documents, Assessments, and Timeline.
3. Complete or cancel open referrals.
4. Select More > Close.
5. Enter a closing reason.
6. Confirm.

### 17.3 Why a Case May Not Close

A case may not close when:

- an internal referral is still pending or in progress;
- a service referral or external transfer is still active;
- required completion notes are missing;
- the user does not have permission to close the case.

Fix the open work first, then try closing again.

### 17.4 Reopen a Case

Use Reopen when work must continue on a closed case.

1. Open the closed case.
2. Select More > Reopen.
3. Enter a reason.
4. Confirm.

The case returns to Open status.

## 18. Services

Services define what assistance can be selected during visits or referrals.

### 18.1 All Services

Use Services > All Services to:

- view available services;
- search and filter services;
- check service provider;
- check service type and category;
- see capacity and waiting list information;
- open service detail.

### 18.2 Create a Service

1. Go to Services > Create Service.
2. Enter service name and description.
3. Select service type and category.
4. Assign provider organisation.
5. Capture contact details.
6. Capture location, cost, duration, capacity, and waiting list details where applicable.
7. Set active status.
8. Save.

Inactive services should not be used for new referrals.

### 18.3 Service Types

Service types group services by kind, such as screening, mobility support, training, or assistive devices.

Only authorised admin users can create or edit service types.

### 18.4 Service Categories

Service categories provide another grouping layer for reporting and filtering.

Only authorised admin users can create or edit service categories.

## 19. Users

Administrators use Users to manage staff access.

### 19.1 Create a User

1. Go to Users > Create User.
2. Enter first name, last name, email address, and required personal details.
3. Select role.
4. Select organisation where required.
5. Save.

### 19.2 Edit a User

1. Go to Users > All Users.
2. Open or edit the user.
3. Update details, role, organisation, or active status.
4. Save.

### 19.3 User Access Rules

- Super Administrators can manage users across organisations.
- Admin Users manage users in their organisation.
- Users should only receive the role they need for their work.
- Deactivate users who no longer need system access.

## 20. Organisations

Organisation management is mainly for Super Administrators and Admin Users.

### 20.1 Organisation Profile

The organisation profile contains:

- organisation name;
- organisation type;
- contact details;
- address and location;
- services linked to the organisation;
- users linked to the organisation;
- reporting details.

### 20.2 Create or Edit an Organisation

1. Go to Organizations.
2. Select Create Organization or open an existing organisation.
3. Capture organisation details.
4. Save.

Keep organisation details accurate because they affect services, reports, and user scoping.

## 21. Reports

Reports help users review activity and performance.

### 21.1 Reports Dashboard

The Reports Dashboard provides a summary of:

- cases;
- services;
- referrals;
- visits;
- workload;
- organisations;
- trends.

### 21.2 Case Reports

Case Reports show case-level details, including:

- case number;
- client name;
- disability type;
- status;
- assigned staff member;
- opened and closed dates;
- referrals;
- assessments;
- visits;
- case actions;
- achievements;
- participants;
- internal referrals;
- last activity.

Use filters such as date range, status, and user where available.

### 21.3 Service Reports

Service Reports show service usage and referral metrics, including:

- service name;
- service type;
- provider organisation;
- total referrals;
- completed referrals;
- pending referrals;
- cancelled referrals;
- completion rate;
- waiting list.

Use this report to see which services are used most and where referrals are still open.

### 21.4 Visit Reports

Visit Reports show assistance sessions, including:

- client;
- case number;
- assisting staff member;
- service type;
- visit date;
- status;
- location;
- next action;
- follow-up date;
- whether assessment notes or results were captured.

### 21.5 Performance Reports

Performance Reports show operational indicators such as:

- new cases;
- closed cases;
- average resolution days;
- case backlog;
- service referrals;
- service completion rate;
- assessment completion rate;
- staff utilisation indicators.

### 21.6 Location Reports

Location Reports show geographic information, such as:

- province;
- persons with disabilities;
- active cases;
- available services;
- service providers;
- coverage ratio.

### 21.7 Report Filters

Common filters include:

- From Date;
- To Date;
- User;
- Search;
- Status;
- Service Type;
- Province.

After changing filters, select Generate Report or Refresh where available.

## 22. Search, Filters, and Views

Many list screens have:

- search fields;
- status filters;
- priority filters;
- user filters;
- date filters;
- table view;
- grid view.

Use filters to narrow results before assuming data is missing.

If a result does not appear:

1. Clear the search box.
2. Set filters to "All".
3. Check the date range.
4. Check whether the record belongs to your organisation.
5. Check whether your role has permission to view it.

## 23. Printing and Exporting

Some screens support:

- Print;
- Export CSV;
- Export JSON.

Use exports for reporting or review purposes only. Store exported files securely because they may contain personal information.

## 24. Data Quality Rules

Good data entry keeps reports useful.

Follow these rules:

- Search before creating new records.
- Use full legal names where available.
- Capture ID number when available.
- Use clear case titles.
- Add meaningful referral reasons.
- Add completion notes when completing work.
- Keep statuses up to date.
- Close or cancel referrals that are no longer active.
- Record achievements when client outcomes are reached.
- Avoid duplicate clients, duplicate cases, and duplicate referrals.

## 25. Privacy and POPIA Good Practice

The system contains personal and sensitive client information. Users must:

- use only their own login;
- not share passwords;
- access only records needed for their work;
- confirm consent where information is shared;
- avoid exporting data unnecessarily;
- store exported reports securely;
- log out when finished, especially on shared computers;
- report incorrect access or data concerns to an administrator.

## 26. Common Workflows

### 26.1 Register a New Client and Open a Case

1. Go to Clients > All Clients.
2. Search for the client.
3. If no record exists, go to Clients > Add New Client.
4. Save the client.
5. Go to Cases > Create Case.
6. Select the client.
7. Capture case details and assign staff.
8. Save.

### 26.2 Record a Walk-In Assistance Visit

1. Go to Assist Client > Assist Client.
2. Search/select the client.
3. Select the service.
4. Capture visit date and location.
5. Add notes, results, and next action.
6. Save the visit.

### 26.3 Refer Work to Another Staff Member

1. Open the case.
2. Go to Referrals.
3. Add an internal referral.
4. Select the staff member.
5. Add instructions.
6. Save.
7. The receiving user checks notifications or My Internal Referrals.

### 26.4 Complete Work Referred to You

1. Go to Cases > My Internal Referrals.
2. Open the referral or case.
3. Select Start if beginning the work.
4. Complete the action.
5. Add completion notes.
6. Select Complete.

### 26.5 Create an External Transfer

1. Open the case.
2. Go to Referrals or external transfer section.
3. Select external service/provider.
4. Enter reason and notes.
5. Set priority, urgency, and expected date.
6. Confirm consent.
7. Select Create External Transfer.

### 26.6 Add a Note That Requires Approval

1. Open the case.
2. Go to Notes.
3. Add a case note.
4. Mark Requires Approval if the note must be reviewed.
5. Save.
6. An authorised user opens the note and approves or rejects it.

### 26.7 Close a Case

1. Open the case.
2. Check Referrals for open internal or service referrals.
3. Complete or cancel open referrals.
4. Check Notes, Documents, Assessments, and Timeline.
5. Select More > Close.
6. Enter reason and confirm.

### 26.8 Generate a Service Report

1. Go to Reports > Service Reports.
2. Choose From Date and To Date.
3. Choose User if needed.
4. Use Search if needed.
5. Select Generate Report.
6. Review totals and table rows.

## 27. Troubleshooting

### 27.1 I Cannot See a Menu

Possible reasons:

- your role does not have access;
- you are not assigned to the correct organisation;
- your account is inactive;
- you need to log out and back in after role changes.

Contact an administrator if access seems incorrect.

### 27.2 I Cannot Find a Case

Try:

1. Go to All Cases.
2. Clear search.
3. Set Status to All Statuses.
4. Set Priority to All Priorities.
5. Check My Cases if you worked on the case.
6. Ask an administrator to confirm the organisation and assignment.

### 27.3 I Cannot Close a Case

Check:

- open internal referrals;
- open service referrals or external transfers;
- missing completion notes;
- whether your role can close cases.

Complete or cancel open referrals before trying again.

### 27.4 A Button Does Nothing

Try:

- confirm all required fields are completed;
- check for inline validation messages;
- refresh the page;
- log out and back in;
- report the case number, page, and button name to support.

### 27.5 A Report Shows No Data

Check:

- date range;
- selected user filter;
- search text;
- whether services/cases/visits exist in that period;
- whether your role can view organisation-wide data.

### 27.6 A Referral Was Sent but the Case Is Closed

Creating new work on a closed case should reopen the case. If the case remains closed, ask an administrator or support user to check the case status and referral record.

## 28. Administrator Checklist

Use this checklist when setting up or maintaining the system.

### 28.1 Organisation Setup

- Organisation profile is complete.
- Address and contact details are correct.
- Users are assigned to the correct organisation.
- Services are linked to the correct provider organisation.

### 28.2 User Setup

- User has correct email address.
- User has correct role.
- User is active.
- User belongs to the correct organisation.
- Users who left the organisation are deactivated.

### 28.3 Service Setup

- Service types exist.
- Service categories exist.
- Active services are current.
- Inactive services are not used for new referrals.
- Contact details and provider details are correct.

### 28.4 Case and Referral Monitoring

- Open internal referrals are reviewed.
- Open external transfers are reviewed.
- Overdue work is reviewed.
- Closed cases do not have active referrals.
- Achievements are recorded for completed outcomes.

### 28.5 Reporting Review

- Case reports match expected case volume.
- Service reports show services and referral activity.
- Visit reports match daily assistance activity.
- Performance reports are reviewed with supervisors.
- Location reports are used for coverage planning.

## 29. Support Information to Include When Reporting an Issue

When reporting a system issue, include:

- your name and role;
- date and time of issue;
- page or menu used;
- case number, client name, referral number, or note title if applicable;
- action you clicked;
- exact error message;
- screenshot if possible;
- whether the issue happens after refreshing or logging in again.

## 30. Glossary

| Word | Description |
| --- | --- |
| Active Case | A case that is open and still being worked on. |
| Assigned User | The user responsible for a task, note, referral, or case. |
| Case Activity | An action, outcome, referral, visit, or other work recorded on a case timeline. |
| Completion Notes | Notes entered when finishing an internal referral or other work item. |
| Due Date | The date by which referred or assigned work should be completed. |
| Follow-Up | A future action required after a visit, note, assessment, or referral. |
| Open Work | Any pending item that still needs action. |
| Provider Organisation | The organisation that provides a service. |
| Referral Reason | The reason a client is being referred internally or externally. |
| Service Area | The work area or support area for an internal referral. |
| Waiting List | Number of clients waiting for a service. |

## 31. Quick Reference

| Need | Go To |
| --- | --- |
| Register a client | Clients > Add New Client |
| Find a client | Clients > All Clients |
| Record assistance | Assist Client > Assist Client |
| View today's visits | Assist Client > Today's Assistance |
| Open a case | Cases > Create Case |
| View your work | Cases > My Cases |
| Handle referred work | Cases > My Internal Referrals |
| Create external transfer | Case > Referrals or Services > Create Referral |
| Add case note | Case > Notes |
| Upload document | Case > Documents or Documents > Upload |
| Add assessment | Case > Assessments or Assessments > Create Assessment |
| Manage services | Services > All Services |
| Manage users | Users > All Users |
| Generate reports | Reports |
| Log out | Account > Logout |
