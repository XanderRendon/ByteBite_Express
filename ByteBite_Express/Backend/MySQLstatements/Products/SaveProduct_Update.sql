-- [9] SaveProduct_Update.sql
UPDATE products
SET product_name = @product_name, category = @category,
    price = @price, stock = @stock, available = @available, image_path = @image_path
WHERE id = @id AND user_id = @userId;