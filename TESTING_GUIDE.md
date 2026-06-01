# Disability Services Management System - Testing Guide

## Table of Contents
1. [Prerequisites](#prerequisites)
2. [Environment Setup](#environment-setup)
3. [Backend API Testing](#backend-api-testing)
4. [Frontend Application Testing](#frontend-application-testing)
5. [Integration Testing](#integration-testing)
6. [Test Cases by Module](#test-cases-by-module)
7. [Common Issues and Solutions](#common-issues-and-solutions)

---

## Prerequisites

### Required Software
- ✅ .NET 8.0 SDK or later
- ✅ Node.js 18.x or later
- ✅ Angular CLI 17.x or later
- ✅ SQL Server (LocalDB or full instance)
- ✅ Redis (optional, for caching)
- ✅ Web Browser (Chrome, Edge, or Firefox)
- ✅ API Testing Tool (Postman, Insomnia, or similar)

### Environment Variables
Create `appsettings.Development.json` in the API project if not exists with:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DisabilityServices;Trusted_Connection=true;MultipleActiveResultSets=true"
  },
  "FileStorage": {
    "BasePath": "uploads",
    "AllowedExtensions": [".pdf", ".doc", ".docx", ".jpg", ".png", ".xlsx"],
    "MaxFileSize": 10485760
  }
}
```

---

## Environment Setup

### 1. Backend Setup

#### Step 1: Database Setup
```bash
cd DisabilityServices.API
dotnet ef database update
```

**Expected Result:** Database created successfully with all tables

#### Step 2: Start Backend API
```bash
cd DisabilityServices.API
dotnet run
```

**Expected Result:**
- API starts on `http://localhost:5227`
- Console shows: "Disability Services API starting up..."
- No errors in console

#### Step 3: Verify API Health
Open browser and navigate to:
- `http://localhost:5227/swagger`

**Expected Result:** Swagger UI loads with all API endpoints listed

### 2. Frontend Setup

#### Step 1: Install Dependencies
```bash
cd disability-services-ui
npm install
```

**Expected Result:** All packages installed without errors

#### Step 2: Start Frontend
```bash
npm start
# OR
ng serve
```

**Expected Result:**
- Application compiles successfully
- Runs on `http://localhost:4200`
- No compilation errors

#### Step 3: Verify Frontend Loads
Open browser and navigate to:
- `http://localhost:4200`

**Expected Result:** Login page displays

---

## Backend API Testing

### 1. Authentication Testing

#### Test Case 1.1: User Login
**Endpoint:** `POST /api/auth/login`

**Request Body:**
```json
{
  "email": "admin@example.com",
  "password": "Admin@123"
}
```

**Expected Response:**
- Status: 200 OK
- Body contains:
  - `token`: JWT token string
  - `user`: User object with id, email, name, roles
  - `expiresAt`: Token expiration timestamp

**Steps:**
1. Open Swagger or Postman
2. Send POST request to `/api/auth/login`
3. Verify response contains valid JWT token
4. Copy token for subsequent requests

#### Test Case 1.2: Invalid Login
**Request Body:**
```json
{
  "email": "admin@example.com",
  "password": "WrongPassword"
}
```

**Expected Response:**
- Status: 401 Unauthorized
- Error message about invalid credentials

### 2. Persons API Testing

#### Test Case 2.1: Get All Persons
**Endpoint:** `GET /api/persons`

**Headers:**
```
Authorization: Bearer {token_from_login}
```

**Expected Response:**
- Status: 200 OK
- Array of person objects
- Each person has: id, firstName, lastName, identityNumber, etc.

#### Test Case 2.2: Create Person
**Endpoint:** `POST /api/persons`

**Request Body:**
```json
{
  "firstName": "John",
  "lastName": "Doe",
  "identityNumber": "8901015800081",
  "dateOfBirth": "1989-01-01",
  "gender": "Male",
  "contactNumber": "0821234567",
  "emailAddress": "john.doe@example.com",
  "address": "123 Main St",
  "city": "Cape Town",
  "province": "WesternCape",
  "postalCode": "8001"
}
```

**Expected Response:**
- Status: 201 Created
- Person object with generated `id`
- Location header with URL to new person

#### Test Case 2.3: Get Person by ID
**Endpoint:** `GET /api/persons/{id}`

**Expected Response:**
- Status: 200 OK
- Full person details

#### Test Case 2.4: Update Person
**Endpoint:** `PUT /api/persons/{id}`

**Request Body:** (similar to create, with changes)

**Expected Response:**
- Status: 200 OK
- Updated person object

### 3. Cases API Testing

#### Test Case 3.1: Create Case
**Endpoint:** `POST /api/cases`

**Request Body:**
```json
{
  "personId": "{person_id_from_previous_test}",
  "title": "Social Grant Application Assistance",
  "description": "Client needs help applying for disability grant",
  "priority": "High",
  "status": "Open"
}
```

**Expected Response:**
- Status: 201 Created
- Case object with generated `caseNumber`

#### Test Case 3.2: Get Case Details
**Endpoint:** `GET /api/cases/{id}`

**Expected Response:**
- Status: 200 OK
- Full case details including:
  - Basic info
  - Person details
  - Service referrals
  - Case notes
  - Documents
  - Assessments
  - Activity log

#### Test Case 3.3: Update Case Status
**Endpoint:** `PUT /api/cases/{id}/status`

**Request Body:**
```json
{
  "status": "InProgress",
  "reason": "Initial assessment completed"
}
```

**Expected Response:**
- Status: 200 OK
- Updated case with new status

### 4. Services API Testing

#### Test Case 4.1: Get All Services
**Endpoint:** `GET /api/services`

**Expected Response:**
- Status: 200 OK
- Paginated list of services
- Each service has: name, description, category, provider organization

#### Test Case 4.2: Search Services
**Endpoint:** `GET /api/services?searchTerm=medical&isActive=true`

**Expected Response:**
- Status: 200 OK
- Filtered list of services matching criteria

### 5. Service Referrals API Testing

#### Test Case 5.1: Create Service Referral
**Endpoint:** `POST /api/service-referrals`

**Request Body:**
```json
{
  "caseId": "{case_id}",
  "serviceId": "{service_id}",
  "priority": "High",
  "reason": "Client requires medical assessment"
}
```

**Expected Response:**
- Status: 201 Created
- Referral object with status "Pending"

#### Test Case 5.2: Get Service Referrals
**Endpoint:** `GET /api/service-referrals`

**Expected Response:**
- Status: 200 OK
- List of service referrals

### 6. Case Notes API Testing

#### Test Case 6.1: Add Case Note
**Endpoint:** `POST /api/case-notes`

**Request Body:**
```json
{
  "caseId": "{case_id}",
  "title": "Initial Assessment",
  "content": "Client is cooperative and eager to receive assistance.",
  "noteType": "Assessment",
  "isPrivate": false
}
```

**Expected Response:**
- Status: 201 Created
- Note object with author information

### 7. Case Documents API Testing

#### Test Case 7.1: Create Document Record
**Endpoint:** `POST /api/case-documents`

**Request Body:**
```json
{
  "caseId": "{case_id}",
  "documentName": "ID Document.pdf",
  "documentType": "ID Document",
  "contentType": "application/pdf",
  "description": "Copy of client's ID"
}
```

**Expected Response:**
- Status: 201 Created
- Document metadata created

#### Test Case 7.2: Upload Document File
**Endpoint:** `POST /api/case-documents/{id}/upload`

**Request:** Multipart form-data with file

**Expected Response:**
- Status: 200 OK
- File uploaded successfully

#### Test Case 7.3: Download Document
**Endpoint:** `GET /api/case-documents/{id}/download`

**Expected Response:**
- Status: 200 OK
- File download starts
- Correct content-type header

---

## Frontend Application Testing

### 1. Authentication Flow

#### Test Case F1.1: Login
**Steps:**
1. Navigate to `http://localhost:4200`
2. Enter valid credentials
3. Click "Login"

**Expected Result:**
- Redirects to dashboard
- User menu shows logged-in user name
- Sidebar shows appropriate menu items for user role

#### Test Case F1.2: Invalid Login
**Steps:**
1. Enter invalid credentials
2. Click "Login"

**Expected Result:**
- Error message displayed
- Stays on login page
- No redirect

#### Test Case F1.3: Logout
**Steps:**
1. Login successfully
2. Click user menu → Logout

**Expected Result:**
- Redirects to login page
- Session cleared
- Cannot access protected routes

### 2. Persons Management

#### Test Case F2.1: View Persons List
**Steps:**
1. Login as admin
2. Navigate to "Persons" menu

**Expected Result:**
- List of persons displays
- Search box visible
- "Add Person" button visible (if authorized)
- Pagination controls present

#### Test Case F2.2: Search Persons
**Steps:**
1. On Persons page
2. Enter search term in search box
3. Press Enter or click search

**Expected Result:**
- List filters to matching results
- Shows "No results" if no matches

#### Test Case F2.3: Create Person
**Steps:**
1. Click "Add Person"
2. Fill all required fields
3. Click "Save"

**Expected Result:**
- Success message displayed
- Redirects to person detail page or list
- New person appears in list

#### Test Case F2.4: Validation Errors
**Steps:**
1. Click "Add Person"
2. Leave required fields empty
3. Click "Save"

**Expected Result:**
- Error messages show for required fields
- Form doesn't submit
- Fields highlighted in red

#### Test Case F2.5: View Person Details
**Steps:**
1. Click on a person in the list

**Expected Result:**
- Person detail page loads
- All information displayed correctly
- Tabs show: Overview, Cases, Documents, History

#### Test Case F2.6: Edit Person
**Steps:**
1. On person detail page
2. Click "Edit"
3. Modify fields
4. Click "Save"

**Expected Result:**
- Changes saved successfully
- Detail page updates with new values
- Success message displayed

### 3. Cases Management

#### Test Case F3.1: View Cases List
**Steps:**
1. Navigate to "Cases" menu

**Expected Result:**
- List of cases displays
- Shows: Case Number, Title, Status, Priority, Assigned Worker
- Filter options visible

#### Test Case F3.2: Filter Cases by Status
**Steps:**
1. On Cases page
2. Select status filter (e.g., "Open")

**Expected Result:**
- List updates to show only cases with selected status

#### Test Case F3.3: Create Case
**Steps:**
1. Click "New Case"
2. Select person
3. Fill in case details
4. Click "Create"

**Expected Result:**
- Case created with unique case number
- Redirects to case detail page
- Success message displayed

#### Test Case F3.4: View Case Details
**Steps:**
1. Click on a case from the list

**Expected Result:**
- Case detail page loads with tabs:
  - Overview: Basic info, person details, status
  - Referrals: Service referrals list
  - Notes: Case notes
  - Documents: Uploaded documents
  - Assessments: Assessment records
  - Activity: Activity timeline

#### Test Case F3.5: Add Service Referral
**Steps:**
1. On case detail page
2. Go to Referrals tab
3. Click "Add Referral" (or "Add First Referral" if empty)

**Expected Result:**
- Modal or form opens
- Can select service
- Can set priority and notes
- Save creates referral

#### Test Case F3.6: Add Case Note
**Steps:**
1. On case detail page
2. Go to Notes tab
3. Click "Add Note"
4. Fill in title and content
5. Save

**Expected Result:**
- Note added to list
- Shows author and timestamp
- Shows approval status if applicable

#### Test Case F3.7: Upload Document
**Steps:**
1. On case detail page
2. Go to Documents tab
3. Click "Upload Document"
4. Select file
5. Choose document type
6. Upload

**Expected Result:**
- Document uploads successfully
- Appears in documents list
- Shows file name, type, upload date
- Can download or delete

#### Test Case F3.8: Update Case Status
**Steps:**
1. On case detail page
2. Click status dropdown or "Change Status"
3. Select new status
4. Provide reason if required
5. Confirm

**Expected Result:**
- Status updates
- Activity log shows status change
- UI reflects new status

#### Test Case F3.9: Close Case
**Steps:**
1. On case detail page with open case
2. Click "Close Case"
3. Select closure reason
4. Provide outcome
5. Confirm

**Expected Result:**
- Case status changes to "Closed"
- Closure date recorded
- Cannot add new referrals/notes (based on business rules)
- Activity log shows closure

#### Test Case F3.10: Assign Worker
**Steps:**
1. On case detail page
2. Click "Assign Worker"
3. Select primary worker from list
4. Optionally select secondary worker
5. Save

**Expected Result:**
- Worker(s) assigned to case
- Names displayed in case overview
- Activity log shows assignment

### 4. Case Assignments

#### Test Case F4.1: View Case Assignments
**Steps:**
1. Login as supervisor/admin
2. Navigate to "Case Assignments"

**Expected Result:**
- Three view modes available: Unassigned, By Worker, Workload
- Can switch between views
- Shows cases and worker statistics

#### Test Case F4.2: Assign Unassigned Cases
**Steps:**
1. On Case Assignments page
2. Switch to "Unassigned" view
3. Select one or more cases
4. Select worker from dropdown
5. Click "Assign Selected"

**Expected Result:**
- Cases assigned to selected worker
- Cases removed from unassigned list
- Success message displayed

#### Test Case F4.3: View Worker Workload
**Steps:**
1. On Case Assignments page
2. Switch to "Workload" view

**Expected Result:**
- Shows all workers with statistics:
  - Total cases
  - Active cases
  - Pending referrals
  - Overdue tasks
- Can click to see worker's cases

### 5. Services Management

#### Test Case F5.1: View Services
**Steps:**
1. Navigate to "Services" → "All Services"

**Expected Result:**
- Grid or list view of services
- Shows: Name, Category, Provider, Status
- Search and filter options
- View toggle (grid/list)

#### Test Case F5.2: Search Services
**Steps:**
1. On Services page
2. Enter search term
3. Apply filters (category, type, location)

**Expected Result:**
- Results update in real-time
- Shows matching services only

#### Test Case F5.3: View Service Details
**Steps:**
1. Click on a service

**Expected Result:**
- Detail page shows:
  - Service name, description
  - Provider organization
  - Location and coverage
  - Eligibility criteria
  - Contact information
  - Capacity and waiting list

#### Test Case F5.4: Create Service (Admin)
**Steps:**
1. Login as admin/coordinator
2. Navigate to Services
3. Click "Add Service"
4. Fill in required fields
5. Save

**Expected Result:**
- Service created
- Appears in services list
- Success message

### 6. Service Categories

#### Test Case F6.1: Manage Categories
**Steps:**
1. Navigate to "Services" → "Categories"

**Expected Result:**
- List of service categories
- Can add, edit, delete categories (if authorized)

---

## Integration Testing

### Workflow Test 1: Complete Case Lifecycle

**Scenario:** Create a person, open a case, add referral, add notes, upload documents, close case

**Steps:**
1. **Create Person**
   - Login as admin
   - Navigate to Persons
   - Create new person with all details
   - Verify person created

2. **Open Case**
   - From person detail page, click "Create Case"
   - OR navigate to Cases → New Case
   - Fill case details
   - Verify case created with case number

3. **Add Service Referral**
   - On case detail page → Referrals tab
   - Add referral to a service
   - Verify referral appears with "Pending" status

4. **Add Case Note**
   - Go to Notes tab
   - Add initial assessment note
   - Verify note appears with timestamp and author

5. **Upload Document**
   - Go to Documents tab
   - Upload ID document
   - Verify document appears and can be downloaded

6. **Update Case Status**
   - Change status to "In Progress"
   - Verify activity log shows status change

7. **Complete Referral**
   - Go back to Referrals tab
   - Update referral status to "Completed"
   - Add completion notes

8. **Close Case**
   - Click "Close Case"
   - Provide closure reason: "Services completed successfully"
   - Select outcome: "Positive"
   - Verify case closed
   - Verify closure date set
   - Verify activity log shows closure

**Expected Result:**
- Complete audit trail in activity log
- All data persisted correctly
- Person has one closed case in their history

### Workflow Test 2: Service Referral Flow

**Scenario:** Search for services, create referral, track referral status

**Steps:**
1. **Search Services**
   - Navigate to Services
   - Search for "medical" services
   - Filter by location
   - Verify results

2. **Create Referral**
   - Select a service
   - From service detail, click "Refer Client"
   - Select case
   - Set priority
   - Add notes
   - Create referral

3. **Track Referral**
   - Navigate to Service Referrals
   - Find the referral
   - Update status to "In Progress"
   - Add follow-up notes

4. **Complete Referral**
   - Update status to "Completed"
   - Add outcome notes
   - Set completion date

**Expected Result:**
- Referral visible in both case and service views
- Status transitions tracked
- Notifications sent (if configured)

### Workflow Test 3: Multi-User Scenario

**Scenario:** Admin assigns case, social worker works on it, supervisor approves

**Steps:**
1. **Admin Creates and Assigns**
   - Login as admin
   - Create person and case
   - Assign to social worker
   - Logout

2. **Social Worker Actions**
   - Login as social worker
   - View "My Cases"
   - Find assigned case
   - Add assessment note
   - Create service referrals
   - Upload documents
   - Logout

3. **Supervisor Review**
   - Login as supervisor
   - View pending approvals
   - Review case notes
   - Approve notes and documents
   - Verify approval status

**Expected Result:**
- Proper role-based access control
- Data visible to appropriate users
- Approval workflow functions correctly

---

## Test Cases by Module

### Module: Organizations

#### Test O1: View Organizations
- Navigate to Organizations menu
- Verify list displays
- Check pagination

#### Test O2: Create Organization
- Click "Add Organization"
- Fill required fields
- Verify creation

#### Test O3: Manage Organization Users
- Select organization
- Add users to organization
- Assign roles
- Verify access

### Module: Users & Roles

#### Test U1: Create User
- Navigate to Users
- Create new user
- Assign roles
- Verify login works

#### Test U2: Role-Based Access
- Login as different roles:
  - SuperAdmin: Full access
  - OrganizationAdmin: Org-level access
  - SocialWorker: Limited to own cases
  - Viewer: Read-only access
- Verify appropriate menu items and permissions

### Module: Reports (if implemented)

#### Test R1: Generate Case Report
- Navigate to Reports
- Select "Cases Report"
- Set date range
- Generate
- Verify data accuracy

#### Test R2: Export Report
- Generate report
- Export to Excel/PDF
- Verify file downloads

---

## Common Issues and Solutions

### Issue 1: API Not Starting
**Symptoms:**
- `dotnet run` fails
- Port already in use

**Solutions:**
```bash
# Check if port 5227 is in use
netstat -ano | findstr :5227

# Kill process if needed
taskkill /F /PID <process_id>

# Or change port in launchSettings.json
```

### Issue 2: Database Connection Error
**Symptoms:**
- "Cannot connect to database"
- Login fails

**Solutions:**
```bash
# Check connection string in appsettings.json
# Ensure SQL Server is running
# Run migrations
dotnet ef database update
```

### Issue 3: CORS Errors
**Symptoms:**
- API calls fail from frontend
- "CORS policy" errors in browser console

**Solutions:**
- Verify CORS is configured in Program.cs
- Check allowed origins include `http://localhost:4200`
- Restart API after changes

### Issue 4: JWT Token Expired
**Symptoms:**
- 401 Unauthorized errors
- Automatically logged out

**Solutions:**
- Login again to get new token
- Check token expiration settings
- Implement token refresh (if available)

### Issue 5: File Upload Fails
**Symptoms:**
- Documents don't upload
- 400/500 errors

**Solutions:**
- Check file size limits
- Verify allowed file extensions
- Ensure upload directory exists and has write permissions
- Check `FileStorage` configuration in appsettings.json

### Issue 6: Frontend Build Errors
**Symptoms:**
- `ng serve` fails
- Compilation errors

**Solutions:**
```bash
# Clear node_modules and reinstall
rm -rf node_modules package-lock.json
npm install

# Clear Angular cache
ng cache clean

# Check Node/Angular versions
node --version
ng version
```

### Issue 7: Missing Service Dependencies
**Symptoms:**
- "Unable to resolve service" errors
- Dependency injection failures

**Solutions:**
- Check Program.cs for service registrations
- Ensure all interfaces have implementations registered
- Verify correct service lifetimes (Scoped, Singleton, Transient)

---

## Performance Testing

### Test P1: Load Test - Concurrent Users
**Tools:** Apache JMeter, k6, or similar

**Steps:**
1. Configure 50 virtual users
2. Each user performs:
   - Login
   - View cases list
   - View case details
   - Create note
3. Run for 5 minutes
4. Monitor response times

**Expected Result:**
- Average response time < 2 seconds
- No errors
- Database connections properly managed

### Test P2: Stress Test - Large Data Sets
**Steps:**
1. Seed database with:
   - 1000 persons
   - 5000 cases
   - 10000 notes
2. Perform searches and filters
3. Monitor query performance

**Expected Result:**
- Search completes in < 3 seconds
- Pagination works smoothly
- No timeouts

---

## Security Testing

### Test S1: SQL Injection
**Steps:**
1. Try SQL injection in search fields:
   - `'; DROP TABLE Persons; --`
   - `1' OR '1'='1`

**Expected Result:**
- Inputs sanitized
- No SQL errors
- No data exposed

### Test S2: XSS Protection
**Steps:**
1. Try entering scripts in text fields:
   - `<script>alert('XSS')</script>`

**Expected Result:**
- Scripts escaped/sanitized
- No script execution
- Safe storage and display

### Test S3: Unauthorized Access
**Steps:**
1. Logout
2. Try accessing protected URLs directly
3. Try API calls without token

**Expected Result:**
- Redirects to login
- 401 Unauthorized responses
- No data exposed

### Test S4: File Upload Security
**Steps:**
1. Try uploading executable files (.exe, .bat)
2. Try uploading oversized files
3. Try path traversal in filenames

**Expected Result:**
- Invalid file types rejected
- File size limits enforced
- Filenames sanitized

---

## Regression Testing Checklist

Before each release, verify:

- [ ] All users can login
- [ ] CRUD operations work for all entities
- [ ] Search and filtering functional
- [ ] File uploads/downloads work
- [ ] Pagination works on all lists
- [ ] Role-based access enforced
- [ ] Validation errors display properly
- [ ] Success/error messages show
- [ ] Navigation works without errors
- [ ] Data persists correctly
- [ ] No console errors in browser
- [ ] No 500 errors in API logs
- [ ] Mobile responsiveness (if applicable)

---

## Test Data Setup

### Seed Data Script
Run to create test data:

```sql
-- Create test organization
INSERT INTO Organizations (Id, Name, Type, IsActive, CreatedAt)
VALUES (NEWID(), 'Test Organization', 'NGO', 1, GETDATE());

-- Create test users
-- (Implement based on your user creation logic)

-- Create test persons
-- Create test cases
-- Create test services
```

---

## Continuous Testing

### Automated Testing
Implement automated tests for:
- Unit tests for services
- Integration tests for APIs
- E2E tests for critical workflows

### CI/CD Integration
- Run tests on every commit
- Block merge if tests fail
- Generate test coverage reports

---

## Test Reporting

### Test Results Template
For each test cycle, document:
- Date and time
- Tester name
- Environment (Dev/Staging/Prod)
- Test cases executed
- Pass/Fail status
- Bugs found
- Screenshots of issues

### Bug Report Template
```markdown
**Bug ID:** #
**Title:** Brief description
**Priority:** High/Medium/Low
**Severity:** Critical/Major/Minor
**Steps to Reproduce:**
1.
2.
3.

**Expected Result:**
**Actual Result:**
**Screenshots:**
**Environment:** Browser, OS, Version
```

---

## Conclusion

This testing guide covers comprehensive testing scenarios for the Disability Services Management System. Follow these steps systematically to ensure quality and reliability.

**Key Recommendations:**
1. Test incrementally as features are developed
2. Maintain a test case repository
3. Automate repetitive tests
4. Perform regular regression testing
5. Document all issues found
6. Retest after bug fixes
7. Conduct user acceptance testing before release

**Questions or Issues?**
- Check application logs
- Review API responses in browser dev tools
- Consult the technical documentation
- Contact the development team
