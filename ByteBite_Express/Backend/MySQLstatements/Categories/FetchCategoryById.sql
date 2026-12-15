-- [1] FetchCategoryById.sql
SELECT id, category_name
FROM categories
WHERE id = @id AND user_id = @userId;
