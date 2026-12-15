-- [10] SaveProduct_Insert.sql
INSERT INTO products (user_id, product_name, category, price, stock, available, image_path)
VALUES (@userId, @product_name, @category, @price, @stock, @available, @image_path);