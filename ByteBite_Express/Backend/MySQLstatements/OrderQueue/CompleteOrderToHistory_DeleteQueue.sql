-- [20] CompleteOrderToHistory_DeleteQueue.sql
DELETE FROM order_queue
WHERE id = @queueId AND user_id = @userId;