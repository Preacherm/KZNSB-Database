# KZNSB System User Acceptance Test Plan

Last updated: 21 May 2026

This test plan is for validating the system from a user and business workflow perspective before handover. It focuses on what KwaZulu-Natal Society for the Blind staff must be able to do in daily operations.

## Test Plan Summary

### Testing Objective

Confirm that users can:

- log in with the correct role: Admin User or KZNSB Staff Member;
- create and manage staff users using the two handover roles;
- search for existing clients before creating new client records;
- register new clients/people where no matching record exists;
- record client assistance visits;
- automatically create, reuse, or reopen the client's single case from visits;
- manage case collaboration between staff members on the same client journey;
- record case actions, notes, optional approvals, achievements, documents, assessments, referrals, and transfers;
- close and reopen cases correctly;
- keep case timeline/log entries for visits, services, referrals, actions, closure, and reopening;
- report by user, service, location, period, case activity, client support history, staff workload, and dashboard indicators.

### Sign-Off Criteria

The system can be accepted for handover when:

- all critical workflows pass;
- no high-severity defects remain open;
- reports match the test data entered during UAT;
- Admin User and KZNSB Staff Member dashboards show the expected role-appropriate information;
- users confirm that the workflow matches operational expectations;
- any remaining refinements are documented as post-handover items.

### Known Post-Handover Refinements

The following items should be tracked separately unless the client makes them mandatory for this handover:

- dedicated document approval queue UI;
- assessment scoring/templates UI;
- case delete support, if required by policy;
- deeper backend authorization policy hardening;
- polished exports beyond JSON, such as PDF/Excel case summaries.

## 1. Testing Objective

Confirm that users can:

- log in with the correct role: Admin User or KZNSB Staff Member;
- create and manage staff users using the two handover roles;
- search for existing clients before creating new client records;
- register new clients/people where no matching record exists;
- record client assistance visits;
- automatically create, reuse, or reopen the client's single case from visits;
- manage case collaboration between staff members;
- record case actions, notes, optional approvals, achievements, documents, assessments, referrals, and transfers;
- close and reopen cases correctly;
- keep case timeline/log entries for visits, services, referrals, actions, closure, and reopening;
- report by user, service, location, period, case activity, client support history, staff workload, and dashboard indicators.

## 2. Test Roles Required

Create or identify test users for the two handover roles:

| Test User | Role | Purpose |
| --- | --- | --- |
| Admin User | OrganizationAdmin | User setup, services, reports, case oversight, and organization management. |
| KZNSB Staff Member | SocialWorker | Employee user for client intake, visits, cases, referrals, notes, assessments, reports, and supervisor-style operational work. |

Technical note: the database/API role value may still be `SocialWorker`, but users should see this role as **KZNSB Staff Member** in the frontend.

### 2.1 Role-Based Menu Expectations

The system should be tested with only these two handover roles visible to normal organization users.

| Role | Should See | Should Not See |
| --- | --- | --- |
| Admin User | Organization Dashboard with organization-wide reporting; Clients; Assist Client; Services including service setup; Cases and case assignments; Users; Reports; My Profile; Logout. | SuperAdmin-only organization management, developer/test menus, or hidden system configuration screens. |
| KZNSB Staff Member | Staff dashboard with personal/current work; Clients search/view and allowed client capture; Assist Client; service referral actions; cases they created, are assigned to, or are collaborating on; internal referrals; operational reports relevant to their work; My Profile; Logout. | Users menu, Create User, Manage Users, service setup menus such as Service Types/Categories/Create Service if reserved for Admin User, organization settings/profile administration, and SuperAdmin-only screens. |

Role labels in the user interface should be business-friendly:

- `OrganizationAdmin` should display as **Admin User**.
- `SocialWorker` should display as **KZNSB Staff Member**.

## 3. Test Data Required

Prepare the following:

- 1 Admin User and 2 KZNSB Staff Member users.
- 3 new clients.
- 1 existing client with no active case.
- 1 existing client with an active case.
- 3 service types, such as Social Support, Assistive Devices, Mobility Training.
- 3 services linked to those service types.
- 1 external provider/organization service, where available.
- Sample document file for upload, such as PDF or image.

## 4. Test Result Statuses

Use these statuses while testing:

| Status | Meaning |
| --- | --- |
| Pass | Works as expected. |
| Fail | Does not work or blocks the workflow. |
| Partial | Works but has usability or data issue. |
| Not Tested | Not tested during this cycle. |

## 5. Login and Role Access

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| AUTH-01 | Login with valid user | Log in as Admin User. | User lands on organization dashboard. |
| AUTH-02 | Login with invalid password | Enter correct email and wrong password. | Login is rejected with clear error. |
| AUTH-03 | Staff menu | Log in as KZNSB Staff Member. | User sees operational menus such as Clients, Assist Client, Services/referrals, Cases, Internal Referrals, Case Assignments, Reports, My Profile, and Logout. |
| AUTH-04 | Staff blocked from admin menus | Log in as KZNSB Staff Member and check the sidebar/quick actions. | Users, Create User, Manage Users, organization settings, and Admin-only service setup menus are not visible. |
| AUTH-05 | Logout | Click Logout. | User session ends and login screen is shown. |
| AUTH-06 | Admin menu | Log in as Admin User. | User sees organization management menus including Users, service setup, organization-wide Cases, Reports, and dashboard management actions. |
| AUTH-07 | Direct route protection | As KZNSB Staff Member, manually browse to a restricted admin route such as user creation or service setup. | Page is blocked or redirects with a clear access message. |

## 6. Role-Based Dashboards

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| DASH-01 | Organization admin dashboard | Log in as Admin User and open Organization Dashboard. | Dashboard shows organization-wide totals for clients, cases, visits, services, referrals, achievements, assessments, optional approvals, overdue activities, case trend, and staff workload. |
| DASH-02 | Admin quick actions | On admin dashboard, click Assist Client, View Reports, Manage Users, Case Assignments, Manage Services. | Each action opens the correct page. |
| DASH-03 | Staff dashboard | Log in as KZNSB Staff Member and open Organization Dashboard. | Dashboard title/content shows personal work data such as my active cases, visits recorded, internal referrals, achievements, and overdue work. |
| DASH-04 | Staff quick actions | On staff dashboard, click Assist Client, My Cases, My Internal Referrals, Create Case, Create Referral, My Reports. | Each action opens the correct operational page. |
| DASH-05 | Worker-scoped metrics | Record a visit/case/referral as KZNSB Staff Member, then refresh dashboard. | Staff dashboard updates for that user's own work, not unrelated organization-wide totals. |
| DASH-06 | Management workload snapshot | As Admin User, create work for multiple staff and open dashboard. | Staff workload table shows users with active cases, visits/actions, and internal referral counts. |
| DASH-07 | Attention items | Create overdue/open internal or external referral data, then refresh dashboard. | Attention section appears and links users to the relevant review screen. |

## 7. User Management

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| USER-01 | Create staff user | Users > Create User. Enter details, role, organization, password. Save. | User is created and appears in user list. |
| USER-02 | Required fields | Try to save user without email or role. | Validation prevents save. |
| USER-03 | Admin role options | Log in as Admin User and create user. | User role list shows Admin User and KZNSB Staff Member, but not SuperAdmin. |
| USER-04 | Edit staff user | Open existing user edit page and update details. | Updated values save correctly. |
| USER-05 | User appears in worker lists | Create active user, then open case worker dropdown. | User appears as selectable worker. |

## 8. Client / Person Management

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| CLIENT-01 | Search existing client | Go to Clients and search by name/ID/phone. | Matching clients appear. |
| CLIENT-02 | Prevent duplicate by workflow | Search before creating a new client. | Existing client can be opened instead of duplicated. |
| CLIENT-03 | Register new client | Clients > Add New Client. Complete required fields. Save. | Client is created and opens/shows in list. |
| CLIENT-04 | Required client fields | Try save without first name, last name, phone, ID, district, or municipality where required. | Validation prevents incomplete save. |
| CLIENT-05 | Edit client | Open existing client and update contact/address details. | Updated details save correctly. |
| CLIENT-06 | Client location reporting data | Add district and municipality, then open Reports > Location Reports. | Client is counted under the correct district and municipality. |

## 9. Visits / Assist Client

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| VISIT-01 | Assist existing client | Assist Client > search client > select service type > add notes/results > submit. | Visit is created successfully. |
| VISIT-02 | Assist new client | Assist Client > choose new client > enter basic details > submit. | Client, visit, and case are created. |
| VISIT-03 | Auto-create first case | Use existing client with no previous case. Submit visit. | System creates a new open case. |
| VISIT-04 | Reuse active case | Use existing client with active case. Submit visit. | System reuses existing active case, not a duplicate case. |
| VISIT-05 | Today's visits | Submit visit for today, then open Today's Assistance. | Visit appears in today list. |
| VISIT-06 | Assistance history | Open Assistance History and filter/search. | Visit appears in history. |
| VISIT-07 | Reopen closed case from visit | Use existing client with a closed case. Submit visit. | System reopens the same case and links the visit to it. |

## 10. Services

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| SERVICE-01 | Create service type | Services > Service Types > Create. | Service type saves and is available. |
| SERVICE-02 | Create category | Services > Service Categories > Create. | Category saves under the correct service type. |
| SERVICE-03 | Create service | Services > Create Service. Add provider, capacity, location, contact info. | Service is created and appears in service list. |
| SERVICE-04 | Service availability | Add capacity and view services list. | Capacity/availability information displays. |
| SERVICE-05 | Inactive service | Mark service inactive. | Inactive service should not be used for new active referrals where filtering applies. |

## 11. Case Creation and Case Detail

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| CASE-01 | Manual case creation | Cases > Create Case. Search/select client with no previous case, enter title, worker, priority. Save. | Case is created. |
| CASE-02 | Remove wrong selected client | Select a client during case creation, then clear/remove selection. | User can choose another client before saving. |
| CASE-03 | Edit case | Open case detail > Edit. Change title/summary/priority/worker. Save. | Case updates and returns to detail. |
| CASE-04 | Change status | Open case detail > Change Status modal. Save new status. | Status updates. |
| CASE-05 | Change priority | Open case detail > Set Priority modal. Save. | Priority updates. |
| CASE-06 | Assign workers | Open case detail > Assign Worker. Select primary/secondary. Save. | Workers update on case. |
| CASE-07 | Case team | Add users through assignment/referrals/actions. | Case team shows participants. |
| CASE-08 | Timeline | Record visit/action/referral/note. Open Timeline. | Timeline shows activities in date order. |
| CASE-09 | Staff can assign/close where responsible | Log in as KZNSB Staff Member, open a case they work on, assign workers or close when work is complete. | Staff member can perform supervisor-style operational case work without needing a Supervisor role. |
| CASE-10 | Manual case reuse | Try to create a case for a client who already has a case. | System reuses or reopens the existing case instead of creating a duplicate. |
| CASE-11 | Service/action logging | Add visit, service referral, internal referral, close, and reopen events. | Case timeline shows clear log entries for each event. |

## 12. Case Actions and Achievements

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| ACTION-01 | Record assistance | Open case > Record Assistance. Enter title and description. Save. | Action is recorded and appears in timeline. |
| ACTION-02 | Required action fields | Try save action without title/description. | Validation message appears. |
| ACH-01 | Record achievement | Open case > Record Achievement. Enter achievement and outcome. Save. | Achievement appears in timeline and reports. |
| ACH-02 | Achievement count | Go to Reports dashboard/case reports. | Achievement count reflects recorded achievement. |

## 13. Internal Referrals

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| INT-REF-01 | Create internal referral | Open case > Refer Internally. Choose staff, service area, instructions, due date. Send. | Referral is created and assigned user is notified/listed. |
| INT-REF-02 | Assigned user sees referral | Log in as assigned user > Cases > My Internal Referrals. | Referral appears. |
| INT-REF-03 | Start referral | Assigned user clicks Start. | Referral status changes to in progress. |
| INT-REF-04 | Complete referral | Add completion notes and complete. | Referral closes and timeline records completion. |
| INT-REF-05 | Missing completion notes | Try complete without notes. | Completion is blocked with validation. |
| INT-REF-06 | Case closure blocked | Try close case with open internal referral. | System prevents closure. |

## 14. External Transfers / Service Referrals

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| EXT-01 | Create external transfer | Open case > External Transfer. Select service, reason, priority, urgency, consent. Save. | External transfer/service referral is created. |
| EXT-02 | Consent required | Try create external transfer without checking consent. | System blocks save. |
| EXT-03 | Service referral list | Open Services > Service Referrals. | External transfer appears. |
| EXT-04 | Referral detail | Open created referral. | Referral details show service, case/client, status, dates. |
| EXT-05 | Case closure blocked by open referral | Try close case while referral is still open. | System prevents closure. |

## 15. Case Notes

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| NOTE-01 | Create note | Open case > Notes > Add Note. Enter title/content/type/priority. Save. | Note is created and opens detail page. |
| NOTE-02 | Note appears on case | Return to case > Notes tab. | Note appears in notes list. |
| NOTE-03 | View full note | Click note title. | Full note detail opens. |
| NOTE-04 | Edit note | Open note > Edit. Change content. Save. | Note updates. |
| NOTE-05 | Add comment | Open note detail, add comment. | Comment appears under note. |
| NOTE-06 | Approval not forced | Create a normal note without Requires Approval. | Note is saved and usable without approval. |
| NOTE-07 | Optional approval reporting | Create note with Requires Approval deliberately selected. | Note is pending approval and appears in approval/reporting counts. |
| NOTE-08 | Approve/reject optional note | Log in as Admin User or KZNSB Staff Member with access, approve or reject the note. | Approval/rejection is recorded. |
| NOTE-09 | Follow-up complete | Create note with follow-up date, then complete follow-up. | Follow-up is marked complete. |

## 16. Documents

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| DOC-01 | Upload document | Open case > Documents > Upload. Complete metadata, choose file, save. | Document uploads and returns to case. |
| DOC-02 | Document appears on case | Open Documents tab. | Uploaded document appears. |
| DOC-03 | Download document | Click download. | File downloads/opens. |
| DOC-04 | Delete document | Click delete and confirm. | Document is removed from case. |
| DOC-05 | Required file | Try upload without file. | Save is blocked. |
| DOC-06 | Document approval not forced | Upload document without requiring approval. | Document is usable without approval. |

## 17. Assessments

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| ASM-01 | Create assessment | Open case > Assessments > New Assessment. Add type, date, purpose, consent. Save. | Assessment is created. |
| ASM-02 | Consent required | Try create assessment without consent. | Save is blocked. |
| ASM-03 | Assessment appears on case | Return to case > Assessments tab. | Assessment appears in list. |
| ASM-04 | Assessment reporting | Open reports after creating assessment. | Assessment counts update where applicable. |

## 18. Case Closure and Reopen

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| CLOSE-01 | Close completed case | Ensure referrals complete. Open case > Close. Add reason/outcome. | Case status becomes Closed. |
| CLOSE-02 | Missing close reason | Try close without reason. | Closure is blocked. |
| CLOSE-03 | Closed case restrictions | Open closed case. | Close button is not available; reopen is available to allowed users. |
| CLOSE-04 | Reopen closed case | Open closed case > Reopen. Add reason. | Case status becomes Open. |

## 19. Reports

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| REP-01 | Reports dashboard | Open Reports. | Summary cards show clients, cases, visits, services, referrals, achievements. |
| REP-02 | Filter by user | As Admin User, filter dashboard by user. | Metrics change to selected user. |
| REP-03 | Case report | Open Reports > Case Reports. | Cases, collaborative cases, referrals, achievements display. |
| REP-04 | Service report | Open Reports > Service Reports. | Service/referral utilization displays. |
| REP-05 | Visit report | Open Reports > Visit Reports. | Assistance visits display by period. |
| REP-06 | Performance report | Open Reports > Performance. | User workload/activity metrics display. |
| REP-07 | Location reporting | Open Reports > Location Reports and confirm clients with municipality/district appear. | Location counts are correct by province, district, and municipality. |

## 20. Notifications

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| NOTIF-01 | Internal referral notification | Create internal referral to another user. | Assigned user receives/sees notification. |
| NOTIF-02 | Mark/read notification | Open notification. | Notification can be treated as read/opened. |

## 21. Negative and Edge Tests

| ID | Test Scenario | Steps | Expected Result |
| --- | --- | --- | --- |
| NEG-01 | Duplicate client attempt | Create client with same ID number as existing client. | Duplicate validation blocks or warns. |
| NEG-02 | Unauthorized page | Log in as KZNSB Staff Member and try an Admin-only route. | Access is blocked. |
| NEG-03 | Invalid service referral | Create referral without service/reason. | Save is blocked. |
| NEG-04 | Case closure with open work | Leave internal/external referral open and close case. | Closure is blocked. |
| NEG-05 | Large/unsupported document | Upload unsupported or very large file. | System blocks or shows clear error. |

## 22. Regression Checklist

Run this after fixes:

- Login still works.
- Admin and KZNSB Staff Member dashboards still load with role-appropriate data.
- Admin and KZNSB Staff Member menus match the role-based menu expectations.
- KZNSB Staff Member cannot access admin-only screens by direct URL.
- Client search still works.
- Client registration still works.
- Assist Client still creates/reuses cases.
- Case detail still loads.
- Reports dashboard still loads.
- Service referral creation still works.
- Internal referrals still work.
- Build passes for API and Angular.

## 23. Sign-Off Criteria

The system is ready for handover when:

- all critical workflows pass;
- no high-severity defects remain open;
- reports match test data entered during UAT;
- Admin User and KZNSB Staff Member dashboards show the expected role-appropriate information;
- users confirm the workflow matches operational expectations;
- any remaining refinements are documented as post-handover items.

## 24. Known Post-Handover Refinements

These should not block basic UAT unless the client makes them mandatory:

- dedicated document approval queue UI;
- assessment scoring/templates UI;
- case delete support, if required by policy;
- deeper backend authorization policy hardening;
- polished exports beyond JSON, such as PDF/Excel case summaries.
