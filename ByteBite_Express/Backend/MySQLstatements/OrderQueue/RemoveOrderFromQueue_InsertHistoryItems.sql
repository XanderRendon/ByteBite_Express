-- [22] RemoveOrderFromQueue_InsertHistoryItems.sql
INSERT INTO order_history_items (order_history_id,
    product_id, product_name_snapshot, unit_price, quantity, line_total)
SELECT LAST_INSERT_ID(), qi.product_id, qi.product_name_snapshot, qi.unit_price,
    qi.quantity, qi.line_total
FROM order_queue_items qi
INNER JOIN order_queue q ON q.id = qi.order_queue_id
WHERE qi.order_queue_id = @queueId AND q.user_id = @userId;