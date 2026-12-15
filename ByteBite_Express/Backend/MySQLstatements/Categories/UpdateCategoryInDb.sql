-- [2] UpdateCategoryInDb.sql
UPDATE categories
SET category_name = @category_name
WHERE id = @id AND user_id = @userId;