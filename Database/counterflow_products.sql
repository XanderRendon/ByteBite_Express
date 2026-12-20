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
-- Table structure for table `products`
--

DROP TABLE IF EXISTS `products`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `products` (
  `id` int NOT NULL AUTO_INCREMENT,
  `user_id` int NOT NULL DEFAULT '1',
  `product_name` varchar(120) NOT NULL,
  `category` int DEFAULT NULL,
  `price` decimal(10,2) NOT NULL DEFAULT '0.00',
  `stock` int NOT NULL DEFAULT '0',
  `available` tinyint(1) NOT NULL DEFAULT '1',
  `image_path` varchar(255) DEFAULT NULL,
  `show_item` tinyint(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`id`),
  KEY `fk_items_category` (`category`),
  KEY `fk_products_user` (`user_id`),
  CONSTRAINT `fk_items_category` FOREIGN KEY (`category`) REFERENCES `categories` (`id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `fk_products_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `chk_items_price_non_negative` CHECK ((`price` >= 0)),
  CONSTRAINT `chk_items_stock_non_negative` CHECK ((`stock` >= 0))
) ENGINE=InnoDB AUTO_INCREMENT=42 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `products`
--

LOCK TABLES `products` WRITE;
/*!40000 ALTER TABLE `products` DISABLE KEYS */;
INSERT INTO `products` VALUES (1,1,'ficu',18,9.00,33,1,'ProductImages\\6b1fcd6f431e42ad9567d7ee91553894.jpg',1),(4,1,'j56',19,45.00,0,0,'ProductImages\\c4d4faf461c446c2885d24ab706f60c3.jpg',1),(5,1,'sabaw',20,5654.00,31,1,'ProductImages\\57109d5cf47248628158e3dce4367094.png',1),(6,1,'tretert',19,54.00,345,1,'ProductImages\\293b81a19d1a446b953a840d9f0d2be8.png',1),(7,1,'gdfg',19,43.00,638,1,'ProductImages\\a1dd88c7ef3a4e488f67c42b6bbc0f93.png',1),(8,1,'bread',18,32.00,5,1,'ProductImages\\deaa7cf32584482e9580dcda20d4f4bd.png',1),(10,1,'vdxx',20,3.00,4,1,'ProductImages\\a202dbe33c82443897ccfd0a2c3dd05c.png',1),(11,1,'fsdfgdsg',18,4.04,10,1,'ProductImages\\1ba3a8f7d43742dca9f3424586a7eefa.png',1),(12,1,'5gd',20,4.00,1,0,'ProductImages\\1829ed5f45f2492a8ba9f6d274f451c0.png',1),(13,1,'yrty',19,4.00,18,1,'ProductImages\\5c55465cf2084676af1776c446335287.png',1),(14,1,'retret',20,4.00,32,1,'ProductImages\\c679ae28875f4709ab09ce80b7364e9f.png',1),(15,1,'ak-47',19,1500.00,5,0,'ProductImages\\29e96bdd672d485088aca52522d63aa7.png',1),(16,1,'m4',21,20.00,9,1,'ProductImages\\1f3f150ba86e4cccbd936312b21b6de3.png',1),(17,1,'ako assignment',21,10.00,55,1,NULL,1),(18,2,'dsad',23,32.00,8,1,'ProductImages\\2545cf5fa5864d46b1c0eff6ceaaab60.png',1),(19,3,'Americano',25,120.00,16,1,'ProductImages\\e5bce142f3fc471eb11fb2a317a10e1f.jpg',1),(20,3,'Normal Coffee',25,80.00,33,1,'ProductImages\\ffe8a5f99d8943839e269cadc38f667c.jpg',1),(21,3,'Chai latte',29,160.00,26,1,'ProductImages\\75df4e833831405abbb34f1fb91a778e.jpg',1),(22,3,'Hot Chocolate',29,150.00,20,1,'ProductImages\\39c566be5c864a69b7b76cef5795f081.jpg',1),(23,3,'Lemonade',29,120.00,10,1,'ProductImages\\207a37ff24a7487f93d6c050f86ac85a.jpeg',1),(24,3,'Smoothie',29,175.00,6,1,'ProductImages\\351689cb0d5a418c8a5e02b67b402a38.jpg',1),(25,3,'Fresh orange juice',29,140.00,4,1,'ProductImages\\dbb64e4ddeac46ee8f320a2e8695c7f5.jpg',1),(26,3,'Apple pie',27,150.00,13,1,'ProductImages\\074b322367e74c09849aa480d012f90f.jpg',1),(27,3,'Crème brûlée',27,180.00,25,1,'ProductImages\\1137a58f9b354e149d83f5c56fc61ba1.jpg',1),(28,3,'Chocolate brownie',27,120.00,22,1,'ProductImages\\238d5651a1c84d9d8f022886429f8887.jpg',1),(29,3,'Ice cream sundae',27,165.00,32,1,'ProductImages\\7f7190f2805340fdad28a8f9f4180f79.jpg',1),(30,3,'Panna cotta',27,160.00,16,1,'ProductImages\\8d6e47b79f9046e9b85ad6a65e453fa5.jpg',1),(31,3,'Tiramisu',27,210.00,17,1,'ProductImages\\82c51429c950432b99202dc075bb6b59.jpg',1),(32,3,'Almond croissant',26,170.00,29,1,'ProductImages\\d496a70d232c4100b40c498575efc484.jpg',1),(33,3,'Cinnamon roll',26,130.00,21,1,'ProductImages\\af8b755a5e224332b34547aa287113cd.jpg',1),(34,3,'Cream Cheese Danish',26,140.00,25,1,'ProductImages\\7fe4a208efd24af985fbc55f443ee1e1.jpg',1),(35,3,'Pain au chocolat',26,150.00,32,1,'ProductImages\\bae13ab531db47e491cac9143583942c.jpg',1),(36,3,'Scone',26,100.00,28,1,'ProductImages\\d5d501b1bc5f4293850501624b205a44.jpg',1),(37,3,'Mashed potatoes',28,100.00,37,1,'ProductImages\\e8fec533a44a4de58d2bdd54e1216154.jpg',1),(38,3,'Coleslaw',28,180.00,26,1,'ProductImages\\2940589400ce43f4bebbea18cf0b2247.jpg',1),(39,3,'Onion rings',28,135.00,38,1,'ProductImages\\df2033f424974a1abed985c447a13a13.jpg',1),(40,3,'Steamed vegetables',28,95.00,34,1,'ProductImages\\a9857d344fa247d39aa2a136f67c0e89.jpg',1),(41,3,'Side salad',28,110.00,23,1,'ProductImages\\b8aedb804bd248469f435f960bac2ad8.jpg',1);
/*!40000 ALTER TABLE `products` ENABLE KEYS */;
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
