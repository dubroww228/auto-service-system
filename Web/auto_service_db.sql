-- MySQL dump 10.13  Distrib 8.0.40, for Win64 (x86_64)
--
-- Host: localhost    Database: auto_service_db
-- ------------------------------------------------------
-- Server version	8.4.7
create database `auto_service_db`;
use `auto_service_db`;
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
-- Table structure for table `clients`
--

DROP TABLE IF EXISTS `clients`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `clients` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Наименование',
  `inn` varchar(12) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'ИНН',
  `address` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'Адрес',
  `phone` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'Телефон',
  `client_type` enum('Оптовый','Розничный','Поставщик','Исполнитель','Заказчик') COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Тип клиента',
  PRIMARY KEY (`id`),
  UNIQUE KEY `inn` (`inn`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `clients`
--

LOCK TABLES `clients` WRITE;
/*!40000 ALTER TABLE `clients` DISABLE KEYS */;
INSERT INTO `clients` VALUES (1,'ООО \"АвтоПарк\"','7701234567','г. Москва, ул. Ленина, 10','+74951234567','Оптовый'),(2,'ИП Смирнов А.В.','504100123456','г. Химки, ул. Мира, 5','+79161234567','Розничный'),(3,'ООО \"Такси-Сервис\"','7809876543','г. Санкт-Петербург, Невский пр., 20','+78129876543','Оптовый'),(4,'ООО \"Запчасть-Опт\"','5023456789','г. Мытищи, ул. Заводская, 1','+74951112233','Поставщик');
/*!40000 ALTER TABLE `clients` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `items`
--

DROP TABLE IF EXISTS `items`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `items` (
  `id` int NOT NULL AUTO_INCREMENT,
  `code` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'Код (например, R-001, M-001)',
  `name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Наименование',
  `unit` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Ед. изм. (шт, л, компл)',
  `price` decimal(10,2) NOT NULL COMMENT 'Цена, руб',
  `item_type` enum('Работа','Материал') COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Тип позиции',
  PRIMARY KEY (`id`),
  UNIQUE KEY `code` (`code`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `items`
--

LOCK TABLES `items` WRITE;
/*!40000 ALTER TABLE `items` DISABLE KEYS */;
INSERT INTO `items` VALUES (1,'R-001','Замена масла','шт',1500.00,'Работа'),(2,'R-002','Замена тормозных колодок','шт',2500.00,'Работа'),(3,'M-001','Масло моторное 5W-40','л',250.00,'Материал'),(4,'M-002','Фильтр масляный','шт',200.00,'Материал'),(5,'M-003','Тормозные колодки','компл',1800.00,'Материал');
/*!40000 ALTER TABLE `items` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `material_consumptions`
--

DROP TABLE IF EXISTS `material_consumptions`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `material_consumptions` (
  `id` int NOT NULL AUTO_INCREMENT,
  `work_execution_id` int NOT NULL COMMENT 'Ссылка на выполнение работы',
  `item_id` int NOT NULL COMMENT 'Ссылка на материал',
  `quantity` decimal(10,2) NOT NULL COMMENT 'Кол-во',
  PRIMARY KEY (`id`),
  KEY `fk_mat_cons_exec` (`work_execution_id`),
  KEY `fk_mat_cons_item` (`item_id`),
  CONSTRAINT `fk_mat_cons_exec` FOREIGN KEY (`work_execution_id`) REFERENCES `work_executions` (`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_mat_cons_item` FOREIGN KEY (`item_id`) REFERENCES `items` (`id`) ON DELETE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `material_consumptions`
--

LOCK TABLES `material_consumptions` WRITE;
/*!40000 ALTER TABLE `material_consumptions` DISABLE KEYS */;
INSERT INTO `material_consumptions` VALUES (1,1,3,40.00),(2,1,4,10.00),(3,2,5,5.00);
/*!40000 ALTER TABLE `material_consumptions` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order_items`
--

DROP TABLE IF EXISTS `order_items`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_items` (
  `id` int NOT NULL AUTO_INCREMENT,
  `order_id` int NOT NULL,
  `item_id` int NOT NULL COMMENT 'Ссылка на работу или материал',
  `quantity` decimal(10,2) NOT NULL COMMENT 'Кол-во',
  `price` decimal(10,2) NOT NULL COMMENT 'Цена на момент заказа',
  `amount` decimal(10,2) NOT NULL COMMENT 'Сумма, руб',
  PRIMARY KEY (`id`),
  KEY `fk_order_items_order` (`order_id`),
  KEY `fk_order_items_item` (`item_id`),
  CONSTRAINT `fk_order_items_item` FOREIGN KEY (`item_id`) REFERENCES `items` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_order_items_order` FOREIGN KEY (`order_id`) REFERENCES `orders` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_items`
--

LOCK TABLES `order_items` WRITE;
/*!40000 ALTER TABLE `order_items` DISABLE KEYS */;
INSERT INTO `order_items` VALUES (1,1,1,10.00,1500.00,15000.00),(2,1,2,5.00,2500.00,12500.00),(3,2,1,2.00,1500.00,3000.00);
/*!40000 ALTER TABLE `order_items` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orders`
--

DROP TABLE IF EXISTS `orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orders` (
  `id` int NOT NULL AUTO_INCREMENT,
  `order_number` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Номер заказа (например, 101)',
  `order_date` date NOT NULL COMMENT 'Дата заказа',
  `executor_id` int NOT NULL COMMENT 'Исполнитель (ссылка на clients)',
  `customer_id` int NOT NULL COMMENT 'Заказчик (ссылка на clients)',
  `total_amount` decimal(10,2) DEFAULT '0.00' COMMENT 'Итого, руб',
  PRIMARY KEY (`id`),
  KEY `fk_orders_executor` (`executor_id`),
  KEY `fk_orders_customer` (`customer_id`),
  CONSTRAINT `fk_orders_customer` FOREIGN KEY (`customer_id`) REFERENCES `clients` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_orders_executor` FOREIGN KEY (`executor_id`) REFERENCES `clients` (`id`) ON DELETE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orders`
--

LOCK TABLES `orders` WRITE;
/*!40000 ALTER TABLE `orders` DISABLE KEYS */;
INSERT INTO `orders` VALUES (1,'101','2025-12-01',3,1,27500.00),(2,'102','2025-12-05',3,2,3000.00),(3,'103','2025-12-10',3,1,15000.00),(4,'104','2025-12-15',3,2,12500.00);
/*!40000 ALTER TABLE `orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orders_december`
--

DROP TABLE IF EXISTS `orders_december`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orders_december` (
  `id` int NOT NULL AUTO_INCREMENT,
  `order_number` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Номер заказа (например, 101)',
  `order_date` date NOT NULL COMMENT 'Дата заказа',
  `executor_id` int NOT NULL COMMENT 'Исполнитель (ссылка на clients)',
  `customer_id` int NOT NULL COMMENT 'Заказчик (ссылка на clients)',
  `total_amount` decimal(10,2) DEFAULT '0.00' COMMENT 'Итого, руб',
  PRIMARY KEY (`id`),
  KEY `fk_orders_executor` (`executor_id`),
  KEY `fk_orders_customer` (`customer_id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orders_december`
--

LOCK TABLES `orders_december` WRITE;
/*!40000 ALTER TABLE `orders_december` DISABLE KEYS */;
INSERT INTO `orders_december` VALUES (1,'101','2025-12-01',3,1,48500.00),(2,'102','2025-12-02',3,2,5400.00),(3,'103','2025-12-03',3,1,0.00);
/*!40000 ALTER TABLE `orders_december` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `specifications`
--

DROP TABLE IF EXISTS `specifications`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `specifications` (
  `id` int NOT NULL AUTO_INCREMENT,
  `service_item_id` int NOT NULL COMMENT 'Продукция/Работа (например, Замена масла)',
  `manufacturer_id` int NOT NULL COMMENT 'Изготовитель (ссылка на clients)',
  `material_item_id` int NOT NULL COMMENT 'Материал (ссылка на items)',
  `quantity` decimal(10,2) NOT NULL COMMENT 'Количество',
  PRIMARY KEY (`id`),
  KEY `fk_spec_service` (`service_item_id`),
  KEY `fk_spec_manufacturer` (`manufacturer_id`),
  KEY `fk_spec_material` (`material_item_id`),
  CONSTRAINT `fk_spec_manufacturer` FOREIGN KEY (`manufacturer_id`) REFERENCES `clients` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_spec_material` FOREIGN KEY (`material_item_id`) REFERENCES `items` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_spec_service` FOREIGN KEY (`service_item_id`) REFERENCES `items` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `specifications`
--

LOCK TABLES `specifications` WRITE;
/*!40000 ALTER TABLE `specifications` DISABLE KEYS */;
INSERT INTO `specifications` VALUES (1,1,3,3,4.00),(2,1,3,4,1.00),(3,2,3,5,1.00);
/*!40000 ALTER TABLE `specifications` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tasks`
--

DROP TABLE IF EXISTS `tasks`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tasks` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Login` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Text` text COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `idx_tasks_login` (`Login`,`Id`),
  CONSTRAINT `fk_tasks_users` FOREIGN KEY (`Login`) REFERENCES `users` (`Login`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tasks`
--

LOCK TABLES `tasks` WRITE;
/*!40000 ALTER TABLE `tasks` DISABLE KEYS */;
INSERT INTO `tasks` VALUES (2,'ivan','Позвонить маме'),(9,'superadmin','Сделать все норм');
/*!40000 ALTER TABLE `tasks` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `Login` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Hash` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Salt` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Role` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`Login`),
  KEY `idx_users_role` (`Role`),
  CONSTRAINT `chk_role` CHECK ((`Role` in (_utf8mb4'Супер Админ',_utf8mb4'Админ',_utf8mb4'Пользователь')))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES ('admin','TShwj2odM1+sidoJy+gaZ4lkG76A5Iv9z0Z4gNQrbGY=','PXgSKbFZ9DFoyUEwbEnPPw==','Админ'),('ivan','LLWmjPWkPQZJEkONw9hb/CKudMI2n2h+kOVgbwRvOVY=','B7kPCTCqIfZNWYjWF+/+CQ==','Пользователь'),('Lukoshenko','LLF/ij4Sl4jysVnNRXfs3gzgjiPjf2KiNvX0GRZ8seo=','4oo7kHyy0ch/C/9AEtr2Sg==','Админ'),('superadmin','5wNYmQTGRBfIK+6Cp7kgaB2i9Xw8wqLdJNnXq32+nc0=','h6xwa8xyfb51cRUgWuudCA==','Супер Админ'),('user','0Y0bpBwURqoWan8zjlf/UCqJp1lxFU0ALa2AKVqkBRM=','ojnXqrjXeQcwC1s5l+p7ag==','Пользователь');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `work_executions`
--

DROP TABLE IF EXISTS `work_executions`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `work_executions` (
  `id` int NOT NULL AUTO_INCREMENT,
  `order_id` int NOT NULL COMMENT 'Ссылка на заказ-наряд',
  `execution_date` date NOT NULL COMMENT 'Дата выполнения',
  `item_id` int NOT NULL COMMENT 'Ссылка на выполненную работу',
  `quantity` decimal(10,2) NOT NULL COMMENT 'Кол-во',
  PRIMARY KEY (`id`),
  KEY `fk_work_exec_order` (`order_id`),
  KEY `fk_work_exec_item` (`item_id`),
  CONSTRAINT `fk_work_exec_item` FOREIGN KEY (`item_id`) REFERENCES `items` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_work_exec_order` FOREIGN KEY (`order_id`) REFERENCES `orders` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `work_executions`
--

LOCK TABLES `work_executions` WRITE;
/*!40000 ALTER TABLE `work_executions` DISABLE KEYS */;
INSERT INTO `work_executions` VALUES (1,1,'2025-12-02',1,10.00),(2,1,'2025-12-02',2,5.00),(3,2,'2025-12-03',1,2.00);
/*!40000 ALTER TABLE `work_executions` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-11 12:58:20
