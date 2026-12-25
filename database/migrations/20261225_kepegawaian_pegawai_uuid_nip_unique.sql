-- Kepegawaian master data: UUID primary key and unique NIP.
-- Safe for a fresh database. Existing incompatible schemas fail explicitly;
-- convert legacy integer IDs and dependent foreign keys in a dedicated migration first.

BEGIN;

CREATE SCHEMA IF NOT EXISTS kepegawaian;

CREATE TABLE IF NOT EXISTS kepegawaian.pegawai
(
    id UUID NOT NULL DEFAULT gen_random_uuid(),
    nip VARCHAR(18) NOT NULL,
    nama VARCHAR(200) NOT NULL,
    jabatan_id INTEGER NULL,
    CONSTRAINT pegawai_pkey PRIMARY KEY (id)
);

DO $$
DECLARE
    id_type TEXT;
    has_primary_key_on_id BOOLEAN;
BEGIN
    SELECT data_type
      INTO id_type
      FROM information_schema.columns
     WHERE table_schema = 'kepegawaian'
       AND table_name = 'pegawai'
       AND column_name = 'id';

    IF id_type IS DISTINCT FROM 'uuid' THEN
        RAISE EXCEPTION
            'Migrasi dibatalkan: kepegawaian.pegawai.id harus bertipe UUID (saat ini: %). Migrasikan ID dan seluruh foreign key terkait secara terpisah.',
            COALESCE(id_type, 'kolom tidak ditemukan');
    END IF;

    IF EXISTS (
        SELECT 1
          FROM kepegawaian.pegawai
         WHERE id IS NULL OR nip IS NULL
    ) THEN
        RAISE EXCEPTION
            'Migrasi dibatalkan: kepegawaian.pegawai memiliki id atau nip NULL.';
    END IF;

    IF EXISTS (
        SELECT 1
          FROM kepegawaian.pegawai
         GROUP BY nip
        HAVING COUNT(*) > 1
    ) THEN
        RAISE EXCEPTION
            'Migrasi dibatalkan: kepegawaian.pegawai memiliki NIP duplikat.';
    END IF;

    SELECT EXISTS (
        SELECT 1
          FROM pg_constraint c
         WHERE c.conrelid = 'kepegawaian.pegawai'::regclass
           AND c.contype = 'p'
           AND c.conkey = ARRAY[
               (SELECT a.attnum
                  FROM pg_attribute a
                 WHERE a.attrelid = c.conrelid
                   AND a.attname = 'id'
                   AND NOT a.attisdropped)
           ]::smallint[]
    )
    INTO has_primary_key_on_id;

    IF EXISTS (
        SELECT 1
          FROM pg_constraint c
         WHERE c.conrelid = 'kepegawaian.pegawai'::regclass
           AND c.contype = 'p'
    ) AND NOT has_primary_key_on_id THEN
        RAISE EXCEPTION
            'Migrasi dibatalkan: primary key kepegawaian.pegawai saat ini bukan kolom id. Tinjau foreign key sebelum mengubah primary key.';
    END IF;

    IF NOT has_primary_key_on_id THEN
        ALTER TABLE kepegawaian.pegawai
            ADD CONSTRAINT pegawai_pkey PRIMARY KEY (id);
    END IF;
END
$$;

ALTER TABLE kepegawaian.pegawai
    ALTER COLUMN id SET DEFAULT gen_random_uuid(),
    ALTER COLUMN id SET NOT NULL,
    ALTER COLUMN nip SET NOT NULL;

CREATE UNIQUE INDEX IF NOT EXISTS ux_pegawai_nip
    ON kepegawaian.pegawai (nip);

-- Pastikan relasi akun menunjuk ke UUID pegawai yang valid.
DO $
DECLARE
    pegawai_id_type TEXT;
    has_pegawai_fk BOOLEAN;
BEGIN
    IF to_regclass('auth."user"') IS NULL THEN
        RAISE EXCEPTION
            'Migrasi memerlukan tabel auth."user" dengan kolom pegawai_id bertipe UUID.';
    END IF;

    SELECT data_type
      INTO pegawai_id_type
      FROM information_schema.columns
     WHERE table_schema = 'auth'
       AND table_name = 'user'
       AND column_name = 'pegawai_id';

    IF pegawai_id_type IS DISTINCT FROM 'uuid' THEN
        RAISE EXCEPTION
            'Migrasi dibatalkan: auth."user".pegawai_id harus bertipe UUID (saat ini: %).',
            COALESCE(pegawai_id_type, 'kolom tidak ditemukan');
    END IF;

    IF EXISTS (
        SELECT 1
          FROM auth."user" u
          LEFT JOIN kepegawaian.pegawai p ON p.id = u.pegawai_id
         WHERE u.pegawai_id IS NOT NULL
           AND p.id IS NULL
    ) THEN
        RAISE EXCEPTION
            'Migrasi dibatalkan: terdapat auth.user.pegawai_id yang tidak memiliki pasangan kepegawaian.pegawai.id.';
    END IF;

    SELECT EXISTS (
        SELECT 1
          FROM pg_constraint c
         WHERE c.conrelid = 'auth."user"'::regclass
           AND c.confrelid = 'kepegawaian.pegawai'::regclass
           AND c.contype = 'f'
           AND c.conkey = ARRAY[
               (SELECT a.attnum
                  FROM pg_attribute a
                 WHERE a.attrelid = c.conrelid
                   AND a.attname = 'pegawai_id'
                   AND NOT a.attisdropped)
           ]::smallint[]
           AND c.confkey = ARRAY[
               (SELECT a.attnum
                  FROM pg_attribute a
                 WHERE a.attrelid = c.confrelid
                   AND a.attname = 'id'
                   AND NOT a.attisdropped)
           ]::smallint[]
    )
    INTO has_pegawai_fk;

    IF NOT has_pegawai_fk THEN
        ALTER TABLE auth."user"
            ADD CONSTRAINT fk_user_pegawai
            FOREIGN KEY (pegawai_id)
            REFERENCES kepegawaian.pegawai (id)
            ON UPDATE RESTRICT
            ON DELETE RESTRICT;
    END IF;
END
$;

COMMIT;
