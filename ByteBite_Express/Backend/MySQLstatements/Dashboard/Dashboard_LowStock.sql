-- [30] Dashboard_LowStock.sql
SELECT COUNT(*)
FROM products
WHERE user_id = @userId AND stock <= @threshold;