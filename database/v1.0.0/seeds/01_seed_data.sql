-- Seed roles
INSERT INTO roles (id, name, description, created_at, updated_at) VALUES
    (uuid_generate_v4(), 'admin', 'System administrator with full access', NOW(), NOW()),
    (uuid_generate_v4(), 'user', 'Standard user', NOW(), NOW());

-- Seed permissions
INSERT INTO permissions (id, name, description, created_at, updated_at) VALUES
    (uuid_generate_v4(), 'manage_users', 'Can manage users', NOW(), NOW()),
    (uuid_generate_v4(), 'manage_roles', 'Can manage roles', NOW(), NOW()),
    (uuid_generate_v4(), 'manage_permissions', 'Can manage permissions', NOW(), NOW()),
    (uuid_generate_v4(), 'manage_api_clients', 'Can manage API clients', NOW(), NOW());

-- Assign all permissions to admin role
INSERT INTO role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM roles r, permissions p
WHERE r.name = 'admin';
