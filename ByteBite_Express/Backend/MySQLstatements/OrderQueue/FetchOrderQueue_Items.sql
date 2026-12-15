-- [17] FetchOrderQueue_Items.sql
SELECT qi.id, qi.order_queue_id, qi.product_id, qi.product_name_snapshot, qi.unit_price, qi.quantity, qi.line_total
FROM order_queue_items qi
INNER JOIN order_queue q ON q.id = qi.order_queue_id
WHERE q.user_id = @userId
ORDER BY qi.id ASC;