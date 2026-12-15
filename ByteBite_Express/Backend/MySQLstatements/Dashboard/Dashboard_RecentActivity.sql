-- [32] Dashboard_RecentActivity.sql
SELECT * FROM (
    SELECT q.order_number, 'QUEUE' AS source_type, q.order_status AS status_label,
        COALESCE(SUM(qi.quantity), 0) AS item_qty, q.total_amount, q.created_at AS event_time
    FROM order_queue q
    LEFT JOIN order_queue_items qi ON qi.order_queue_id = q.id
    WHERE q.user_id = @userId
    GROUP BY q.id, q.order_number, q.order_status, q.total_amount, q.created_at
    UNION ALL
    SELECT h.order_number, 'HISTORY' AS source_type, h.final_status AS status_label,
        COALESCE(SUM(hi.quantity), 0) AS item_qty, h.total_amount, h.completed_at AS event_time
    FROM order_history h
    LEFT JOIN order_history_items hi ON hi.order_history_id = h.id
    WHERE h.user_id = @userId
    GROUP BY h.id, h.order_number, h.final_status, h.total_amount, h.completed_at
) activity
ORDER BY event_time DESC;