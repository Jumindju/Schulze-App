-- Adding the user entity table

CREATE TABLE app_user
(
    id INTEGER GENERATED ALWAYS AS IDENTITY CONSTRAINT pk_app_user PRIMARY KEY,
    zitadel_id VARCHAR(64) NOT NULL,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    email VARCHAR(320) NOT NULL,
    palette SMALLINT NOT NULL DEFAULT 0,
    language VARCHAR(10) NOT NULL,
    profile_picture_url VARCHAR(2048) NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    synced_at TIMESTAMPTZ,
    deleted_at TIMESTAMPTZ
);

CREATE INDEX ix_user_zitadel_id ON
    app_user(id);