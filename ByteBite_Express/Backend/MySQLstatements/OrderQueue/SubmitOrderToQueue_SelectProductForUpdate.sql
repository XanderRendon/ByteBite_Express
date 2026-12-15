-- [12] SubmitOrderToQueue_SelectProductForUpdate.sql
SELECT id, product_name, price, stock, available
FROM products
WHERE id = @id AND user_id = @userId
FOR UPDATE;