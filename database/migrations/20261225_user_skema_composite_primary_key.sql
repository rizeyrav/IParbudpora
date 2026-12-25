-- Mendukung satu user memiliki banyak skema.
-- Jalankan setelah backup dan pastikan tidak ada pasangan user_id/skema_id duplikat
-- atau skema_id NULL. Script sengaja gagal jika data perlu dibersihkan terlebih dahulu.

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
            'Migrasi dibatalkan: auth.user_skema memiliki skema_id NULL.';
    END IF;

    IF EXISTS (
        SELECT 1
        FROM auth.user_skema
        GROUP BY user_id, skema_id
        HAVING COUNT(*) > 1
    ) THEN
        RAISE EXCEPTION
            'Migrasi dibatalkan: terdapat pasangan user_id/skema_id duplikat.';
    END IF;
END
$$;

ALTER TABLE auth.user_skema
    ALTER COLUMN user_id DROP DEFAULT,
    ALTER COLUMN skema_id SET NOT NULL;

ALTER TABLE auth.user_skema
    DROP CONSTRAINT IF EXISTS user_skema_pkey;

ALTER TABLE auth.user_skema
    ADD CONSTRAINT user_skema_pkey PRIMARY KEY (user_id, skema_id);

DROP SEQUENCE IF EXISTS auth.user_skema_id_seq;

COMMIT;
