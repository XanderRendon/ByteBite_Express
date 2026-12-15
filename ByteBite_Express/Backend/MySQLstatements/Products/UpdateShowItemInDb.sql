-- [6] UpdateShowItemInDb.sql
UPDATE products
SET show_item = @show_item
WHERE id = @id AND user_id = @userId;
