-- [24] FetchOrderHistory_Orders.sql
SELECT id, source_queue_id, order_number, customer_note, total_amount, final_status, ordered_at, completed_at
FROM order_history
WHERE user_id = @userId
ORDER BY completed_at DESC, id DESC;