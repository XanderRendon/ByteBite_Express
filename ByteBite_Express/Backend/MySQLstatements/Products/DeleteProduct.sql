-- [8] DeleteProduct.sql
DELETE FROM products
WHERE id = @id AND user_id = @userId;