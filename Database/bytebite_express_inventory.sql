
-- =========================================
-- BYTEBITE EXPRESS INVENTORY OPERATIONS
-- =========================================

USE bytebite_express;

-- 1. REDUCE CLASSIC BURGER STOCK BY 2
UPDATE menu_items
SET stock_qty = stock_qty - 2
WHERE name = 'Classic Burger'
AND stock_qty >= 2;

-- 2. REDUCE PEPSI STOCK BY 3
UPDATE menu_items
SET stock_qty = stock_qty - 3
WHERE name = 'Pepsi'
AND stock_qty >= 3;

-- 3. UPDATE TEST ORDER STATUS
UPDATE orders
SET status = 'Preparing'
WHERE receipt_code = 'BBE-0001';

-- 4. CHECK UPDATED STOCK
SELECT id, name, stock_qty
FROM menu_items
WHERE name IN ('Classic Burger', 'Pepsi');

-- 5. CHECK UPDATED ORDER STATUS
SELECT receipt_code, status, total
FROM orders
WHERE receipt_code = 'BBE-0001';
