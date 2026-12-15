-- [29] Dashboard_CompletedToday.sql
SELECT COUNT(*)
FROM order_history
WHERE user_id = @userId AND final_status = 'COMPLETED' AND DATE(completed_at) = CURDATE();