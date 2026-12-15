-- [3] DeleteCategoryFromDb.sql
DELETE FROM categories
WHERE id = @id AND user_id = @userId;