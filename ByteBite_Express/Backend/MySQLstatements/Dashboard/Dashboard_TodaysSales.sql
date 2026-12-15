-- [27] Dashboard_TodaysSales.sql
SELECT COALESCE(SUM(total_amount), 0)
FROM order_history
WHERE user_id = @userId AND final_status = 'COMPLETED' AND DATE(completed_at) = CURDATE();