-- Satu user dapat memiliki lebih dari satu skema.
-- Backup database sebelum menjalankan migration ini.

BEGIN;

LOCK TABLE auth.user_skema IN ACCESS EXCLUSIVE MODE;

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM auth.user_skema
        WHERE skema_id IS NULL
    ) THEN
        RAISE EXCEPTION
            'Migration dibatalkan: auth.user_skema memiliki skema_id NULL.';
    END IF;

    IF EXISTS (
        SELECT 1
        FROM auth.user_skema
        GROUP BY user_id, skema_id
        HAVING COUNT(*) > 1
    ) THEN
        RAISE EXCEPTION
            'Migration dibatalkan: terdapat pasangan user_id/skema_id duplikat.';
    END IF;
END
$$;

ALTER TABLE auth.user_skema
    ALTER COLUMN user_id DROP DEFAULT,
    ALTER COLUMN skema_id SET NOT NULL;

DO $$
DECLARE
    current_primary_key TEXT;
BEGIN
    SELECT constraint_name
      INTO current_primary_key
      FROM information_schema.table_constraints
     WHERE table_schema = 'auth'
       AND table_name = 'user_skema'
       AND constraint_type = 'PRIMARY KEY';

    IF current_primary_key IS NOT NULL THEN
        EXECUTE format(
            'ALTER TABLE auth.user_skema DROP CONSTRAINT %I',
            current_primary_key);
    END IF;
END
$$;

ALTER TABLE auth.user_skema
    ADD CONSTRAINT user_skema_pkey PRIMARY KEY (user_id, skema_id);

ALTER TABLE auth.user_skema
    ALTER COLUMN id DROP DEFAULT;

DROP SEQUENCE IF EXISTS auth.user_skema_id_seq;

-- Mempercepat join user berdasarkan pegawai saat login menggunakan NIP.
CREATE INDEX IF NOT EXISTS ix_user_pegawai_id
    ON auth."user" (pegawai_id);

COMMIT;