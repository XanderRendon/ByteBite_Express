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
-- Table structure for table `order_queue_items`
--

DROP TABLE IF EXISTS `order_queue_items`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_queue_items` (
  `id` int NOT NULL AUTO_INCREMENT,
  `order_queue_id` int NOT NULL,
  `product_id` int DEFAULT NULL,
  `product_name_snapshot` varchar(120) NOT NULL,
  `unit_price` decimal(10,2) NOT NULL DEFAULT '0.00',
  `quantity` int NOT NULL DEFAULT '1',
  `line_total` decimal(10,2) NOT NULL DEFAULT '0.00',
  PRIMARY KEY (`id`),
  KEY `fk_queue_items_order` (`order_queue_id`),
  KEY `fk_queue_items_product` (`product_id`),
  CONSTRAINT `fk_queue_items_order` FOREIGN KEY (`order_queue_id`) REFERENCES `order_queue` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_queue_items_product` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `chk_queue_item_price_non_negative` CHECK ((`unit_price` >= 0)),
  CONSTRAINT `chk_queue_item_qty_positive` CHECK ((`quantity` > 0)),
  CONSTRAINT `chk_queue_item_total_non_negative` CHECK ((`line_total` >= 0))
) ENGINE=InnoDB AUTO_INCREMENT=86 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_queue_items`
--

LOCK TABLES `order_queue_items` WRITE;
/*!40000 ALTER TABLE `order_queue_items` DISABLE KEYS */;
INSERT INTO `order_queue_items` VALUES (20,6,6,'tretert',54.00,2,108.00),(21,6,7,'gdfg',43.00,3,129.00),(25,9,4,'j56',45.00,1,45.00),(26,9,6,'tretert',54.00,2,108.00),(27,9,7,'gdfg',43.00,1,43.00),(30,11,4,'j56',45.00,27,1215.00),(31,11,6,'tretert',54.00,5,270.00),(39,15,6,'tretert',54.00,1,54.00),(40,15,7,'gdfg',43.00,1,43.00),(41,16,12,'5gd',4.00,1,4.00),(42,16,10,'vdxx',3.00,1,3.00),(43,16,5,'sabaw',5654.00,1,5654.00),(62,25,28,'Chocolate brownie',120.00,1,120.00),(63,25,21,'Chai latte',160.00,1,160.00),(74,30,19,'Americano',120.00,1,120.00),(75,30,33,'Cinnamon roll',130.00,1,130.00),(79,33,19,'Americano',120.00,1,120.00),(82,35,27,'Crème brûlée',180.00,1,180.00),(83,35,28,'Chocolate brownie',120.00,1,120.00),(84,35,32,'Almond croissant',170.00,1,170.00),(85,35,33,'Cinnamon roll',130.00,2,260.00);
/*!40000 ALTER TABLE `order_queue_items` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-20 20:09:20
