SELECT id, category_name
FROM categories
WHERE user_id = @userId
ORDER BY category_name ASC;