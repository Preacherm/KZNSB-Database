# Disability Services Management System - Complete Functionality Documentation

## Table of Contents

1. [System Overview](#system-overview)
2. [Core Modules](#core-modules)
3. [User Roles & Access Control](#user-roles--access-control)
4. [Module-by-Module Functionality](#module-by-module-functionality)
5. [API Endpoints Reference](#api-endpoints-reference)
6. [Frontend Components](#frontend-components)
7. [Business Workflows](#business-workflows)
8. [Data Management](#data-management)
9. [Reporting & Analytics](#reporting--analytics)
10. [Integration Points](#integration-points)

---

## 1. System Overview

### 1.1 Purpose
The Disability Services Management System is a comprehensive multi-tenant SaaS platform designed for managing disability services in South Africa. It provides end-to-end case management, service coordination, and compliance tracking while ensuring POPIA (Protection of Personal Information Act) compliance.

### 1.2 Target Users
- **Government Agencies**: Social development departments
- **NGOs**: Non-profit organizations providing disability services
- **Healthcare Providers**: Hospitals and clinics with disability programs
- **Social Workers**: Field workers managing cases
- **Case Managers**: Coordinators overseeing multiple cases
- **Service Providers**: Organizations offering specialized services

### 1.3 Key Capabilities
- ✅ **Person Management**: Comprehensive beneficiary records
- ✅ **Case Management**: End-to-end case lifecycle tracking
- ✅ **Service Referrals**: Coordinate services across providers
- ✅ **Document Management**: Secure storage with approval workflows
- ✅ **Multi-tenant Architecture**: Organization-level data isolation
- ✅ **Role-Based Access Control**: Granular permissions system
- ✅ **Audit Trails**: Complete activity logging
- ✅ **POPIA Compliance**: Consent-based data access

### 1.4 Technology Stack

**Backend:**
- Framework: ASP.NET Core 8.0
- Database: SQL Server with Entity Framework Core
- Authentication: JWT with refresh tokens
- Caching: Redis (optional)
- API Style: RESTful

**Frontend:**
- Framework: Angular 17+ (Standalone Components)
- State Management: RxJS (BehaviorSubject, Observables)
- Styling: SCSS with responsive design
- Forms: Reactive Forms with validation

---

## 2. Core Modules

### 2.1 Module Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    Disability Services System                │
├─────────────────────────────────────────────────────────────┤
│  Authentication & Authorization                              │
│  ├── User Management                                        │
│  ├── Role Management                                        │
│  └── Permission Management                                  │
├─────────────────────────────────────────────────────────────┤
│  Organization Management                                     │
│  ├── Organization CRUD                                      │
│  ├── Multi-tenant Isolation                                 │
│  └── Organization Settings                                  │
├─────────────────────────────────────────────────────────────┤
│  Person Management (Beneficiaries)                          │
│  ├── Person Records                                         │
│  ├── Demographic Information                                │
│  ├── Contact Management                                     │
│  └── Consent Tracking                                       │
├─────────────────────────────────────────────────────────────┤
│  Case Management                                             │
│  ├── Case Lifecycle (Open → In Progress → Closed)          │
│  ├── Case Assignments                                       │
│  ├── Case Notes                                             │
│  ├── Case Documents                                         │
│  ├── Case Activities (Audit Trail)                         │
│  └── Case Status Tracking                                   │
├─────────────────────────────────────────────────────────────┤
│  Service Management                                          │
│  ├── Service Directory                                      │
│  ├── Service Categories                                     │
│  ├── Service Providers                                      │
│  └── Service Eligibility                                    │
├─────────────────────────────────────────────────────────────┤
│  Service Referrals                                           │
│  ├── Create Referrals                                       │
│  ├── Track Referral Status                                  │
│  ├── Pending Approvals                                      │
│  └── Overdue Referrals                                      │
├─────────────────────────────────────────────────────────────┤
│  Document Management                                         │
│  ├── Document Upload                                        │
│  ├── Document Approval Workflows                            │
│  ├── Document Download                                      │
│  └── Document Expiry Tracking                               │
├─────────────────────────────────────────────────────────────┤
│  Reporting & Analytics                                       │
│  ├── Case Reports                                           │
│  ├── Service Utilization Reports                            │
│  ├── Worker Performance Reports                             │
│  └── Compliance Reports                                     │
└─────────────────────────────────────────────────────────────┘
```

### 2.2 Module Interdependencies

```
Person ──────┐
             ├──> Case ──────┐
             │                ├──> Service Referral ──> Service
             │                │
             │                ├──> Case Note
             │                │
             │                ├──> Case Document
             │                │
             │                └──> Case Activity
             │
             └──> Consent ──> Data Permission

Organization ─┬──> User
              ├──> Case
              ├──> Service
              └──> Person
```

---

## 3. User Roles & Access Control

### 3.1 Role Hierarchy

| Role | Level | Description | Access Scope |
|------|-------|-------------|--------------|
| **SuperAdmin** | 1 (Highest) | System-wide administrator | All organizations, all data |
| **OrganizationAdmin** | 2 | Organization manager | Own organization only |
| **Supervisor** | 3 | Team supervisor | Team members' cases |
| **CaseManager** | 4 | Case coordinator | Assigned and team cases |
| **SocialWorker** | 5 | Field worker | Assigned cases only |
| **ServiceCoordinator** | 6 | Service manager | Service directory management |
| **Assessor** | 7 | Assessment specialist | Assessment-related data |
| **Viewer** | 8 (Lowest) | Read-only user | View-only access |

### 3.2 Permission Matrix

| Module/Function | SuperAdmin | OrgAdmin | Supervisor | CaseManager | SocialWorker | ServiceCoord | Assessor | Viewer |
|----------------|------------|----------|------------|-------------|--------------|--------------|----------|--------|
| **Organizations** |
| Create Organization | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| View Organization | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Edit Organization | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Delete Organization | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| **Users** |
| Create User | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| View Users | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Edit User | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Delete User | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Assign Roles | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| **Persons** |
| Create Person | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ |
| View All Persons | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ |
| View Assigned Persons | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✓ |
| Edit Person | ✓ | ✓ | ✓ | ✓ | ✓* | ✗ | ✗ | ✗ |
| Delete Person | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Export Person Data | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| **Cases** |
| Create Case | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ |
| View All Cases | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ |
| View Assigned Cases | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✓ |
| Edit Case | ✓ | ✓ | ✓ | ✓ | ✓* | ✗ | ✗ | ✗ |
| Close Case | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ |
| Reopen Case | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Delete Case | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Assign Worker | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ |
| **Case Notes** |
| Create Note | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ |
| View Notes | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✓ | ✓ |
| Edit Own Note | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ |
| Delete Note | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Approve Note | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| **Documents** |
| Upload Document | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ |
| View Documents | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✓ | ✓ |
| Download Document | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✓ | ✓ |
| Delete Document | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Approve Document | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| **Services** |
| Create Service | ✓ | ✓ | ✗ | ✗ | ✗ | ✓ | ✗ | ✗ |
| View Services | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Edit Service | ✓ | ✓ | ✗ | ✗ | ✗ | ✓ | ✗ | ✗ |
| Delete Service | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| **Service Referrals** |
| Create Referral | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ |
| View Referrals | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✓ |
| Update Referral Status | ✓ | ✓ | ✓ | ✓ | ✓* | ✓ | ✗ | ✗ |
| Cancel Referral | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ |
| **Reports** |
| View Reports | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✓ |
| Create Reports | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Export Reports | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |

*_Limited to assigned cases/persons only_

---

## 4. Module-by-Module Functionality

### 4.1 Authentication & Authorization Module

#### Features:
- **User Registration**: Self-registration with organization assignment
- **User Login**: Email/password authentication with JWT tokens
- **Token Management**: Access tokens (60 min) and refresh tokens (7 days)
- **Multi-Factor Authentication**: Optional 2FA support
- **Password Management**: Reset, change, forgot password workflows
- **Session Management**: Track active sessions, force logout
- **Account Security**: Lockout after failed attempts, password policies

#### Key Functions:
```
✓ Register new user
✓ Login with credentials
✓ Refresh access token
✓ Logout (revoke tokens)
✓ Change password
✓ Reset password (email link)
✓ Verify email address
✓ Enable/disable user account
```

#### API Endpoints:
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Authenticate user
- `POST /api/auth/refresh-token` - Refresh JWT token
- `POST /api/auth/logout` - Logout user
- `POST /api/auth/change-password` - Change password
- `POST /api/auth/forgot-password` - Request password reset
- `POST /api/auth/reset-password` - Reset password with token
- `GET /api/auth/me` - Get current user profile
- `GET /api/auth/permissions` - Get user permissions

---

### 4.2 Organization Management Module

#### Features:
- **Organization CRUD**: Create, read, update, delete organizations
- **Multi-tenancy**: Complete data isolation between organizations
- **Organization Types**: NGO, Government, Healthcare, Private
- **Organization Settings**: Configure organization-specific settings
- **User Assignment**: Assign users to organizations
- **Service Provider Management**: Manage service providers

#### Key Functions:
```
✓ Create organization
✓ View organization details
✓ Edit organization information
✓ Deactivate/activate organization
✓ Manage organization users
✓ View organization statistics
✓ Configure organization settings
✓ Manage data sharing agreements
```

#### Data Model:
```typescript
Organization {
  id: string;
  name: string;
  type: OrganizationType; // NGO, Government, Healthcare, Private
  registrationNumber: string;
  contactPerson: string;
  emailAddress: string;
  phoneNumber: string;
  address: string;
  city: string;
  province: Province;
  postalCode: string;
  isActive: boolean;
  createdAt: Date;
  updatedAt: Date;
}
```

#### API Endpoints:
- `GET /api/organizations` - List organizations (paginated)
- `GET /api/organizations/{id}` - Get organization details
- `POST /api/organizations` - Create organization
- `PUT /api/organizations/{id}` - Update organization
- `DELETE /api/organizations/{id}` - Delete organization
- `GET /api/organizations/{id}/users` - Get organization users
- `GET /api/organizations/{id}/stats` - Get organization statistics

---

### 4.3 Person Management Module

#### Features:
- **Person Registry**: Comprehensive beneficiary database
- **Demographic Information**: Name, ID number, DOB, gender, race, etc.
- **Contact Management**: Phone, email, physical address
- **Disability Information**: Type, level, assistive devices
- **Emergency Contacts**: Store emergency contact information
- **Consent Management**: Track data sharing consent
- **Document Storage**: Link documents to person records
- **Case History**: View all cases for a person

#### Key Functions:
```
✓ Create person record
✓ Search persons (by name, ID, contact)
✓ View person details
✓ Edit person information
✓ Add demographic fields (title, race, qualification)
✓ Manage contact information
✓ Record disability information
✓ Add emergency contacts
✓ View person's cases
✓ View person's documents
✓ Track consent status
✓ Export person data
✓ Merge duplicate persons
✓ Archive inactive persons
```

#### Data Model:
```typescript
Person {
  id: string;
  firstName: string;
  lastName: string;
  title?: Title; // Mr, Mrs, Ms, Dr, Prof
  identityNumber: string; // SA ID or Passport
  dateOfBirth: Date;
  gender: Gender;
  race?: Race; // African, Coloured, Indian, White, Other
  qualification?: Qualification; // Education level

  // Contact Information
  contactNumber: string;
  alternativeNumber?: string;
  emailAddress?: string;
  address: string;
  city: string;
  province: Province;
  postalCode: string;

  // Disability Information
  disabilityType: DisabilityType;
  disabilityLevel?: string;
  requiresAssistiveDevice: boolean;
  assistiveDeviceDetails?: string;

  // Emergency Contact
  emergencyContactName?: string;
  emergencyContactNumber?: string;
  emergencyContactRelationship?: string;

  // System Fields
  organizationId: string;
  isActive: boolean;
  consentGiven: boolean;
  consentDate?: Date;
  createdAt: Date;
  updatedAt: Date;
}
```

#### API Endpoints:
- `GET /api/persons` - Search/list persons (paginated)
- `GET /api/persons/{id}` - Get person details
- `POST /api/persons` - Create person
- `PUT /api/persons/{id}` - Update person
- `DELETE /api/persons/{id}` - Delete person
- `GET /api/persons/{id}/cases` - Get person's cases
- `GET /api/persons/{id}/documents` - Get person's documents
- `POST /api/persons/{id}/consent` - Record consent
- `GET /api/persons/search` - Advanced search

---

### 4.4 Case Management Module

#### Features:
- **Case Lifecycle**: Open → In Progress → Closed/Resolved
- **Case Assignment**: Assign primary and secondary workers
- **Priority Management**: Low, Medium, High, Urgent
- **Status Tracking**: Real-time case status updates
- **Case Notes**: Add notes with approval workflows
- **Case Documents**: Attach supporting documents
- **Service Referrals**: Link to external services
- **Activity Timeline**: Complete audit trail
- **Case Closure**: Record closure reasons and outcomes

#### Key Functions:
```
✓ Create new case
✓ View case details (all tabs)
✓ Edit case information
✓ Assign/reassign primary worker
✓ Assign secondary workers
✓ Update case status
✓ Set case priority
✓ Add case goals
✓ Add case summary
✓ Close case with reason
✓ Reopen closed case
✓ Delete case
✓ View case timeline
✓ Export case data
✓ Duplicate case template
```

#### Case Detail Tabs:
1. **Overview**: Basic information, person details, status
2. **Referrals**: Service referrals linked to case
3. **Notes**: Case notes with approval status
4. **Documents**: Uploaded documents
5. **Assessments**: Assessment records
6. **Activity**: Complete activity log

#### Data Model:
```typescript
Case {
  id: string;
  caseNumber: string; // Auto-generated unique number
  personId: string;
  organizationId: string;

  // Basic Information
  title: string;
  description: string;
  caseSummary?: string;
  goals?: string;

  // Status & Priority
  status: CaseStatus; // Open, InProgress, Closed, Resolved
  priority: Priority; // Low, Medium, High, Urgent

  // Assignment
  primaryWorkerId: string;
  secondaryWorkerIds?: string[];

  // Dates
  openedDate: Date;
  closedDate?: Date;
  targetCloseDate?: Date;

  // Closure Information
  closureReason?: string;
  closureOutcome?: string;

  // System Fields
  createdAt: Date;
  updatedAt: Date;
  createdById: string;
  updatedById?: string;
}
```

#### API Endpoints:
- `GET /api/cases` - Search/list cases (paginated)
- `GET /api/cases/{id}` - Get case details
- `POST /api/cases` - Create case
- `PUT /api/cases/{id}` - Update case
- `DELETE /api/cases/{id}` - Delete case
- `PUT /api/cases/{id}/status` - Update case status
- `PUT /api/cases/{id}/priority` - Update priority
- `POST /api/cases/{id}/assign` - Assign worker
- `POST /api/cases/{id}/close` - Close case
- `POST /api/cases/{id}/reopen` - Reopen case
- `GET /api/cases/{id}/activities` - Get activity log
- `GET /api/cases/my-cases` - Get current user's cases

---

### 4.5 Case Assignments Module

#### Features:
- **Three View Modes**: Unassigned, By Worker, Workload Overview
- **Bulk Assignment**: Assign multiple cases at once
- **Worker Statistics**: View workload per worker
- **Capacity Management**: Track worker capacity
- **Pending Referrals**: See pending referrals per worker
- **Overdue Tasks**: Track overdue items

#### View Modes:

**1. Unassigned Cases View**
```
Shows:
- All cases without assigned primary worker
- Case number, title, person name, priority
- Bulk selection for assignment
- Quick assign to worker

Actions:
- Select multiple cases
- Assign to selected worker
- View case details
```

**2. By Worker View**
```
Shows:
- Cases grouped by assigned worker
- Worker name and total case count
- Cases list per worker
- Filter by status, priority

Actions:
- Reassign cases between workers
- View worker details
- Filter and search
```

**3. Workload Overview**
```
Shows:
- Worker statistics table
- Total cases per worker
- Active cases count
- Pending referrals count
- Overdue tasks count
- Capacity indicator

Actions:
- Sort by workload metrics
- Click worker to see their cases
- Balance workload
```

#### API Endpoints:
- `GET /api/cases/unassigned` - Get unassigned cases
- `GET /api/cases/by-worker` - Get cases grouped by worker
- `GET /api/cases/worker-stats` - Get worker workload statistics
- `POST /api/cases/bulk-assign` - Bulk assign cases

---

### 4.6 Case Notes Module

#### Features:
- **Note Types**: Assessment, Progress, Contact, Incident, Other
- **Approval Workflow**: Supervisor approval for certain notes
- **Private Notes**: Mark notes as private
- **Follow-up Tracking**: Set follow-up requirements
- **Comments**: Add comments to notes
- **Search & Filter**: Find notes by content, type, date

#### Key Functions:
```
✓ Create case note
✓ View all notes for a case
✓ Edit own notes
✓ Delete notes (admin only)
✓ Approve/reject notes
✓ Mark follow-up completed
✓ Add comments to notes
✓ Search notes
✓ Filter by type, status, author
```

#### Data Model:
```typescript
CaseNote {
  id: string;
  caseId: string;

  // Content
  title: string;
  content: string;
  noteType: NoteType; // Assessment, Progress, Contact, Incident

  // Status
  isPrivate: boolean;
  isApproved: boolean;
  approvedBy?: string;
  approvedDate?: Date;
  rejectionReason?: string;

  // Follow-up
  requiresFollowUp: boolean;
  followUpDate?: Date;
  followUpCompleted: boolean;

  // Author
  authorId: string;
  authorName: string;

  // System Fields
  createdAt: Date;
  updatedAt: Date;
}
```

#### API Endpoints:
- `GET /api/case-notes` - Search case notes
- `GET /api/case-notes/case/{caseId}` - Get notes for case
- `GET /api/case-notes/{id}` - Get note details
- `POST /api/case-notes` - Create note
- `PUT /api/case-notes/{id}` - Update note
- `DELETE /api/case-notes/{id}` - Delete note
- `POST /api/case-notes/{id}/approve` - Approve note
- `POST /api/case-notes/{id}/reject` - Reject note
- `POST /api/case-notes/{id}/follow-up/complete` - Mark follow-up complete
- `POST /api/case-notes/{id}/comments` - Add comment

---

### 4.7 Case Documents Module

#### Features:
- **Document Upload**: Upload files up to 10MB
- **Document Types**: ID, Medical, Financial, Legal, Assessment, etc.
- **Approval Workflow**: Require approval for certain document types
- **Expiry Tracking**: Alert on expiring documents
- **Version Control**: Track document versions
- **Secure Storage**: Encrypted storage with access logging
- **Download & Preview**: Download or preview documents

#### Key Functions:
```
✓ Upload document
✓ Create document metadata
✓ Download document
✓ Delete document
✓ Approve/reject document
✓ Track expiring documents
✓ Search documents
✓ Filter by type, status, date
✓ View pending approvals
```

#### Supported File Types:
- Documents: `.pdf`, `.doc`, `.docx`
- Images: `.jpg`, `.jpeg`, `.png`
- Spreadsheets: `.xlsx`, `.xls`
- Other: As configured

#### Data Model:
```typescript
CaseDocument {
  id: string;
  caseId: string;

  // Document Information
  documentName: string;
  documentType: DocumentType; // ID, Medical, Financial, etc.
  description?: string;
  category?: string;

  // File Information
  filePath: string;
  fileSize: number;
  contentType: string;

  // Metadata
  expiryDate?: Date;
  isConfidential: boolean;
  tags?: string[];
  version: number;

  // Approval
  isApproved: boolean;
  approvedBy?: string;
  approvedDate?: Date;
  rejectionReason?: string;

  // Upload Information
  uploadedBy: string;
  uploadedByName: string;
  uploadedDate: Date;
}
```

#### API Endpoints:
- `GET /api/case-documents` - Search documents
- `GET /api/case-documents/case/{caseId}` - Get documents for case
- `GET /api/case-documents/{id}` - Get document metadata
- `POST /api/case-documents` - Create document record
- `PUT /api/case-documents/{id}` - Update document metadata
- `DELETE /api/case-documents/{id}` - Delete document
- `POST /api/case-documents/{id}/upload` - Upload file
- `GET /api/case-documents/{id}/download` - Download file
- `POST /api/case-documents/{id}/approve` - Approve document
- `POST /api/case-documents/{id}/reject` - Reject document
- `GET /api/case-documents/pending-approvals` - Get pending approvals
- `GET /api/case-documents/expiring` - Get expiring documents

---

### 4.8 Services Management Module

#### Features:
- **Service Directory**: Comprehensive catalog of available services
- **Service Categories**: Organize services by category
- **Provider Management**: Track service providers
- **Eligibility Criteria**: Define who can access services
- **Capacity Tracking**: Monitor service capacity
- **Service Areas**: Geographic coverage
- **Waiting Lists**: Manage waiting lists

#### Key Functions:
```
✓ Create service
✓ View service directory
✓ Search services by name, category, location
✓ Filter by type, status, provider
✓ Edit service information
✓ Set eligibility criteria
✓ Track service capacity
✓ Manage waiting list
✓ Activate/deactivate service
```

#### Service Types:
- Medical
- Rehabilitation
- Educational
- Vocational
- Assistive Technology
- Social Support
- Housing
- Transport
- Financial Assistance
- Legal Services
- Recreational
- Respite Care

#### Data Model:
```typescript
Service {
  id: string;
  name: string;
  description: string;

  // Classification
  serviceType: ServiceType;
  categoryId: string;

  // Provider
  organizationId: string; // Provider organization
  contactPerson: string;
  contactNumber: string;
  emailAddress: string;

  // Location
  address: string;
  city: string;
  province: Province;
  serviceArea: string[]; // Areas covered

  // Availability
  isActive: boolean;
  hasCapacity: boolean;
  currentCapacity: number;
  maxCapacity: number;
  waitingListCount: number;

  // Eligibility
  eligibilityCriteria?: string;
  minAge?: number;
  maxAge?: number;
  disabilityTypes?: string[];

  // System Fields
  createdAt: Date;
  updatedAt: Date;
}
```

#### API Endpoints:
- `GET /api/services` - Search/list services (paginated)
- `GET /api/services/{id}` - Get service details
- `POST /api/services` - Create service
- `PUT /api/services/{id}` - Update service
- `DELETE /api/services/{id}` - Delete service
- `GET /api/services/search` - Advanced search
- `GET /api/services/{id}/eligibility` - Check eligibility
- `GET /api/services/{id}/availability` - Check availability

---

### 4.9 Service Categories Module

#### Features:
- **Category Hierarchy**: Parent-child category structure
- **Category Management**: CRUD operations
- **Service Grouping**: Group services by category

#### Standard Categories:
- Health & Medical
- Rehabilitation Services
- Education & Training
- Employment Services
- Social Services
- Assistive Technology
- Housing & Accommodation
- Transport Services
- Financial Support
- Legal Services

#### API Endpoints:
- `GET /api/service-categories` - List all categories
- `GET /api/service-categories/{id}` - Get category details
- `POST /api/service-categories` - Create category
- `PUT /api/service-categories/{id}` - Update category
- `DELETE /api/service-categories/{id}` - Delete category

---

### 4.10 Service Referrals Module

#### Features:
- **Referral Creation**: Refer cases to services
- **Status Tracking**: Pending → In Progress → Completed/Cancelled
- **Priority Management**: Set referral priority
- **Follow-up Tracking**: Track referral outcomes
- **Pending Approvals**: Manage referrals requiring approval
- **Overdue Alerts**: Identify overdue referrals

#### Referral Lifecycle:
```
1. Created (Pending)
   ↓
2. Approved/Rejected
   ↓
3. In Progress
   ↓
4. Completed/Cancelled
```

#### Key Functions:
```
✓ Create service referral
✓ View all referrals
✓ View referrals by case
✓ View referrals by service
✓ Update referral status
✓ Add referral notes
✓ Track referral outcomes
✓ View pending referrals
✓ View overdue referrals
✓ Cancel referral
```

#### Data Model:
```typescript
ServiceReferral {
  id: string;
  caseId: string;
  serviceId: string;

  // Referral Information
  priority: Priority; // Low, Medium, High, Urgent
  reason: string;
  notes?: string;

  // Status
  status: ReferralStatus; // Pending, Approved, InProgress, Completed, Cancelled

  // Dates
  referredDate: Date;
  approvedDate?: Date;
  startDate?: Date;
  completedDate?: Date;

  // Outcome
  outcome?: string;
  outcomeNotes?: string;

  // Referrer
  referredBy: string;
  referredByName: string;

  // System Fields
  createdAt: Date;
  updatedAt: Date;
}
```

#### API Endpoints:
- `GET /api/service-referrals` - Search referrals (paginated)
- `GET /api/service-referrals/{id}` - Get referral details
- `GET /api/service-referrals/case/{caseId}` - Get referrals for case
- `POST /api/service-referrals` - Create referral
- `PUT /api/service-referrals/{id}` - Update referral
- `DELETE /api/service-referrals/{id}` - Delete referral
- `PUT /api/service-referrals/{id}/status` - Update status
- `GET /api/service-referrals/pending` - Get pending referrals
- `GET /api/service-referrals/overdue` - Get overdue referrals
- `POST /api/service-referrals/{id}/cancel` - Cancel referral

---

### 4.11 User Management Module

#### Features:
- **User CRUD**: Create, read, update, delete users
- **Role Assignment**: Assign roles to users
- **Organization Assignment**: Link users to organizations
- **Profile Management**: Manage user profiles
- **Password Management**: Reset passwords, force password change
- **Account Status**: Activate/deactivate accounts

#### Key Functions:
```
✓ Create user account
✓ View user list
✓ View user profile
✓ Edit user information
✓ Assign role
✓ Change user organization
✓ Reset user password
✓ Activate/deactivate account
✓ View user activity history
```

#### API Endpoints:
- `GET /api/users` - List users (paginated)
- `GET /api/users/{id}` - Get user details
- `POST /api/users` - Create user
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user
- `PUT /api/users/{id}/role` - Update user role
- `POST /api/users/{id}/reset-password` - Reset password
- `PUT /api/users/{id}/activate` - Activate account
- `PUT /api/users/{id}/deactivate` - Deactivate account

---

### 4.12 Case Activities Module

#### Features:
- **Activity Logging**: Automatic logging of all case activities
- **Activity Timeline**: Chronological view of activities
- **Activity Types**: Status changes, assignments, notes, documents, etc.
- **Audit Trail**: Complete audit trail for compliance

#### Activity Types:
- Case Created
- Case Updated
- Status Changed
- Priority Changed
- Worker Assigned
- Worker Reassigned
- Note Added
- Note Approved
- Document Uploaded
- Document Approved
- Referral Created
- Referral Status Changed
- Case Closed
- Case Reopened

#### API Endpoints:
- `GET /api/case-activities/case/{caseId}` - Get activities for case
- `GET /api/case-activities/{id}` - Get activity details

---

### 4.13 Reporting Module

#### Features:
- **Pre-built Reports**: Standard reports for common needs
- **Custom Reports**: Build custom reports
- **Export Options**: PDF, Excel, CSV
- **Scheduled Reports**: Schedule automatic report generation
- **Data Visualization**: Charts and graphs

#### Available Reports:

**1. Case Reports**
- Cases by Status
- Cases by Priority
- Cases by Worker
- Open Cases Report
- Closed Cases Report
- Case Aging Report

**2. Service Utilization Reports**
- Service Referrals by Service
- Service Referrals by Status
- Service Provider Performance
- Waiting List Report

**3. Worker Performance Reports**
- Cases per Worker
- Case Closure Rate
- Average Case Duration
- Worker Activity Report

**4. Organization Reports**
- Organization Summary
- Multi-organization Comparison
- Service Coverage Report

**5. Compliance Reports**
- POPIA Compliance Report
- Consent Status Report
- Document Expiry Report
- Overdue Tasks Report

#### API Endpoints:
- `GET /api/reports` - List available reports
- `GET /api/reports/{reportType}` - Generate report
- `POST /api/reports/custom` - Create custom report
- `GET /api/reports/{id}/export` - Export report

---

## 5. API Endpoints Reference

### Summary of All Endpoints

#### Authentication & Authorization
```
POST   /api/auth/register
POST   /api/auth/login
POST   /api/auth/refresh-token
POST   /api/auth/logout
POST   /api/auth/change-password
POST   /api/auth/forgot-password
POST   /api/auth/reset-password
GET    /api/auth/me
GET    /api/auth/permissions
```

#### Organizations
```
GET    /api/organizations
GET    /api/organizations/{id}
POST   /api/organizations
PUT    /api/organizations/{id}
DELETE /api/organizations/{id}
GET    /api/organizations/{id}/users
GET    /api/organizations/{id}/stats
```

#### Users
```
GET    /api/users
GET    /api/users/{id}
POST   /api/users
PUT    /api/users/{id}
DELETE /api/users/{id}
PUT    /api/users/{id}/role
POST   /api/users/{id}/reset-password
PUT    /api/users/{id}/activate
PUT    /api/users/{id}/deactivate
```

#### Persons
```
GET    /api/persons
GET    /api/persons/{id}
POST   /api/persons
PUT    /api/persons/{id}
DELETE /api/persons/{id}
GET    /api/persons/{id}/cases
GET    /api/persons/{id}/documents
POST   /api/persons/{id}/consent
GET    /api/persons/search
```

#### Cases
```
GET    /api/cases
GET    /api/cases/{id}
POST   /api/cases
PUT    /api/cases/{id}
DELETE /api/cases/{id}
PUT    /api/cases/{id}/status
PUT    /api/cases/{id}/priority
POST   /api/cases/{id}/assign
POST   /api/cases/{id}/close
POST   /api/cases/{id}/reopen
GET    /api/cases/{id}/activities
GET    /api/cases/my-cases
GET    /api/cases/unassigned
GET    /api/cases/by-worker
GET    /api/cases/worker-stats
POST   /api/cases/bulk-assign
```

#### Case Notes
```
GET    /api/case-notes
GET    /api/case-notes/case/{caseId}
GET    /api/case-notes/{id}
POST   /api/case-notes
PUT    /api/case-notes/{id}
DELETE /api/case-notes/{id}
POST   /api/case-notes/{id}/approve
POST   /api/case-notes/{id}/reject
POST   /api/case-notes/{id}/follow-up/complete
POST   /api/case-notes/{id}/comments
```

#### Case Documents
```
GET    /api/case-documents
GET    /api/case-documents/case/{caseId}
GET    /api/case-documents/{id}
POST   /api/case-documents
PUT    /api/case-documents/{id}
DELETE /api/case-documents/{id}
POST   /api/case-documents/{id}/upload
GET    /api/case-documents/{id}/download
POST   /api/case-documents/{id}/approve
POST   /api/case-documents/{id}/reject
GET    /api/case-documents/pending-approvals
GET    /api/case-documents/expiring
```

#### Services
```
GET    /api/services
GET    /api/services/{id}
POST   /api/services
PUT    /api/services/{id}
DELETE /api/services/{id}
GET    /api/services/search
GET    /api/services/{id}/eligibility
GET    /api/services/{id}/availability
```

#### Service Categories
```
GET    /api/service-categories
GET    /api/service-categories/{id}
POST   /api/service-categories
PUT    /api/service-categories/{id}
DELETE /api/service-categories/{id}
```

#### Service Referrals
```
GET    /api/service-referrals
GET    /api/service-referrals/{id}
GET    /api/service-referrals/case/{caseId}
POST   /api/service-referrals
PUT    /api/service-referrals/{id}
DELETE /api/service-referrals/{id}
PUT    /api/service-referrals/{id}/status
GET    /api/service-referrals/pending
GET    /api/service-referrals/overdue
POST   /api/service-referrals/{id}/cancel
```

#### Case Activities
```
GET    /api/case-activities/case/{caseId}
GET    /api/case-activities/{id}
```

#### Reports
```
GET    /api/reports
GET    /api/reports/{reportType}
POST   /api/reports/custom
GET    /api/reports/{id}/export
```

#### Files
```
POST   /api/files/upload
GET    /api/files/{id}/download
DELETE /api/files/{id}
```

---

## 6. Frontend Components

### Page Components Structure

```
src/app/pages/
│
├── auth/
│   ├── login.component
│   └── register.component
│
├── dashboard/
│   └── dashboard.component
│
├── organizations/
│   ├── organizations-list.component
│   ├── organization-profile.component
│   ├── create-organization.component
│   └── organization-dashboard.component
│
├── users/
│   ├── users-list.component
│   ├── create-user.component
│   └── edit-user.component
│
├── person/
│   ├── person-list.component
│   ├── person-form.component (create/edit)
│   └── person-detail.component
│
├── cases/
│   ├── case-list.component
│   ├── case-form.component (create/edit)
│   ├── case-detail.component (with tabs)
│   └── case-assignments.component (3 view modes)
│
├── services/
│   ├── services-list.component
│   ├── service-form.component (create/edit)
│   └── service-detail.component
│
├── service-categories/
│   ├── service-categories-list.component
│   └── service-category-form.component
│
├── service-referrals/
│   ├── service-referrals-list.component
│   ├── service-referral-form.component (create/edit)
│   └── service-referral-detail.component
│
└── user-profile/
    └── user-profile.component
```

### Key UI Features

#### Navigation
- **Sidebar**: Role-based menu items
- **Top Bar**: User menu, notifications, search
- **Breadcrumbs**: Navigation trail

#### Common Features
- **Search**: Real-time search across all lists
- **Filters**: Advanced filtering options
- **Pagination**: Server-side pagination
- **Sorting**: Column-based sorting
- **Export**: Export data to Excel/CSV
- **Bulk Actions**: Select multiple items for bulk operations

#### Form Features
- **Reactive Forms**: Angular reactive forms with validation
- **Validation**: Real-time client-side validation
- **Error Messages**: Clear, user-friendly error messages
- **Auto-save**: Draft saving (where applicable)
- **Required Fields**: Visual indicators for required fields

---

## 7. Business Workflows

### Workflow 1: Complete Case Management

```
1. Create Person Record
   ↓
2. Create Case for Person
   ↓
3. Assign Primary Worker
   ↓
4. Add Initial Assessment Note
   ↓
5. Upload Supporting Documents (ID, medical reports, etc.)
   ↓
6. Create Service Referrals
   ↓
7. Track Referral Progress
   ↓
8. Add Progress Notes
   ↓
9. Update Case Status (Open → In Progress)
   ↓
10. Complete Services
    ↓
11. Add Closure Notes
    ↓
12. Close Case with Outcome
```

### Workflow 2: Service Referral Process

```
1. Social Worker identifies service need
   ↓
2. Search service directory
   ↓
3. Check service eligibility
   ↓
4. Create service referral
   ↓
5. Referral goes to Pending (if approval required)
   ↓
6. Supervisor approves referral
   ↓
7. Referral forwarded to service provider
   ↓
8. Provider updates status to In Progress
   ↓
9. Service delivered
   ↓
10. Provider marks as Completed
    ↓
11. Social Worker adds outcome notes
    ↓
12. Case updated with service completion
```

### Workflow 3: Document Approval

```
1. Social Worker uploads document
   ↓
2. Document appears in "Pending Approvals"
   ↓
3. Supervisor receives notification
   ↓
4. Supervisor reviews document
   ↓
5a. Approve → Document becomes active
5b. Reject → Worker receives notification with reason
   ↓
6. If rejected, worker uploads corrected document
   ↓
7. Cycle repeats until approved
```

### Workflow 4: Multi-Organization Collaboration

```
1. Organization A creates person record
   ↓
2. Organization A requests data sharing with Organization B
   ↓
3. Person provides consent
   ↓
4. Data permission record created
   ↓
5. Organization B can now access specified data
   ↓
6. Organization B creates referral to their service
   ↓
7. Organizations collaborate on case
   ↓
8. All activities logged to both organizations
```

---

## 8. Data Management

### 8.1 Multi-Tenancy Implementation

**Organization-Level Isolation:**
- Each organization has a unique ID
- All data queries automatically filtered by organization
- SuperAdmin can access all organizations
- Organization data cannot be accessed by other organizations (without explicit permission)

**Implementation:**
```csharp
// Automatic organization filtering
public class OrganizationFilterAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var organizationId = context.HttpContext.User
            .FindFirst("organizationId")?.Value;

        // Apply filter to queries
        context.HttpContext.Items["OrganizationId"] = organizationId;
    }
}
```

### 8.2 Data Consent Management

**POPIA Compliance:**
- Explicit consent required for data access
- Consent tracked with date and version
- Right to withdraw consent
- Right to data portability
- Right to erasure (delete)

**Consent Types:**
- General data processing
- Data sharing with specific organizations
- Data sharing with service providers
- Use for research purposes
- Use for reporting purposes

### 8.3 Audit Logging

**All Logged Actions:**
- User authentication (login, logout, failed attempts)
- Data access (view, create, edit, delete)
- Permission changes
- Data sharing events
- Consent changes
- Case status changes
- Document access

**Audit Log Structure:**
```typescript
AuditLog {
  id: string;
  userId: string;
  organizationId: string;
  action: string;
  entityType: string;
  entityId: string;
  oldValue?: string;
  newValue?: string;
  ipAddress: string;
  userAgent: string;
  timestamp: Date;
}
```

### 8.4 Data Retention

**Retention Policies:**
- Active cases: Retained indefinitely
- Closed cases: Retained for 7 years (configurable)
- Audit logs: Retained for 7 years (compliance)
- Documents: Retained as per case retention
- Personal data: Deleted upon request (right to erasure)

### 8.5 Backup & Recovery

**Backup Strategy:**
- Daily automated backups
- Point-in-time recovery capability
- Offsite backup storage
- Backup encryption
- Regular restore testing

---

## 9. Reporting & Analytics

### 9.1 Dashboard Metrics

**Organization Dashboard:**
- Total active cases
- Cases by status (pie chart)
- Cases by priority (bar chart)
- New cases this month
- Closed cases this month
- Average case duration
- Active service referrals
- Pending approvals
- Overdue tasks

**Worker Dashboard:**
- My active cases
- My pending tasks
- Cases by status
- Recent activities
- Upcoming follow-ups
- Cases requiring attention

### 9.2 Report Categories

**Operational Reports:**
- Daily case summary
- Weekly activity report
- Monthly performance report
- Quarterly service utilization

**Management Reports:**
- Worker productivity report
- Organization performance
- Service provider analysis
- Budget vs. actual spending

**Compliance Reports:**
- POPIA compliance audit
- Data consent status
- Document expiry warnings
- Access log reports

### 9.3 Data Export

**Export Formats:**
- Excel (.xlsx)
- CSV
- PDF
- JSON (for API integrations)

**Export Options:**
- Export current view
- Export filtered results
- Export with selected columns
- Export with date range

---

## 10. Integration Points

### 10.1 External System Integration

**Supported Integrations:**

**1. SASSA (South African Social Security Agency)**
- Verify grant status
- Check disability status
- Validate identity numbers
- Sync grant information

**2. Department of Health**
- Share medical records
- Receive referrals
- Update service status
- Access health records

**3. Department of Home Affairs**
- Verify identity
- Check vital status
- Validate ID numbers
- Access address information

**4. Email Services**
- Send notifications
- Send password resets
- Send reports
- Send alerts

**5. SMS Services**
- Send appointment reminders
- Send status updates
- Send verification codes

### 10.2 API Integration

**REST API:**
- Full CRUD operations via API
- OAuth 2.0 authentication
- Rate limiting
- API versioning
- Swagger documentation

**Webhook Support:**
- Case status changes
- Referral updates
- Document uploads
- User activities

### 10.3 Data Import/Export

**Import Capabilities:**
- Bulk person import (CSV, Excel)
- Bulk case import
- Legacy data migration
- Template-based imports

**Export Capabilities:**
- Export to Excel
- Export to CSV
- Export to JSON
- Scheduled exports

---

## Appendices

### Appendix A: Enums Reference

```typescript
// User Roles
enum UserRole {
  SuperAdmin = 0,
  OrganizationAdmin = 1,
  Supervisor = 2,
  CaseManager = 3,
  SocialWorker = 4,
  ServiceCoordinator = 5,
  Assessor = 6,
  Viewer = 7
}

// Case Status
enum CaseStatus {
  Open = 0,
  InProgress = 1,
  PendingClosure = 2,
  Closed = 3,
  Resolved = 4,
  Archived = 5
}

// Priority
enum Priority {
  Low = 0,
  Medium = 1,
  High = 2,
  Urgent = 3
}

// Referral Status
enum ReferralStatus {
  Pending = 0,
  Approved = 1,
  Rejected = 2,
  InProgress = 3,
  Completed = 4,
  Cancelled = 5
}

// South African Provinces
enum Province {
  EasternCape = 0,
  FreeState = 1,
  Gauteng = 2,
  KwaZuluNatal = 3,
  Limpopo = 4,
  Mpumalanga = 5,
  NorthWest = 6,
  NorthernCape = 7,
  WesternCape = 8
}

// Disability Types
enum DisabilityType {
  Physical = 0,
  Visual = 1,
  Hearing = 2,
  Intellectual = 3,
  Psychosocial = 4,
  Multiple = 5,
  Other = 6
}
```

### Appendix B: Configuration Settings

**Application Settings:**
```json
{
  "ApplicationSettings": {
    "ApplicationName": "Disability Services Management System",
    "Version": "1.0.0",
    "Environment": "Production",
    "EnableAuditLogging": true,
    "EnableDataEncryption": true
  },
  "FileStorage": {
    "BasePath": "uploads",
    "MaxFileSize": 10485760,
    "AllowedExtensions": [".pdf", ".doc", ".docx", ".jpg", ".png", ".xlsx"]
  },
  "Pagination": {
    "DefaultPageSize": 20,
    "MaxPageSize": 100
  },
  "CaseManagement": {
    "AutoGenerateCaseNumber": true,
    "CaseNumberPrefix": "CASE",
    "RequireApprovalForClosure": true,
    "DefaultCasePriority": "Medium"
  }
}
```

---

## Conclusion

This Disability Services Management System provides a comprehensive solution for managing disability services across South Africa. With its multi-tenant architecture, role-based access control, and POPIA compliance features, it enables organizations to efficiently deliver services while maintaining data security and privacy.

### Key Strengths:
✅ **Comprehensive**: Covers entire case management lifecycle
✅ **Secure**: Multi-layer security with encryption and audit trails
✅ **Compliant**: POPIA compliance built-in
✅ **Scalable**: Multi-tenant architecture supports growth
✅ **User-friendly**: Intuitive interface with role-based views
✅ **Integrated**: APIs for external system integration
✅ **Auditable**: Complete audit trail for compliance

### Support & Documentation:
- **API Documentation**: Available at `/swagger`
- **User Guide**: [TESTING_GUIDE.md](TESTING_GUIDE.md)
- **Technical Documentation**: [README.md](README.md)
- **Source Code**: GitHub repository

---

**Document Version:** 1.0
**Last Updated:** January 2026
**Maintained By:** Development Team
