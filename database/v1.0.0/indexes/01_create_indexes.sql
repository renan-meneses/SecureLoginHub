-- Users
CREATE UNIQUE INDEX ix_users_email ON users(email);

-- Refresh Tokens
CREATE UNIQUE INDEX ix_refresh_tokens_token_hash ON refresh_tokens(token_hash);
CREATE INDEX ix_refresh_tokens_user_id ON refresh_tokens(user_id);
CREATE INDEX ix_refresh_tokens_expires_at ON refresh_tokens(expires_at);

-- Roles
CREATE UNIQUE INDEX ix_roles_name ON roles(name);

-- Permissions
CREATE UNIQUE INDEX ix_permissions_name ON permissions(name);

-- API Clients
CREATE UNIQUE INDEX ix_api_clients_name ON api_clients(name);
