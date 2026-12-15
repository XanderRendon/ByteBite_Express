-- [11] IsProductAvailable.sql
SELECT available, stock
FROM products
WHERE id = @id AND user_id = @userId;