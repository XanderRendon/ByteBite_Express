-- [7] RestockProduct.sql
UPDATE products
SET stock = stock + 10, available = TRUE
WHERE id = @id AND user_id = @userId;