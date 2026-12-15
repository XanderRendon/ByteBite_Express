-- [25] FetchOrderHistory_Items.sql
SELECT hi.id, hi.order_history_id, hi.product_id, hi.product_name_snapshot, hi.unit_price, hi.quantity, hi.line_total
FROM order_history_items hi
INNER JOIN order_history h ON h.id = hi.order_history_id
WHERE h.user_id = @userId
ORDER BY hi.id ASC;