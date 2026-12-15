SELECT id, order_history_id, product_id, product_name_snapshot, unit_price, quantity, line_total
FROM order_history_items
WHERE order_history_id = @orderHistoryId
ORDER BY id ASC;