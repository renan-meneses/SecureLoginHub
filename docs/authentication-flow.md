# Authentication Flow

## Register Flow

1. Client sends `POST /api/v1/auth/register` with FullName, Email, Password
2. Controller delegates to `RegisterUserCommand` via MediatR
3. Handler checks if email already exists
4. Password is hashed using BCrypt
5. User entity is created and persisted
6. Response returns user ID, name, email, and creation timestamp

## Login Flow

1. Client sends `POST /api/v1/auth/login` with Email, Password
2. Controller delegates to `LoginCommand` via MediatR
3. Handler retrieves user by email
4. Verifies password hash using BCrypt
5. Updates last login timestamp
6. Creates `Access` aggregate with user info, roles, permissions
7. Generates JWT access token
8. Generates refresh token (hashed before storage)
9. Persists refresh token in database
10. Returns access token, refresh token, expiration, and user info

## JWT Generation

- Uses HMAC-SHA256 signing
- Contains claims: NameIdentifier, Email, Name, roles, permissions
- Configurable expiration (default 15 minutes)
- Configured via JwtTokenSettings (Issuer, Audience, Secret)

## Refresh Token Flow

1. Client sends `POST /api/v1/auth/refresh-token` with refresh token
2. Handler hashes the provided refresh token
3. Looks up stored token by hash
4. Validates token is not revoked or expired
5. Marks old token as revoked (token rotation)
6. Creates and persists new refresh token
7. Generates new JWT access token
8. Returns new access token, refresh token, and expiration

## Logout Flow

1. Client sends `POST /api/v1/auth/logout` with refresh token
2. Handler hashes the refresh token
3. Revokes the stored refresh token if found
4. Future refresh attempts with this token will fail

## Change Password Flow

1. Client sends `POST /api/v1/auth/change-password` with current and new passwords
2. Handler gets current user from JWT claims
3. Verifies current password hash
4. Hashes new password and updates user

## API Client Access Key Validation

1. Client sends `POST /api/v1/api-clients/validate-access-key` with Name and AccessKey
2. Handler retrieves API client by name
3. Validates client is active
4. Verifies access key hash using BCrypt
5. Returns validation result with client ID and name
