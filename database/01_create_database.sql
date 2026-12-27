-- ============================================================================
-- 01_create_database.sql
-- Purpose : Create the distribution_erp PostgreSQL database safely.
-- Safety  : Does NOT drop or overwrite an existing database.
-- Mode    : Modifies server catalog (creates database if missing).
-- Execution: Run connected to the default 'postgres' database as a superuser
--            or a role with CREATEDB privilege.
--            In psql: \i 01_create_database.sql
-- ============================================================================

SELECT 'CREATE DATABASE distribution_erp
    WITH
    ENCODING = ''UTF8''
    TEMPLATE = template0;'
WHERE NOT EXISTS (
    SELECT 1
    FROM pg_database
    WHERE datname = 'distribution_erp'
)\gexec

-- Note for pgAdmin Query Tool users:
-- pgAdmin does not support psql's \gexec meta-command.
-- If using pgAdmin, run the following statement manually only if the database
-- does not already exist:
--
-- CREATE DATABASE distribution_erp
--     WITH ENCODING = 'UTF8' TEMPLATE = template0;
