-- [26] DeleteOrderHistory.sql
DELETE FROM order_history
WHERE id = @historyId AND user_id = @userId;