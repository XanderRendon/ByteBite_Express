-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: counterflow
-- ------------------------------------------------------
-- Server version	8.0.46

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `order_history_items`
--

DROP TABLE IF EXISTS `order_history_items`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_history_items` (
  `id` int NOT NULL AUTO_INCREMENT,
  `order_history_id` int NOT NULL,
  `product_id` int DEFAULT NULL,
  `product_name_snapshot` varchar(120) NOT NULL,
  `unit_price` decimal(10,2) NOT NULL DEFAULT '0.00',
  `quantity` int NOT NULL DEFAULT '1',
  `line_total` decimal(10,2) NOT NULL DEFAULT '0.00',
  PRIMARY KEY (`id`),
  KEY `fk_history_items_order` (`order_history_id`),
  KEY `fk_history_items_product` (`product_id`),
  CONSTRAINT `fk_history_items_order` FOREIGN KEY (`order_history_id`) REFERENCES `order_history` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_history_items_product` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `chk_history_item_price_non_negative` CHECK ((`unit_price` >= 0)),
  CONSTRAINT `chk_history_item_qty_positive` CHECK ((`quantity` > 0)),
  CONSTRAINT `chk_history_item_total_non_negative` CHECK ((`line_total` >= 0))
) ENGINE=InnoDB AUTO_INCREMENT=70 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_history_items`
--

LOCK TABLES `order_history_items` WRITE;
/*!40000 ALTER TABLE `order_history_items` DISABLE KEYS */;
INSERT INTO `order_history_items` VALUES (1,1,4,'j56',45.00,2,90.00),(2,1,6,'tretert',54.00,2,108.00),(3,1,13,'yrty',4.00,2,8.00),(4,1,7,'gdfg',43.00,4,172.00),(5,1,1,'ficu',9.00,1,9.00),(6,1,8,'bread',32.00,1,32.00),(8,2,6,'tretert',54.00,1,54.00),(9,2,4,'j56',45.00,1,45.00),(10,2,7,'gdfg',43.00,1,43.00),(11,2,13,'yrty',4.00,1,4.00),(15,3,6,'tretert',54.00,2,108.00),(16,3,7,'gdfg',43.00,1,43.00),(18,4,15,'ak-47',1500.00,7,10500.00),(19,5,5,'sabaw',5654.00,2,11308.00),(20,5,12,'5gd',4.00,2,8.00),(21,6,10,'vdxx',3.00,1,3.00),(22,6,12,'5gd',4.00,1,4.00),(23,6,5,'sabaw',5654.00,1,5654.00),(24,7,7,'gdfg',43.00,3,129.00),(25,7,6,'tretert',54.00,1,54.00),(26,7,13,'yrty',4.00,1,4.00),(27,8,5,'sabaw',5654.00,5,28270.00),(28,9,18,'dsad',32.00,4,128.00),(29,10,25,'Fresh orange juice',140.00,1,140.00),(30,10,22,'Hot Chocolate',150.00,1,150.00),(31,10,23,'Lemonade',120.00,2,240.00),(32,11,25,'Fresh orange juice',140.00,1,140.00),(33,11,37,'Mashed potatoes',100.00,2,200.00),(34,11,33,'Cinnamon roll',130.00,1,130.00),(35,12,24,'Smoothie',175.00,1,175.00),(36,12,26,'Apple pie',150.00,1,150.00),(38,13,40,'Steamed vegetables',95.00,2,190.00),(39,13,41,'Side salad',110.00,3,330.00),(41,14,19,'Americano',120.00,1,120.00),(42,14,23,'Lemonade',120.00,1,120.00),(44,15,23,'Lemonade',120.00,1,120.00),(45,15,27,'Crème brûlée',180.00,1,180.00),(46,15,31,'Tiramisu',210.00,1,210.00),(47,16,20,'Normal Coffee',80.00,1,80.00),(48,16,37,'Mashed potatoes',100.00,1,100.00),(49,17,16,'m4',20.00,1,20.00),(50,17,8,'bread',32.00,1,32.00),(51,17,11,'fsdfgdsg',4.04,1,4.04),(52,18,10,'vdxx',3.00,1,3.00),(53,18,5,'sabaw',5654.00,2,11308.00),(55,19,32,'Almond croissant',170.00,1,170.00),(56,19,33,'Cinnamon roll',130.00,1,130.00),(58,20,26,'Apple pie',150.00,1,150.00),(59,20,30,'Panna cotta',160.00,1,160.00),(61,21,21,'Chai latte',160.00,1,160.00),(62,22,24,'Smoothie',175.00,1,175.00),(63,22,33,'Cinnamon roll',130.00,1,130.00),(65,23,37,'Mashed potatoes',100.00,1,100.00),(66,23,40,'Steamed vegetables',95.00,1,95.00),(67,23,26,'Apple pie',150.00,1,150.00),(68,24,19,'Americano',120.00,1,120.00),(69,24,20,'Normal Coffee',80.00,1,80.00);
/*!40000 ALTER TABLE `order_history_items` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-20 20:09:19
