-- Enum types
CREATE TYPE user_role AS ENUM ('User', 'Admin');
CREATE TYPE book_condition AS ENUM ('LikeNew', 'MinorDamage', 'WornOut');
CREATE TYPE cover_type AS ENUM ('Hard', 'Soft');
CREATE TYPE request_status AS ENUM ('Submitted', 'Confirmed', 'Rejected');
CREATE TYPE log_type AS ENUM ('BookReceived', 'BookGiven');

-- Allow EF Core to send enum values as plain text strings
CREATE CAST (text AS user_role)      WITH INOUT AS IMPLICIT;
CREATE CAST (text AS book_condition) WITH INOUT AS IMPLICIT;
CREATE CAST (text AS cover_type)     WITH INOUT AS IMPLICIT;
CREATE CAST (text AS request_status) WITH INOUT AS IMPLICIT;
CREATE CAST (text AS log_type)       WITH INOUT AS IMPLICIT;

-- Points = cover_factor * page_count * condition_factor
CREATE OR REPLACE FUNCTION calculate_points(
    p_page_count INT,
    p_condition book_condition,
    p_cover cover_type
) RETURNS NUMERIC(10, 2) AS $$
DECLARE
    v_condition_factor NUMERIC;
    v_cover_factor NUMERIC;
BEGIN
    v_condition_factor := CASE p_condition
        WHEN 'LikeNew' THEN 1.0
        WHEN 'MinorDamage' THEN 0.8
        WHEN 'WornOut' THEN 0.5
    END;

    v_cover_factor := CASE p_cover
        WHEN 'Hard' THEN 1.0
        WHEN 'Soft' THEN 0.8
    END;

    RETURN ROUND(p_page_count * v_condition_factor * v_cover_factor, 2);
END;
$$ LANGUAGE plpgsql IMMUTABLE;


-- Users
CREATE TABLE users (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(100) NOT NULL,
    email VARCHAR(200) NOT NULL UNIQUE,
    password_hash VARCHAR(500) NOT NULL,
    role user_role NOT NULL DEFAULT 'User',
    points_balance NUMERIC(10, 2) NOT NULL DEFAULT 0,

    CONSTRAINT chk_points_non_negative CHECK (points_balance >= 0)
);

-- Authors
CREATE TABLE authors (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    full_name VARCHAR(200) NOT NULL
);

-- Genres
CREATE TABLE genres (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(100) NOT NULL UNIQUE
);

-- Catalog books
CREATE TABLE books (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    title VARCHAR(300) NOT NULL,
    year SMALLINT NOT NULL,
    page_count INT NOT NULL,
    cover cover_type NOT NULL,
    condition book_condition NOT NULL,
    -- calculated automatically, cannot be set manually
    points_price NUMERIC(10, 2) NOT NULL
        GENERATED ALWAYS AS (calculate_points(page_count, condition, cover)) STORED,
    is_available BOOLEAN NOT NULL DEFAULT TRUE,

    CONSTRAINT chk_page_count CHECK (page_count > 0),
    CONSTRAINT chk_year       CHECK (year > 0)
);

-- Book <-> Author  (many-to-many)
CREATE TABLE book_authors (
    book_id UUID NOT NULL REFERENCES books(id)   ON DELETE CASCADE,
    author_id UUID NOT NULL REFERENCES authors(id) ON DELETE CASCADE,
    PRIMARY KEY (book_id, author_id)
);

-- Book <-> Genre  (many-to-many)
CREATE TABLE book_genres (
    book_id  UUID NOT NULL REFERENCES books(id)  ON DELETE CASCADE,
    genre_id UUID NOT NULL REFERENCES genres(id) ON DELETE CASCADE,
    PRIMARY KEY (book_id, genre_id)
);

-- Submit requests (user wants to donate books)
CREATE TABLE submit_requests (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id),
    status request_status NOT NULL DEFAULT 'Submitted',
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    reviewed_at TIMESTAMPTZ,
    admin_comment TEXT
);

-- Books listed inside a submit request (not yet in catalog)
CREATE TABLE submit_request_books (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    submit_request_id UUID NOT NULL REFERENCES submit_requests(id) ON DELETE CASCADE,
    title VARCHAR(300) NOT NULL,
    -- stored as free text since the book is not yet in the system
    authors VARCHAR(500) NOT NULL,
    genres VARCHAR(500) NOT NULL,
    year SMALLINT NOT NULL,
    page_count INT NOT NULL,
    cover cover_type NOT NULL,
    condition book_condition NOT NULL,
    estimated_points NUMERIC(10, 2) NOT NULL
        GENERATED ALWAYS AS (calculate_points(page_count, condition, cover)) STORED,
    -- filled in after admin confirms the request
    catalog_book_id UUID REFERENCES books(id),

    CONSTRAINT chk_srb_page_count CHECK (page_count > 0),
    CONSTRAINT chk_srb_year CHECK (year > 0)
);

-- Acquire requests (user wants to get books from catalog)
CREATE TABLE acquire_requests (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id),
    status request_status NOT NULL DEFAULT 'Submitted',
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    reviewed_at TIMESTAMPTZ,
    total_points NUMERIC(10, 2) NOT NULL DEFAULT 0,

    CONSTRAINT chk_total_points CHECK (total_points >= 0)
);

-- Books inside an acquire request
CREATE TABLE acquire_request_items (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    acquire_request_id UUID NOT NULL REFERENCES acquire_requests(id) ON DELETE CASCADE,
    book_id UUID NOT NULL REFERENCES books(id)
);

-- Exchange log (admin history of received/given books)
CREATE TABLE exchange_logs (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    type log_type NOT NULL,
    book_id UUID NOT NULL REFERENCES books(id),
    user_id UUID NOT NULL REFERENCES users(id),
    admin_id UUID NOT NULL REFERENCES users(id),
    -- points to either submit_requests.id or acquire_requests.id depending on type
    request_id UUID NOT NULL,
    logged_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    notes TEXT
);


-- Indexes
CREATE INDEX idx_users_email ON users(email);
CREATE INDEX idx_books_is_available ON books(is_available);
CREATE INDEX idx_submit_requests_user ON submit_requests(user_id);
CREATE INDEX idx_submit_requests_status ON submit_requests(status);
CREATE INDEX idx_acquire_requests_user ON acquire_requests(user_id);
CREATE INDEX idx_acquire_requests_status ON acquire_requests(status);
CREATE INDEX idx_exchange_logs_user ON exchange_logs(user_id);
CREATE INDEX idx_exchange_logs_book ON exchange_logs(book_id);
CREATE INDEX idx_exchange_logs_logged_at ON exchange_logs(logged_at DESC);
