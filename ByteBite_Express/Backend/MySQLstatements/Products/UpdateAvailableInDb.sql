-- [5] UpdateAvailableInDb.sql
UPDATE products
SET available = @available
WHERE id = @id AND user_id = @userId;