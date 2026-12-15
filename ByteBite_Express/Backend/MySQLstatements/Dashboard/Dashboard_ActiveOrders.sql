-- [28] Dashboard_ActiveOrders.sql
SELECT COUNT(*)
FROM order_queue
WHERE user_id = @userId;