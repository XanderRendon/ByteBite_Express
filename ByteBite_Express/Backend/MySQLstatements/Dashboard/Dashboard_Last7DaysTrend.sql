-- [31] Dashboard_Last7DaysTrend.sql
SELECT
    DATE(completed_at) AS sale_day,
    COALESCE(SUM(total_amount), 0) AS day_total
FROM order_history
WHERE user_id = @userId
  AND final_status = 'COMPLETED'
  AND DATE(completed_at) >= @startDate
GROUP BY DATE(completed_at)
ORDER BY sale_day ASC;