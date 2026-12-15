SELECT id, order_queue_id, product_id, product_name_snapshot, unit_price, quantity, line_total
FROM order_queue_items
WHERE order_queue_id = @orderQueueId
ORDER BY id ASC;