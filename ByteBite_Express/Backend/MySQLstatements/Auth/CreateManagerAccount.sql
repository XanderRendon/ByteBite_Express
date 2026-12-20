INSERT INTO users (store_name, email, password)
VALUES (@storeName, @email, @passwordHash);
SELECT LAST_INSERT_ID();