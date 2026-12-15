-- [16] FetchOrderQueue_Orders.sql
SELECT id, order_number, customer_note, total_amount, order_status, created_at
FROM order_queue
WHERE user_id = @userId
ORDER BY created_at ASC, id ASC;