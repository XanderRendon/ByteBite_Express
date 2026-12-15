-- [33] Dashboard_TopSellingItems.sql
SELECT hi.product_name_snapshot, COALESCE(SUM(hi.quantity), 0) AS qty_sold,
    COALESCE(SUM(hi.line_total), 0) AS rev_total
FROM order_history_items hi
INNER JOIN order_history h ON h.id = hi.order_history_id
WHERE h.user_id = @userId AND h.final_status = 'COMPLETED'
GROUP BY hi.product_name_snapshot
ORDER BY qty_sold DESC, rev_total DESC;