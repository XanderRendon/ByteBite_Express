USE counterflow;

UPDATE categories
SET category_name = CASE id
    WHEN 18 THEN 'Burgers'
    WHEN 19 THEN 'Sides'
    WHEN 20 THEN 'Meals'
    WHEN 21 THEN 'Drinks'
END
WHERE user_id = 1
AND id IN (18, 19, 20, 21);

SELECT id, category_name
FROM categories
WHERE user_id = 1
ORDER BY id;

-- ----------------------- --
USE counterflow;

SELECT id, product_name, category, price, image_path
FROM products
WHERE user_id = 1
ORDER BY id;

UPDATE products
SET product_name = CASE id
    WHEN 1 THEN 'Classic Burger'
    WHEN 4 THEN 'Cheese Burger'
    WHEN 5 THEN 'Chicken Burger'
    WHEN 6 THEN 'French Fries'
    WHEN 7 THEN 'Fried Chicken'
    WHEN 8 THEN 'Rice Meal'
    WHEN 10 THEN 'Pepsi'
    WHEN 11 THEN 'Iced Tea'
    WHEN 12 THEN 'Chicken Sandwich'
    WHEN 13 THEN 'Onion Rings'
    WHEN 14 THEN 'Chicken Nuggets'
    WHEN 15 THEN 'Spaghetti'
    WHEN 16 THEN 'Bottled Water'
    WHEN 17 THEN 'Chocolate Milk'
END
WHERE user_id = 1
AND id IN (1,4,5,6,7,8,10,11,12,13,14,15,16,17);

SELECT id, product_name, category, price, show_item
FROM products
WHERE user_id = 1
ORDER BY id;

-- --------------------- --

USE counterflow;

UPDATE products
SET image_path = CASE id
    WHEN 1 THEN 'https://images.unsplash.com/photo-1568901346375-23c9450c58cd?auto=format&fit=crop&w=600&q=80'
    WHEN 4 THEN 'https://images.unsplash.com/photo-1553979459-d2229ba7433a?auto=format&fit=crop&w=600&q=80'
    WHEN 5 THEN 'https://images.unsplash.com/photo-1606755962773-d324e0a13086?auto=format&fit=crop&w=600&q=80'
    WHEN 6 THEN 'https://images.unsplash.com/photo-1573080496219-bb080dd4f877?auto=format&fit=crop&w=600&q=80'
    WHEN 7 THEN 'https://images.unsplash.com/photo-1626082927389-6cd097cdc6ec?auto=format&fit=crop&w=600&q=80'
    WHEN 8 THEN 'https://images.unsplash.com/photo-1512058564366-18510be2db19?auto=format&fit=crop&w=600&q=80'
    WHEN 10 THEN 'https://images.unsplash.com/photo-1629203851122-3726ecdf080e?auto=format&fit=crop&w=600&q=80'
    WHEN 11 THEN 'https://images.unsplash.com/photo-1556679343-c7306c1976bc?auto=format&fit=crop&w=600&q=80'
END
WHERE user_id = 1
AND id IN (1, 4, 5, 6, 7, 8, 10, 11);

SELECT id, product_name, image_path
FROM products
WHERE user_id = 1
AND show_item = 1
ORDER BY id;
-- ----------- --
USE counterflow;

UPDATE products
SET image_path = 'https://images.unsplash.com/photo-1568901346375-23c9450c58cd?auto=format&fit=crop&w=600&q=80'
WHERE id = 4 AND user_id = 1;
-- ----------- --

-- Update product categories and prices
USE counterflow;

UPDATE products
SET
    category = CASE id
        WHEN 1 THEN 18
        WHEN 4 THEN 18
        WHEN 5 THEN 18
        WHEN 6 THEN 19
        WHEN 7 THEN 20
        WHEN 8 THEN 20
        WHEN 10 THEN 21
        WHEN 11 THEN 21
    END,
    price = CASE id
        WHEN 1 THEN 30.00
        WHEN 4 THEN 40.00
        WHEN 5 THEN 45.00
        WHEN 6 THEN 25.00
        WHEN 7 THEN 75.00
        WHEN 8 THEN 60.00
        WHEN 10 THEN 15.00
        WHEN 11 THEN 20.00
    END
WHERE user_id = 1
AND id IN (1, 4, 5, 6, 7, 8, 10, 11);

-- Hide unused products
UPDATE products
SET show_item = 0
WHERE user_id = 1
AND id IN (12, 13, 14, 15, 16, 17);
