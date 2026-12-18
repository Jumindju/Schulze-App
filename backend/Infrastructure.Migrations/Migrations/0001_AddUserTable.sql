-- Adding the user entity table

CREATE TABLE app_user
(
    id INTEGER GENERATED ALWAYS AS IDENTITY CONSTRAINT pk_app_user PRIMARY KEY,
    zitadel_id VARCHAR(64),
    first_name VARCHAR(100),
    last_name VARCHAR(100),
    email VARCHAR(320),
    palette SMALLINT NOT NULL DEFAULT 0,
    language VARCHAR(10) NOT NULL,
    profile_picture_url VARCHAR(2048) NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    synced_at TIMESTAMPTZ,
    deleted_at TIMESTAMPTZ
)