# SQLite Persistence and Security Notes

CSMS uses SQLite for local development and demo persistence.

## Local database location

Local SQLite database files are configured outside the web root and outside publicly served folders. The development database should not be stored under `wwwroot`.

The local database connection strings use the `.local` folder:

- `../.local/csms.dev.db` for development
- `../.local/csms.db` as the default local fallback

The application prepares the SQLite path at startup and creates the local database directory when needed.

## Git ignore rules

The repository ignores local SQLite database files and temporary SQLite files:

- `*.db`
- `*.sqlite`
- `*.sqlite3`
- `*.db-shm`
- `*.db-wal`
- `.local/`

These files should not be committed to the repository.

## Password storage

User passwords must be stored using the `PasswordHash` field. Plaintext passwords must not be stored in the database or seed data.

Password hashing behavior is not changed by this cleanup.

## Production recommendation

For production use, the SQLite database or production database should be stored outside the source code folder and outside publicly served folders, with proper operating-system file permissions.

The database should not be placed under `wwwroot`.