-- Check constraints
ALTER TABLE users ADD CONSTRAINT chk_users_status CHECK (status IN ('active', 'inactive', 'suspended'));
ALTER TABLE api_clients ADD CONSTRAINT chk_api_clients_status CHECK (status IN ('active', 'inactive'));

-- Foreign key indexes (already covered by unique constraints on composite PKs)
