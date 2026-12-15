SELECT id, order_number, customer_note, final_status, total_amount, ordered_at, completed_at
FROM order_history
WHERE user_id = @userId
ORDER BY completed_at DESC;