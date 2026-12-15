-- [13] SubmitOrderToQueue_InsertOrder.sql
INSERT INTO order_queue (user_id, order_number, customer_note, total_amount, order_status)
VALUES (@userId, @order_number, @customer_note, @total_amount, 'PENDING');
SELECT LAST_INSERT_ID();