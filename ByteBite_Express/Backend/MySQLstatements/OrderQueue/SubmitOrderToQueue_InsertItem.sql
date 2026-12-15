-- [14] SubmitOrderToQueue_InsertItem.sql
INSERT INTO order_queue_items (order_queue_id, product_id, product_name_snapshot, unit_price, quantity, line_total)
VALUES (@order_queue_id, @product_id, @product_name_snapshot, @unit_price, @quantity, @line_total);