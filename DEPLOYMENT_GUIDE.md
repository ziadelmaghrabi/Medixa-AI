# Monster API Deployment Guide with Local SQL Testing

## Database Configuration

**Production (Monster API):**
- **Server**: db58193.databaseasp.net
- **Database**: db58193
- **User**: db58193
- **Password**: 4q%NW-3m?5fB
- **Connection String**: `Server=db58193.databaseasp.net; Database=db58193; User Id=db58193; Password=4q%NW-3m?5fB; Encrypt=False; MultipleActiveResultSets=True;`

**Local Testing (Your SQL Server):**
- **Server**: (localdb)\MSSQLLocalDB
- **Database**: Medixa_AI_DB
- **Connection String**: `Server=(localdb)\MSSQLLocalDB;Database=Medixa_AI_DB;Trusted_Connection=true;TrustServerCertificate=true;`

## Configuration Files

1. **backend/Medixa-AI.Api/appsettings.json** - Currently set to Monster API (Production)
2. **backend/Medixa-AI.Api/appsettings.Development.json** - Currently set to Monster API (Production)
3. **backend/Medixa-AI.Api/Program.cs** - CORS policy updated to allow any origin

## Pre-Deployment Steps

### 1. Test Schema Locally First (Recommended)

Before deploying to Monster API, test the schema on your local SQL Server:

**Step 1: Temporarily switch to local database for testing**
```bash
# Edit appsettings.Development.json and change connection string to:
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=Medixa_AI_DB;Trusted_Connection=True;TrustServerCertificate=True;"
```

**Step 2: Run schema on local SQL Server**
```bash
# Create local database
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "CREATE DATABASE Medixa_AI_DB"

# Execute schema
sqlcmd -S "(localdb)\MSSQLLocalDB" -d "Medixa_AI_DB" -E -i backend\schema.sql
```

**Step 3: Test application locally**
```bash
cd backend/Medixa-AI.Api
dotnet run
```

**Step 4: Revert to Monster API connection string**
```bash
# Change appsettings.Development.json back to Monster API:
"DefaultConnection": "Server=db58193.databaseasp.net; Database=db58193; User Id=db58193; Password=4q%NW-3m?5fB; Encrypt=False; MultipleActiveResultSets=True;"
```

**Alternative: Skip local testing and go directly to Monster API**
If you prefer not to test locally, you can:
1. Initialize Monster API database using WebMSSQL (most reliable)
2. Deploy application directly to Monster API
3. Test on the live Monster API environment

### 2. Initialize Monster API Database

After local testing, initialize the production database:

**Option 1: Use WebMSSQL interface (Recommended - Most Reliable)**
1. Visit: https://webmssql.monsterasp.net
2. Login with Monster API credentials
3. Copy and paste contents of `backend/schema.sql`
4. Execute the script

**Option 2: Use your local SQL Server Management Studio to connect remotely**
⚠️ **Note**: Remote SSMS connection may fail due to network/firewall restrictions (Error 64). If you encounter connection errors, use Option 1 instead.

1. Open SSMS
2. Connect to: db58193.databaseasp.net
3. Authentication: SQL Server Authentication
4. Login: db58193
5. Password: 4q%NW-3m?5fB
6. Open `backend/schema.sql` and execute

**If SSMS remote connection fails:**
- Use WebMSSQL interface (Option 1)
- Or test schema locally first, then deploy schema via WebMSSQL

### 3. Build the Application

```bash
# Build backend
cd backend
dotnet build Medixa-AI.sln

# Build frontend
cd ../frontend
npm install
npm run build
```

### 3. Test Locally with Monster API Database

```bash
# Run backend
cd backend/Medixa-AI.Api
dotnet run
```

The application will automatically run migrations on startup (in Development mode) and seed initial data.

## Deployment to Monster API

### Option 1: Monster API Web Deploy

1. **Prepare the application**:
   - Build the frontend: `cd frontend && npm run build`
   - Publish the backend: `cd backend/Medixa-AI.Api && dotnet publish -c Release`

2. **Upload to Monster API**:
   - Use Monster API's deployment panel
   - Upload the published files from `backend/Medixa-AI.Api/bin/Release/net8.0/publish`
   - Ensure the `frontend/dist` folder is included in the deployment

3. **Configure Environment Variables** (if needed):
   - Set `ASPNETCORE_ENVIRONMENT` to `Production`
   - Connection string is already set in appsettings.json

### Option 2: FTP Deployment

1. **Build and publish**:
   ```bash
   cd backend/Medixa-AI.Api
   dotnet publish -c Release -o ./publish
   ```

2. **Upload via FTP**:
   - Connect to Monster API FTP server
   - Upload contents of `publish` folder
   - Upload frontend build from `frontend/dist` to appropriate location

## Post-Deployment Verification

### 1. Check Monster API Database Connection
- Use SSMS to connect to db58193.databaseasp.net and verify tables were created
- Or use WebMSSQL at https://webmssql.monsterasp.net
- Check that all 15 tables exist (Employees, Patients, LabTests, etc.)

### 2. Test API Endpoints
- Swagger UI: `https://your-monster-api-domain.com/swagger`
- Test authentication endpoints
- Verify CORS is working for your frontend domain

### 3. Test Frontend
- Ensure frontend loads correctly on Monster API domain
- Test login functionality
- Verify API calls are successful to Monster API database

## Important Notes

### Security Considerations
- The JWT key in appsettings.json should be changed for production
- Consider using environment variables for sensitive data
- Enable HTTPS in production
- Review and update CORS policy to specific domains instead of allowing all origins

### Database Management
- **Local Testing**: Use SQL Server Management Studio for local testing
- **Production**: Use WebMSSQL at https://webmssql.monsterasp.net or SSMS remote connection
- LocalDB databases are stored in: `%userprofile%\` folder
- Monster API database limit: 1024 MB (currently at 1% usage)

### Troubleshooting
- **Local Testing**: If migrations fail, ensure SQL Server LocalDB is installed
- **Monster API**: If remote SSMS connection fails, use WebMSSQL interface
- If CORS issues occur, verify the frontend domain is allowed
- Check application logs for runtime errors
- Ensure the database collation (SQL_Latin1_General_CP1_CI_AS) matches schema expectations

## Frontend Configuration

**For Local Testing:**
Update `frontend/.env`:
```env
VITE_API_URL=http://localhost:5000/api
VITE_GOOGLE_CLIENT_ID=
```

**For Monster API Production:**
Update `frontend/.env` before deployment:
```env
VITE_API_URL=https://your-monster-api-domain.com/api
VITE_GOOGLE_CLIENT_ID=your-google-client-id
```

## Quick Start

### Local Testing (with your SQL Server)
```bash
# 1. Switch to local connection in appsettings.Development.json
# 2. Run schema locally
sqlcmd -S "(localdb)\MSSQLLocalDB" -d "Medixa_AI_DB" -E -i backend\schema.sql

# 3. Start backend
cd backend/Medixa-AI.Api
dotnet run

# 4. Start frontend  
cd frontend
npm run dev
```

### Monster API Deployment
```bash
# 1. Initialize Monster API database using SSMS or WebMSSQL
# 2. Build frontend
cd frontend
npm run build

# 3. Publish backend
cd ../backend/Medixa-AI.Api
dotnet publish -c Release

# 4. Deploy to Monster API using their deployment panel
```

## Current Status

✅ Connection strings configured for Monster API production
✅ CORS policy updated for deployment flexibility
✅ Database schema verified (schema.sql exists)
✅ Entity Framework migrations configured
✅ Instructions provided for local SQL Server testing
✅ Ready for deployment after Monster API database initialization
