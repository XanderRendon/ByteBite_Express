-- [4] FetchProductsCore.sql
SELECT p.id, p.product_name, p.category AS category_id, c.category_name,
    p.price, p.stock, p.available, p.show_item, p.image_path
FROM products p
LEFT JOIN categories c ON p.category = c.id AND c.user_id = @userId
WHERE p.user_id = @userId
-- append " AND p.category = @categoryId" in C# only when a category filter is provided
ORDER BY p.id ASC;