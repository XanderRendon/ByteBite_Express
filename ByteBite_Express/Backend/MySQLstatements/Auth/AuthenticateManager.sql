SELECT id
FROM users
WHERE LOWER(email) = LOWER(@email)
  AND password = @passwordHash;