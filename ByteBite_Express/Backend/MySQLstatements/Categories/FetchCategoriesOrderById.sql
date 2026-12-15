SELECT id, category_name
FROM categories
WHERE user_id = @userId
ORDER BY id ASC;