
-- =========================================
-- BYTEBITE EXPRESS DATABASE SCHEMA
-- =========================================

CREATE DATABASE IF NOT EXISTS bytebite_express;
USE bytebite_express;

-- 1. MENU ITEMS TABLE
CREATE TABLE IF NOT EXISTS menu_items (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    category VARCHAR(50) NOT NULL,
    price DECIMAL(10,2) NOT NULL,
    icon_path VARCHAR(255) DEFAULT NULL,
    stock_qty INT NOT NULL DEFAULT 0,
    is_top_pick BOOLEAN NOT NULL DEFAULT FALSE,
    is_available BOOLEAN NOT NULL DEFAULT FALSE,

    CONSTRAINT uq_menu_items_name UNIQUE (name),
    CONSTRAINT chk_menu_price CHECK (price >= 0),
    CONSTRAINT chk_menu_stock CHECK (stock_qty >= 0)
) ENGINE=InnoDB;

-- 2. ORDERS TABLE
CREATE TABLE IF NOT EXISTS orders (
    id INT AUTO_INCREMENT PRIMARY KEY,
    receipt_code VARCHAR(50) NOT NULL UNIQUE,
    subtotal DECIMAL(10,2) NOT NULL,
    tax DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    total DECIMAL(10,2) NOT NULL,
    status VARCHAR(50) NOT NULL DEFAULT 'Pending Counter',
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT chk_orders_subtotal CHECK (subtotal >= 0),
    CONSTRAINT chk_orders_tax CHECK (tax >= 0),
    CONSTRAINT chk_orders_total CHECK (total >= 0)
) ENGINE=InnoDB;

-- 3. ORDER ITEMS TABLE
CREATE TABLE IF NOT EXISTS order_items (
    id INT AUTO_INCREMENT PRIMARY KEY,
    order_id INT NOT NULL,
    menu_item_id INT NOT NULL,
    quantity INT NOT NULL,
    unit_price DECIMAL(10,2) NOT NULL,

    CONSTRAINT chk_order_quantity CHECK (quantity > 0),
    CONSTRAINT chk_order_unit_price CHECK (unit_price >= 0),

    CONSTRAINT fk_order_items_order
        FOREIGN KEY (order_id)
        REFERENCES orders(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_order_items_menu
        FOREIGN KEY (menu_item_id)
        REFERENCES menu_items(id)
        ON DELETE RESTRICT,

    INDEX idx_order_items_order (order_id),
    INDEX idx_order_items_menu (menu_item_id)
) ENGINE=InnoDB;
