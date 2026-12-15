SELECT id, order_number, customer_note, order_status, total_amount, created_at
FROM order_queue
WHERE user_id = @userId
ORDER BY created_at DESC;