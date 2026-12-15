SELECT product_name, category, price, stock, image_path
FROM products
WHERE id = @id AND user_id = @userId;