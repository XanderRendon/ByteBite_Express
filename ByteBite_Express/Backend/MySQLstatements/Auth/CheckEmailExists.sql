SELECT COUNT(1)
FROM users
WHERE LOWER(email) = LOWER(@email);