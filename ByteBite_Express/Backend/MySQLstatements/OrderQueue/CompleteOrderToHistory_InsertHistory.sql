-- [18] CompleteOrderToHistory_InsertHistory.sql
INSERT INTO order_history (user_id, source_queue_id, order_number, customer_note,
    total_amount, final_status, ordered_at, completed_at)
SELECT q.user_id, q.id, q.order_number, q.customer_note, q.total_amount, 'COMPLETED', q.created_at, NOW()
FROM order_queue q
WHERE q.id = @queueId AND q.user_id = @userId;