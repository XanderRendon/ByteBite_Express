-- [15] SubmitOrderToQueue_DeductStock.sql
UPDATE products
SET stock = stock - @qty,
    available = CASE WHEN (stock - @qty) <= 0 THEN FALSE ELSE available END
WHERE id = @id AND user_id = @userId;